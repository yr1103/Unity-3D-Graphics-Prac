using UnityEngine;
using UnityEngine.InputSystem;
using Unity.Cinemachine;

public class CameraController : MonoBehaviour
{
    [SerializeField] private InputActionReference _switchCamAction;
    // 구버전 : CineamachineVirtualCamera
    [SerializeField] private CinemachineCamera _camera;

    private void OnEnable()
    {
        ActivateInputActions();
        BindInputEvents();
    }

    private void OnDisable()
    {
        UnbindInputEvents();
        DeactivateInputActions();
    }
    
    private void BindInputEvents()
    {
        _switchCamAction.action.performed += HandleCameraPriority;
    }

    private void UnbindInputEvents()
    {
        _switchCamAction.action.performed -= HandleCameraPriority;
    }

    private void ActivateInputActions()
    {
        _switchCamAction.action.Enable();
    }

    private void DeactivateInputActions()
    {
        _switchCamAction.action.Disable();
    }
    
    
    private void HandleCameraPriority(InputAction.CallbackContext ctx)
    {
        if (_camera.Priority == 0)
        {
            _camera.Priority = 2;
        }
        else if (_camera.Priority == 2)
        {
            _camera.Priority = 0;
        }
    }
}
