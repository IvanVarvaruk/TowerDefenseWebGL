using UnityEngine;

public class MageTower : Tower
{
    public Animator mageAnimator;

    protected override void PerformAction()
    {
        base.PerformAction();

        if (mageAnimator != null)
        {
            mageAnimator.SetTrigger("Shoot");
        }
    }
}