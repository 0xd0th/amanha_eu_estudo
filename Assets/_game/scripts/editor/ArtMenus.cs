using System.IO;
using System.Linq;
using System.Text;
using AmanhaEuEstudo.Art;
using UnityEditor;
using UnityEngine;

namespace AmanhaEuEstudo.EditorTools
{
    // Art catalog: creation, documentation, empty slots and import settings.
    public static class ArtMenus
    {
        private const string Folder = "Assets/_game/data/art";
        internal const string CatalogPath = Folder + "/ArtCatalog.asset";
        private const string SlotsDocument = "Docs/ARTE-SLOTS.md";
        private const string Menu = "Tools/Amanhã eu estudo/Arte/";

        // Adds the missing slots. Existing slots are never changed nor removed.
        [MenuItem(Menu + "Criar ou atualizar ArtCatalog", priority = 160)]
        public static void CreateOrUpdate()
        {
            if (!UiBuild.CanRun()) return;
            int added = EnsureCatalog(out var catalog);
            AssetDatabase.SaveAssets();
            Debug.Log($"[Arte] {CatalogPath}: {added} slot(s) novo(s), {catalog.slots.Count} no total.");
        }

        internal static int EnsureCatalog(out ArtCatalog catalog)
        {
            UiBuild.EnsureFolder(Folder);
            catalog = AssetDatabase.LoadAssetAtPath<ArtCatalog>(CatalogPath);
            if (catalog == null)
            {
                catalog = ScriptableObject.CreateInstance<ArtCatalog>();
                AssetDatabase.CreateAsset(catalog, CatalogPath);
            }
            int added = 0;
            foreach (var definition in ArtSlotCatalogDefinitions.All)
            {
                if (catalog.Find(definition.id) != null) continue;
                catalog.slots.Add(new ArtSlot
                {
                    id = definition.id,
                    kind = definition.kind,
                    description = definition.description,
                    whereUsed = definition.whereUsed,
                    frame = definition.frame,
                    size = definition.size,
                    placeholderColor = definition.color,
                });
                added++;
            }
            EditorUtility.SetDirty(catalog);
            return added;
        }

        [MenuItem(Menu + "Gerar Docs/ARTE-SLOTS.md", priority = 161)]
        public static void WriteDocument()
        {
            var catalog = Load();
            if (catalog == null) return;
            var text = new StringBuilder("# slots de arte\n\nGerado por `" + Menu
                + "Gerar Docs/ARTE-SLOTS.md`. Para trocar a arte, arraste o sprite no campo `sprite` do slot em `"
                + CatalogPath + "`.\n\n| id | descrição | onde aparece | tamanho sugerido | quadro | situação |\n"
                + "|---|---|---|---|---|---|\n");
            foreach (var slot in catalog.slots.OrderBy(slot => slot.id))
                text.AppendLine($"| `{slot.id}` | {slot.description} | {slot.whereUsed} | {slot.size.x}×{slot.size.y} "
                    + $"| {slot.frame} | {(slot.sprite != null ? "preenchido" : "vazio")} |");
            File.WriteAllText(SlotsDocument, text.ToString());
            Debug.Log($"[Arte] {SlotsDocument}: {catalog.slots.Count} slots.");
        }

        [MenuItem(Menu + "Listar slots vazios", priority = 162)]
        public static void ListEmpty()
        {
            var catalog = Load();
            if (catalog == null) return;
            var empty = catalog.slots.Where(slot => slot.sprite == null).Select(slot => slot.id).ToList();
            Debug.Log($"[Arte] {empty.Count} slot(s) vazio(s) de {catalog.slots.Count}:\n" + string.Join("\n", empty),
                catalog);
            foreach (string problem in catalog.ValidateIds()) Debug.LogError("[Arte] " + problem, catalog);
        }

        // Only the sprites placed in the "sprite" field of a slot; the old ones are never touched.
        [MenuItem(Menu + "Ajustar import dos sprites do catálogo", priority = 163)]
        public static void AdjustImport()
        {
            if (!UiBuild.CanRun()) return;
            var catalog = Load();
            if (catalog == null) return;
            int changed = 0, total = 0;
            var paths = catalog.slots.Where(slot => slot.sprite != null)
                .Select(slot => AssetDatabase.GetAssetPath(slot.sprite)).Distinct();
            foreach (string path in paths)
            {
                if (!(AssetImporter.GetAtPath(path) is TextureImporter importer)) continue;
                total++;
                if (importer.textureType == TextureImporterType.Sprite && importer.filterMode == FilterMode.Point
                    && importer.textureCompression == TextureImporterCompression.Uncompressed) continue;
                importer.textureType = TextureImporterType.Sprite;
                importer.filterMode = FilterMode.Point;
                importer.textureCompression = TextureImporterCompression.Uncompressed;
                importer.SaveAndReimport();
                changed++;
            }
            Debug.Log($"[Arte] Import: {changed} ajustado(s) de {total}.");
        }

        private static ArtCatalog Load()
        {
            var catalog = AssetDatabase.LoadAssetAtPath<ArtCatalog>(CatalogPath);
            if (catalog == null)
                Debug.LogError($"[Arte] Não encontrado: {CatalogPath}. Rode '{Menu}Criar ou atualizar ArtCatalog'.");
            return catalog;
        }
    }
}
