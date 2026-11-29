using System;
using System.IO;
using AmanhaEuEstudo.Core;
using UnityEngine;

namespace AmanhaEuEstudo.Flow
{
    // File access for the single save slot. The path is injected so tests can use a temporary folder.
    public sealed class SaveStore
    {
        private readonly string path;

        public SaveStore(string path)
        {
            if (string.IsNullOrWhiteSpace(path)) throw new ArgumentException("Save path is empty.", nameof(path));
            this.path = path;
        }

        public bool TryLoad(GameConfig config, out SaveData data)
        {
            data = null;
            try
            {
                return File.Exists(path) && SaveSerializer.TryParse(File.ReadAllText(path), config, out data);
            }
            catch (Exception e) when (e is IOException || e is UnauthorizedAccessException)
            {
                Debug.LogWarning($"Could not read the save file: {e.Message}");
                return false;
            }
        }

        // Writes to a temporary file first, so an interrupted write keeps the previous save.
        public bool Write(SaveData data)
        {
            if (data == null) return false;
            try
            {
                string folder = Path.GetDirectoryName(path);
                if (!string.IsNullOrEmpty(folder)) Directory.CreateDirectory(folder);
                string temporary = path + ".tmp";
                File.WriteAllText(temporary, SaveSerializer.ToJson(data));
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
    }
}
