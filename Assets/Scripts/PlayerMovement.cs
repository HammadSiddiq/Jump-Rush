using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
public class PlayerMovement : MonoBehaviour
{
    Rigidbody rb;
    public float jumpForce;
    public bool canJump;
    public AudioSource jumpSound;
    public AudioSource coinSound;

    public TextMeshProUGUI coinCountText;
    public int coinCount;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0) && canJump == true)
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            jumpSound.Play();
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "Ground")
        {
            canJump = true;
        }
    }

    void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.tag == "Ground")
        {
            canJump = false;
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Obstacle")
        {
            SceneManager.LoadScene("Game");
        }

        if (other.tag == "Coin")
        {
            coinCount++;
            coinCountText.text = coinCount.ToString();
            coinSound.Play();
            Destroy(other.gameObject);
        }
    }
}