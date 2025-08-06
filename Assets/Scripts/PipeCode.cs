using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;
using static UnityEngine.GraphicsBuffer;

public class PipeCode : MonoBehaviour
{
    public int points;
    private bool hasPassedBird = false;

    private BirdCode birdcode;

    //Variable for randomizing pipe y level.
    private int pipeSize;

    //Pipe speed when moving.
    [SerializeField] private float pipeSpeed = 10f;

    void Start()
    {
        //Assign birdscript by finding the first active gameobject which has the script component.
        birdcode = GameObject.FindObjectOfType<BirdCode>();

        //Randomizes the pipes.
        pipeSize = Random.Range(-3, 3);
    }

    void Update()
    {
        //Checks if bird has touched the ground.
        if (birdcode.isDead == false)
        {
            //Moves the pipe on y axis to make varying pipes.
            transform.position = new Vector2(transform.position.x, pipeSize);

            //Moves pipe to the other side of the screen.
            transform.position = new Vector2(Mathf.MoveTowards(transform.position.x, -20, pipeSpeed * Time.deltaTime), transform.position.y);
        }

        if(!hasPassedBird)
        {
            if (transform.position.x < -4.5)
            {
                PointManager.AddPoint();
                hasPassedBird = true;
            }
        }
    }
}
