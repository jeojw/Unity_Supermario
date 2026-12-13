using UnityEngine;

public static class MarioColliderData
{
    // NORMAL
    public static readonly ColliderInfo NormalBody = new(
        new Vector2(0f, 0.08982966f),
        new Vector2(0.1322532f, 0.1709347f));

    public static readonly ColliderInfo NormalHead = new(
        new Vector2(0f, 0.1692148f),
        new Vector2(0.09458637f, 0.01490875f));

    public static readonly ColliderInfo NormalStep = new(
        new Vector2(0f, 0.008158471f),
        new Vector2(0.1142714f, 0.01296879f));

    public static readonly ColliderInfo NormalLeftSide = new(
        new Vector2(-0.06026857f, 0.09144947f),
        new Vector2(0.00861603f, 0.1510002f));

    public static readonly ColliderInfo NormalRightSide = new(
        new Vector2(0.06026857f, 0.09144947f),
        new Vector2(0.00861603f, 0.1510002f));

    // GIANT, FLOWER
    public static readonly ColliderInfo GiantBody = new(
        new Vector2(0f, 0.1677019f),
        new Vector2(0.18f, 0.3354038f));

    public static readonly ColliderInfo GiantHead = new(
        new Vector2(0f, 0.3292462f),
        new Vector2(0.1166832f, 0.01301849f));

    public static readonly ColliderInfo GiantLeftSide = new(
        new Vector2(-0.07353811f, 0.1690064f),
        new Vector2(0.03515509f, 0.2878786f));

    public static readonly ColliderInfo GiantRightSide = new(
        new Vector2(0.07353811f, 0.1690064f),
        new Vector2(0.03515509f, 0.2878786f));
}
