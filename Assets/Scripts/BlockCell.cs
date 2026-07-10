using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BlockCell : MonoBehaviour
{
    [SerializeField] private AntColor color;
    private bool isAvailable = true;
    private bool isReserved = false;
    private bool isTaken = false;
    [SerializeField] private SpriteRenderer spriteRenderer;

    public AntColor Color => color;
    public bool IsTaken => isTaken;

    // Start is called before the first frame update
    private void Start()
    {
        UpdateVisual();
    }
    public void Setup(AntColor newColor)
    {
        this.color = newColor;
        UpdateVisual();
    }   

    public bool CanBeTakenByColor(AntColor cardColor)
    {
        if (cardColor != color || !isAvailable || isReserved || isTaken) return false;
        return true;
    }

    public void Reserve()
    {
        isReserved = true;
    }

    public void Unreserve()
    {
        isReserved = false;
    }

    public void RemoveVisual()
    {
        isTaken = true;
        isReserved = false;

        if (spriteRenderer != null) spriteRenderer.enabled = false;
    }

    public void SetAvailable(bool value)
    {
        isAvailable = value;
    }

    public void UpdateVisual()
    {
        if(spriteRenderer == null) return;
        switch (color)
        {
            case AntColor.Red:
                spriteRenderer.color = UnityEngine.Color.red;
                break;
            case AntColor.Blue:
                spriteRenderer.color = UnityEngine.Color.blue;
                break;
            case AntColor.Green:
                spriteRenderer.color = UnityEngine.Color.green;
                break;
            case AntColor.Yellow:
                spriteRenderer.color = UnityEngine.Color.yellow;
                break;
            case AntColor.Purple:
                spriteRenderer.color = new UnityEngine.Color(0.5f, 0f, 0.5f);
                break;
            case AntColor.White:
                spriteRenderer.color = UnityEngine.Color.white;
                break;

            case AntColor.Pink:
                spriteRenderer.color = new UnityEngine.Color(1f, 0.75f, 0.8f);
                break;
        }
    }
}