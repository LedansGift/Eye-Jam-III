using UnityEngine;

public enum TextBarkSize
{
    small,
    medium,
    large
}

public class TextBarkManager : MonoBehaviour
{
    private static int barkPoolIndex = 0;

    [SerializeField]
    private TextBarkUI[] localBarkPool;
    private static TextBarkUI[] barkPool;

    private void Awake()
    {
        barkPool = localBarkPool;
        barkPoolIndex = 0;
    }

    public static void SpawnBark(
        Vector3 position,
        Vector2 barkMoveDirection,
        string barkText,
        Color barkColour,
        TextBarkSize barkSize = TextBarkSize.medium
    )
    {
        if (barkPool.Length <= 0)
        {
            return;
        }

        TextBarkUI bark = barkPool[barkPoolIndex];
        bark.SpawnBark(barkText, barkColour, barkMoveDirection, barkSize);
        bark.transform.position = position;

        barkPoolIndex++;

        if (barkPoolIndex >= barkPool.Length)
        {
            barkPoolIndex = 0;
        }
    }
}
