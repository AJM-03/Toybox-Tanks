using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField] private int bouncesAllowed = 3;
    [SerializeField] private float destroyTime;
    [SerializeField] private ParticleSystem bulletDestroyParticles;
    [SerializeField] private AudioSource bounceSound;

    private Rigidbody rb;
    private Vector3 lastVelocity;
    private Vector3 direction;
    private int currentBounces = 0;
    private float currentAliveTime, currentBounceTime;

    public float speed;
    [HideInInspector] public PlayerTank player;


    void Start()
    {
        rb = gameObject.GetComponent<Rigidbody>();
        currentAliveTime = 0;
        StartCoroutine(ActivateCollider(0.15f));
    }

    void LateUpdate()
    {
        lastVelocity = rb.velocity;

        if (currentAliveTime <= destroyTime)
            currentAliveTime += Time.deltaTime;
        else
            DestroyBullet(true);

        if (currentBounceTime > 0)
            currentBounceTime -= Time.deltaTime;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Wall") && currentBounceTime <= 0)  // Bounce off of walls
        {
            if (currentBounces < bouncesAllowed)
            {
                currentBounceTime = 0.025f;

                speed = lastVelocity.magnitude;
                direction = Vector3.Reflect(lastVelocity.normalized, collision.contacts[0].normal);
                transform.rotation = Quaternion.LookRotation(direction) * Quaternion.Euler(0, -90, 0);

                rb.velocity = direction * Mathf.Max(speed, 0);
                bounceSound.Play();
                currentBounces++;
            }
            else
                DestroyBullet(true);  // Destroy if no bounces are left
        }


        else if (collision.gameObject.CompareTag("Bullet"))  // Destroy bullet
        {
            DestroyBullet(true);
        }


        else if (collision.gameObject.CompareTag("Player"))
        {
            DestroyBullet(false);
            GameManager.Instance.PlayerTankDestroyed(collision.gameObject);
        }


        else if (collision.gameObject.CompareTag("Tank"))
        {
            if (collision.gameObject.TryGetComponent<AITank>(out AITank tank))
            {
                GameManager.Instance.EnemyTankDestroyed(collision.gameObject);
                DestroyBullet(false);
            }
        }
    }

    public void DestroyBullet(bool particles)
    {
        if (player != null)
            player.activeBullets --;

        if (particles)
        bulletDestroyParticles.gameObject.SetActive(true);

        Destroy(gameObject);
    }


    private IEnumerator ActivateCollider(float time)
    {
        yield return new WaitForSeconds(time);
        gameObject.GetComponent<CapsuleCollider>().enabled = true;
    }
}


//https://www.youtube.com/watch?v=8YsoWh78gDk