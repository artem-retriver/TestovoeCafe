using System.Collections;
using UnityEngine;

public class CupController : MonoBehaviour
{
    private Animator _animator;
    private BoxCollider _collider;
    private Rigidbody _rigidbody;

    private bool _isEmptyCup = true;

    private void Start()
    {
        _animator = GetComponentInChildren<Animator>();
        _collider = GetComponentInChildren<BoxCollider>();
        _rigidbody = GetComponent<Rigidbody>();

        if (_animator != null)
        {
            _animator.enabled = false;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.TryGetComponent(out CupPlace cupPlace))
        {
            transform.position = cupPlace.transform.position;
            cupPlace.ChangeActiveBoxCollider(false);

            if (_isEmptyCup)
            {
                StartCoroutine(WaitCoffeeInCup(cupPlace));
            }
        }
    }

    private void OnCollisionEnter(Collision other)
    {
        if (other.gameObject.TryGetComponent(out NPCController npcController))
        {
            if (npcController.waitOrder && npcController.needCoffee && !_isEmptyCup)
            {
                SoundController.Instance.ActivateRightDecisionSound();
                
                npcController.needCoffee = false;

                if (!npcController.needCoffee && !npcController.needBeef)
                {
                    npcController.waitOrder = false;
                    npcController.TriggerNextNpc();
                
                    UIController.Instance.CompleteOrder();
                    UIController.Instance.ChangeCurrentOrderText("");
                }
                else if (npcController.needBeef)
                {
                    UIController.Instance.ChangeCurrentOrderText("- One big beef");
                }
                
                Destroy(gameObject);
            }
        }
    }

    private IEnumerator WaitCoffeeInCup(CupPlace cupPlace)
    {
        _isEmptyCup = false;
        _animator.enabled = true;
        _collider.enabled = false;
        _rigidbody.isKinematic = true;
        
        cupPlace.FillAndReset();
        
        TelekinesisController.Instance.ThrowAnItem();
        SoundController.Instance.ActiveCoffeeSounds();
        
        yield return new WaitForSeconds(cupPlace.createCoffeeDuration);
        
        _collider.enabled = true;
        _rigidbody.isKinematic = false;
    }
}