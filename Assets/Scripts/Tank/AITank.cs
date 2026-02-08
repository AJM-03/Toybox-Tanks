using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AITank : MonoBehaviour
{
    [HideInInspector] public bool active;
    [SerializeField] private float moveDistance, minMoveDistance;
    [SerializeField] private float positionTolerance;
    [SerializeField] private bool debugMovement;
    [SerializeField] private GameObject destroyParticles;
    private GameObject player;
    private Vector3 moveToLocation;
    private float currentFireWaitTime;
    public float fireWaitTime;


    private TankMovement movement;
    private TankAiming aiming;


    void Start()
    {
        movement = gameObject.GetComponent<TankMovement>();
        aiming = gameObject.GetComponent<TankAiming>();
        player = GameManager.Instance.playerTank.gameObject;
        currentFireWaitTime = fireWaitTime;
        active = false;
    }


    public void TankLand()
    {
        active = true;
        movement.active = true;
        FindMoveToLocation();
    }


    void Update()
    {
        if (active)
        {
            EnemyTankMovement();
            AimTurret();
            TankFiring();
        }
    }


    private void EnemyTankMovement()
    {
        Vector3 direction = (transform.position - moveToLocation).normalized;
        movement.xMovement = direction.z;
        movement.yMovement = -direction.x;

        if (AtLocation(transform.position, moveToLocation, positionTolerance))
            FindMoveToLocation();
    }


    private void FindMoveToLocation()
    {
        Vector3 point = transform.position + Random.insideUnitSphere * moveDistance;
        point.y = transform.position.y;

        float distToPoint = Vector3.Distance(transform.position, point);
        Vector3 dirToPoint = point - transform.position;

        if (distToPoint < minMoveDistance)
        {
            FindMoveToLocation();
            return;
        }

        if (debugMovement)
            Debug.DrawRay(transform.position, dirToPoint, Color.gray, distToPoint);

        RaycastHit[] hit = Physics.RaycastAll(transform.position, dirToPoint, distToPoint);
        if (hit.Length != 0)
        {
            FindMoveToLocation();
        }
        else
        {
            moveToLocation = point;
        }
    }


    private void AimTurret()
    {
        aiming.lookAt = new Vector2(player.transform.position.x, player.transform.position.z);
    }


    private void TankFiring()
    {
        if (currentFireWaitTime > 0)
            currentFireWaitTime = currentFireWaitTime - Time.deltaTime;
        else
        {
            currentFireWaitTime = fireWaitTime;
            
            float distToPoint = Vector3.Distance(transform.position, player.transform.position);
            Vector3 dirToPoint =  player.transform.position - transform.position;

            if (debugMovement)
                Debug.DrawRay(transform.position, dirToPoint, Color.red, distToPoint);

            RaycastHit[] hit = Physics.RaycastAll(transform.position, dirToPoint, distToPoint);
            if (hit.Length != 0)
            {
                if (hit[0].transform.gameObject.CompareTag("Player"))
                    aiming.Fire();
            }
            else
            {
                aiming.Fire();
            }
        }
    }


    public void DestroyTank()
    {
        destroyParticles.SetActive(true);
        Destroy(gameObject);
    }


    private bool AtLocation(Vector3 a, Vector3 b, float tolerance)
    {
        if (a.x >= b.x - tolerance && a.x <= b.x + tolerance)
            if (a.z >= b.z - tolerance && a.z <= b.z + tolerance)
                return true;
        return false;
    }


    private void OnDrawGizmos()
    {
        if (debugMovement)
        {
            Gizmos.color = Color.grey;
            Gizmos.DrawWireSphere(moveToLocation, 1);
        }
    }
}
