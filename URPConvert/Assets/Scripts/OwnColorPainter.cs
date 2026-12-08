using UnityEngine;

public class OwnColorPainter : MonoBehaviour
{
    private Renderer _renderer;

    private void Awake()
    {
        _renderer = GetComponent<Renderer>();
    }

    private void Start()
    {
        PaintRed();
    }

    private void PaintRed()
    {
        // URP Lit은 _Color로 색을 그리지 않는다
        // _renderer.material.SetColor("_Color", Color.red);
        _renderer.material.color = Color.red;


        Debug.Log("OwnColorPainter: 이 오브젝트만 바꿨습니다.");
    }



}
