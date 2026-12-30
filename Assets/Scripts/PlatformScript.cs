using UnityEngine;

public class PlatformScript : MonoBehaviour
{
    [SerializeField]
    private SpriteRenderer _spriteRenderer;

    [SerializeField]
    private float _fadeTime = 0.1f;
    [SerializeField]
    private Color _ColorSet = Color.black;

    [SerializeField]
    private BoxCollider2D _BoxCollider2D;
    private float _darkness;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _spriteRenderer.color = Color.white;
    }

    // Update is called once per frame
    void Update()
    {
        _darkness = Mathf.Max(0f,_darkness- Time.deltaTime / _fadeTime);
        _spriteRenderer.color = Color.Lerp(Color.white, _ColorSet, _darkness);

        if (_darkness < 0.3f)
        {
            _BoxCollider2D.isTrigger = true;
        }
        else
            _BoxCollider2D.isTrigger = false;
    }

    public void paint()
    {
        _darkness = 1f;
    }
}
