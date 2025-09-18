using UnityEngine;

public class EXNejikoController : MonoBehaviour
{
    CharacterController controller;
    Animator animator;

    Vector3 moveDirection;

    public Transform cameraTransform;
    public float gravity;
    public float moveSpeed;
    public float speedJump;

    void Start()
    {
        // 必要なコンポーネントを自動取得
        controller = GetComponent<CharacterController>();
        animator = GetComponent<Animator>();        
    }

    void Update()
    {
        // 入力取得
        float horizontal = Input.GetAxis("Horizontal"); // A/D or ←→
        float vertical = Input.GetAxis("Vertical");     // W/S or ↑↓

        // カメラの向きから移動方向を決定（Y軸のみ）
        Vector3 forward = cameraTransform.forward;
        Vector3 right = cameraTransform.right;

        // 垂直方向の影響を排除（XZ平面に投影）
        forward.y = 0f;
        right.y = 0f;
        forward.Normalize();
        right.Normalize();

        // 移動ベクトルを合成
        Vector3 moveDirection = forward * vertical + right * horizontal;

        // キャラクターを移動
        controller.Move(moveDirection * moveSpeed * Time.deltaTime);

    }
}
