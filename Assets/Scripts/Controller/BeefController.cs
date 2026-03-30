using UnityEngine;

public class BeefController : MonoBehaviour
{
    [Header("Meshes")]
    [SerializeField] private MeshFilter meshFilter;
    [SerializeField] private Mesh rawMesh;
    [SerializeField] private Mesh cookedMesh;
    [SerializeField] private Mesh spoiledMesh;
    
    private BoxCollider _collider;
    private Rigidbody _rigidbody;
    
    public bool isRaw = true;
    public bool isCooked;
    public bool isSpoiled;

    private void Start()
    {
        _collider = GetComponent<BoxCollider>();
        _rigidbody = GetComponent<Rigidbody>();
        
        UpdateVisual();
    }

    private void OnCollisionEnter(Collision other)
    {
        if (other.gameObject.TryGetComponent(out FoodPlace foodPlace))
        {
            if (foodPlace.isReady && isRaw)
            {
                PlaceOnFoodPlace(foodPlace);
            }
        }
        
        if (other.gameObject.TryGetComponent(out NPCController npc))
        {
            if (npc.waitOrder && npc.needBeef && isCooked)
            {
                SoundController.Instance.ActivateRightDecisionSound();
                
                npc.needBeef = false;
                
                if (!npc.needCoffee && !npc.needBeef)
                {
                    npc.waitOrder = false;
                    npc.TriggerNextNpc();
                    
                    UIController.Instance.CompleteOrder();
                    UIController.Instance.ChangeCurrentOrderText("");
                }
                else if (npc.needCoffee)
                {
                    UIController.Instance.ChangeCurrentOrderText("- One cup of coffee");
                }
                
                Destroy(gameObject);
            }
        }
    }

    private void PlaceOnFoodPlace(FoodPlace foodPlace)
    {
        _rigidbody.isKinematic = true;
        _collider.enabled = false;
        
        transform.SetParent(foodPlace.transform);
        transform.localPosition = new Vector3(0, 0, 0.023f);
        
        TelekinesisController.Instance.ThrowAnItem();
        
        foodPlace.StartCooking(this);
    }

    public void SetCooked()
    {
        isRaw = false;
        isCooked = true;
        isSpoiled = false;
        _rigidbody.isKinematic = false;
        _collider.enabled = true;
        
        UpdateVisual();
    }

    public void SetSpoiled()
    {
        isRaw = false;
        isCooked = false;
        isSpoiled = true;
        
        UpdateVisual();
    }

    private void UpdateVisual()
    {
        if (meshFilter == null)
        {
            return;
        }

        if (isRaw)
        {
            meshFilter.mesh = rawMesh;
        }
        else if (isCooked)
        {
            meshFilter.mesh = cookedMesh;
        }
        else if (isSpoiled)
        {
            meshFilter.mesh = spoiledMesh;
        }
    }
}