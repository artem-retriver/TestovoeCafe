using System.Collections;
using Cinemachine;
using UnityEngine;
using Random = UnityEngine.Random;

public class GameManager : MonoBehaviour
{
    [Header("Player Settings")]
    [SerializeField] private PlayerMovement playerMovement;
    [SerializeField] private MouseLook mouseLook;
    [SerializeField] private CinemachineBrain mainCameraBrain;
    [SerializeField] private CinemachineVirtualCamera[] cameraPool;
    
    [Space(10)]
    [Header("Game Elements")]
    [SerializeField] private BoxCollider[] coffeeMachinePositionPool;

    private readonly string[] _dialoguesOnCoffee =
    {
        "Добрый вечер! Я хотел бы сделать заказ, на одну чашку свежего кофе.",
        "Я слышал у вас тут крайне необыкновенный кофе, хотелось бы его попробовать.",
        "Ухх.. у вас тут прохладно, можно мне чашечку горячего кофе.",
        "Здравствуйте! Мне бы хотелось чашечку вашего чудесного кофе."
    };
    
    private readonly string[] _dialoguesOnBeef =
    {
        "Добрый вечер! Я хотел бы сделать заказ, на лучший стейк.",
        "Я слышал у вас тут крайне вкусный стейк, хотелось бы его попробовать.",
        "Ухх.. у вас тут вкусно пахнет, можно мне порцию вашего фирменного стейка.",
        "Здравствуйте! Мне бы хотелось перекусить стейком."
    };
    
    private readonly string[] _dialoguesOnCoffeeAndBeef =
    {
        "Добрый вечер! Я хотел бы сделать заказ, на лучший стейк и кофе.",
        "Я слышал у вас тут крайне вкусный стейк и кофе, хотелось бы их попробовать.",
        "Ухх.. у вас тут вкусно пахнет и я ещё замёрз, можно мне тарелку вашего фирменного стейка и горячего кофе.",
        "Здравствуйте! Мне бы хотелось чашечку вашего чудесного кофе и перекусить фирменным стейком."
    };
    
    public static GameManager Instance;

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
        StartCoroutine(StartCameraIntro());
    }
    
    public void ChangeActiveCoffeeMachinePositionPool(bool active)
    {
        foreach (var coffeeMachinePosition in coffeeMachinePositionPool)
        {
            coffeeMachinePosition.enabled = active;
        }
    }

    public void ChangeReadyFoodPlace(bool ready)
    {
        FoodPlace.Instance.isReady = ready;
    }

    private IEnumerator StartCameraIntro()
    {
        UIController.Instance.ChangeActiveShowSceneUI(true);
        
        yield return new WaitForSeconds(mainCameraBrain.m_DefaultBlend.BlendTime);
        
        UIController.Instance.ChangeActiveShowSceneUI(false);
        
        ChangeActiveCameraByIndex(2);
        
        yield return new WaitForSeconds(mainCameraBrain.m_DefaultBlend.BlendTime);
        
        TelekinesisController.Instance.enabled = true;
        
        playerMovement.enabled = true;
        mouseLook.enabled = true;
        
        UIController.Instance.ChangeActiveCurrentOrderPanel(true);
        UIController.Instance.ChangeActiveCenterMousePanel(true);
    }

    public IEnumerator StartDialogue(int indexCamera, int indexOrder, string orderText)
    {
        UIController.Instance.ChangeActiveCenterMousePanel(false);
        TelekinesisController.Instance.enabled = false;
        
        playerMovement.enabled = false;
        mouseLook.enabled = false;
        
        ChangeActiveCameraByIndex(indexCamera);
        
        yield return new WaitForSeconds(mainCameraBrain.m_DefaultBlend.BlendTime);
        
        UIController.Instance.ChangeActiveDialoguePanel(true);
        UIController.Instance.ChangeDialogueTextUI(GetRandomDialogue(indexOrder));
        UIController.Instance.StartTypeText(orderText);
        SoundController.Instance.ActiveManDialogueSound();
    }
    
    public void EndDialogueLogic()
    {
        StartCoroutine(EndDialogue());
    }

    private IEnumerator EndDialogue()
    {
        yield return new WaitForSeconds(0.5f);
        
        UIController.Instance.ChangeActiveDialoguePanel(false);
        ChangeActiveCameraByIndex(2);
        
        yield return new WaitForSeconds(mainCameraBrain.m_DefaultBlend.BlendTime);
        
        TelekinesisController.Instance.enabled = true;
        UIController.Instance.ChangeActiveCenterMousePanel(true);
        
        playerMovement.enabled = true;
        mouseLook.enabled = true;
    }

    private void ChangeActiveCameraByIndex(int indexCamera)
    {
        foreach (var virtualCamera in cameraPool)
        {
            virtualCamera.enabled = false;
        }
        
        cameraPool[indexCamera].enabled = true;
    }
    
    private string GetRandomDialogue(int indexOfDialogue)
    {
        switch (indexOfDialogue)
        {
            case 0:
                int randomCoffeeIndex = Random.Range(0, _dialoguesOnCoffee.Length);
                return _dialoguesOnCoffee[randomCoffeeIndex];
            case 1:
                int randomBeefIndex = Random.Range(0, _dialoguesOnBeef.Length);
                return _dialoguesOnBeef[randomBeefIndex];
            case 2:
                int randomCoffeeAndBeefIndex = Random.Range(0, _dialoguesOnCoffeeAndBeef.Length);
                return _dialoguesOnCoffeeAndBeef[randomCoffeeAndBeefIndex];
        }
        
        return "";
    }
}