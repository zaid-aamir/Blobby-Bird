using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PointManager : MonoBehaviour
{
    public static int score = 0;

    public static void AddPoint()
    {
        score++;
        Debug.Log("Score: " + score);
    }
}
