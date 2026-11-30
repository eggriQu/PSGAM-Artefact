using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using static UnityEngine.RuleTile.TilingRuleOutput;

public class Node : MonoBehaviour
{
    public Node cameFrom;
    public List<Node> connections;
    private NodeSpawner spawner;

    public float gScore;
    public float hScore;

    public RaycastHit2D groundCast;
    public RaycastHit2D wallCast;
    public RaycastHit2D nodeCast;
    private Vector3 horizontalOffset = new Vector3(1.28f, 0, 0);
    private Vector3 verticalOffset = new Vector3(0, -1.28f, 0);
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private LayerMask pathLayer;
    public Collider2D newCollider;

    public float FScore()
    {
        return gScore + hScore;
    }

    public void Awake()
    {
        spawner = GetComponentInParent<NodeSpawner>();

        groundCast = Physics2D.Raycast(transform.position, Vector2.down, 1, groundLayer);
        wallCast = Physics2D.Raycast(transform.position, Vector2.right, 1, groundLayer);

        Invoke("SpawnNeighbourNode", 0.05f);
        Invoke("SpawnConnectingNode", 0.05f);
    }

    public void Start()
    {
        
    }

    public void Update()
    {
        nodeCast = Physics2D.BoxCast(transform.position + (Vector3.down * 1.28f), Vector2.one * 0.5f, 0, Vector2.zero, 1, pathLayer);
    }

    public void SpawnNeighbourNode()
    {
        if (groundCast == false && connections.Count == 0)
        {
            Node rightNeighbour = Instantiate(spawner.nodePrefab, transform.position + horizontalOffset, Quaternion.identity, GameObject.Find("Graph Nodes").transform).GetComponent<Node>();
            Debug.Log("groundCast false & connections = 0");
        }
        else if (groundCast == true && !wallCast)
        {
            Node rightNeighbour = Instantiate(spawner.nodePrefab, transform.position + horizontalOffset, Quaternion.identity, GameObject.Find("Graph Nodes").transform).GetComponent<Node>();
            Debug.Log("groundCast true");
        }
    }

    public void SpawnConnectingNode()
    {
        if (!nodeCast && !groundCast && AStarManager.verticalNodeSpawning)
        {
            Instantiate(spawner.nodePrefab, transform.position + verticalOffset, Quaternion.identity, GameObject.Find("Graph Nodes").transform);
        }
        else if (nodeCast && !groundCast && AStarManager.verticalNodeSpawning)
        {
            AStarManager.allNodesSpawned = true;
        }
    }

    public void DestroyNode()
    {
        foreach (Node node in connections)
        {
            node.connections.Remove(this);

            for (int i = 0; i < node.connections.Count; i++)
            {
                if (node.connections[i] == null)
                {
                    node.connections.RemoveAt(i);
                }
            }
        }

        Destroy(gameObject);
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.whiteSmoke;

        if (connections.Count >= 1)
        {
            for (int i = 0; i < connections.Count; i++)
            {
                Gizmos.DrawLine(transform.position, connections[i].transform.position);
            }
        }

        //Gizmos.DrawLine(transform.position, transform.position + -Vector3.up);
        //Gizmos.DrawLine(transform.position, transform.position + Vector3.right);
        Gizmos.DrawWireCube(transform.position + (-Vector3.up * 1.28f), Vector2.one * 0.5f);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Node"))
        {
            connections.Add(other.GetComponent<Node>());
        }
    }
}
