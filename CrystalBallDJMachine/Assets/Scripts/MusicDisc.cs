using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;

public class MusicDisc : MonoBehaviour
{
    SpriteRenderer sr;

    public float Border;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        var textBorder = sr.sprite.bounds.extents;
        Border = transform.position.x + textBorder.x;
    }
}
