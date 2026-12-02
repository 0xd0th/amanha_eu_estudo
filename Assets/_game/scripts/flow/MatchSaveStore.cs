using System;
using System.IO;
using AmanhaEuEstudo.Core;
using UnityEngine;

namespace AmanhaEuEstudo.Flow
{
    // File access for the save slot. The path is injected so tests can use a temporary folder.
    // Losing during the preparation does not touch the file; the result of the exam erases it.
    public sealed class MatchSaveStore
    {
        private readonly string path;

        public MatchSaveStore(string path)
        {
            if (string.IsNullOrWhiteSpace(path)) throw new ArgumentException("Save path is empty.", nameof(path));
            this.path = path;
        }

        public bool TryLoad(BalanceRules rules, out MatchSave data)
        {
            data = null;
            try
            {
                return File.Exists(path) && MatchSaveSerializer.TryParse(File.ReadAllText(path), rules, out data);
            }
            catch (Exception e) when (e is IOException || e is UnauthorizedAccessException)
            {
                Debug.LogWarning($"Could not read the save file: {e.Message}");
                return false;
            }
        }

        // After the exam the match is over.
        public void Delete()
        {
            try
            {
                if (File.Exists(path)) File.Delete(path);
            }
            catch (Exception e) when (e is IOException || e is UnauthorizedAccessException)
            {
                Debug.LogError($"Could not delete the save file: {e.Message}");
            }
        }

        // Writes to a temporary file first, so an interrupted write keeps the previous save.
        public bool Write(MatchSave data)
        {
            if (data == null) return false;
            try
            {
                string folder = Path.GetDirectoryName(path);
                if (!string.IsNullOrEmpty(folder)) Directory.CreateDirectory(folder);
                string temporary = path + ".tmp";
                File.WriteAllText(temporary, MatchSaveSerializer.ToJson(data));
                if (File.Exists(path)) File.Replace(temporary, path, null);
                else File.Move(temporary, path);
                return true;
            }
            catch (Exception e) when (e is IOException || e is UnauthorizedAccessException)
            {
                Debug.LogError($"Could not write the save file: {e.Message}");
                return false;
            }
        }
    }
}
