using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class CupPlace : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private BoxCollider boxCollider;
    
    private Image _image;
    private Coroutine _fillRoutine;
    
    public float createCoffeeDuration = 3f;

    private void Start()
    {
        boxCollider = GetComponent<BoxCollider>();
        _image = GetComponentInChildren<Image>();
    }
    
    public void ChangeActiveBoxCollider(bool active)
    {
        boxCollider.enabled = active;
    }
    
    public void FillAndReset()
    {
        if (_fillRoutine != null)
        {
            StopCoroutine(_fillRoutine);
        }
        
        _fillRoutine = StartCoroutine(FillCoroutine());
    }

    private IEnumerator FillCoroutine()
    {
        float elapsed = 0f;
        _image.fillAmount = 0f;
        
        while (elapsed < createCoffeeDuration)
        {
            elapsed += Time.deltaTime;
            _image.fillAmount = Mathf.Clamp01(elapsed / createCoffeeDuration);
            
            yield return null;
        }
        
        _image.fillAmount = 1f;

        yield return null;
        
        _image.fillAmount = 0f;

        _fillRoutine = null;
    }
}