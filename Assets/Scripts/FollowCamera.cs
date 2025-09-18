using UnityEngine;

public class FollowCamera : MonoBehaviour
{
    public Transform target;         // プレイヤーの Transform
    public Vector3 offset = new Vector3(0, 2, -4); // カメラの位置オフセット
    public float sensitivity = 5f;   // マウス感度
    public float distance = 4f;      // プレイヤーからの距離
    public float minY = -30f;        // カメラの上下制限（下）
    public float maxY = 60f;         // カメラの上下制限（上）

    private float yaw = 0f;          // 水平方向の回転
    private float pitch = 0f;        // 垂直方向の回転

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked; // カーソルを画面中央に固定
    }

    void LateUpdate()
    {
        // マウス入力を取得
        yaw += Input.GetAxis("Mouse X") * sensitivity;
        pitch -= Input.GetAxis("Mouse Y") * sensitivity;
        pitch = Mathf.Clamp(pitch, minY, maxY);

        // カメラの回転を計算
        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0);

        // カメラの位置をターゲットの後方に設定
        Vector3 desiredPosition = target.position + rotation * offset;

        // カメラの位置と回転を更新
        transform.position = desiredPosition;
        transform.LookAt(target.position + Vector3.up * 1.5f); // 少し上を向く
    }

}
