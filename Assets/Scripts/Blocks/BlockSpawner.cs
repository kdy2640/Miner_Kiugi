using System.Collections.Generic;
using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(BlockPooler))]
public sealed class BlockSpawner : MonoBehaviour
{
    [SerializeField] private BlockPooler pooler;

    private readonly List<BlockActor> spawnedBlocks = new();

    public BlockActor Spawn(Vector3 position, float maxHp)
    {
        BlockActor block = pooler.Get(new BlockArgs(position, maxHp));
        block.SubscribeReturnListener(OnBlockReturned);
        spawnedBlocks.Add(block);
        return block;
    }

    public void Clear()
    {
        while (spawnedBlocks.Count > 0)
            spawnedBlocks[spawnedBlocks.Count - 1].RequestReturn();
    }

    private void OnBlockReturned(Poolable poolable)
    {
        BlockActor block = (BlockActor)poolable;
        block.UnsubscribeReturnListener(OnBlockReturned);
        spawnedBlocks.Remove(block);
    }
}
