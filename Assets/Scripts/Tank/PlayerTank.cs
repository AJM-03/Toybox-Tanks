using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerTank : MonoBehaviour
{
    public bool active;
    public GameObject destroyParticles;

    [Header("Firing")]
    [HideInInspector] public int maxActiveBullets = 2;
    [HideInInspector] public int activeBullets = 0;
    private int mouseLayerMask;
    private Vector2 oldMousePosition;

    private TankMovement movement;
    private TankAiming aiming;

    void Start()
    {
        movement = gameObject.GetComponent<TankMovement>();
        aiming = gameObject.GetComponent<TankAiming>();
        mouseLayerMask = LayerMask.GetMask("Mouse");
    }

    // Update is called once per frame
    void Update()
    {
        GetMousePosition();
    }


    public void OnFireInput(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            if (activeBullets < 0)
                activeBullets = 0;

            if (activeBullets < maxActiveBullets && active)
            {
                aiming.Fire();
                activeBullets++;
            }
        }
    }


    public void OnMoveInput(InputAction.CallbackContext context)
    {
        movement.xMovement = context.ReadValue<Vector2>().x;
        movement.yMovement = context.ReadValue<Vector2>().y;
        movement.active = active;
    }


    private void GetMousePosition()
    {
        if (oldMousePosition != Mouse.current.position.ReadValue())  // If the mouse has been moved
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);

            RaycastHit hit;
            if (Physics.Raycast(ray, out hit, 100, mouseLayerMask))
            {
                //Debug.Log(hit.point);
                aiming.lookAt = new Vector2(hit.point.x, hit.point.z);
            }
        }

        oldMousePosition = Mouse.current.position.ReadValue();
    }
}
