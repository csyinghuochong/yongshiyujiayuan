using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

//自动挂机时,在大范围内自动寻找怪物(开启挂机时挂载在角色身上,由挂机循环每秒调用一次)
public class Rose_GuaJiXunGuai : MonoBehaviour
{
    private const float FindRange = 50f;            //寻怪范围
    private const float PathMax = 100f;             //最远寻路距离,避免绕路过远
    private const float SelectRange = 20f;          //进入此范围才选中目标(距离过远时角色会自动取消目标)
    private const float BossRange = 10f;            //不主动攻击Boss周围此范围内的怪物
    private const float TakeRange = 10f;            //击杀后的拾取范围
    private const int TakeNumMax = 3;               //同一个道具的最大拾取次数,背包满时不会一直停留
    private const int PathNumMax = 8;               //每次最多计算寻路的怪物数量

    private Rose_Status roseStatus;
    private NavMeshAgent roseNav;
    private NavMeshPath path;
    private bool ifHaveTarget;                      //上一次是否有攻击目标
    private GameObject lastFindObj;                 //上一次寻找到的怪物
    private GameObject lastTakeObj;                 //上一次拾取的道具
    private int takeNum;

    void Awake()
    {
        roseStatus = GetComponent<Rose_Status>();
        roseNav = GetComponent<NavMeshAgent>();
        path = new NavMeshPath();
    }

    //执行一次寻怪,返回false表示范围内没有可以攻击的怪物
    public bool XunGuai()
    {
        if (roseStatus.RoseDeathStatus || roseStatus.XuanYunStatus || roseStatus.FanGunStatus || roseStatus.YaoGanStopMoveTime > 0)
        {
            return true;
        }

        //优先攻击当前目标,其次反击正在攻击自己的怪物(包括Boss)
        GameObject target = roseStatus.Obj_ActTarget;
        if (!IfMonsterLive(target))
        {
            target = GetFightMonster();
        }
        if (target != null)
        {
            ifHaveTarget = true;
            roseStatus.GuaJiActTarget(target);
            return true;
        }

        //拾取附近的道具
        if (TakeDrop())
        {
            return true;
        }

        //刚击杀怪物时停留一次,等待道具掉落
        if (ifHaveTarget)
        {
            ifHaveTarget = false;
            return true;
        }

        lastFindObj = FindMonster();
        if (lastFindObj == null)
        {
            return false;
        }

        if (Vector3.Distance(lastFindObj.transform.position, transform.position) <= SelectRange)
        {
            ifHaveTarget = true;
            roseStatus.GuaJiActTarget(lastFindObj);
        }
        else
        {
            roseStatus.GuaJiMove(lastFindObj.transform.position);
        }
        return true;
    }

    //怪物是否可以攻击(死亡、脱离战斗和玩家召唤的怪物除外)
    private bool IfMonsterLive(GameObject monsterObj)
    {
        if (monsterObj == null || !monsterObj.activeInHierarchy)
        {
            return false;
        }

        AI_1 ai = monsterObj.GetComponent<AI_1>();
        AI_Property aiProperty = monsterObj.GetComponent<AI_Property>();
        return ai != null && aiProperty != null && aiProperty.AI_Hp > 0 && !ai.ai_IfDeath && !ai.IfRosePet && ai.AI_Status != "4";
    }

    //获取正在攻击自己的最近的怪物
    private GameObject GetFightMonster()
    {
        GameObject fightObj = null;
        float minDis = SelectRange;
        foreach (GameObject monsterObj in roseStatus.RoseFightMonsterActList)
        {
            if (!IfMonsterLive(monsterObj))
            {
                continue;
            }

            float dis = Vector3.Distance(monsterObj.transform.position, transform.position);
            if (dis < minDis)
            {
                minDis = dis;
                fightObj = monsterObj;
            }
        }
        return fightObj;
    }

    private bool TakeDrop()
    {
        GameObject dropObj = roseStatus.NextAutomaticDropObj;
        if (dropObj == null || roseStatus.NextAutomaticDropDis > TakeRange)
        {
            return false;
        }

        if (dropObj != lastTakeObj)
        {
            lastTakeObj = dropObj;
            takeNum = 0;
        }

        if (takeNum >= TakeNumMax)
        {
            return false;
        }

        takeNum = takeNum + 1;
        roseStatus.IfAutomaticTake = true;
        roseStatus.shiquNullNum = 0;
        return true;
    }

    //寻找路程最近的普通怪物,不主动寻找Boss
    private GameObject FindMonster()
    {
        List<GameObject> monsterList = new List<GameObject>();
        List<Vector3> bossList = new List<Vector3>();
        Collider[] colliderList = Physics.OverlapSphere(transform.position, FindRange, 1 << LayerMask.NameToLayer("Monster"));
        for (int i = 0; i < colliderList.Length; i++)
        {
            GameObject monsterObj = colliderList[i].gameObject;
            if (!IfMonsterLive(monsterObj))
            {
                continue;
            }

            string monsterType = Game_PublicClassVar.Get_function_DataSet.DataSet_ReadData("MonsterType", "ID", monsterObj.GetComponent<AI_1>().AI_ID.ToString(), "Monster_Template");
            if (monsterType == "3")
            {
                bossList.Add(monsterObj.transform.position);
            }
            else
            {
                monsterList.Add(monsterObj);
            }
        }

        monsterList.RemoveAll(monsterObj => bossList.Exists(bossPosi => Vector3.Distance(bossPosi, monsterObj.transform.position) <= BossRange));

        Vector3 rosePosi = transform.position;
        monsterList.Sort((a, b) => (a.transform.position - rosePosi).sqrMagnitude.CompareTo((b.transform.position - rosePosi).sqrMagnitude));

        //按实际路程比较,防止选中隔墙或无法到达的怪物
        GameObject findObj = null;
        float minLength = PathMax;
        for (int i = 0; i < monsterList.Count && i < PathNumMax; i++)
        {
            float length = GetPathLength(monsterList[i].transform.position);

            //优先保持上一次的目标,防止在两个怪物之间来回切换
            if (monsterList[i] == lastFindObj)
            {
                length = length * 0.8f;
            }

            if (length < minLength)
            {
                minLength = length;
                findObj = monsterList[i];
            }
        }
        return findObj;
    }

    //获取到目标点的路程,无法到达返回最大值
    private float GetPathLength(Vector3 targetPosi)
    {
        if (!roseNav.isOnNavMesh || !roseNav.CalculatePath(targetPosi, path) || path.status != NavMeshPathStatus.PathComplete)
        {
            return float.MaxValue;
        }

        float length = 0;
        Vector3[] corners = path.corners;
        for (int i = 1; i < corners.Length; i++)
        {
            length = length + Vector3.Distance(corners[i - 1], corners[i]);
        }
        return length;
    }
}
