using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class CoinMechanics : MonoBehaviour
{
    public float speed;

    void Update()
    {  
        transform.Translate(Vector3.forward * speed * Time.deltaTime);
    }

    void OnBecameInvisible()
    {
        Destroy(gameObject);
    }
}