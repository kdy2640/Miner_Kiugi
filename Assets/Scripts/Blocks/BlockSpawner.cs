using System.Collections.Generic;
using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(BlockPooler))]
public sealed class BlockSpawner : MonoBehaviour
{
    [SerializeField] private BlockPooler pooler;

    private StageController stageController;
    private readonly List<BlockActor> spawnedBlocks = new();

    public void Init(StageController controller)
    {
        stageController = controller;
    }

    public BlockActor Spawn(Vector3 position, float maxHp)
    {
        BlockActor block = pooler.Get(new BlockArgs(position, maxHp));
        block.SubscribeReturnListener(OnBlockReturned);
        spawnedBlocks.Add(block);
        return block;
    }

    public void Clear()
    {
        foreach (BlockActor block in spawnedBlocks)
        {
            block.UnsubscribeReturnListener(OnBlockReturned);
            block.RequestReturn();
        }

        spawnedBlocks.Clear();
    }

    public int GetAliveCount()
    {
        int count = 0;
        foreach (BlockActor block in spawnedBlocks)
        {
            if (block.CurrentHp > 0f)
                count++;
        }
        return count;
    }

    private void OnBlockReturned(Poolable poolable)
    {
        BlockActor block = (BlockActor)poolable;
        block.UnsubscribeReturnListener(OnBlockReturned);
        spawnedBlocks.Remove(block);

        if (spawnedBlocks.Count == 0)
            stageController.OnAllBlocksReturned();
    }
}
