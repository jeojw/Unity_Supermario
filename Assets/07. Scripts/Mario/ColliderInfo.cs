using UnityEngine;

public readonly struct ColliderInfo
{
    public readonly Vector2 Offset;
    public readonly Vector2 Size;

    public ColliderInfo(Vector2 offset, Vector2 size)
    {
        Offset = offset;
        Size = size;
    }
}
