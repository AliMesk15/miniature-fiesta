using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class ActionOnTrigger : MonoBehaviour
{

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("grow"))
        {
            Debug.Log("growth");
            GetComponent<ShrinkOrGrow>().grow();
        }
        if (other.gameObject.CompareTag("shrink"))
        {
            GetComponent<ShrinkOrGrow>().shrink();
        }
        if (other.gameObject.CompareTag("normal_size"))
        {
            GetComponent<ShrinkOrGrow>().originalSize();
        }
    }
}