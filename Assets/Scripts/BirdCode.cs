using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BirdCode : MonoBehaviour
{
    private Rigidbody2D rb;

    [SerializeField] private float jumpForce = 35f;

    public bool isDead;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        isDead = false;
    }

    void Update()
    {

        //Code to Jump (Will need changes)
        if (Input.GetKeyDown(KeyCode.Space))
            rb.AddForce(Vector2.up * jumpForce);

        if (isDead == true)
            rb.bodyType = RigidbodyType2D.Static;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        //Checks if bird has touched the ground.
        if (collision.gameObject.CompareTag("lava"))
        {
            //If bird has touched the ground or a pipe, then changes variable to true.
            isDead = true;

            //If bird has touched the ground or a pipe then changes the rigidbody type of bird to static.
            rb.bodyType = RigidbodyType2D.Static;
        }
    }
}
