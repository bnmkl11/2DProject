using TMPro;
using UnityEditor;
using UnityEngine;

public class UIPopup : MonoBehaviour
{
    [SerializeField]
    private TextMeshProUGUI infoText;

    private System.Action onClickOK; 

    public void SetCallback(System.Action callback)
    {
        onClickOK = callback;
    }

    public void SetMessage(string message)
    {
        infoText.text = message;
    }

    public void OnClickOK()
    {
        onClickOK?.Invoke();
    }

}
