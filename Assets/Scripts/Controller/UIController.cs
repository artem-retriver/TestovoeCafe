using TMPro;
using UnityEngine;

public class UIController : MonoBehaviour
{
    [Header("UI Elements")]
    [SerializeField] private TMPTypewriter typewriter;
    [SerializeField] private GameObject centerMousePanel;
    [SerializeField] private GameObject currentOrderPanel;
    [SerializeField] private TextMeshProUGUI currentOrderText;
    [SerializeField] private GameObject completeOrderPanel;
    [SerializeField] private GameObject dialoguePanel;
    [SerializeField] private GameObject showSceneUI;
    
    public static UIController Instance;
    
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        typewriter.OnTextCompleted += GameManager.Instance.EndDialogueLogic;
    }
    
    public void ChangeActiveCenterMousePanel(bool active)
    {
        centerMousePanel.SetActive(active);
    }

    public void ChangeActiveCurrentOrderPanel(bool active)
    {
        currentOrderPanel.SetActive(active);
    }

    public void ChangeCurrentOrderText(string text)
    {
        currentOrderText.text = text;
    }

    public void ChangeDialogueTextUI(string text)
    {
        typewriter.ChangeDialogueText(text);
    }

    public void StartTypeText(string orderText)
    {
        StartCoroutine(typewriter.TypeText(orderText));
    }

    public void ChangeActiveShowSceneUI(bool active)
    {
        showSceneUI.SetActive(active);
    }
    
    public void ChangeActiveDialoguePanel(bool active)
    {
        dialoguePanel.SetActive(active);
    }
    
    public void CompleteOrder()
    {
        var newCompleteOrderPanel = Instantiate(completeOrderPanel, typewriter.transform);
        newCompleteOrderPanel.SetActive(true);
        Destroy(newCompleteOrderPanel, 1);
    }
}