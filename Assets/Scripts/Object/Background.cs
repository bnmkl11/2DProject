using UnityEngine;

public class Background : MonoBehaviour
{
    [SerializeField]
    private float _speed = 2f;

    private float _height;

    private void Start()
    {
        var spriteRendener =GetComponent<SpriteRenderer>();
        _height = spriteRendener.bounds.size.y;
        Debug.Log("Height °ª : " +  _height);
    }

    private void Update()
    {
        transform.position += (Vector3.down * _speed * Time.deltaTime);

        if (transform.position.y <= -_height)
        {
            transform.position += Vector3.up * _height * 2;
        }
    }

}
