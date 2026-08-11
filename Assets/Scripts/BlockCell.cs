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
        if (spriteRenderer == null)
        {
            return;
        }

        spriteRenderer.color =
            MapColorTokenUtility.GetDisplayColor(color);
    }
}