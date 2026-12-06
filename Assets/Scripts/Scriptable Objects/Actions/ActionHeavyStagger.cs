using System.Collections;
using UnityEngine;

[CreateAssetMenu(menuName = "Actions/Player/Heavy Stagger")]
public class ActionHeavyStagger : IAction
{
    public override IEnumerator ActionRoutine(BaseController controller)
    {
        Time.timeScale = 0;

        controller.rb.linearVelocity = Vector2.zero;
        Vector2 hitForce = controller.currentOpponent.facingDirection * 15;
        controller.rb.AddForce(hitForce, ForceMode2D.Impulse);
        yield return new WaitForSecondsRealtime(recoveryFrames);
        controller.actionCoroutine = null;
        controller.beenHit = false;
        controller.isAttacking = false;

        Time.timeScale = 1;
    }

    public override void UpdateActionPhysics(BaseController controller)
    {

    }
}
