using UnityEngine;

public class GateTeleport : MonoBehaviour
{
    private bool isTransitioning = false; // Biến phụ để tránh kích hoạt trùng lặp

    private void OnTriggerEnter2D(Collider2D other)
    {
        // 1. Kiểm tra có phải Player chạm vào không và có đang trong quá trình chuyển màn không
        if (other.CompareTag("Player") && !isTransitioning)
        {
            BSPDungeonGenerator generator = Object.FindFirstObjectByType<BSPDungeonGenerator>();

            // 2. Kiểm tra xem cổng đã thực sự mở chưa
            if (generator != null && generator.IsPortalOpened())
            {
                isTransitioning = true; // Khóa cổng lại để không chạy hàm này nhiều lần

                Debug.Log("<color=cyan>Dịch chuyển sang màn tiếp theo!</color>");

                // Gọi hàm xử lý chuyển màn đã viết sẵn trong Generator
                // Hàm này sẽ tự tăng currentLevel và vẽ lại map mới cho bạn
                generator.GoToNextLevel();

                // Reset lại biến khóa sau khi map đã sinh xong (đề phòng)
                isTransitioning = false;
            }
            else
            {
                // Thông báo nếu cổng chưa mở
                Debug.Log("<color=yellow>Cổng vẫn đang đóng! Bạn phải hạ thêm quái.</color>");
            }
        }
    }
}