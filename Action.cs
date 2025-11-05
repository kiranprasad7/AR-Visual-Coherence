using UnityEngine;

public class Action : MonoBehaviour
{
    public Transform theAdventurerBlake;  // Use Transform for better performance
    private Animator animator;

    private void Start()
    {
        // Cache the Animator component for better performance
        animator = GetComponent<Animator>();
    }

    private void Update()
    {
        animator.Play("running");
    }
}
