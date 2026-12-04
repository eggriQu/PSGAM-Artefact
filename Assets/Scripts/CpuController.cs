using NUnit.Framework;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class CpuController : BaseController
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    public override void Update()
    {
        base.Update();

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
            targetPlayer = AllPlayers()[Random.Range(0, AllPlayers().Count)];
        }
        else
        {
            targetPlayer = AllPlayers()[0];
        }

        currentOpponent = targetPlayer;
        nodePath = AStarManager.instance.GeneratePath(currentNode, targetPlayer.currentNode);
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
