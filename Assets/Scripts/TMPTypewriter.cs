using System;
using System.Collections;
using TMPro;
using UnityEngine;

public class TMPTypewriter : MonoBehaviour
{
    [SerializeField] private TMP_Text tmpText;
    [SerializeField] private float charsPerSecond;
    
    public event Action OnTextCompleted;
    
    private string _dialogueText;

    public void ChangeDialogueText(string newText)
    {
        _dialogueText = newText;
    }
    
    public IEnumerator TypeText(string orderText)
    {
        for (int i = 0; i <= _dialogueText.Length; i++)
        {
            tmpText.text = _dialogueText.Substring(0, i);


            if (i == _dialogueText.Length)
            {
                OnTextCompleted?.Invoke();
            }

            yield return new WaitForSeconds(charsPerSecond);
        }
        
        UIController.Instance.ChangeCurrentOrderText(orderText);
    }
}