using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TankMovement : MonoBehaviour
{
    [SerializeField] private float moveSpeed;
    [SerializeField] private float turnSpeed;
    [SerializeField] private float turnStopDistance;

    [HideInInspector] public float xMovement, yMovement;
    private Vector3 movementDirection, lastMovementDirection;
    [HideInInspector] public bool active;
    public Transform turretRotate;


    void Update()
    {
        if (active)
        {
            movementDirection = new Vector3(xMovement, 0 ,yMovement);
            if (movementDirection != new Vector3(0, 0, 0))
            {          
                RotateTank();
            }
        }
    }


    private void RotateTank()
    {
        Quaternion rot = Quaternion.LookRotation(movementDirection);
        if ((movementDirection.x == -lastMovementDirection.x && movementDirection.x != 0) ||
            (movementDirection.z == -lastMovementDirection.z && movementDirection.z != 0))
        {
            transform.rotation *= Quaternion.AngleAxis(180, transform.up);
            turretRotate.rotation *= Quaternion.AngleAxis(180, transform.up);
        }
        else
        {
            transform.rotation = Quaternion.RotateTowards(transform.rotation, rot, turnSpeed);
        }

        lastMovementDirection = movementDirection;



        if (transform.rotation.eulerAngles.y <= rot.eulerAngles.y + turnStopDistance &&  // Is the tank facing the right direction?
            transform.rotation.eulerAngles.y >= rot.eulerAngles.y - turnStopDistance)
        {
            MoveTank();
        }
    }


    private void MoveTank()
    {
        //Vector3 movement = new Vector3(movementDirection.z, 0, -movementDirection.x) * moveSpeed * Time.deltaTime;
        Vector3 movement = transform.right * moveSpeed * Time.deltaTime;

        if (xMovement != 0 && yMovement != 0)  // Is the tank moving diagonally?
            movement = movement * 0.9f;

        movement = transform.position + movement;
        transform.position = movement;
    }
}
