using Cinemachine;
using UnityEngine;

public class LookAtCamera : MonoBehaviour
{
    [SerializeField] private CinemachineVirtualCamera virtualCamera;

    private void LateUpdate()
    {
        if (virtualCamera == null)
        {
            return;
        }
        
        transform.LookAt(virtualCamera.transform);
    }
}