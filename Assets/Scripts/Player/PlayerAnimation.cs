using UnityEngine;

public class PlayerAnimation : MonoBehaviour
{
    [SerializeField]
    private Animator _animator;

    private void Update()
    {
        // 왼쪽 키를 누르면 -1, 오른쪽 키를 누르면 1이 나오는 메소드.
        float h = Input.GetAxisRaw("Horizontal");
        int dir = (int)h;

        // Dir의 int 파라미터의 값을 변경 시킬 수 있습니다.
        _animator.SetInteger("Dir", dir);
    }
}
