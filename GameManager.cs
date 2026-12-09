using UnityEngine;

public class GameManager : MonoBehaviour
{
    [Header("Layer Setup")]
    [SerializeField] private LayerMask modelLayer;

    [Header("Object Pools")]
    [Tooltip("Drag all your starting draggable objects into this list")]
    [SerializeField] private Draggable[] currentDraggableObjects;

    [Tooltip("Drag any static, non-draggable objects you want to disappear into this list")]
    [SerializeField] private GameObject[] staticObjectsToHide;

    [Tooltip("Drag the standard new assets that should appear into this list")]
    [SerializeField] private GameObject[] newAssetsToAppear;

    // ⬇️ NEW FIELD: Drag the specific asset you want at the absolute front here ⬇️
    [Header("Special Top Priority Asset")]
    [Tooltip("Drag the ONE asset here that must be on top of absolutely everything else when it appears")]
    [SerializeField] private GameObject topPriorityAsset;

    void Start()
    {
        // Hide standard upcoming new assets at the start of the game
        foreach (GameObject asset in newAssetsToAppear)
        {
            if (asset != null) asset.SetActive(false);
        }

        // Hide the special top priority asset at the start of the game
        if (topPriorityAsset != null)
        {
            topPriorityAsset.SetActive(false);
        }
    }

    public void OnReadyButtonClicked()
    {
        // 1. Check current draggable items (hide if not overlapping the model)
        foreach (Draggable obj in currentDraggableObjects)
        {
            if (obj != null && obj.gameObject.activeSelf)
            {
                if (!obj.IsOverlappingModel(modelLayer))
                {
                    obj.gameObject.SetActive(false);
                }
            }
        }

        // 2. Hide specified static non-draggable objects
        foreach (GameObject staticObj in staticObjectsToHide)
        {
            if (staticObj != null) staticObj.SetActive(false);
        }

        // 3. Simply reveal the standard new assets in their default layout settings
        foreach (GameObject asset in newAssetsToAppear)
        {
            if (asset != null)
            {
                asset.SetActive(true);
            }
        }

        // 4. Reveal the special asset and force its sorting order to the absolute front
        if (topPriorityAsset != null)
        {
            topPriorityAsset.SetActive(true);

            // Find all SpriteRenderers on this asset and force them to layer 2000
            SpriteRenderer[] renderers = topPriorityAsset.GetComponentsInChildren<SpriteRenderer>(true);
            foreach (SpriteRenderer sr in renderers)
            {
                sr.sortingOrder = 2000;
            }
            
            // Sync the draggable script's internal tracking for any future dragging on this piece
            Draggable.HighestSortingOrder = 2005;
        }
    }
}
