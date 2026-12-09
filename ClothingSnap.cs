using UnityEngine;

public class FreePlacementClothes : MonoBehaviour
{
    private bool isDragging = false;
    private Collider2D clothingCollider;
    
    [Header("Model Detection")]
    [SerializeField] private Collider2D modelCollider; // Drag your Character Model's collider here

    private void Start()
    {
        clothingCollider = GetComponent<Collider2D>();

        // Automatically try to find the model collider if you forgot to drag it in
        if (modelCollider == null)
        {
            GameObject model = GameObject.Find("Character_Model");
            if (model != null) modelCollider = model.GetComponent<Collider2D>();
        }
    }

    private void Update()
    {
        if (isDragging)
        {
            Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            mousePos.z = 0; // Lock to 2D plane
            transform.position = mousePos;
        }
    }

    private void OnMouseDown()
    {
        isDragging = true;
        
        // Detach temporarily while moving it around again
        transform.SetParent(null); 
    }

    private void OnMouseUp()
    {
        isDragging = false;

        // The moment they let go, check if the clothes are physically overlapping the model
        if (modelCollider != null && clothingCollider.IsTouching(modelCollider))
        {
            // Set it as a child of the model, but KEEP its current screen position!
            transform.SetParent(modelCollider.transform, true);
        }
        else
        {
            // It's not touching the model, but it STILL stays right where the player dropped it.
            // It will NOT snap back to the start position anymore.
            transform.SetParent(null); 
        }
    }
}
