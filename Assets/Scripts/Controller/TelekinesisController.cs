using DG.Tweening;
using UnityEngine;

public class TelekinesisController : MonoBehaviour
{
    #region Serialized Fields
    [Header("Settings")]
    [SerializeField] private float grabDistance = 5f;
    [SerializeField] private float holdDistance = 3f;
    [SerializeField] private float throwForce = 10f;
    [SerializeField] private float followSpeed = 15f;
    [SerializeField] private LayerMask interactableLayer;
    [SerializeField] private Camera playerCamera;
    #endregion

    #region Private Fields
    private Rigidbody _grabbedObject;
    private Ray _ray;
    private RaycastHit _hit;
    private Vector3 _targetPosition;
    
    private bool _isHolding;
    private bool _isPropAnimating;
    private int _propRotationState;
    private static readonly int WaitCoffee = Animator.StringToHash("WaitCoffee");
    #endregion
    
    #region Singleton

    public static TelekinesisController Instance;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        
        Instance = this;
        
        DontDestroyOnLoad(gameObject);
    }
    #endregion

    #region Unity Lifecycle
    private void Update()
    {
        UpdateRay();
        UpdateOutlineAndTarget();

        if (Input.GetMouseButtonDown(0))
        {
            HandleClick();
        }
    }

    private void LateUpdate()
    {
        if (_isHolding && _grabbedObject != null)
        {
            UpdateTargetPosition();
        }
    }

    private void FixedUpdate()
    {
        if (_isHolding && _grabbedObject != null)
        {
            MoveGrabbedObject();
        }
    }
    #endregion

    #region Ray & Target Helpers
    private void UpdateRay()
    {
        _ray = playerCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));
    }

    private void UpdateTargetPosition()
    {
        _targetPosition = _ray.origin + _ray.direction * holdDistance;
    }

    private void MoveGrabbedObject()
    {
        Vector3 direction = _targetPosition - _grabbedObject.position;
        _grabbedObject.velocity = direction * followSpeed;
        _grabbedObject.angularVelocity = Vector3.zero;
    }
    #endregion

    #region Outline Logic
    private void UpdateOutlineAndTarget()
    {
        bool hitSomething = Physics.Raycast(_ray, out _hit, grabDistance, interactableLayer);
        
        if (!hitSomething)
        {
            if (_grabbedObject != null)
            {
                ChangeGrabbedOutline(false);
            }
            return;
        }

        Rigidbody newObject = _hit.rigidbody;
        
        if (_grabbedObject != newObject)
        {
            if (_grabbedObject != null)
            {
                ChangeGrabbedOutline(false);
            }

            if (!_isHolding)
            {
                _grabbedObject = newObject;
            }
        }

        if (!_isHolding && _grabbedObject != null)
        {
            ChangeGrabbedOutline(true);
        }
    }

    private void ChangeGrabbedOutline(bool active)
    {
        if (_grabbedObject == null)
        {
            return;
        }
        
        Transform outline = FindChildRecursive(_grabbedObject.transform, "Outline");

        if (outline != null)
        {
            outline.gameObject.SetActive(active);
        }
    }

    private Transform FindChildRecursive(Transform parent, string childName)
    {
        foreach (Transform child in parent)
        {
            if (child.name == childName)
            {
                return child;
            }
            
            Transform found = FindChildRecursive(child, childName);

            if (found != null)
            {
                return found;
            }
        }
        return null;
    }
    #endregion

    #region Click Handling
    private void HandleClick()
    {
        if (!_isHolding && Physics.Raycast(_ray, out _hit, grabDistance, interactableLayer))
        {
            _grabbedObject = _hit.rigidbody;

            if (_grabbedObject == null)
            {
                return;
            }

            if (_grabbedObject.CompareTag("Prop"))
            {
                HandleProp();
            }
            else if (_grabbedObject.CompareTag("Man"))
            {
                HandleMan();
            }
            else
            {
                GrabRegularItem();
            }
        }
        else if (_isHolding)
        {
            DropObject();
        }
    }

    private void GrabRegularItem()
    {
        _grabbedObject.useGravity = false;
        _grabbedObject.drag = 10f;
        _grabbedObject.angularDrag = 10f;
        _grabbedObject.collisionDetectionMode = CollisionDetectionMode.Continuous;
        _isHolding = true;
        
        ChangeGrabbedOutline(false);

        if (_grabbedObject.CompareTag("Beef"))
        {
            if (_grabbedObject.TryGetComponent(out BeefController beef) && FoodPlace.Instance.CheckCurrentBeef(beef) &&
                (beef.isCooked || beef.isSpoiled))
            {
                FoodPlace.Instance?.ResetPlace();
            }
        }
    }

    private void HandleProp()
    {
        if (_isPropAnimating)
        {
            return;
        }
        
        _isPropAnimating = true;
        
        ChangeGrabbedOutline(false);
        SoundController.Instance?.ActivePropSound();

        Vector3 targetRot = _propRotationState == 0 ? new Vector3(100f, 0f, 0f) : Vector3.zero;
        
        _grabbedObject.DORotate(targetRot, 2f).OnComplete(() =>
        {
            _isPropAnimating = false;
            _propRotationState = _propRotationState == 0 ? 1 : 0;
        });
    }

    private void HandleMan()
    {
        ChangeGrabbedOutline(false);

        if (!_grabbedObject.TryGetComponent(out NPCController npc) || npc.waitOrder)
        {
            return;
        }

        bool needCoffee = npc.needCoffee;
        bool needBeef = npc.needBeef;

        if (needCoffee && !needBeef)
        {
            GameManager.Instance?.ChangeActiveCoffeeMachinePositionPool(true);
            StartCoroutine(GameManager.Instance?.StartDialogue(npc.indexCamera, 0, "- One cup of coffee"));
        }
        else if (needBeef && !needCoffee)
        {
            GameManager.Instance?.ChangeReadyFoodPlace(true);
            StartCoroutine(GameManager.Instance?.StartDialogue(npc.indexCamera, 1, "- One big beef"));
        }
        else if (needCoffee && needBeef)
        {
            GameManager.Instance?.ChangeActiveCoffeeMachinePositionPool(true);
            GameManager.Instance?.ChangeReadyFoodPlace(true);
            StartCoroutine(GameManager.Instance?.StartDialogue(npc.indexCamera, 2, "- One big beef and coffee"));
        }

        npc.waitOrder = true;
        npc.ChangeActiveCanvas(false);

        if (_grabbedObject.TryGetComponent(out Animator anim))
        {
            anim.SetTrigger(WaitCoffee);
        }
    }
    #endregion

    #region Drop & Throw
    private void DropObject()
    {
        if (_grabbedObject != null)
        {
            _grabbedObject.useGravity = true;
            _grabbedObject.drag = 0f;
            _grabbedObject.angularDrag = 0.05f;
            _grabbedObject.velocity = _ray.direction * throwForce;
            
            ChangeGrabbedOutline(false);
        }
        
        _grabbedObject = null;
        _isHolding = false;
    }

    public void ThrowAnItem()
    {
        if (_grabbedObject != null)
        {
            _grabbedObject.useGravity = true;

            if (_grabbedObject.TryGetComponent<CupController>(out _))
            {
                GameManager.Instance?.ChangeActiveCoffeeMachinePositionPool(false);
            }
        }
        
        _grabbedObject = null;
        _isHolding = false;
    }
    #endregion
}