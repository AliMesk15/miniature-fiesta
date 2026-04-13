using UnityEngine;
using UnityEngine.InputSystem;

public class test : MonoBehaviour

{
    Jump jump;
    FirstPersonMovement fps;

    public bool shrinking;
    public bool shrunken;
    public bool growing;

    public InputSystem_Actions Size_Shrink;
    private InputAction fire;

    public InputSystem_Actions Size_Grow;
    private InputAction grow;

    private Vector3 startSize;
    private Vector3 ShrinkSize;

    float currentTime = 0f;
    float timeToMove = 2f;

    private void Awake()
    {
        Size_Shrink = new InputSystem_Actions();
        Size_Grow= new InputSystem_Actions();
    }
    private void OnEnable()
    {
        fire = Size_Shrink.Player.Attack;
        fire.Enable();
        fire.performed += Fire;
        Size_Shrink.Enable();

        grow = Size_Grow.Player.big_boi;
        grow.Enable();
        grow.performed += big_boi;
        Size_Grow.Enable();
    }

    private void OnDisable()
    {
        fire.Disable();
        Size_Shrink.Disable();

        grow.Disable();
        Size_Grow.Disable();
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        shrinking = false;
        startSize = transform.localScale;
        ShrinkSize = new Vector3(1, 1, 1);
    }
    private void Fire(InputAction.CallbackContext context)
    {
        shrinking = true;
    }

    private void big_boi(InputAction.CallbackContext context)
    {
        growing = true;
    }
    // Update is called once per frame
    void Update()
    {
        if (shrinking)
        {
            if (currentTime <= timeToMove)
            {
                currentTime += Time.deltaTime;
                transform.localScale = Vector3.Lerp(startSize, ShrinkSize/4, currentTime / timeToMove);
                fps = transform.GetComponent<FirstPersonMovement>();
                if (fps != null) ;
                jump = transform.GetComponent<Jump>();
                if (jump != null) ;
                fps.speed = 5 / 2;
                fps.runSpeed = 9 / 2;
                jump.jumpStrength = 2 / 2;
                shrunken = true;
            }
            
        }
        if (growing)
        {
            if (currentTime <= timeToMove)
            {
                currentTime += Time.deltaTime;
                transform.localScale = startSize;
                shrunken = false;
            }
        }
    }


}
