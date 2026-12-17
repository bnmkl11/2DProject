using UnityEngine;
using UnityEngine.Rendering;

public class PlayerMove : MonoBehaviour
{
    private float _moveSpeed = 5f;

    private const float kMIN_X = -9f;
    private const float kMAX_X = 9f;

    private const float kMIN_Y = -4.5f;
    private const float kMAX_Y = 4.5f;

    private void Update()
    {
        // GetAxis는 부드럽게 서서히 값을 증가하고 감소함. -1 ~ 1.
        // GetAxisRaw는 투박하게 -1, 0, 1을 그냥 뱉어준다.
        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");

        Vector3 dir = new Vector3(h, v, 0);
        dir = dir.normalized;
        transform.Translate(dir * _moveSpeed * Time.deltaTime);
    }

    private void LateUpdate()
    {
        Vector3 pos = transform.position;

        // X좌표 -10이 들어왔다. -> -9 , 
        // X좌표가 3이 들어왔다. -> 3
        // X좌표가 11이 들어왔다. -> 9
        // Mathf.Clamp(넣고싶은 값, 최소값, 최대값);
        pos.x = Mathf.Clamp(pos.x, kMIN_X, kMAX_X);
        pos.y = Mathf.Clamp(pos.y, kMIN_Y, kMAX_Y);

        transform.position = pos;
        // X 좌표가 -9 ~ 9
        // Y 좌표는 -4.5 ~ 4.5


    }
}
