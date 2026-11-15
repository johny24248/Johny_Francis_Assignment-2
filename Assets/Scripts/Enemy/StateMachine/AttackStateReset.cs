using UnityEngine;

public class AttackStateReset : StateMachineBehaviour
{
    override public void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (animator.TryGetComponent<PlayerAttack>(out PlayerAttack playerAttack))
        {
            playerAttack.EndAttack();
        }
    }
}
