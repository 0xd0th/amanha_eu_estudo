using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace AmanhaEuEstudo.Core
{
    // Strict JSON reading for the catalog files. Unlike JsonUtility it reports unknown keys, missing
    // fields and repeated keys, so a typo never becomes a silent zero.
    public static class CatalogJson
    {
        // Returns Dictionary<string, object>, List<object>, string, double, bool or null.
        public static object Parse(string text)
        {
            if (text == null) throw new FormatException("Empty JSON.");
            int position = 0;
            if (text.Length > 0 && text[0] == '﻿') position = 1;
            object value = Value(text, ref position, 0);
            Skip(text, ref position);
            if (position != text.Length) throw Error(text, position, "unexpected content after the end");
            return value;
        }

        private const int MaxDepth = 32;

        private static object Value(string text, ref int position, int depth)
        {
            if (depth > MaxDepth) throw Error(text, position, "nested too deeply");
            Skip(text, ref position);
            if (position >= text.Length) throw Error(text, position, "unexpected end");
            char c = text[position];
            if (c == '{') return Object(text, ref position, depth + 1);
            if (c == '[') return Array(text, ref position, depth + 1);
            if (c == '"') return String(text, ref position);
            if (Literal(text, ref position, "true")) return true;
            if (Literal(text, ref position, "false")) return false;
            if (Literal(text, ref position, "null")) return null;
            return Number(text, ref position);
        }

        private static Dictionary<string, object> Object(string text, ref int position, int depth)
        {
            var result = new Dictionary<string, object>();
            position++;
            Skip(text, ref position);
            if (Take(text, ref position, '}')) return result;
            while (true)
            {
                Skip(text, ref position);
                if (position >= text.Length || text[position] != '"') throw Error(text, position, "expected a key");
                string key = String(text, ref position);
                Skip(text, ref position);
                if (!Take(text, ref position, ':')) throw Error(text, position, "expected ':'");
                if (result.ContainsKey(key)) throw Error(text, position, $"repeated key '{key}'");
                result[key] = Value(text, ref position, depth);
                Skip(text, ref position);
                if (Take(text, ref position, '}')) return result;
                if (!Take(text, ref position, ',')) throw Error(text, position, "expected ',' or '}'");
            }
        }

        private static List<object> Array(string text, ref int position, int depth)
        {
            var result = new List<object>();
            position++;
            Skip(text, ref position);
            if (Take(text, ref position, ']')) return result;
            while (true)
            {
                result.Add(Value(text, ref position, depth));
                Skip(text, ref position);
                if (Take(text, ref position, ']')) return result;
                if (!Take(text, ref position, ',')) throw Error(text, position, "expected ',' or ']'");
            }
        }

        private static string String(string text, ref int position)
        {
            var result = new StringBuilder();
            position++;
            while (position < text.Length)
            {
                char c = text[position++];
                if (c == '"') return result.ToString();
                if (c != '\\')
                {
                    result.Append(c);
                    continue;
                }
                if (position >= text.Length) break;
                char escape = text[position++];
                switch (escape)
                {
                    case '"': case '\\': case '/': result.Append(escape); break;
                    case 'b': result.Append('\b'); break;
                    case 'f': result.Append('\f'); break;
                    case 'n': result.Append('\n'); break;
                    case 'r': result.Append('\r'); break;
                    case 't': result.Append('\t'); break;
                    case 'u':
                        if (position + 4 > text.Length || !int.TryParse(text.Substring(position, 4),
                                NumberStyles.HexNumber, CultureInfo.InvariantCulture, out int code))
                            throw Error(text, position, "bad unicode escape");
                        result.Append((char)code);
                        position += 4;
                        break;
                    default: throw Error(text, position, "bad escape");
                }
            }
            throw Error(text, position, "unterminated text");
        }

        private static double Number(string text, ref int position)
        {
            int start = position;
            while (position < text.Length && "+-0123456789.eE".IndexOf(text[position]) >= 0) position++;
            if (start == position || !double.TryParse(text.Substring(start, position - start), NumberStyles.Float,
                    CultureInfo.InvariantCulture, out double value))
                throw Error(text, start, "unexpected value");
            return value;
        }

        private static bool Literal(string text, ref int position, string literal)
        {
            if (string.CompareOrdinal(text, position, literal, 0, literal.Length) != 0) return false;
            position += literal.Length;
            return true;
        }

        private static bool Take(string text, ref int position, char expected)
        {
            if (position >= text.Length || text[position] != expected) return false;
            position++;
            return true;
        }

        private static void Skip(string text, ref int position)
        {
            while (position < text.Length && char.IsWhiteSpace(text[position])) position++;
        }

        private static FormatException Error(string text, int position, string message)
        {
            int line = 1 + text.Take(Math.Min(position, text.Length)).Count(c => c == '\n');
            return new FormatException($"JSON, line {line}: {message}.");
        }
    }

    // Typed reading of one JSON object, collecting every problem instead of stopping at the first.
    internal sealed class JsonObjectReader
    {
        private readonly Dictionary<string, object> values;
        private readonly HashSet<string> used = new HashSet<string>();
        private readonly List<string> errors;

        public string Path { get; }

        private JsonObjectReader(Dictionary<string, object> values, string path, List<string> errors)
        {
            this.values = values;
            this.errors = errors;
            Path = path;
        }

        public static JsonObjectReader From(object value, string path, List<string> errors)
        {
            if (value is Dictionary<string, object> map) return new JsonObjectReader(map, path, errors);
            errors.Add($"{path}: expected an object.");
            return null;
        }

        public bool Has(string key) => values.ContainsKey(key);

        public string Text(string key, bool required = true)
        {
            if (!Find(key, required, out object value)) return string.Empty;
            if (value is string text && (!required || !string.IsNullOrWhiteSpace(text))) return text;
            errors.Add($"{Path}.{key}: expected a non empty text.");
            return string.Empty;
        }

        public int Integer(string key)
        {
            if (!Find(key, true, out object value)) return 0;
            if (TryInteger(value, out int number)) return number;
            errors.Add($"{Path}.{key}: expected a whole number.");
            return 0;
        }

        public bool Flag(string key, bool required, bool fallback = false)
        {
            if (!Find(key, required, out object value)) return fallback;
            if (value is bool flag) return flag;
            errors.Add($"{Path}.{key}: expected true or false.");
            return fallback;
        }

        // [F, P, S, E]
        public EffectVector Effect(string key)
        {
            if (!Find(key, true, out object value)) return EffectVector.Zero;
            var numbers = new int[Meters.Count];
            if (value is List<object> list && list.Count == Meters.Count
                && Enumerable.Range(0, Meters.Count).All(i => TryInteger(list[i], out numbers[i])))
                return new EffectVector(numbers[0], numbers[1], numbers[2], numbers[3]);
            errors.Add($"{Path}.{key}: expected four whole numbers [F, P, S, E].");
            return EffectVector.Zero;
        }

        public string[] Texts(string key, bool required = true)
        {
            if (!Find(key, required, out object value)) return new string[0];
            if (value is List<object> list && list.All(item => item is string))
                return list.Cast<string>().ToArray();
            errors.Add($"{Path}.{key}: expected a list of texts.");
            return new string[0];
        }

        public List<object> Items(string key, bool required = true)
        {
            if (!Find(key, required, out object value)) return new List<object>();
            if (value is List<object> list) return list;
            errors.Add($"{Path}.{key}: expected a list.");
            return new List<object>();
        }

        // Readers of the objects of a list. "label" names each item in the error messages.
        public IEnumerable<JsonObjectReader> Objects(string key, bool required = true)
        {
            var items = Items(key, required);
            for (int i = 0; i < items.Count; i++)
            {
                var reader = From(items[i], $"{Path}.{key}[{i}]", errors);
                if (reader != null) yield return reader;
            }
        }

        // Call after reading every known key.
        public void Done()
        {
            foreach (string key in values.Keys)
                if (!used.Contains(key)) errors.Add($"{Path}: unknown key '{key}'.");
        }

        private bool Find(string key, bool required, out object value)
        {
            used.Add(key);
            if (values.TryGetValue(key, out value)) return true;
            if (required) errors.Add($"{Path}: missing '{key}'.");
            return false;
        }

        private static bool TryInteger(object value, out int number)
        {
            number = 0;
            if (!(value is double real) || real != Math.Floor(real) || real < int.MinValue || real > int.MaxValue)
                return false;
            number = (int)real;
            return true;
        }
    }
}
