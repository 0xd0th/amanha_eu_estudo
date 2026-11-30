using System.Linq;
using AmanhaEuEstudo.UI;
using AmanhaEuEstudo.Core;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace AmanhaEuEstudo.EditorTools
{
    public static class SegmentedHudSetup
    {
        private const string Folder="Assets/_game/art/ui/hud/";
        [MenuItem("Tools/Amanhã eu estudo/HUD/Aplicar barras segmentadas")]
        public static void Apply()
        {
            var config=AssetDatabase.LoadAssetAtPath<HudConfig>("Assets/_game/data/game_rules/HudConfig.asset");
            var so=new SerializedObject(config);var bars=so.FindProperty("bars");
            for(int i=0;i<bars.arraySize;i++)
            {
                var bar=bars.GetArrayElementAtIndex(i);var stat=(StatType)bar.FindPropertyRelative("stat").intValue;
                string name=stat==StatType.Health?"barra_fisica_vazia":stat==StatType.Psychological?"barra_psicologica_vazia":"barra_social_vazia";
                string path=Folder+name+".png";
                var importer=(TextureImporter)AssetImporter.GetAtPath(path);
                importer.textureType=TextureImporterType.Sprite;importer.spriteImportMode=SpriteImportMode.Single;
                importer.filterMode=FilterMode.Point;importer.mipmapEnabled=false;importer.alphaIsTransparency=true;
                importer.textureCompression=TextureImporterCompression.Uncompressed;importer.npotScale=TextureImporterNPOTScale.None;importer.SaveAndReimport();
                var sprite=AssetDatabase.LoadAssetAtPath<Sprite>(path);
                ColorUtility.TryParseHtmlString(stat==StatType.Health?"#490100":stat==StatType.Psychological?"#F3898B":"#102B42",out var color);
                float x=stat==StatType.Health?150:stat==StatType.Psychological?190:135;
                bar.FindPropertyRelative("barArt").objectReferenceValue=sprite;
                var slot=bar.FindPropertyRelative("barSlot");if(slot!=null){slot.FindPropertyRelative("catalog").objectReferenceValue=null;slot.FindPropertyRelative("slotId").stringValue="";}
                bar.FindPropertyRelative("segmented").boolValue=true;
                bar.FindPropertyRelative("segmentArea").rectValue=new Rect(x/sprite.rect.width,44/sprite.rect.height,310/sprite.rect.width,38/sprite.rect.height);
                bar.FindPropertyRelative("fillColor").colorValue=color;bar.FindPropertyRelative("pixelSteps").intValue=0;
                bar.FindPropertyRelative("fillStart").floatValue=0;
            }
            so.ApplyModifiedPropertiesWithoutUndo();EditorUtility.SetDirty(config);AssetDatabase.SaveAssets();
            ApplyPrefab("Assets/_game/prefabs/ui/StatBar.prefab",config,true);
            ApplyPrefab("Assets/_game/prefabs/ui/HUD.prefab",config,false);
            AssetDatabase.SaveAssets();
            Debug.Log("HUD_SEGMENTS_READY: ten cells, 0–100, three empty sprites; no full-reference asset imported.");
        }
        private static void ApplyPrefab(string path,HudConfig config,bool standalone)
        {
            var root=PrefabUtility.LoadPrefabContents(path);
            try
            {
                foreach(var view in root.GetComponentsInChildren<StatBarView>(true))
                {
                    if(!config.TryGetBar(view.Stat,out var visual))continue;
                    if(standalone)((RectTransform)view.transform).sizeDelta=new Vector2(212,56);
                    HudStoryboardBuilder.StyleBar(view.transform,visual.barArt);
                    var back=view.transform.Find("Frame/Background");
                    var segment=back.GetComponentInChildren<SegmentedBarFill>(true);
                    if(segment==null)
                    {
                        var host=new GameObject("Segments",typeof(RectTransform),typeof(SegmentedBarFill));host.transform.SetParent(back,false);
                        var rt=(RectTransform)host.transform;rt.anchorMin=Vector2.zero;rt.anchorMax=Vector2.one;rt.offsetMin=rt.offsetMax=Vector2.zero;
                        segment=host.GetComponent<SegmentedBarFill>();segment.BuildCells();
                    }
                    var so=new SerializedObject(view);so.FindProperty("segments").objectReferenceValue=segment;so.ApplyModifiedPropertiesWithoutUndo();
                    view.Configure(config,view.Stat,0,100);view.SetInstant(50);
                }
                PrefabUtility.SaveAsPrefabAsset(root,path);
            }
            finally { PrefabUtility.UnloadPrefabContents(root); }
        }
    }
}
