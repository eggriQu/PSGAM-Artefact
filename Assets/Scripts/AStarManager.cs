using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEditor;
using UnityEditor.VersionControl;
using UnityEngine;

public class AStarManager : MonoBehaviour
{
    public static AStarManager instance;

    public static bool verticalNodeSpawning;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Invoke("MakeConnections", 2);
    }

    // Update is called once per frame
    void Update()
    {

    }

    private void MakeConnections()
    {
        verticalNodeSpawning = true;

        foreach (Node node in AllNodes())
        {
            if (!node.groundCast)
            {
                node.SpawnConnectingNode();
            }
        }
    }

    public List<Node> AllNodes()
    {
        return FindObjectsByType<Node>(FindObjectsSortMode.None).ToList<Node>();
    }
}
