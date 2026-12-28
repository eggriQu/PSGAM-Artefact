using System.Collections;
using UnityEngine;

[CreateAssetMenu(menuName = "Actions/Player/Heavy Stagger")]
public class ActionHeavyStagger : IAction
{
    public override IEnumerator ActionRoutine(BaseController controller)
    {
        Time.timeScale = 0;

        controller.rb.linearVelocity = Vector2.zero;
        Vector2 hitForce = new Vector2(controller.currentOpponent.facingDirection.x, 1) * 15f;

        yield return new WaitForSecondsRealtime(activeFrames);
        controller.rb.AddForce(hitForce, ForceMode2D.Impulse);

        Time.timeScale = 1;

        yield return new WaitForSecondsRealtime(recoveryFrames);
        controller.actionCoroutine = null;
        controller.beenHit = false;
        controller.isAttacking = false;
    }

    public override void UpdateActionPhysics(BaseController controller)
    {

    }
}
