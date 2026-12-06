using NUnit.Framework;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class CpuController : BaseController
{
    private int randomIndex;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        randomIndex = Random.Range(0, AllPlayers().Count);
    }

    // Update is called once per frame
    public override void Update()
    {
        base.Update();
        OppCastCheck();

        if (AStarManager.allNodesSpawned)
        {
            SetTargetPath();
        }
    }

    public override void FixedUpdate()
    {
        base.FixedUpdate();
    }

    private void SetTargetPath()
    {
        BaseController targetPlayer;

        if (AllPlayers().Count > 1)
        {
            targetPlayer = AllPlayers()[randomIndex];
        }
        else
        {
            targetPlayer = AllPlayers()[0];
        }

        currentOpponent = targetPlayer;
        nodePath = AStarManager.instance.GeneratePath(currentNode, targetPlayer.currentNode);
    }

    private void OppCastCheck()
    {
        opponentCasts[0] = Physics2D.Raycast(transform.position, Vector2.up, 2.5f, playerLayer); Debug.Log("Up cast:" + !opponentCasts[0]);
        opponentCasts[1] = Physics2D.Raycast(transform.position, Vector2.one, 2.5f, playerLayer); Debug.Log("Upright cast:" + !opponentCasts[1]);
        opponentCasts[2] = Physics2D.Raycast(transform.position, Vector2.right, 2.5f, playerLayer); Debug.Log("right cast:" + !opponentCasts[2]);
        opponentCasts[3] = Physics2D.Raycast(transform.position, Vector2.down + Vector2.right, 2.5f, playerLayer); Debug.Log("downright cast:" + !opponentCasts[3]);
        opponentCasts[4] = Physics2D.Raycast(transform.position, Vector2.down, 2.5f, playerLayer); Debug.Log("down cast:" + !opponentCasts[4]);
        opponentCasts[5] = Physics2D.Raycast(transform.position, -Vector2.one, 2.5f, playerLayer); Debug.Log("downleft cast:" + !opponentCasts[5]);
        opponentCasts[6] = Physics2D.Raycast(transform.position, Vector2.left, 2.5f, playerLayer); Debug.Log("left cast:" + !opponentCasts[6]);
        opponentCasts[7] = Physics2D.Raycast(transform.position, Vector2.left + Vector2.up, 2.5f, playerLayer); Debug.Log("Upleft cast:" + !opponentCasts[7]);

        foreach (RaycastHit2D ray in opponentCasts)
        {
            Debug.DrawRay(ray.centroid, ray.normal * 2.5f, Color.red);
        }
    }

    private List<BaseController> AllPlayers()
    {
        List<BaseController> playerList = new();

        foreach (BaseController controller in FindObjectsByType<BaseController>(FindObjectsSortMode.None))
        {
            if (controller != this)
            {
                playerList.Add(controller);
            }
        }

        return playerList;
    }

    public override void OnTriggerEnter2D(Collider2D collision)
    {
        base.OnTriggerEnter2D(collision);
    }
}
