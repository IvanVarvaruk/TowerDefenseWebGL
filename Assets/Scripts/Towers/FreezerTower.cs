using UnityEngine;

public class FreezerTower : Tower
{
    public Animator freezerAnimator;

    protected override void PerformAction()
    {
        base.PerformAction();

        if (freezerAnimator != null)
        {
            freezerAnimator.SetTrigger("Shoot");
        }
    }
}