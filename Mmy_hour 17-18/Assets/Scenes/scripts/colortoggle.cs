using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class colortoggle : MonoBehaviour
{
   public Animator animator;

   bool isAnimating = false;

    // Start is called before the first frame update
    void Start()
    {
        animator.SetBool("color change", false);

    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.W))
        {
            isAnimating = !isAnimating;
            animator.SetBool("color change", isAnimating);

        }
    }
}
