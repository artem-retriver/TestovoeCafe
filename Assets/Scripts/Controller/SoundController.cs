using UnityEngine;

public class SoundController : MonoBehaviour
{
    [Header("Sound Elements")]
    [SerializeField] private AudioSource backgroundMusic;
    [SerializeField] private AudioSource manDialogueMusic;
    [SerializeField] private AudioSource coffeeMachineMusic;
    [SerializeField] private AudioSource coffeeCupFullMusic;
    [SerializeField] private AudioSource beefCookingMusic;
    [SerializeField] private AudioSource propMusic;
    [SerializeField] private AudioSource rightDecision;
    
    public static SoundController Instance;
    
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
    
    public void ActiveManDialogueSound()
    {
        manDialogueMusic.Play();
    }
    
    public void ActiveBeefCookingSound()
    {
        beefCookingMusic.Play();
    }

    public void StopBeefCookingSound()
    {
        beefCookingMusic.Stop();
    }
    
    public void ActivePropSound()
    {
        propMusic.Play();
    }

    public void ActiveCoffeeSounds()
    {
        coffeeMachineMusic.Play();
        coffeeCupFullMusic.Play();
    }
    
    public void ActivateRightDecisionSound()
    {
        rightDecision.Play();
    }
}