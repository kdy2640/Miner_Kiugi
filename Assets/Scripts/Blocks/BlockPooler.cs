using UnityEngine;

public sealed class BlockArgs : PoolArgs
{
    public readonly Vector3 WorldPosition;
    public readonly float MaxHp;

    public BlockArgs(Vector3 worldPosition, float maxHp)
    {
        WorldPosition = worldPosition;
        MaxHp = maxHp;
    }
}

public sealed class BlockPooler : Pooler<BlockActor>
{
}
