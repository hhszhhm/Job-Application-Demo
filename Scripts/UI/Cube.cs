using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Cube : MonoBehaviour
{
    Animator cubeAnimator;
    // Start is called before the first frame update
    void Start()
    {
        cubeAnimator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void SetAnimatorFalse()
    {
        cubeAnimator.enabled = false;
    }
}
