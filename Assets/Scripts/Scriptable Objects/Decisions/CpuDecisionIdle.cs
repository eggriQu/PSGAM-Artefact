using UnityEngine;

[CreateAssetMenu(menuName = "Decision/CPU/Idle")]
public class CpuDecisionIdle : IDecision
{
    public override int Check(BaseController fsm)
    {
        if (fsm.nodePath.Count > 1)
        {
            if (fsm.nodePath[1].transform.position.y <= fsm.transform.position.y)
            {
                return 1;
            }
            else
            {
                return 2;
            }
        }
        else
        {
            return 0;
        }
    }

    public override void ActionCheck(BaseController fsm, BaseController.AttackType attackType)
    {
        
    }
}
