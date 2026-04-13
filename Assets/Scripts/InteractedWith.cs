using EJETAGame;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InteractedWith : MonoBehaviour
{
    new Vector3 SizeDoubled;
    [SerializeField] GameObject barrier;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        InteractionTEST interactionTEST = GetComponent<InteractionTEST>();
        interactionTEST.Interacted += InteractionTEST_Interacted;
        SizeDoubled = transform.localScale * 2;
    }

    private void InteractionTEST_Interacted(object sender, EventArgs e)
    {
        Debug.Log("Interacted");
        transform.localScale = SizeDoubled;
        barrier.SetActive(false);
    }

    //private void IW_OnInteract
    // Update is called once per frame
    void Update()
    {
        
    }
}
