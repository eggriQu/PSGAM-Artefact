using UnityEngine;
using UnityEngine.InputSystem.XR;

[CreateAssetMenu(menuName = "Decision/CPU/Idle")]
public class CpuDecisionIdle : IDecision
{
    public override int Check(BaseController fsm)
    {
        if (!fsm.beenHit)
        {
            if (fsm.nodePath.Count > 1 && fsm.currentOpponent != null)
            {
                if (fsm.nodePath[1].transform.position.y <= fsm.transform.position.y)
                {
                    if (fsm.transform.position.x - fsm.currentOpponent.transform.position.x > 3
                    || fsm.transform.position.x - fsm.currentOpponent.transform.position.x < -3)
                    {
                        return 3;
                    }
                    else
                    {
                        return 1;
                    }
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
        else
        {
            return 4;
        }
    }

    public override void ActionCheck(BaseController fsm, BaseController.AttackType attackType)
    {
        
    }
}
