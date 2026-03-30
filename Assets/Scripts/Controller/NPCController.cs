using System.Collections;
using UnityEngine;

public class NPCController : MonoBehaviour
{
    [Header("Settings")] 
    [SerializeField] private NPCController[] nextNpcPool;
    [SerializeField] private Animator animator;
    
    private Canvas _canvas;

    public int indexCamera;
    public float startRandomTime, endRandomTime;
    public bool needCoffee, needBeef;
    public bool waitOrder;
    public bool isFirstMan;

    private void Start()
    {
        animator = GetComponent<Animator>();
        _canvas = GetComponentInChildren<Canvas>();

        if (isFirstMan)
        {
            AssignRandomOrder();
        }
        
        UpdateCanvasState();
    }

    private void AssignRandomOrder()
    {
        int randomOrder = Random.Range(0, 3);
        
        switch (randomOrder)
        {
            case 0: 
                StartWantCoffee(); 
                break;
            case 1: 
                StartWantBeef(); 
                break;
            case 2: 
                StartWantCoffeeAndBeef(); 
                break;
        }
    }

    public void TriggerNextNpc()
    {
        if (nextNpcPool == null || nextNpcPool.Length == 0)
        {
            return;
        }

        int randomNpc = Random.Range(0, nextNpcPool.Length);
        nextNpcPool[randomNpc].AssignRandomOrder();
    }

    private void UpdateCanvasState()
    {
        bool hasOrder = needCoffee || needBeef;
        ChangeActiveCanvas(hasOrder);
    }

    private void StartWantCoffee()
    {
        StartCoroutine(WantItemCoroutine(true, false));
    }
    
    private void StartWantBeef()
    {
        StartCoroutine(WantItemCoroutine(false, true));
    } 
    
    private void StartWantCoffeeAndBeef() 
    {
        StartCoroutine(WantItemCoroutine(true, true));
    }
    
    private IEnumerator WantItemCoroutine(bool needCoffeeItem, bool needBeefItem)
    {
        float randomTime = Random.Range(startRandomTime, endRandomTime);
        
        yield return new WaitForSeconds(randomTime);
    
        needCoffee = needCoffeeItem;
        needBeef = needBeefItem;
        animator.SetTrigger("WantCoffee");
    
        bool needSomething = needCoffee || needBeef;
        ChangeActiveCanvas(needSomething);
    }

    public void ChangeActiveCanvas(bool active)
    {
        _canvas.enabled = active;
    }
}