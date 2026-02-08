using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class PlayParticles : MonoBehaviour
{
    [SerializeField] private bool changeParent;
    [SerializeField] private bool destroy;
    [SerializeField] private bool disable;
    [SerializeField] private float waitTime;

    void OnEnable()
    {
        if (changeParent)
            transform.parent = transform.parent.parent;

        gameObject.GetComponent<ParticleSystem>().Play();

        if (destroy || disable) 
            StartCoroutine(DestroyAfter());
    }

    private IEnumerator DestroyAfter()
    {
        yield return new WaitForSeconds(waitTime);

        if (disable)
            gameObject.SetActive(false);
        else  // Destroy
            Destroy(gameObject);
    }
}
