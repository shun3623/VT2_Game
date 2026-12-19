using UnityEngine;
using DG.Tweening;
using UnityEngine.InputSystem;

public class CameraController : MonoBehaviour
{
    [Header("参照設定")]
    [SerializeField] private Transform cameraTransform;

    [Header("感度と制限")]
    [SerializeField] private float sensitivity;
    [SerializeField] private float topClamp;
    [SerializeField] private float bottomClamp;

    private float xRotation = 0f;
    private float yRotation = 0f;
    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        if (cameraTransform != null)
            xRotation = cameraTransform.localEulerAngles.x;
            yRotation = cameraTransform.localEulerAngles.y;
    }

    void Update()
    {
        Vector2 mouseDelta = Pointer.current.delta.ReadValue() * sensitivity;

        // 左右回転
        transform.Rotate(Vector3.up * mouseDelta.x);

        // 上下回転
        yRotation += mouseDelta.x;
        xRotation -= mouseDelta.y;
        xRotation = Mathf.Clamp(xRotation, topClamp, bottomClamp);

        cameraTransform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
    }

    // カメラの向いている水平方向を取得
    public Vector3 GetForwardDirection()
    {
        Vector3 forward = cameraTransform.forward;
        forward.y = 0f;
        return forward.normalized;
    }

    public Vector3 GetRightDirection()
    {
        Vector3 right = cameraTransform.right;
        right.y = 0f;
        return right.normalized;
    }
}
