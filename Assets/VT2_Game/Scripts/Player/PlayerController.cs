using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    private CharacterController characterController;
    private Vector2 moveInput;

    [Header("移動設定")]
    [SerializeField] private float MoveSpeed;       // 移動速度
    [SerializeField] private float gravity;         // 重力

    [Header("参照設定")]
    [SerializeField] CameraController cameraController;

    private Vector3 velocity;

    void Start()
    {
        characterController = GetComponent<CharacterController>();
    }

    void Update()
    {
        Move();
    }

    void OnMove(InputValue value)
    {
        // 入力値を取得
        moveInput = value.Get<Vector2>();
    }

    void Move()
    {
        // 入力がない場合は何もしない
        if (moveInput.sqrMagnitude < 0.01f || cameraController == null) return;

        // 地面についていたらY方向の速度をリセット
        if (characterController.isGrounded && velocity.y < 0)
            velocity.y = -2f;

        // CameraControllerから水平方向の前・右ベクトルを取得
        Vector3 forward = cameraController.GetForwardDirection();
        Vector3 right = cameraController.GetRightDirection();

        // WASD入力に応じた移動ベクトルを計算
        Vector3 moveDirection = (forward * moveInput.y) + (right * moveInput.x);

        // CharactorControllerを使って移動
        characterController.Move(moveDirection * MoveSpeed * Time.deltaTime);

        // 重力の適用
        velocity.y += gravity * Time.deltaTime;
        characterController.Move(velocity * Time.deltaTime);
    }
}
