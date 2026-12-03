using UnityEngine;

[CreateAssetMenu(menuName = "Decision/CPU/Air")]
public class CpuDecisionAir : IDecision
{
    public override int Check(BaseController fsm)
    {
        if (fsm.nodePath.Count > 1)
        {
            if (!fsm.isAirborne)
            {
                return 1;
            }
            else
            {
                if (fsm.nodePath[1].transform.position.x > fsm.transform.position.x)
                {
                    fsm.followDirection.x = 1;
                    fsm.facingDirection = fsm.followDirection;
                }
                else if (fsm.nodePath[1].transform.position.x > fsm.transform.position.x)
                {
                    fsm.followDirection.x = -1;
                    fsm.facingDirection = fsm.followDirection;
                }
                else if (fsm.nodePath[1].transform.position.x - fsm.transform.position.x == Mathf.Epsilon)
                {
                    if (fsm.currentOpponent.transform.position.x > fsm.transform.position.x)
                    {
                        fsm.followDirection.x = 1;
                        fsm.facingDirection = fsm.followDirection;
                    }
                    else
                    {
                        fsm.followDirection.x = -1;
                        fsm.facingDirection = fsm.followDirection;
                    }
                }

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
