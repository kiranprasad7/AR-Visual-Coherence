using UnityEngine;

public class Reaction : MonoBehaviour
{
    public Transform Zombie;  // Use Transform for better performance
    private Animator animator;

    private void Start()
    {
        // Cache the Animator component for better performance
        animator = GetComponent<Animator>();
    }

    private void Update()
    {
        animator.Play("Z_Run_InPlace");
    }
}
