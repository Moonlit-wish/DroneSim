using System;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField] float bulletSpeed = 40f;

   
    void Update()
    {
        transform.Translate(Vector3.forward * Time.deltaTime * bulletSpeed);

    }

    void OnCollisionEnter(Collision collision)
    {
        
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("총알에 맞았습니다.");
        }
        else if (other.CompareTag("Enemy"))
        {
            Debug.Log("적이 총알에 맞았습니다.");
        }
        else
        {
            Debug.Log("벽에 총알이 맞았습니다.");
        }
    }
}
