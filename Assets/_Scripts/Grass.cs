using System.Collections.Generic;
using UnityEngine;

public class Grass : MonoBehaviour
{
    [SerializeField] private Transform treePrefabs;

    public HashSet<int> Init(float z)
    {
        // place the obstacle at the location provided
        transform.position = new Vector3(0, 0, z);

        // always have obstacldes outside the game area
        HashSet<int> locations = new() {-6, 6};

        // populate with some obstacles
        int numTrees = Random.Range(1, 5);
        for(int i = 0; i < numTrees; i++)
        {
            // create a new tree object
            Transform tree = Instantiate(treePrefabs, transform);

            // put it in a random position
            int xPos = Random.Range(-5, 6);
            tree.position = new Vector3(xPos, 0.2f, z);

            // record the location in our HashSet
            locations.Add(xPos);
        }
        return locations; 
    }

}
