using UnityEngine;

public class CannonTower : Tower
{
    public Animator cannonAnimator;

    protected override void PerformAction()
    {
        base.PerformAction();

        if (cannonAnimator != null)
        {
            cannonAnimator.SetTrigger("Shoot");
        }
    }
}