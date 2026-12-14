#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using UnityEngine.SceneManagement;
using UnityEditor.SceneManagement;
using UnityEngine.AI;
using Ravenfall.Enemies;
using System.Collections;
using System.Linq;
using System.Collections.Generic;

public class TravelSmoke : MonoBehaviour
{
    const string Root="Assets/_Project/";
    static T Asset<T>(string path) where T:Object => AssetDatabase.LoadAssetAtPath<T>(Root+path);

    static void Set(Object obj,string field,object value)
    {
        var data=new SerializedObject(obj);
        var prop=data.FindProperty(field);
        if(value is bool b) prop.boolValue=b;
        else if(value is string s) prop.stringValue=s;
        else prop.objectReferenceValue=(Object)value;
        data.ApplyModifiedPropertiesWithoutUndo();
    }

    static string MakeLevel(string name,string other)
    {
        var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
        var player=new GameObject("Itan"){tag="Player"};
        player.AddComponent<PlayerHealth>();
        player.AddComponent<AudioListener>();
        player.AddComponent<PlayerInteractor>();
        Set(player.GetComponent<InventoryHolder>(),"keepPlayerDocumentsBetweenScenes",true);

        var gate=new GameObject("Gate");
        var key=gate.AddComponent<KeyDoorLock>();
        Set(key,"requiredKey",Asset<ItemData>("TravelKey.asset"));
        var door=gate.AddComponent<CrossSceneDoor>();
        Set(door,"targetScene",other);
        Set(door,"doorId",name);
        Set(door,"exitDoorId",other);
        var exit=new GameObject("Spawn").transform;
        exit.position=Vector3.right*(name=="TravelA"?3:5);
        Set(door,"exitPoint",exit);
        var core=new GameObject("Core");
        var child=new GameObject("Level controls");
        child.transform.SetParent(core.transform);
        child.AddComponent<CrossSceneController>();
        child.AddComponent<DoorTransitionController>();
        if(name=="TravelA")
        {
            new GameObject("Puzzle").AddComponent<CodePuzzle>();
            var zone=new GameObject("Once").AddComponent<TriggerZone>();
            zone.transform.position=Vector3.up*20;
            Set(zone,"m_TriggerOnce",true);
            new GameObject("OnceGroup").AddComponent<EnemyActivationGroup>();
            new GameObject("Intro").AddComponent<CutsceneTrigger>();
            PrefabUtility.InstantiatePrefab(Asset<GameObject>("StoryNotes/Prefabs/01_RoadSign.prefab"));
            PrefabUtility.InstantiatePrefab(Asset<GameObject>("Stick/StickPickup.prefab"));
            for(int i=0;i<2;i++){
                var e=(GameObject)PrefabUtility.InstantiatePrefab(Asset<GameObject>("Character/Enemy/Enemy.prefab"));
                e.transform.position=new Vector3(i*2,0,4);
            }
        }
        string path=Root+name+".unity";
        EditorSceneManager.SaveScene(scene,path);
        return path;
    }

