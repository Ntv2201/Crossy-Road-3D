using System.Collections.Generic;
using UnityEngine;

public class Road : MonoBehaviour
{
    public HashSet<int> Init(float z)
    {
        // place the obstacle at location provided
        transform.position = new Vector3(0, 0, z);
        
        // the only obstacle are those outside the game area
        return new() {-6, 6};
    }
}
