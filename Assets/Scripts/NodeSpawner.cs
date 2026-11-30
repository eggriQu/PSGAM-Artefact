using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class NodeSpawner : MonoBehaviour
{
    public GameObject nodePrefab;
    [SerializeField] private List<Vector2> nodeSpawns;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SpawnNodes();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void SpawnNodes()
    {
        foreach (Vector2 pos in nodeSpawns)
        {
            Node node = Instantiate(nodePrefab, pos, Quaternion.identity, transform).GetComponent<Node>();
        }
    }

    private void OnDrawGizmos()
    {
        foreach (Vector2 pos in nodeSpawns)
        {
            Gizmos.DrawCube(pos, Vector3.one * 0.5f);
        }
    }
}
