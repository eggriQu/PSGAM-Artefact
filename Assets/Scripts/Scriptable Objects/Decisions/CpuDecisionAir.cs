using UnityEngine;

[CreateAssetMenu(menuName = "Decision/CPU/Air")]
public class CpuDecisionAir : IDecision
{
    public override int Check(BaseController fsm)
    {
        ActionCheck(fsm, BaseController.AttackType.Heavy);

        if (!fsm.beenHit)
        {
            if (fsm.nodePath.Count > 1 && fsm.currentOpponent != null)
            {
                if (!fsm.isAirborne)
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
                    if (fsm.nodePath[1].transform.position.x > fsm.transform.position.x)
                    {
                        fsm.followDirection.x = 1;
                        fsm.facingDirection = fsm.followDirection;
                    }
                    else if (fsm.nodePath[1].transform.position.x < fsm.transform.position.x)
                    {
                        fsm.followDirection.x = -1;
                        fsm.facingDirection = fsm.followDirection;
                    }

                    if (fsm.nodePath[1].transform.position.x - fsm.transform.position.x == Mathf.Epsilon)
                    {
                        fsm.facingDirection = fsm.followDirection;
                    }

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
        if (fsm.currentOpponent == null || fsm.usedAction) { return; }

        if (fsm.actionCoroutine != null) { fsm.StopCoroutine(fsm.actionCoroutine); }
        fsm.isAttacking = true;

        bool upperCastsHit = fsm.opponentCasts[0] || fsm.opponentCasts[1] || fsm.opponentCasts[7];
        bool sideCastsHit = fsm.opponentCasts[2] || fsm.opponentCasts[6];
        bool lowerCastsHit = fsm.opponentCasts[3] || fsm.opponentCasts[4] || fsm.opponentCasts[5];
        bool anyCastsHit = upperCastsHit || sideCastsHit || lowerCastsHit;

        float distanceX = fsm.transform.position.x - fsm.currentOpponent.transform.position.x;
        float distanceY = fsm.transform.position.y - fsm.currentOpponent.transform.position.y;

        if (upperCastsHit)
        {
            fsm.currentState.currentAction = fsm.currentState.actionList[1];
            fsm.actionCoroutine = fsm.StartCoroutine(fsm.currentState.actionList[1].ActionRoutine(fsm));
        }
        else if (sideCastsHit)
        {
            fsm.currentState.currentAction = fsm.currentState.actionList[0];
            fsm.actionCoroutine = fsm.StartCoroutine(fsm.currentState.actionList[0].ActionRoutine(fsm));
        }
        else if (lowerCastsHit)
        {
            fsm.currentState.currentAction = fsm.currentState.actionList[1];
            fsm.actionCoroutine = fsm.StartCoroutine(fsm.currentState.actionList[1].ActionRoutine(fsm));
        }
        else if (!anyCastsHit && fsm.nodePath.Count > 1)
        {
            if (fsm.nodePath[1].transform.position.y > fsm.transform.position.y)
            {
                fsm.followDirection = Vector2.up;
                fsm.currentState.currentAction = fsm.currentState.actionList[1];
                fsm.actionCoroutine = fsm.StartCoroutine(fsm.currentState.actionList[1].ActionRoutine(fsm));
            }
            else if ((distanceX > 4 || distanceX < - 4))
            {
                fsm.followDirection = (fsm.currentOpponent.transform.position - fsm.transform.position).normalized;
                fsm.facingDirection = fsm.followDirection;

                if (!fsm.usedAirDash)
                {
                    fsm.currentState.currentAction = fsm.currentState.dashAction;
                    fsm.actionCoroutine = fsm.StartCoroutine(fsm.currentState.dashAction.ActionRoutine(fsm));
                }
                else
                {
                    fsm.currentState.currentAction = fsm.currentState.actionList[1];
                    fsm.actionCoroutine = fsm.StartCoroutine(fsm.currentState.actionList[1].ActionRoutine(fsm));
                }
            }
            else if (fsm.usedAction)
            {
                fsm.isAttacking = false;
                fsm.currentState.currentAction = null;
                fsm.actionCoroutine = null;
            }
        }
        else
        {
            fsm.currentState.currentAction = fsm.currentState.actionList[0];
            fsm.actionCoroutine = fsm.StartCoroutine(fsm.currentState.actionList[0].ActionRoutine(fsm));
        }
    }
}
