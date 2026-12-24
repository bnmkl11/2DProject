using UnityEngine;

public class PlayerManager : Singleton<PlayerManager>
{
    private Player _player;

    public Player MyPlayer
    {
        get
        {
            // 초기화를 아직 진행안한 경우. 그래서 일단 씬먼저 찾은 다음에
            if (_player == null)
            {
                _player = FindAnyObjectByType<Player>();
            }

            // 씬에서 플레이러를 못찾은 경우의 예외처리.
            // 플레이어를 새롭게 만드는 코드 진행.
            if (_player == null)
            {
                var playerPrefab = Resources.Load<GameObject>("Prefabs/Player");
                if (playerPrefab == null)
                {
                    Debug.LogError("Prefabs/Player 에 플레이어가 없다.");
                    return null;
                }

                var playerObject = Instantiate(playerPrefab, Vector2.zero, Quaternion.identity);
                _player = playerObject.GetComponent<Player>();
            }

            return _player;
        }
    }
}
