

namespace EJETAGame
{
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using UnityEngine;

    /**
     * Interactable test case where we change the color of a sphere gameobject
     * into a random color;
     */
    public class InteractionTEST : MonoBehaviour, IInteractable
    {
        public event EventHandler Interacted;
        public Boolean E;
        private Color randomColor;

        private void Start()
        {
            E = false;
           
        }
      
        //Which button the user must press to initiate the Interaction;
        public KeyCode interactionKey;
        public void Interact()
        {
            if (Input.GetKeyDown(interactionKey))
            {
                E = true;
                this.GetComponent<Renderer>().material.color = RandomColor();
                Interacted?.Invoke(this, EventArgs.Empty);
            }
            
        }

        //When our interaction begin, we set the UI text to prompt the user to
        //press a button to interact with the gameobject;
        public void OnInteractEnter()
        {
            InteractionText.instance.SetText("Press "+interactionKey+" to interact");
        }


        //We can debug a statement to let us know when the interaction ends;
        public void OnInteractExit()
        {
            Debug.Log("Interaction Ended");
        }

        private Color RandomColor()
        {
            return randomColor = UnityEngine.Random.ColorHSV();
        }
    }

}
