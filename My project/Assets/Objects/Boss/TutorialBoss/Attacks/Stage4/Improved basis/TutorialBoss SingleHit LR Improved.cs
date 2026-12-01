using System;
using System.Collections;
using UnityEngine;

public class TutorialBossSingleHitLRImproved : TutorialBossAttackGenerator
{
    [SerializeField] float distance = 5f;
    float lastAnimTime = 0f;
    protected override IEnumerator StartAttack()
    {
        while (!ShouldMove())
            yield return null;
        while (true)
        {
            AnimatorClipInfo clipInfo = animator.GetCurrentAnimatorClipInfo(0)[0];
            if (clipInfo.clip.name != GetComponent<TutorialBossAnimatedAttack>().AttackAnimation.name)
                break;
            AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo(0);
            float curAnimTime = stateInfo.normalizedTime;
            Move(curAnimTime - lastAnimTime);
            lastAnimTime = curAnimTime;
            yield return null;
        }
        // Destroy(gameObject);
    }
    protected virtual void Move(float normalizedDeltaTime)
    {
        float disp = distance * normalizedDeltaTime;
        Vector3 relativePosition = spawner.transform.position - target.transform.position;
        float dis = relativePosition.magnitude;
        if (dis <= Mathf.Epsilon)
            return;

        float angle = disp / dis * Mathf.Rad2Deg;
        Quaternion rotation = Quaternion.AngleAxis(-angle, transform.up);
        Vector3 destination = target.transform.position + rotation * relativePosition;

        // Edited: move through the controller so wall collisions are respected.
        spawner.GetComponent<CharacterController>().Move(destination - spawner.transform.position);
        spawner.transform.rotation = rotation * spawner.transform.rotation;
    }
    protected virtual bool ShouldMove()
    {
        return !GetComponent<TutorialBossCommonSwordAttackgenerator>().isWindup;
    }
    protected override void OnDestroy()
    {
        base.OnDestroy();
        Move(1 - lastAnimTime);
    }
}
