using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
public enum AntColor
{
    Red = 0,
    White = 1,
    Pink = 2,
    Blue = 3,
    Green = 4,
    Yellow = 5,
    Purple = 6,

    Cyan = 7,
    DarkBlue = 8,
    Orange = 9,
    Brown = 10,
    Gray = 11,
    Black = 12,
    Beige = 13
}
public class Card : MonoBehaviour
{
    [SerializeField] private SpriteRenderer cardRenderer;
    [SerializeField] private TextMeshPro countText;
    private AntColor color;
    private int antCount;
    private Transform spawnPoint;
    private bool isInteractable;

    public AntColor Color => color;
    public int AntCount => antCount;
    public Transform SpawnPoint => spawnPoint;

    public void Setup(AntColor newColor, int newAntCount){
        this.color = newColor;
        this.antCount = newAntCount;
        UpdateVisual();
    }
    
    public void SetInteractable(bool value)
    {
          this.isInteractable = value;
    }
    
    public bool HasAnt()
    {
        return this.antCount > 0;
    }

    public void DecreaseAnt()
    {
         if(antCount > 0) this.antCount--;
        UpdateVisual();
    }

    private void OnMouseDown()
    {
        if (this.isInteractable) GameController.Instance.OnCardClicked(this);
    }

    public void UpdateVisual()
    {
        if (countText != null)
        {
            countText.text = antCount.ToString();
        }

        if (cardRenderer != null)
        {
            cardRenderer.color =
                MapColorTokenUtility.GetDisplayColor(color);
        }
    }
}
