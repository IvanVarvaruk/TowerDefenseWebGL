using UnityEngine;

public class ArcherTower : Tower
{
    public Animator archerAnimator;

    protected override void PerformAction()
    {
        base.PerformAction();

        if (archerAnimator != null)
        {
            archerAnimator.SetTrigger("Shoot");
        }
    }
}