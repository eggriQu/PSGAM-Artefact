using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEditor;
using UnityEditor.VersionControl;
using UnityEngine;

public class AStarManager : MonoBehaviour
{
    public static AStarManager instance;

    private float spawnDelay = 2;
    private bool horizontalNodesSpawned = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (spawnDelay > 0 && !horizontalNodesSpawned)
        {
            spawnDelay -= Time.deltaTime;
        }
        else
        {
            horizontalNodesSpawned = true;
            MakeConnections();
        }
    }

    private void MakeConnections()
    {
        foreach (Node node in AllNodes())
        {
            if (!node.groundCast)
            {
                node.ConnectNodePaths();
            }
        }
    }

    public List<Node> AllNodes()
    {
        return FindObjectsByType<Node>(FindObjectsSortMode.None).ToList<Node>();
    }
}
