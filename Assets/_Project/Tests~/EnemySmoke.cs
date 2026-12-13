#if UNITY_EDITOR
using UnityEngine;
using UnityEngine.AI;
using UnityEditor;
using System.Collections;
using System.Collections.Generic;
using Ravenfall.Enemies;

public class EnemySmoke : MonoBehaviour
{
    public static void Run()
    {
        if (!Application.isBatchMode) throw new System.InvalidOperationException("Batch mode only");
        SessionState.SetBool("EnemySmoke", true);
        EditorApplication.EnterPlaymode();
    }

    [RuntimeInitializeOnLoadMethod]
    static void Boot()
    {
        if (!SessionState.GetBool("EnemySmoke", false)) return;
        SessionState.EraseBool("EnemySmoke");
        new GameObject("EnemySmoke").AddComponent<EnemySmoke>();
    }
    void Check(bool ok,string label)
    {
        Debug.Log("CHECK "+label+" "+ok);
        if (!ok) EditorApplication.Exit(2);
    }

    IEnumerator Start()
    {
        var nav=NavMeshBuilder.BuildNavMeshData(NavMesh.GetSettingsByIndex(0),new List<NavMeshBuildSource>{
            new NavMeshBuildSource{shape=NavMeshBuildSourceShape.Box,size=new Vector3(30,1,30),transform=Matrix4x4.Translate(Vector3.down*.5f)}
        },new Bounds(Vector3.zero,Vector3.one*35),Vector3.zero,Quaternion.identity);
        NavMesh.AddNavMeshData(nav);
        var prefab=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Project/Character/Enemy/Enemy.prefab");
        var actor=new GameObject("Player"){tag="Player"};
        actor.AddComponent<AudioListener>();
        var hp=actor.AddComponent<PlayerHealth>();
        actor.transform.position=Vector3.forward*4;
        var wall=GameObject.CreatePrimitive(PrimitiveType.Cube);
        wall.transform.position=new Vector3(0,1,2);
        wall.transform.localScale=new Vector3(4,2,.2f);
        var e=Instantiate(prefab).GetComponent<EnemyController>();
        var agent=e.GetComponent<NavMeshAgent>();
        var anim=e.GetComponentInChildren<Animator>(true);
        Check(!e.enabled && !agent.enabled && !anim.gameObject.activeSelf,"Hidden");
        e.Activate();
        yield return new WaitForSeconds(.3f);
        Check(e.State=="Idle"&&agent.isOnNavMesh,"LOS blocked");
        wall.SetActive(false);
        actor.transform.position=new Vector3(3.74f,.04f,.25f);
        yield return new WaitForSeconds(.5f);
        Check(e.State=="Idle" && Vector3.Angle(e.transform.forward,Vector3.forward)<1,"idle pause");
        for(float until=Time.time+4;Time.time<until && e.State=="Idle";) yield return null;
        Check(e.State=="Alert" && e.transform.forward.x>.4f,"idle detects Itan at 86 degrees");
        e.Deactivate();
        e.transform.rotation=Quaternion.identity;
        actor.transform.position=Vector3.forward*4;
        e.Activate();
        int attacks=0;
        e.OnAttack.AddListener(()=>attacks++);
        string last="";
        for(float until=Time.time+8;Time.time<until&&hp.CurrentHealth==100;){
            if(last!=e.State) Debug.Log("STATE "+(last=e.State)+" "+e.transform.position+" "+anim.transform.Find("Node_17/sh1model/0").position);
            yield return null;
        }
        Check(hp.CurrentHealth==80&&attacks==1,"Chase event hit");
        yield return new WaitForSeconds(.7f);
        Check(hp.CurrentHealth==80,"single hit");
        for(float until=Time.time+4;Time.time<until&&attacks<2;) yield return null;
        actor.transform.position=Vector3.forward*12;
        yield return new WaitForSeconds(1.3f);
        Check(attacks==2&&hp.CurrentHealth==80,"evade");
        wall.transform.position=e.transform.position+Vector3.forward*2;
        wall.SetActive(true);
        yield return new WaitForSeconds(.25f);
        Check(e.State=="Search","lost sight");
        e.TakeDamage(30);e.Activate();
        Check(e.State=="Hit"&&e.CurrentHealth==70,"hit");
        e.Deactivate();e.Activate();
        Check(e.CurrentHealth==70,"persistent health");
        int deaths=0;e.OnDeath.AddListener(()=>deaths++);
        e.TakeDamage(100);e.Activate();e.TakeDamage(1);
        yield return new WaitForSeconds(1);
        Check(deaths==1&&!agent.enabled&&!e.enabled&&anim.GetCurrentAnimatorStateInfo(0).IsName("Death"),"death");
        var parent=new GameObject();parent.SetActive(false);
        var a=Instantiate(prefab,parent.transform).GetComponent<EnemyController>();
        a.initial=EnemyStart.Active;
        var b=Instantiate(prefab,parent.transform).GetComponent<EnemyController>();
        b.initial=EnemyStart.Dormant;
        var c=Instantiate(prefab,parent.transform).GetComponent<EnemyController>();
        parent.SetActive(true);
        yield return null;
        Check(a.enabled&&!b.enabled&&b.GetComponentInChildren<Animator>()!=null,"Active Dormant");
        var group=parent.AddComponent<EnemyActivationGroup>();
        group.enemies=new[]{b,c};group.sequential=true;group.interval=.2f;group.Activate();
        Check(b.State=="Wake"&&!c.enabled,"group first");
        yield return new WaitForSeconds(1.4f);
        Check(c.enabled&&b.State!="Wake","group second");
        group.Deactivate();group.Activate();
        Check(!b.enabled&&!c.enabled,"once");
        a.Deactivate();
        actor.transform.position=Vector3.back*6;
        wall.transform.position=new Vector3(0,1,2);
        wall.transform.localScale=new Vector3(30,2,.25f);
        wall.AddComponent<SceneDoor>();
        var p=new GameObject().transform;
        p.position=Vector3.forward*5;
        var walker=Instantiate(prefab).GetComponent<EnemyController>();
        walker.patrol=new[]{p};
        walker.Activate();
        yield return new WaitForSeconds(3.5f);
        Check(wall.GetComponent<NavMeshObstacle>().carving && walker.State=="Patrol" && walker.transform.position.z<2,"closed door");
        wall.SetActive(false);
        // Allow the carved tiles to rebuild and the agent to request a new path.
        float opened = Time.time;
        while (walker.transform.position.z <= 2 && Time.time - opened < 5) yield return null;
        Debug.Log($"Patrol after opening: {walker.State} {walker.transform.position} in {Time.time-opened}s");
        Check(walker.State=="Patrol" && walker.transform.position.z>2,"patrol");
        actor.SetActive(false);
        var itanAsset=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Project/Prefab/Itan.prefab");
        var itan=Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Project/Character/MainCharacter/Itan.fbx"));
        itan.SetActive(false);
        itan.transform.position=walker.transform.position+Vector3.back*1.1f;
        itan.AddComponent<MainCharacterMovement>().enabled=false;
        var interactor=itan.AddComponent<PlayerInteractor>();
        var melee=itan.AddComponent<PlayerMelee>();
        EditorUtility.CopySerialized(itanAsset.GetComponent<PlayerMelee>(),melee);
        var animator=itan.GetComponent<Animator>();
        animator.runtimeAnimatorController=itanAsset.GetComponent<Animator>().runtimeAnimatorController;
        animator.applyRootMotion=false;
        animator.cullingMode=AnimatorCullingMode.AlwaysAnimate;
        itan.SetActive(true);
        yield return null;
        melee.SendMessage("Strike");
        yield return new WaitForSeconds(.5f);
        Check(!melee.EquippedItem && walker.CurrentHealth==100 && animator.GetCurrentAnimatorStateInfo(1).IsName("Ready"),"unarmed");
        var pickup=Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Project/Stick/StickPickup.prefab")).GetComponent<PickupItem>();
        pickup.transform.position=itan.transform.position+Vector3.forward*.75f;
        Physics.SyncTransforms();
        Check(Physics.Raycast(itan.transform.position+Vector3.up*1.21f,Vector3.forward,out var found,1) &&
            found.collider.GetComponent<PickupItem>()==pickup,"pickup reachable");
        Check(pickup.TryCollect(interactor) && melee.EquippedItem==pickup.ItemData && melee.EquippedItem.Icon,"equip");
        var hand=itan.transform.Find("Node_19/sh1model/0/1/7/8/9/10");
        var model=hand.GetComponentInChildren<MeshFilter>();
        Check(model && model.sharedMesh,"held stick");
        itan.transform.position=walker.transform.position+Vector3.back*1.15f;
        melee.SendMessage("Strike");
        yield return new WaitForSeconds(.2f);
        Check(walker.CurrentHealth==100 && animator.GetCurrentAnimatorStateInfo(1).IsName("StickAttack"),"windup");
        yield return new WaitForSeconds(.23f);
        Debug.Log("Stick tip "+itan.transform.InverseTransformPoint(model.transform.TransformPoint(Vector3.up*1.1f)));
        yield return new WaitForSeconds(.15f);
        melee.StickContact();
        Check(walker.CurrentHealth==75,"one animated hit");
        yield return new WaitForSeconds(.5f);
        itan.transform.position=walker.transform.position+Vector3.back*1.15f;
        melee.SendMessage("Strike");
        yield return new WaitForSeconds(.2f);
        itan.transform.position+=Vector3.back*3;
        yield return new WaitForSeconds(.4f);
        Check(walker.CurrentHealth==75,"miss after moving");
        interactor.Inventory.RemoveItem(pickup.ItemData);
        Check(!melee.EquippedItem && !model.gameObject.activeSelf,"unequip");
        EditorApplication.Exit(0);
    }
}
#endif
