using System.Collections.Generic;
using UnityEngine;

public class UIManager : Singleton<UIManager>
{
    
    private UIMain uiMain;

    public UIMain UIMainProprety
    {
        get
        {
            return uiMain;
        }
    }

    // string : UI의 클래스 이름이 들어가요.
    // ex) UIMain 이 들어간다면? 키값은 UIMain으로 들어가고, 밸류는 UIMain 오브젝트가 들어감.
    private Dictionary<string, GameObject> dicUI = new Dictionary<string, GameObject>();

    public void ClearUI()
    {
        dicUI.Clear();
    }

    public void ShowUI<T>() where T : MonoBehaviour
    {
        GameObject uiPrefab = Resources.Load<GameObject>($"Prefabs/{typeof(T)}");
        if (uiPrefab == null)
        {
            Debug.LogError($"Prefabs/{typeof(T)}이 없습니다!!! 확인해!!");
            return;
        }

        string key = typeof(T).Name;

        // 딕셔너리에 이미 존재한다라는 뜻은, 이미 씬에 출력된 상태임.
        if (dicUI.TryGetValue(key, out GameObject foundUI))
        {
            Debug.LogError($"Prefabs/{typeof(T)} 있습니다!! ");
            return;
        }
        // 이미 출력되지 않은 상태라서, UI 를 만들고 생성하는 부분임.
        var newUI = Instantiate(uiPrefab);
        dicUI.Add(key, newUI);
    }

    public void ShowMain()
    {
        // 리소스 폴더에서 uiPopup 프리팹을 불러옴.
        GameObject uiMainPrefab = Resources.Load<GameObject>("Prefabs/UIMain");
        if (uiMainPrefab == null)
        {
            Debug.LogError("Prefabs/UIPopup이 없습니다!! 확인해!!!");
            return;
        }

        // 실제 씬에 만들어진 uiPopup을 담아둡니다.
        var newUI = Instantiate(uiMainPrefab);
        uiMain = newUI.GetComponent<UIMain>();
    }

    /// <summary>
    /// Popup을 보여주는 메소드.
    /// </summary>
    public void ShowPopup(string message, System.Action callback = null)
    {
        // 리소스 폴더에서 uiPopup 프리팹을 불러옴.
        GameObject uiPopup = Resources.Load<GameObject>("Prefabs/UIPopup");
        if (uiPopup == null)
        {
            Debug.LogError("Prefabs/UIPopup이 없습니다!! 확인해!!!");
            return;
        }

        // 실제 씬에 만들어진 uiPopup을 담아둡니다.
        var newUI = Instantiate(uiPopup);
        UIPopup newUIPopup = newUI.GetComponent<UIPopup>();
        // 컴포넌트를 가져왔는데 컴포넌트가 존재하지 않는 경우.
        if (newUIPopup == null)
        {
            Debug.LogError("야!! UIPopup 오브젝트에 컴포넌트 붙여라!!!!!!");
            return;
        }

        newUIPopup.SetMessage(message);
        newUIPopup.SetCallback(callback);
    }



}
