using UnityEngine;

public class UITitle : MonoBehaviour
{
    public void OnClickStart()
    {
        GameManager.Instance.LoadScene(SceneType.Sample);
    }
}
