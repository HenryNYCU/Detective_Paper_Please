using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro;
using System.Linq;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem.UI;
#endif
namespace RainSevenThree {
 public static class BuildOffice {
    const string Path="Assets/Opinion73/";
    static T Asset<T>(string path) where T: Object {
        var obj=AssetDatabase.LoadAssetAtPath<T>(Path+path);
        if(!obj)throw new System.Exception("找不到 "+path);
        return obj;
    }
    static RectTransform Layer(Transform parent,string name){
        var r=(RectTransform)new GameObject(name,typeof(RectTransform)).transform;
        r.SetParent(parent,false);r.anchorMin=r.anchorMax=r.pivot=new Vector2(0,1);
        r.sizeDelta=new Vector2(1600,900);return r;
    }
    [MenuItem("Tools/輿論與罪惡/V7.3 建立獨立七日場景")]
    public static void Make(){
        var font=AssetDatabase.FindAssets("t:TMP_FontAsset",new[]{"Assets"}).Select(g=>AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(AssetDatabase.GUIDToAssetPath(g))).FirstOrDefault(f=>f&&f.name.Contains("NotoSansTC-Regular"));
        if(!font){EditorUtility.DisplayDialog("缺少中文字型","請先匯入專案的 NotoSansTC-Regular SDF。","知道了");return;}
        var scripts=Enumerable.Range(1,7).Select(i=>Asset<TextAsset>("Story/Day"+i+".json")).ToArray();
        foreach(var t in scripts){var d=JsonUtility.FromJson<Episode>(t.text);if(d.visits==null||d.visits.Any(v=>v.options.Length==0||v.lines.Length==0))throw new System.Exception("劇本缺少資料 "+t.name);}
        if(Enumerable.Range(0,UnityEngine.SceneManagement.SceneManager.sceneCount).Any(i=>UnityEngine.SceneManagement.SceneManager.GetSceneAt(i).isDirty)){
            EditorUtility.DisplayDialog("尚有未儲存場景","先保留目前場景的修改，再執行建立。","知道了");return;
        }
        var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
        var cam=new GameObject("Main Camera",typeof(Camera),typeof(AudioListener)).GetComponent<Camera>();
        cam.tag="MainCamera";cam.clearFlags=CameraClearFlags.SolidColor;cam.backgroundColor=Color.black;cam.orthographic=true;
        var es=new GameObject("EventSystem",typeof(EventSystem));
#if ENABLE_INPUT_SYSTEM
        es.AddComponent<InputSystemUIInputModule>().AssignDefaultActions();
#else
        es.AddComponent<StandaloneInputModule>();
#endif
        var canvas=new GameObject("Canvas",typeof(Canvas),typeof(CanvasScaler),typeof(GraphicRaycaster)).GetComponent<Canvas>();
        canvas.renderMode=RenderMode.ScreenSpaceOverlay;
        var scale=canvas.GetComponent<CanvasScaler>();scale.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scale.referenceResolution=new Vector2(1600,900);scale.screenMatchMode=CanvasScaler.ScreenMatchMode.Expand;
        var game=new GameObject("Case Manager").AddComponent<RainGame>();game.font=font;game.interfaceFile=Asset<TextAsset>("Story/Interface.json");game.cinemaFile=Asset<TextAsset>("Story/Cinema.json");
        game.lowValueWarning=Asset<Texture2D>("Art/閃爍.png");
        game.closedCurtainImage=Asset<Texture2D>("Art/窗簾關.png");
        game.folderIcon=Asset<Texture2D>("Art/Folder.png");game.fileIcon=Asset<Texture2D>("Art/File.png");
        for(int i=1;i<=6;i++)game.proofImages[i]=Asset<Texture2D>("Art/E"+i+".png");
        game.proofImages[3]=Asset<Texture2D>("Art/鑰匙.png");
        game.scripts=scripts;
        game.stage=Layer(canvas.transform,"舞台");game.stage.anchorMin=game.stage.anchorMax=game.stage.pivot=new Vector2(.5f,.5f);
        game.stage.gameObject.AddComponent<RectMask2D>();
        game.world=Layer(game.stage,"鏡頭");game.ui=Layer(game.stage,"互動介面");game.overlay=Layer(game.stage,"狀態提示");
        game.overlay.gameObject.AddComponent<CanvasGroup>().blocksRaycasts=false;
        game.office=Asset<Texture2D>("Art/Stage.png");game.film=Asset<Texture2D>("Art/Reel.png");game.faces=Asset<Texture2D>("Art/Cast.png");game.logo=Asset<Texture2D>("Art/LOGO.png");
        game.fields=Asset<Texture2D>("Art/Fields.png");game.paper=Asset<Texture2D>("Art/Paper.png");game.night=Asset<Texture2D>("Art/Routes.png");
        game.furniture=Asset<Texture2D>("Art/Desk.png");game.guests=Asset<Texture2D>("Art/Guests.png");
        game.portraits=new[]{"克萊兒","謝寶","老蔡","林書遠","陳柏揚","沈醫生","老魏","方局長"}.Select(n=>new PortraitSlot{name=n}).ToArray();
        game.grades=new[]{"FFFFFF","E8EFF6","CFDFEE","BDCBDD","B1B6BF","8092AC","DED8C9"}.Select(hex=>{ColorUtility.TryParseHtmlString("#"+hex,out Color c);return c;}).ToArray();
        var backdrop=Layer(game.world,"警所背景");backdrop.gameObject.AddComponent<RawImage>().texture=game.office;
        var preview=Layer(game.world,"桌面前景");preview.gameObject.AddComponent<RawImage>().texture=game.furniture;
        const string plate=Path+"InkChoice.prefab";
        if(!AssetDatabase.LoadAssetAtPath<GameObject>(plate)){
            var part=Layer(game.ui,"InkChoice");part.sizeDelta=new Vector2(320,70);
            var skin=part.gameObject.AddComponent<RawImage>();skin.color=new Color(.08f,.16f,.19f,.96f);
            PrefabUtility.SaveAsPrefabAsset(part.gameObject,plate);Object.DestroyImmediate(part.gameObject);
        }
        game.keyPrefab=Asset<GameObject>("InkChoice.prefab").GetComponent<RawImage>();
        game.rulesData=Asset<TextAsset>("Story/Rules.json");game.sites=Asset<TextAsset>("Story/Websites.json");game.copyFile=Asset<TextAsset>("Story/Script.json");
        game.sound=new GameObject("Sound Manager").AddComponent<SoundDesk>();
        game.sound.ambient=new GameObject("Ambience").AddComponent<AudioSource>();game.sound.ambient.loop=true;game.sound.ambient.playOnAwake=false;
        game.sound.music=new GameObject("Music").AddComponent<AudioSource>();game.sound.music.loop=true;game.sound.music.playOnAwake=false;
        game.sound.sounds=System.Enum.GetValues(typeof(Cue)).Cast<Cue>().Select(c=>new SoundDesk.Slot{cue=c}).ToArray();
        var file=AssetDatabase.GenerateUniqueAssetPath(Path+"RainSevenThree.unity");
        if(!EditorSceneManager.SaveScene(scene,file))throw new System.Exception("無法儲存 "+file);
        Selection.activeGameObject=game.gameObject;Debug.Log("場景已建立 "+file);
    }
 }
}
