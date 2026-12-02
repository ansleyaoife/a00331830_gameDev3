using UnityEngine;

public class ChillaAnimation : MonoBehaviour
{
    [SerializeField] private ChillaStats chillaStats;
    [SerializeField] private Animator animator;

    private void Update()
    {
        animator.SetBool("IsSleeping", chillaStats.IsSleeping);
    }
}