    public static void Run()
    {
        if(!Application.isBatchMode) throw new System.Exception("Isolated batch project only");
        if(!System.IO.File.Exists("TravelSmoke.sandbox"))
            throw new System.Exception("Run only in a disposable test copy with TravelSmoke.sandbox at its root.");
        if(!Asset<ItemData>("TravelKey.asset"))
            AssetDatabase.CreateAsset(ScriptableObject.CreateInstance<ItemData>(),Root+"TravelKey.asset");
        var a=MakeLevel("TravelA","TravelB");
        var b=MakeLevel("TravelB","TravelA");
        EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(a,true),new EditorBuildSettingsScene(b,true)};
        EditorSceneManager.OpenScene(a);
        SessionState.SetBool("TravelSmoke",true);
        EditorApplication.EnterPlaymode();
    }

    [RuntimeInitializeOnLoadMethod]
    static void Boot()
    {
        if(!SessionState.GetBool("TravelSmoke",false)) return;
        SessionState.EraseBool("TravelSmoke");
        var runner=new GameObject("TravelTest");
        DontDestroyOnLoad(runner);
        runner.AddComponent<TravelSmoke>();
    }

    static T One<T>() where T:Component => Object.FindAnyObjectByType<T>(FindObjectsInactive.Include);
    static PlayerInteractor Player => One<PlayerInteractor>();
    static void Check(bool condition,string label)
    {
        Debug.Log("TRAVEL "+label+" "+condition);
        if(!condition) EditorApplication.Exit(2);
    }
    IEnumerator Travel(string destination,float x)
    {
        One<CrossSceneDoor>().Interact(Player);
        float end=Time.realtimeSinceStartup+15;
        do { yield return null; }
        while(Time.realtimeSinceStartup<end && (SceneManager.GetActiveScene().name!=destination ||
            CrossSceneController.Instance.IsTransitioning));
        yield return null;
        Check(SceneManager.GetActiveScene().name==destination && Time.timeScale==1 && Player.transform.position.x==x,"arrive "+destination);
    }
    IEnumerator Start()
    {
        var data=NavMeshBuilder.BuildNavMeshData(NavMesh.GetSettingsByIndex(0),new List<NavMeshBuildSource>{
            new NavMeshBuildSource{shape=NavMeshBuildSourceShape.Box,size=new Vector3(30,1,30),transform=Matrix4x4.Translate(Vector3.down*.5f)}
        },new Bounds(Vector3.zero,Vector3.one*35),Vector3.zero,Quaternion.identity);
        NavMesh.AddNavMeshData(data);
        yield return null;
        var stick=One<PickupItem>().ItemData;
        var key=Asset<ItemData>("TravelKey.asset");
        Player.Inventory.AddItem(key);
        One<PickupItem>().TryCollect(Player);
        One<DocumentPickup>().Interact(Player);
        var doc=Player.DocumentLog.Documents[0];
        Player.DocumentLog.SetRead(doc,true);
        One<PlayerHealth>().TakeDamage(35);
        One<CodePuzzle>().Solve();
        One<EnemyActivationGroup>().Activate();
        var collider=Player.gameObject.AddComponent<BoxCollider>();
        One<TriggerZone>().SendMessage("OnTriggerEnter",collider);
        One<CutsceneTrigger>().SendMessage("OnTriggerEnter",collider);
        var enemies=Object.FindObjectsByType<EnemyController>(FindObjectsInactive.Include).OrderBy(x=>x.transform.position.x).ToArray();
        foreach(var enemy in enemies) enemy.Activate();
        enemies[0].TakeDamage(100);
        enemies[1].TakeDamage(30);
        yield return null;
        yield return Travel("TravelB",5);
        Check(One<PlayerHealth>().CurrentHealth==65,"HP");
        Check(Player.Inventory.HasItem(stick) && !Player.Inventory.HasItem(key),"items and spent key");
        Check(!One<KeyDoorLock>().IsLocked,"return door unlocked");
        Check(Player.DocumentLog.HasDocument(doc)&&!Player.DocumentLog.IsUnread(doc),"read state");
        One<PlayerHealth>().Heal(10);
        Player.Inventory.AddItem(stick,2);
        yield return Travel("TravelA",3);
        Check(One<PlayerHealth>().CurrentHealth==75 && Player.Inventory.Items[stick]==3,"healing and stacks");
        Check(!One<KeyDoorLock>().IsLocked && One<CodePuzzle>().IsSolved,"lock and puzzle");
        Check(One<TriggerZone>().Used && One<CutsceneTrigger>().Used && One<EnemyActivationGroup>().Capture().used,"one-shot events");
        Check(One<PickupItem>().IsTaken && !One<PickupItem>().gameObject.activeSelf,"no repeat item");
        Check(!One<DocumentPickup>().gameObject.activeSelf,"no repeat document");
        enemies=Object.FindObjectsByType<EnemyController>(FindObjectsInactive.Include).OrderBy(x=>x.transform.position.x).ToArray();
        Check(enemies[0].State=="Dead" && !enemies[0].enabled && enemies[0].GetComponentInChildren<Animator>(),"corpse");
        Check(enemies[1].CurrentHealth==70 && enemies[1].enabled,"wounded active enemy");
        yield return Travel("TravelB",5);
        Check(Player.Inventory.Items[stick]==3,"repeat transition");
        EditorApplication.Exit(0);
    }
}
#endif
