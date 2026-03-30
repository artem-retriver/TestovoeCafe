using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class FoodPlace : MonoBehaviour
{
    [Header("Time Cooking")]
    public float cookDuration = 5f;
    public float spoilDelay = 3f;

    [Header("UI")]
    public Image progressImage;
    public Color rawColor = Color.yellow;
    public Color cookedColor = Color.green;
    public Color spoiledColor = Color.red;

    private BeefController _currentBeef;
    
    public bool isReady;
    
    public static FoodPlace Instance;
    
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

    public void StartCooking(BeefController beef)
    {
        if (!isReady)
        {
            return;
        }
        
        _currentBeef = beef;
        isReady = false;
        
        StartCoroutine(CookingProcess());
    }

    private IEnumerator CookingProcess()
    {
        SoundController.Instance.ActiveBeefCookingSound();
    
        float elapsed = 0f;
        progressImage.fillAmount = 0f;
        progressImage.color = rawColor;

        while (elapsed < cookDuration)
        {
            elapsed += Time.deltaTime;
            progressImage.fillAmount = elapsed / cookDuration;
            yield return null;
        }
        
        _currentBeef?.SetCooked();
        
        progressImage.fillAmount = 1f;
        progressImage.color = cookedColor;
        
        float spoilTimer = 0f;
        
        while (spoilTimer < spoilDelay)
        {
            if (_currentBeef == null)
            {
                break;
            }
            
            spoilTimer += Time.deltaTime;
            
            float remaining = 1f - (spoilTimer / spoilDelay);
            progressImage.fillAmount = remaining;
            progressImage.color = Color.Lerp(cookedColor, spoiledColor, spoilTimer / spoilDelay);
        
            yield return null;
        }

        if (_currentBeef != null)
        {
            isReady = true;
            _currentBeef.SetSpoiled();
            progressImage.fillAmount = 0f;
            progressImage.color = spoiledColor;
            
            ResetPlace();
        }
    }

    public bool CheckCurrentBeef(BeefController beef)
    {
        return _currentBeef == beef;
    }

    public void ResetPlace()
    {
        progressImage.fillAmount = 0f;
        _currentBeef = null;
        
        SoundController.Instance.StopBeefCookingSound();
    }
}