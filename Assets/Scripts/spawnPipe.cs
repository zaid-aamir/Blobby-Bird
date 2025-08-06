using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class spawnPipe : MonoBehaviour
{
    [SerializeField] private GameObject pipePrefab;

    private Vector2 spawnPoint;

    private BirdCode birdcode;

    void Start()
    {
        //Initializes the vector 2 of spawnpoint.
        spawnPoint = transform.position;

        //Assign birdscript by finding the first active gameobject which has the script component.
        birdcode = GameObject.FindObjectOfType<BirdCode>();

        //Repeatedly runs SpawnPipe().
        InvokeRepeating("SpawnPipe", 2f, 1.5f);
    }

    void SpawnPipe()
    {
        //Checks if bird has touched the ground.
        if (birdcode.isDead == false)
            //Clones pipes.
            Instantiate(pipePrefab, spawnPoint, Quaternion.identity);
    }
}
