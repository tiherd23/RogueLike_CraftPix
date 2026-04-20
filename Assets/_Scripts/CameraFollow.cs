using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target; // Nhân vật để camera đi theo
    public float smoothSpeed = 0.125f; // Độ mượt (càng nhỏ càng chậm)
    public Vector3 offset = new Vector3(0, 0, -10); // Khoảng cách giữa camera và nhân vật

    void LateUpdate()
    {
        // Nếu chưa gán nhân vật, thử tự đi tìm đối tượng có tên là "Player"
        if (target == null)
        {
            GameObject playerObj = GameObject.Find("Player");
            if (playerObj != null) target = playerObj.transform;
            return;
        }

        // Tính toán vị trí mới và di chuyển camera mượt mà tới đó
        Vector3 desiredPosition = target.position + offset;
        transform.position = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed);
    }
}