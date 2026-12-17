using System.Collections;
using Unity.Properties;
using UnityEngine;
using UnityEngine.SceneManagement;

public enum SceneType
{
    Sample = 0,
    Test = 1,
    Title = 2
}

// 싱글톤 : 전역적으로 접근이 가능하고 딱 한개만 존재해야하는 오브젝트인 경우 쓰는 패턴.
public class GameManager : Singleton<GameManager>
{
    private int score;

    private void Awake()
    {
        UIManager.Instance.ShowMain();
    }

    // 초기화 하는 메소드.
    public void Init()
    {
        
    }

    public void AddScore(int score)
    {
        this.score += score;
        UIManager.Instance.UIMainProprety.UpdateScore(this.score);
    }

    /// <summary>
    /// 플레이어가 이기면 실행되는 메소드.
    /// </summary>
    public void PlayerVictory()
    {
        Debug.Log($"Clear!!!!! 점수 : {score}");
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.K))
        {
            LoadSceneAdditive(SceneType.Test);
            //StartCoroutine(LoadSceneAsync(SceneType.Test));
        }
    }

    // 씬 불러오는 코루틴 메소드 작성.
    IEnumerator LoadSceneAsync(SceneType type)
    {
        AsyncOperation operation = SceneManager.LoadSceneAsync((int)type);

        while (operation.isDone == false)
        {
            // 진행바를 여기다가 출력을 해주는 코드를 만드는 경우가 많다!!!!
            Debug.Log(operation.progress);
            yield return null;
        }
    }

    // 실수를 막기 위해 enum문으로 받아서 씬을 로드하게 한다.
    private void LoadSceneAdditive(SceneType type)
    {
        // 동기 방법.
        // 씬을 불러올때까지 게임이 그냥 멈춤!!!!!!!
        SceneManager.LoadScene((int)type, LoadSceneMode.Additive);
    }


    // 실수를 막기 위해 enum문으로 받아서 씬을 로드하게 한다.
    public void LoadScene(SceneType type, System.Action callback = null)
    {
        UIManager.Instance.ClearUI();

        // 동기 방법.
        // 씬을 불러올때까지 게임이 그냥 멈춤!!!!!!!
        SceneManager.LoadScene((int)type);
        callback?.Invoke();
    }

}
