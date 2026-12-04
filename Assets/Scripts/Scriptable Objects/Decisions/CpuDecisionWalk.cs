using UnityEngine;

[CreateAssetMenu(menuName = "Decision/CPU/Walk")]
public class CpuDecisionWalk : IDecision
{
    public override int Check(BaseController fsm)
    {
        if (!fsm.beenHit)
        {
            if (fsm.nodePath.Count > 1 && fsm.currentOpponent != null)
            {
                if (fsm.nodePath[1].transform.position.y <= fsm.transform.position.y)
                {
                    if (fsm.nodePath[1].transform.position.x > fsm.transform.position.x)
                    {
                        fsm.followDirection.x = 1;
                        fsm.facingDirection = fsm.followDirection;
                    }
                    else
                    {
                        fsm.followDirection.x = -1;
                        fsm.facingDirection = fsm.followDirection;
                    }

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
