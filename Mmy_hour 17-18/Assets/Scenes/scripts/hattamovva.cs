using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class hattamovva : MonoBehaviour
{
    public Animator animator;
    bool isAnimating = false;

    // Start is called before the first frame update
    void Start()
    {
        animator.SetBool("HatMovement", false);

    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.S))

        {
            isAnimating = !isAnimating;
            animator.SetBool("HatMovement", isAnimating);

        }
    }
}
