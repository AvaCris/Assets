using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class BringToTopOnMouseClick : MonoBehaviour
{
    // A static or manager-wide counter so each clicked object gets a higher order than the last
    private static int globalSortingOrder = 10;
    private SpriteRenderer spriteRenderer;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void OnMouseDown()
    {
        globalSortingOrder++;
        spriteRenderer.sortingOrder = globalSortingOrder;
    }
}