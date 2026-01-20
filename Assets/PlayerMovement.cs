using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    void Update()
    {
        // 1. Lấy vị trí chuột (Screen Space)
        Vector3 mouseScreenPosition = Input.mousePosition;

        // 2. Chuyển từ Screen Space sang World Space
        Vector3 mouseWorldPosition =
            Camera.main.ScreenToWorldPoint(mouseScreenPosition);

        // 3. Fix trục Z = 0 (game 2D)
        mouseWorldPosition.z = 0f;

        // 4. Di chuyển Player tới vị trí chuột
        transform.position = mouseWorldPosition;
    }
}
