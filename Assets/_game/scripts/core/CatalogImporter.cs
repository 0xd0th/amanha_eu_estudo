using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace AmanhaEuEstudo.Core
{
    public sealed class CatalogImportResult
    {
        // Only meaningful when there is no error.
        public CatalogData Data { get; } = new CatalogData();
        public List<string> Errors { get; } = new List<string>();
        public bool Success => Errors.Count == 0;
    }

    // Turns the two catalog files (format in Docs/CATALOGO-FORMATO.md) into catalog data. Pure C#.
    public static class CatalogImporter
    {
        public const int Format = 1;
        public const string PlayerToken = "[JOGADOR]";
        private const string PlayerSpeaker = "JOGADOR";
        private const int MinOptions = 3;
        private const int MaxOptions = 4;
        private static readonly Regex Token = new Regex(@"\{([^{}]*)\}");

        private static readonly Dictionary<string, DayStage> Stages = new Dictionary<string, DayStage>
        {
            { "manha", DayStage.Morning }, { "tarde", DayStage.Afternoon },
            { "extra", DayStage.ExtraEvent }, { "noite", DayStage.Night },
        };

        private static readonly Dictionary<string, MinigameKind> Minigames = new Dictionary<string, MinigameKind>
        {
            { "nenhum", MinigameKind.None }, { "aula", MinigameKind.Lesson }, { "academia", MinigameKind.Gym },
        };

        private sealed class Context
        {
            public CatalogImportResult result;
            public readonly Dictionary<string, string> names = new Dictionary<string, string>();
            public List<string> Errors => result.Errors;

            // Replaces {A}, {B}, {C} with the character names.
            public string Resolve(string text, string path)
            {
                return Token.Replace(text, match =>
                {
                    if (names.TryGetValue(match.Groups[1].Value, out string name)) return name;
                    Errors.Add($"{path}: unknown character '{match.Value}'.");
                    return match.Value;
                });
            }

            public string Text(JsonObjectReader reader, string key, bool required = true)
            {
                return Resolve(reader.Text(key, required), $"{reader.Path}.{key}");
            }
        }

        public static CatalogImportResult Import(string catalogJson, string questionsJson, BalanceRules balance)
        {
            var context = new Context { result = new CatalogImportResult() };
            if (balance == null)
            {
                context.Errors.Add("Balance rules missing.");
                return context.result;
            }

            var catalog = Root(catalogJson, "catalogo", context);
            var questions = Root(questionsJson, "perguntas", context);
            if (catalog != null) ReadCatalog(catalog, context);
            if (questions != null) ReadQuestions(questions, context);
            if (catalog == null || questions == null) return context.result;

            context.Errors.AddRange(CatalogValidator.Validate(context.result.Data, balance));
            CheckCompleteness(context, balance);
            return context.result;
        }

        private static JsonObjectReader Root(string json, string name, Context context)
        {
            try
            {
                var reader = JsonObjectReader.From(CatalogJson.Parse(json), name, context.Errors);
                if (reader != null && reader.Integer("formato") != Format)
                    context.Errors.Add($"{name}.formato: expected {Format}.");
                return reader;
            }
            catch (FormatException e)
            {
                context.Errors.Add($"{name}: {e.Message}");
                return null;
            }
        }

        private static void ReadCatalog(JsonObjectReader root, Context context)
        {
            var data = context.result.Data;
            data.catalogId = root.Text("id");

            var characters = new List<CharacterDefinition>();
            foreach (var item in root.Objects("personagens"))
            {
                var character = new CharacterDefinition { code = item.Text("codigo"), name = item.Text("nome") };
                item.Done();
                if (context.names.ContainsKey(character.code))
                    context.Errors.Add($"{item.Path}: repeated character code '{character.code}'.");
                context.names[character.code] = character.name;
                characters.Add(character);
            }
            data.characters = characters.ToArray();
            data.tags = root.Texts("tags");

            data.combos = root.Objects("combos").Select(item =>
            {
                var combo = new ComboRule
                {
                    id = item.Text("id"),
                    afternoonTag = item.Text("tagTarde"),
                    nightTag = item.Text("tagNoite"),
                    effect = item.Effect("efeito"),
                };
                item.Done();
                return combo;
            }).ToArray();

            data.events = root.Objects("eventos").Select(item => ReadEvent(item, context)).ToArray();
            data.conversations = root.Objects("conversas").Select(item => ReadConversation(item, context))
                .ToArray();
            root.Done();
        }

        private static EventDefinition ReadEvent(JsonObjectReader item, Context context)
        {
            var result = new EventDefinition { id = item.Text("id"), day = item.Integer("dia") };
            string stage = item.Text("estagio");
            if (!Stages.TryGetValue(stage, out result.stage))
                context.Errors.Add($"{item.Path}.estagio: use manha, tarde, extra or noite.");
            result.context = context.Text(item, "contexto");
            result.characters = item.Texts("personagens");
            foreach (string code in result.characters)
                if (!context.names.ContainsKey(code))
                    context.Errors.Add($"{item.Path}.personagens: unknown character '{code}'.");
            result.alternatives = item.Objects("alternativas")
                .Select(alternative => ReadAlternative(alternative, context)).ToArray();
            item.Done();
            return result;
        }

        private static AlternativeDefinition ReadAlternative(JsonObjectReader item, Context context)
        {
            var result = new AlternativeDefinition
            {
                id = item.Text("id"),
                text = context.Text(item, "rotulo"),
                subtext = context.Text(item, "subtexto", false),
                effect = item.Effect("efeito"),
                tags = item.Texts("tags"),
                consequence = context.Text(item, "consequencia"),
                provisional = item.Flag("provisorio", true),
                hidden = !item.Flag("disponivel", false, true),
            };
            if (!Minigames.TryGetValue(item.Text("minigame"), out result.minigame))
                context.Errors.Add($"{item.Path}.minigame: use nenhum, aula or academia.");
            // The field is reserved: there is no rule for conditions yet.
            if (item.Items("condicoes", false).Count > 0)
                context.Errors.Add($"{item.Path}.condicoes: conditions are not supported yet.");
            item.Done();
            return result;
        }

        private static ConversationDefinition ReadConversation(JsonObjectReader item, Context context)
        {
            var result = new ConversationDefinition
            {
                day = item.Integer("dia"),
                lines = ReadLines(item, "falas", context),
                responses = item.Objects("respostas").Select(response =>
                {
                    var definition = new ResponseDefinition
                    {
                        text = context.Text(response, "texto"),
                        lines = ReadLines(response, "falas", context),
                    };
                    response.Done();
                    return definition;
                }).ToArray(),
                closing = ReadLines(item, "fechamento", context),
            };
            item.Done();
            return result;
        }

        private static DialogueLine[] ReadLines(JsonObjectReader owner, string key, Context context)
        {
            return owner.Objects(key).Select(item =>
            {
                string who = item.Text("quem");
                string speaker = PlayerToken;
                if (who != PlayerSpeaker && !context.names.TryGetValue(who, out speaker))
                    context.Errors.Add($"{item.Path}.quem: unknown character '{who}'.");
                var line = new DialogueLine { speaker = speaker, text = context.Text(item, "texto") };
                item.Done();
                return line;
            }).ToArray();
        }

        private static void ReadQuestions(JsonObjectReader root, Context context)
        {
            context.result.Data.questions = root.Objects("perguntas").Select(item =>
            {
                var question = new QuizQuestion
                {
                    id = item.Text("id"),
                    day = item.Integer("dia"),
                    difficulty = ReadDifficulty(item, context),
                    prompt = item.Text("pergunta"),
                    options = item.Texts("opcoes"),
                    correct = item.Integer("correta"),
                    provisional = item.Flag("provisorio", true),
                };
                item.Done();
                return question;
            }).ToArray();
            root.Done();
        }

        private static QuestionDifficulty ReadDifficulty(JsonObjectReader item, Context context)
        {
            if (!item.Has("dificuldade")) return QuestionDifficulty.Medium;
            switch (item.Text("dificuldade").ToLowerInvariant())
            {
                case "facil": case "fácil": return QuestionDifficulty.Easy;
                case "medio": case "médio": return QuestionDifficulty.Medium;
                case "dificil": case "difícil": return QuestionDifficulty.Hard;
                default:
                    context.Errors.Add($"{item.Path}.dificuldade: use facil, medio ou dificil.");
                    return QuestionDifficulty.Medium;
            }
        }

        // A playable match: every decision point, one conversation per day and enough questions for a round.
        private static void CheckCompleteness(Context context, BalanceRules balance)
        {
            var data = context.result.Data;
            var errors = context.Errors;
            foreach (var (day, stage) in balance.Schedule())
            {
                var found = data.EventAt(day, stage);
                if (found == null)
                    errors.Add($"Missing event: day {day}, {stage}.");
                else if (!found.alternatives.Any(a => MatchRules.IsAllowed(balance, day, stage, a)))
                    errors.Add($"{found.id}: no alternative can be chosen.");
                else if (stage == DayStage.Morning && balance.IsLessonMandatory(day)
                         && found.alternatives.Any(a => a.minigame != MinigameKind.Lesson))
                    errors.Add($"{found.id}: the lesson is mandatory, skipping cannot be listed.");
            }

            int roundSize = (balance.quiz ?? new QuizRoundRules()).questionsPerRound;
            if (data.questions.Length < roundSize)
                errors.Add($"Question bank: expected at least {roundSize} questions, found {data.questions.Length}.");
            for (int day = 1; day <= balance.totalDays; day++)
            {
                int conversations = data.conversations.Count(c => c.day == day);
                if (conversations != 1) errors.Add($"Day {day}: expected one conversation, found {conversations}.");
                else if (data.ConversationOf(day).lines.Length == 0 || data.ConversationOf(day).responses.Length == 0)
                    errors.Add($"Day {day}: the conversation needs lines and at least one response.");


            }

            var ids = new HashSet<string>();
            foreach (var question in data.questions)
            {
                if (!ids.Add(question.id)) errors.Add($"Repeated question id '{question.id}'.");
                if (question.day < 1 || question.day > balance.totalDays)
                    errors.Add($"{question.id}: day out of range.");
                if (question.options.Length < MinOptions || question.options.Length > MaxOptions)
                    errors.Add($"{question.id}: use {MinOptions} or {MaxOptions} options.");
                if (question.correct < 0 || question.correct >= question.options.Length)
                    errors.Add($"{question.id}: 'correta' points to no option.");
                if (question.options.Distinct().Count() != question.options.Length)
                    errors.Add($"{question.id}: repeated option.");
            }
        }
    }
}
