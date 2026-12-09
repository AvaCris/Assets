using UnityEngine;

public class Draggable : MonoBehaviour
{
    private Vector3 offset;
    private Collider2D myCollider;
    private Camera mainCamera;
    private SpriteRenderer mySpriteRenderer;
    private bool isDragging = false;

    private static Draggable currentlyDraggedObject = null;
    
    // Shared baseline sorting order tracker across all instances
    public static int HighestSortingOrder { get; set; } = 100;

    void Start()
    {
        myCollider = GetComponent<Collider2D>();
        mySpriteRenderer = GetComponent<SpriteRenderer>();
        mainCamera = Camera.main;
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            if (currentlyDraggedObject != null) return;

            Vector3 mousePos = mainCamera.ScreenToWorldPoint(Input.mousePosition);
            Vector2 mousePos2D = new Vector2(mousePos.x, mousePos.y);

            RaycastHit2D[] hits = Physics2D.RaycastAll(mousePos2D, Vector2.zero);
            
            if (hits.Length > 0)
            {
                RaycastHit2D bestHit = hits[0];
                float highestSortingOrder = -99999f;

                foreach (RaycastHit2D hit in hits)
                {
                    SpriteRenderer sr = hit.collider.GetComponent<SpriteRenderer>();
                    if (sr != null)
                    {
                        if (sr.sortingOrder > highestSortingOrder)
                        {
                            highestSortingOrder = sr.sortingOrder;
                            bestHit = hit;
                        }
                    }
                }

                if (bestHit.collider == myCollider)
                {
                    isDragging = true;
                    currentlyDraggedObject = this;
                    offset = transform.position - GetMouseWorldPos();

                    HighestSortingOrder++;
                    if (mySpriteRenderer != null)
                    {
                        mySpriteRenderer.sortingOrder = HighestSortingOrder;
                    }
                }
            }
        }

        if (isDragging && currentlyDraggedObject == this && Input.GetMouseButton(0))
        {
            transform.position = GetMouseWorldPos() + offset;
        }

        if (Input.GetMouseButtonUp(0) && isDragging)
        {
            isDragging = false;
            currentlyDraggedObject = null;
        }
    }

    private Vector3 GetMouseWorldPos()
    {
        Vector3 mouseScreenPos = Input.mousePosition;
        Vector3 mouseWorldPos = mainCamera.ScreenToWorldPoint(mouseScreenPos);
        mouseWorldPos.z = transform.position.z; 
        return mouseWorldPos;
    }

   public bool IsOverlappingModel(LayerMask modelLayer)
{
    if (myCollider == null) return false;

    ContactFilter2D filter = new ContactFilter2D();
    filter.SetLayerMask(modelLayer);
    filter.useLayerMask = true;
    filter.useTriggers = true; // Ensures it still works if your model collider is a Trigger

    Collider2D[] results = new Collider2D[5];
    int hitCount = myCollider.Overlap(filter, results);

    return hitCount > 0;
}

}
