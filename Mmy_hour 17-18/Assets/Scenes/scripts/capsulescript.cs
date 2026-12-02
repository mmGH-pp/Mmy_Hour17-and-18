using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class capsulescript : MonoBehaviour
{
    public Animator animator;
    bool isAnimating = false;

    // Start is called before the first frame update
    void Start()
    {
        animator.SetBool("trigger", false);
    }

    // Update is called once per frame
    void Update()
    {
         if (Input.GetKeyDown(KeyCode.A))

        {
            isAnimating = !isAnimating;
            animator.SetBool("trigger", isAnimating);
        }
    }
}
