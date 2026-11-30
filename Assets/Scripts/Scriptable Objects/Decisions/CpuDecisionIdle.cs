using UnityEngine;

[CreateAssetMenu(menuName = "Decision/CPU/Idle")]
public class CpuDecisionIdle : IDecision
{
    public override int Check(BaseController fsm)
    {
        if (fsm.nodePath.Count > 1)
        {
            return 1;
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
