using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace AmanhaEuEstudo.EditorTools
{
    // Copies only the storyboard sprites each phase needs. Never overwrites an existing asset.
    public static class StoryboardSpriteImporter
    {
        private const string SourceFolder = "Docs/storyboard/sprites";
        private const float PixelsPerUnit = 100f;

        private struct Entry
        {
            public string source;
            public string destination;

            public Entry(string source, string destination)
            {
                this.source = source;
                this.destination = destination;
            }
        }

        // Add the sprites of each new phase here.
        private static readonly Entry[] Entries =
        {
            // Phase 1, frame 07: exit icon.
            new Entry("p07_016_1153x1153.png", FlowPaths.TitleArt + "/icone_sair.png"),
            // Phase 2, frame 50: point of view at the machine.
            new Entry("p50_128_1184x896.png", FlowPaths.Gym + "/pov_fundo.png"),
            new Entry("p50_129_1184x896.png", FlowPaths.Gym + "/pov_puxador.png"),
            // Phase 2, frames 53-54: doomscroll background and symbol.
            new Entry("p53_135_1280x864.png", FlowPaths.Doom + "/fundo_doomscroll.png"),
            new Entry("p53_138_448x397.png", FlowPaths.Doom + "/simbolo_zz.png"),
        };

        // Menu disabled in phase 3B: it writes legacy data or fixed sprites. Re-enabled when adapted to art slots.
        public static void Import()
        {
            if (!UiBuild.CanRun()) return;
            var report = new List<string>();
            foreach (var entry in Entries) report.Add(ImportOne(entry));
            AssetDatabase.SaveAssets();
            Debug.Log("[Sprites]\n" + string.Join("\n", report));
        }

        private static string ImportOne(Entry entry)
        {
            string source = Path.Combine(SourceFolder, entry.source);
            if (!File.Exists(source))
                return $"FALTA a origem: {source} (registrar em Docs/ASSETS-FALTANDO.md)";
            var sourceSize = PngSize(source);

            if (File.Exists(entry.destination))
            {
                var size = PngSize(entry.destination);
                if (size != sourceSize)
                    return $"NÃO sobrescrito: {entry.destination} tem {size.x}x{size.y}, a origem tem " +
                           $"{sourceSize.x}x{sourceSize.y}. Confira manualmente.";
                Configure(entry.destination);
                return $"Já existe (reaproveitado): {entry.destination}";
            }

            string name = Path.GetFileName(entry.destination);
            foreach (string path in Directory.GetFiles(FlowPaths.Art, name, SearchOption.AllDirectories))
            {
                if (PngSize(path) == sourceSize) return $"Equivalente em {path}: nada copiado.";
            }

            UiBuild.EnsureFolder(Path.GetDirectoryName(entry.destination).Replace('\\', '/'));
            File.Copy(source, entry.destination);
            AssetDatabase.ImportAsset(entry.destination);
            Configure(entry.destination);
            return $"Importado: {entry.source} -> {entry.destination}";
        }

        private static void Configure(string path)
        {
            var importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer == null) return;
            if (importer.textureType == TextureImporterType.Sprite
                && importer.spriteImportMode == SpriteImportMode.Single
                && importer.filterMode == FilterMode.Point
                && importer.textureCompression == TextureImporterCompression.Uncompressed
                && Mathf.Approximately(importer.spritePixelsPerUnit, PixelsPerUnit)
                && !importer.mipmapEnabled) return;

            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.filterMode = FilterMode.Point;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.spritePixelsPerUnit = PixelsPerUnit;
            importer.mipmapEnabled = false;
            importer.alphaIsTransparency = true;
            importer.SaveAndReimport();
        }

        // Width and height from the PNG header (big endian, bytes 16-23).
        private static Vector2Int PngSize(string path)
        {
            var header = new byte[24];
            using (var stream = File.OpenRead(path))
            {
                if (stream.Read(header, 0, header.Length) < header.Length) return Vector2Int.zero;
            }
            int Read(int i) => (header[i] << 24) | (header[i + 1] << 16) | (header[i + 2] << 8) | header[i + 3];
            return new Vector2Int(Read(16), Read(20));
        }
    }
}
