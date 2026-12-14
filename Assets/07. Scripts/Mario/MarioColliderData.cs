using UnityEngine;

public static class MarioColliderData
{
    // NORMAL
    public static readonly ColliderInfo NormalTrigger = new(
        new Vector2(0f, 0.09f),
        new Vector2(0.1203755f, 0.1601422f));
    public static readonly ColliderInfo NormalBody = new(
        new Vector2(0f, 0.09f),
        new Vector2(0.1203755f, 0.1601422f));

    public static readonly ColliderInfo NormalHead = new(
        new Vector2(0f, 0.1692148f),
        new Vector2(0.09458637f, 0.01490875f));

    // GIANT, FLOWER
    public static readonly ColliderInfo GiantTrigger = new(
        new Vector2(6e-06f, 0.17f),
        new Vector2(0.16f, 0.32f));
    public static readonly ColliderInfo GiantBody = new(
        new Vector2(6e-06f, 0.17f),
        new Vector2(0.16f, 0.32f));

    public static readonly ColliderInfo GiantHead = new(
        new Vector2(0f, 0.3292462f),
        new Vector2(0.1166832f, 0.01301849f));
}

