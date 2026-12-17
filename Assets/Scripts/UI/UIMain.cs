using TMPro;
using UnityEditor;
using UnityEngine;

public class UIMain : MonoBehaviour
{
    [SerializeField]
    private TextMeshProUGUI scoreText;

    [SerializeField]
    private TextMeshProUGUI playerName;

    private void Awake()
    {
        UpdateScore(0);
    }

    public void UpdateScore(int score)
    {
        Debug.Log($"score {score}");
        scoreText.text = $"Score : {score}";
    }

    public void UpdatePlayerName(string name)
    {
        playerName.text = name;
    }

    public void OnClickExitGame()
    {
        // 종료 버튼 -> 종료 할래요? 팝업이 나옴.
        UIManager.Instance.ShowPopup(" Go to Title ??", 
        () => 
        {
            GameManager.Instance.LoadScene(SceneType.Title);
        } );
    }

}
