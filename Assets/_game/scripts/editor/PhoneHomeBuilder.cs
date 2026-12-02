using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

public static class PhoneHomeBuilder
{
    const string ScenePath = "Assets/_game/scenes/01_init_screen.unity";
    const string PrefabPath = "Assets/_game/prefabs/ui/phone_home.prefab";
    static Font font;
    static RectTransform Rect(string name, Transform parent, Vector2 size, Vector2 position)
    {
        var rect = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
        rect.SetParent(parent, false); rect.sizeDelta = size; rect.anchoredPosition = position;
        return rect;
    }
    static Image Box(string name, Transform parent, Vector2 size, Vector2 position, Color color)
    {
        var image = Rect(name, parent, size, position).gameObject.AddComponent<Image>();
        image.color = color;
        image.raycastTarget = false;
        if (name == "StatusPanel" || name == "Dock" || name == "IconBackground")
        {
            image.sprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/_game/art/ui/hud/phone/rounded_panel.png");
            image.type = Image.Type.Sliced;
        }
        return image;
    }
    static Text Label(string name, Transform parent, string value, int size, Vector2 dimensions, Vector2 position)
    {
        var text = Rect(name, parent, dimensions, position).gameObject.AddComponent<Text>();
        text.font = font; text.fontSize = size; text.text = value;
        text.color = Color.white; text.alignment = TextAnchor.MiddleCenter; text.raycastTarget = false;
        return text;
    }
    static void Stretch(RectTransform r) { r.anchorMin=Vector2.zero; r.anchorMax=Vector2.one; r.offsetMin=r.offsetMax=Vector2.zero; }
    static PhoneAppTile Tile(Transform parent, string id, string label, string glyph, Vector2 position, Color color, bool footer=false)
    {
        var root = Rect(char.ToUpperInvariant(id[0]) + id.Substring(1) + "App", parent, new Vector2(112,142), position);
        var tile = root.gameObject.AddComponent<PhoneAppTile>(); tile.appId=id;
        tile.group = root.gameObject.AddComponent<CanvasGroup>();
        var background = Box("IconBackground", root, new Vector2(100,100), new Vector2(0,15), color);
        background.raycastTarget=true;
        tile.button=background.gameObject.AddComponent<Button>(); tile.button.targetGraphic=background;
        tile.icon=Box("Icon", background.transform, new Vector2(76,76), Vector2.zero, Color.white);
        tile.icon.preserveAspect=true;tile.icon.enabled=false;
        tile.placeholder=Label("Placeholder", background.transform, glyph, footer?18:24, new Vector2(94,80),Vector2.zero);
        tile.label=Label("Label",root,label,9,new Vector2(118,32),new Vector2(0,-54));
        return tile;
    }
    [MenuItem("Tools/Game/Create Phone Home")]
    public static void Build()
    {
        if (System.IO.File.Exists(PrefabPath)) { Debug.Log("Phone Home já existe. Edite o prefab para preservar seus ajustes."); return; }
        var scene=EditorSceneManager.OpenScene(ScenePath);
        font=AssetDatabase.LoadAssetAtPath<Font>("Assets/_game/art/fonts/pressstart2p.ttf");
        var oldCanvas=Object.FindObjectsByType<Canvas>(FindObjectsInactive.Include,FindObjectsSortMode.None).Single(c=>c.name=="Canvas");
        var oldBackground=oldCanvas.GetComponentsInChildren<Image>(true).Single(i=>i.name=="BackgroundImage").sprite;
        var phoneSprite=oldCanvas.GetComponentsInChildren<Image>(true).Single(i=>i.name=="PhoneFrameImage").sprite;
        var root=new GameObject("PhoneHome",typeof(RectTransform),typeof(Canvas),typeof(CanvasScaler),typeof(GraphicRaycaster),typeof(PhoneHomeController));
        root.GetComponent<Canvas>().renderMode=RenderMode.ScreenSpaceOverlay;root.GetComponent<Canvas>().sortingOrder=100;
        var scaler=root.GetComponent<CanvasScaler>();scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution=new Vector2(1920,1080);scaler.screenMatchMode=CanvasScaler.ScreenMatchMode.Expand;
        var bg=Box("Background",root.transform,Vector2.zero,Vector2.zero,Color.white);Stretch(bg.rectTransform);bg.sprite=oldBackground;
        var shade=Box("BackgroundShade",root.transform,Vector2.zero,Vector2.zero,new Color(0,0,0,.25f));Stretch(shade.rectTransform);shade.raycastTarget=true;
        var frame=Rect("Composition",root.transform,new Vector2(1920,1080),Vector2.zero);
        var phone=Box("HandPhoneImage",frame,new Vector2(850,1272),new Vector2(65,-125),Color.white);phone.sprite=phoneSprite;phone.preserveAspect=true;
        var screen=Rect("PhoneScreen",frame,new Vector2(380,740),new Vector2(-38,100));
        var stats=Box("StatusPanel",screen,new Vector2(360,180),new Vector2(0,260),new Color(1,1,1,.22f));
        var percentages=new List<Text>();
        string[] symbols={"M","S","+"};
        for(int i=0;i<3;i++)
        {
            var stat=Box("StatusPlaceholder"+(i+1),stats.transform,new Vector2(92,92),new Vector2((i-1)*116,20),new Color(1,1,1,.28f));
            Label("Placeholder",stat.transform,symbols[i],38,new Vector2(85,80),Vector2.zero);
            percentages.Add(Label("Value",stats.transform,"60%",20,new Vector2(112,40),new Vector2((i-1)*116,-55)));
        }
        var apps=new List<PhoneAppTile>();
        apps.Add(Tile(screen,"college","FACULDADE","FAC",new Vector2(-120,75),new Color(.12f,.36f,.85f)));
        apps.Add(Tile(screen,"gym","ACADEMIA","ACA",new Vector2(0,75),new Color(.35f,.43f,.5f)));
        apps.Add(Tile(screen,"transport","UBER","UBR",new Vector2(120,75),new Color(.12f,.13f,.16f)));
        apps.Add(Tile(screen,"instagram","INSTANTGRAM","IG",new Vector2(-120,-95),new Color(.7f,.25f,.45f)));
        apps.Add(Tile(screen,"tiktok","TOKTOK","TOK",new Vector2(0,-95),new Color(.15f,.2f,.25f)));
        apps.Add(Tile(screen,"spark","SPARK","SPK",new Vector2(120,-95),new Color(.85f,.6f,.12f)));
        Box("Dock",screen,new Vector2(370,150),new Vector2(0,-285),new Color(1,1,1,.3f));
        apps.Add(Tile(screen,"settings","AJUSTES","CFG",new Vector2(-120,-280),new Color(.4f,.45f,.5f),true));
        apps.Add(Tile(screen,"accessibility","ACESSIBILIDADE","ACC",new Vector2(0,-280),new Color(.1f,.32f,.5f),true));
        apps.Add(Tile(screen,"exit","SAIR","SAIR",new Vector2(120,-280),new Color(.8f,.12f,.15f),true));
        System.IO.Directory.CreateDirectory("Assets/_game/data/phone");
        var profile=ScriptableObject.CreateInstance<PhoneAvailabilityProfile>();profile.contextId="first_morning";
        profile.availableAppIds.AddRange(new[]{"college","settings","accessibility","exit"});
        AssetDatabase.CreateAsset(profile,"Assets/_game/data/phone/first_morning.asset");
        var free=ScriptableObject.CreateInstance<PhoneAvailabilityProfile>();free.contextId="all_apps_preview";
        free.availableAppIds.AddRange(apps.Select(a=>a.appId));
        AssetDatabase.CreateAsset(free,"Assets/_game/data/phone/all_apps_preview.asset");
        foreach(var app in apps) app.SetAvailable(profile.availableAppIds.Contains(app.appId),.3f);
        var so=new SerializedObject(root.GetComponent<PhoneHomeController>());
        so.FindProperty("initialProfile").objectReferenceValue=profile;
        var array=so.FindProperty("apps");array.arraySize=apps.Count;
        for(int i=0;i<apps.Count;i++)array.GetArrayElementAtIndex(i).objectReferenceValue=apps[i];
        array=so.FindProperty("statusValues");array.arraySize=percentages.Count;
        for(int i=0;i<percentages.Count;i++)array.GetArrayElementAtIndex(i).objectReferenceValue=percentages[i];
        so.ApplyModifiedPropertiesWithoutUndo();
        System.IO.Directory.CreateDirectory("Assets/_game/prefabs/ui");
        var prefab=PrefabUtility.SaveAsPrefabAsset(root,PrefabPath);Object.DestroyImmediate(root);
        ((GameObject)PrefabUtility.InstantiatePrefab(prefab,scene)).name="PhoneHome";
        oldCanvas.gameObject.SetActive(false);
        EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();
        Debug.Log("PHONE_HOME_CREATED");
    }
}
