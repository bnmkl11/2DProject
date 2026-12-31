using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;

public class PoolManager : Singleton<PoolManager>
{
    // Key : 프리팹 경로, Vqlue: 지금 풀에 있는 오브젝트들을 담아놓은 풀리스트.
    // 빌려주면, 풀리스트에서 빼고, 반납하면 풀리스트에 집어넣을겁니다.
    // 도서관 : 책장.
    Dictionary<string, List<GameObject>> _pool = new();

    // (책장에 있는 책의 리스트.) -> (손님들이 대여해간 책의 리스트.)
    // _pool -> _active.

    // 책을 대여해간 사람들의 풀을 또 적을거에요.
    // 풀에서 꺼내서 활성화된 오브젝트들을 관리하는 풀을 또 따로 하나 만든다.
    Dictionary<string, List<GameObject>> _active = new();

    // AllDespawn 
    // 구현방법 : _pool에서 오브젝트들을 꺼내온다. -> _active에 집어넣는다.
    // Spawn() -> _pool에서 오브젝트를 꺼내오는 메소드.
    // _active 요 오브젝트들을 하나씩 전부 돌며 _pool에 전부다 집어넣을겁니다.

    public void AllDespawn(string path)
    {
        // TODO :: 12.29 과제.
        // 현재 활성화된 오브젝트들을 전부 다 풀리스트에 집어넣는 기능.

        // 활성화된 풀에서 path 키값을 가진 풀을 가져오지 못한 경우.
        if (_active.TryGetValue(path, out var list) == false)
            return;

        // 리스트. -> 배열형식.
        // i = 0
        // 인덱스 =   0     1   2   3  4 
        //           null   5   7   8  9

        // 인덱스 =   0   1   2   3 
        //            5   7   8   9

        // i = 1    0  1  2  3 
        //          5  7  8  9

        // 앞에서 부터 돌면 위험함.
        // 뒤에 있던 것이 앞으로 한칸씩 땡겨지게 되면서 i 의 연산이 꼬이게 됩니다.
        // 활성화된 오브젝트의 리스트.
        for (int i = list.Count - 1; i >= 0; i--)
        {
            GameObject go = list[i];
            if (go == null)
            {
                list.RemoveAt(i);
                continue;
            }

            Despawn(go);
        }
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

        // 오브젝트를 풀에서 꺼내왔고, 이제 여기에서 활성화된 오브젝트를 _active 풀에 집어넣습니다.
        if (_active.ContainsKey(path) == false)
        {
            _active.Add(path, new List<GameObject>());
        }

        // 활성화 풀에 활성화된 오브젝트를 집어넣어준다.
        List<GameObject> activeList = _active[path];
        activeList.Add(resultObject);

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

        // 활성화된 오브젝트를 비활성화된 풀에다가 집어넣기 때문에.
        // 활성화된 풀에서 꺼내야 합니다.
        // 도서관 비유하자면 대여한 손님 리스트에서 반납을 했으므로 대여 리스트에서 빼야만 합니다.
        if (_active.TryGetValue(obj.name, out var list))
        {
            // 활성화된 오브젝트들을 담는 풀 리스트.
            list.Remove(obj);
        }

        // 풀매니저의 자식으로 다시 오브젝트를 되돌림.
        // PoolManager
        //  ㄴ obj
        obj.transform.SetParent(transform);

        // 비활성된 (= 책장) 풀에 다시 집어넣습니다.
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


