using System.ComponentModel;
using UnityEngine;

public class Singleton<T> : MonoBehaviour where T : MonoBehaviour
{
    private static T instance;

    private void Awake()
    {
        // 씬이 바뀌어도 파괴되지 않게끔 변경해주는 메소드.
        DontDestroyOnLoad(gameObject);
    }

    public static T Instance
    {
        get
        {
            if (instance == null)
            {
                instance = FindAnyObjectByType<T>();
                if (instance == null)
                {
                    var obj = new GameObject(typeof(T).Name);
                    instance = obj.AddComponent<T>();
                }
            }
            // 씬이 바뀌어도 파괴되지 않게끔 변경해주는 메소드.
            DontDestroyOnLoad(instance.gameObject);
            return instance;
        }
    }
}
