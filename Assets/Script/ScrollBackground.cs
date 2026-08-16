using UnityEngine;

public class ScrollBackground : MonoBehaviour
{
    Material _mat;
    [SerializeField] float velocidade;
    Vector2 _offset;
    float _offsetX;

    void Awake()
    {
        _mat = GetComponent<SpriteRenderer>().material;
    }

    void Update()
    {
        _offsetX += velocidade * Time.deltaTime;
        _offset.x = _offsetX;
        _mat.mainTextureOffset = _offset;
    }
}