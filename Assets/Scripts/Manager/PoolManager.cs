using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;
using System.Linq;

public class PoolManager : Singleton<PoolManager>
{
    // Key : 프리팹 경로, Vqlue: 지금 풀에 있는 오브젝트들을 담아놓은 풀리스트.
    // 빌려주면, 풀리스트에서 빼고, 반납하면 풀리스트에 집어넣을겁니다.
    Dictionary<string, List<GameObject>> _pool = new();

    // 요 풀은 불릿 전용 풀 리스트입니다. 안좋은 예시. 쓰지말기
    //private List<GameObject> _listBullet = new();
    //private List<GameObject> _listEnemy = new();
    //private List<GameObject> _listEnemyBullet = new();
    //private List<GameObject> _listEffect = new();
    //private List<GameObject> _listBoss = new();

    public void AllDespawn(string path)
    {
        // TODO :: 12.29 과제.
        // 현재 활성화된 오브젝트들을 전부 다 풀리스트에 집어넣는 기능.
    }

    // 빌려주는 기능을 가진 스폰만들기!
    public GameObject Spawn(
        string path, // ex) EnemyBullet
        Vector3 position = default(Vector3),
        Quaternion rotaiton = default(Quaternion))
    {
        // 만약 처음 쓰는 종류면 빈 리스트 먼저 만들고 _pool에 집어넣기.
        if (_pool.ContainsKey(path) == false)
        {
            _pool.Add(path, new List<GameObject>());
        }

        // 새롭게 풀리스트 가져왔음.
        List<GameObject> objects = _pool[path];
        // 스폰되서 활성화된 오브젝트 결과임.
        GameObject resultObject;

        // 플리스트에 오브젝트를 체크해줍니다.
        if (objects.Count > 0)
        {
            // 풀 리스트의 맨 마지막에 있는 오브젝트를 가져온다.
            resultObject = objects.LastOrDefault();
            // 맨마지막에 있는 인덱스를 적음으로써 리스트에 오브젝트를 삭제해줍니다.
            objects.RemoveAt(objects.Count - 1);
        }
        else
        {
            // 풀리스트에 오브젝트가 없는 경우.
            // 풀리스트에 오브젝트를 하나 만들고 채워넣는다.
            resultObject = Create(path);
        }

        if (resultObject == null)
            return null;

        // 위치 잡고, 회전값 잡고, 활성화하고.
        resultObject.transform.position = position;
        resultObject.transform.rotation = rotaiton;
        resultObject.SetActive(true);

        var poolable = resultObject.GetComponent<IPoolable>();
        if (poolable == null)
        {
            Debug.LogError($"{path} 이 오브젝트는 IPooalbe 을 상속받지 못했습니다. 상속(= 구현)해주세요.");
            return null;
        }

        // 마지막에 OnSpawn를 실행 함으로써! 초기화를 진행해줍니다!!!
        poolable.OnSpawn();

        return resultObject;
    }

    // 반납을 해서 풀리스트에 다시 집어넣는 메소드.
    // 반납을 할 오브젝트는 매개변수를 통해 전달받는다.
    public void Despawn(GameObject obj)
    {
        if (obj == null)
        {
            Debug.LogError("반납할려는 오브젝트가 null이다!! 이상해!");
            return;
        }

        // 딕셔너리 풀에 반납하는데 키값이 존재하지 않는 경우.
        if (_pool.ContainsKey(obj.name) == false)
        {
            Destroy(obj);
            return;
        }

        // 풀 딕셔너리에 키값이 있다라는 걸 알게됬죠.
        var poolList = _pool[obj.name];

        // 이미 풀리스트에 들어가 있는 경우. 중복체크.
        if (poolList.Contains(obj))
            return;

        var poolable = obj.GetComponent<IPoolable>();
        if (poolable == null)
            return;

        poolable.OnDespawn();
        obj.SetActive(false);

        poolList.Add(obj);
    }

    // 오브젝트를 새로 생성하는 메소드.
    // 그리고 오브젝트가 풀리스트에 비어있으면 오브젝트를 만들어준다.
    private GameObject Create(string path)
    {
        // path -> Prefabs/EnemyBullet

        GameObject prefab = Resources.Load<GameObject>(path);
        if (prefab == null)
        {
            Debug.LogError($"{path} 프리팹이 없다!! 경로를 확인해라!!");
            return null;
        }

        if (prefab.GetComponent<IPoolable>() == null)
        {
            Debug.LogError($"{path} 프리팹에는 IPoolable 컴포넌트가 없다.");
            return null;
        }

        // 예외처리가 다 된 경우.
        var newObj = Instantiate(prefab, transform);
        // PoolManager
        //  ㄴ newObj
        //  ㄴ newObj

        // path를 통해서  풀리스트의 키값을 쉽게 찾기 위해서!! 이름을 셋팅해줍니다!!
        newObj.name = path;
        return newObj;
    }
}


