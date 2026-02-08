using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.GraphicsBuffer;

public class TankAiming : MonoBehaviour
{
    [Header("Aiming")]
    [SerializeField] private float turretRotateSpeed;
    [SerializeField] private Transform turretRotate;

    [HideInInspector] public Vector2 lookAt;

    [Header("Firing")]
    [SerializeField] private Transform firePoint;
    [SerializeField] private GameObject bullet;
    [SerializeField] private ParticleSystem fireParticles;
    [SerializeField] private AudioSource fireSound;


    void Start()
    {

    }

    void Update()
    {
        turretRotate.LookAt(new Vector3(lookAt.x, turretRotate.position.y, lookAt.y));
    }


    public void Fire()
    {
        fireSound.Play();
        GameObject newBullet = Instantiate(bullet, firePoint.position, firePoint.rotation);
        newBullet.GetComponent<Rigidbody>().AddForce(firePoint.right * newBullet.GetComponent<Bullet>().speed);
        newBullet.GetComponent<Bullet>().player = gameObject.GetComponent<PlayerTank>();
        fireParticles.Play();
    }
}
