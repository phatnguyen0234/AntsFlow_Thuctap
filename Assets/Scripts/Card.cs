using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
public enum AntColor
{
    Red,
    White,
    Pink,
    Blue,
    Green,
    Yellow,
    Purple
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
        if (countText != null) countText.text = antCount.ToString();
        if(cardRenderer != null)
        {
            switch (color)
            {
                case AntColor.Red:
                    cardRenderer.color = UnityEngine.Color.red;
                    break;
                case AntColor.Blue:
                    cardRenderer.color = UnityEngine.Color.blue;
                    break;
                case AntColor.Green:
                    cardRenderer.color = UnityEngine.Color.green;
                    break;
                case AntColor.Yellow:
                    cardRenderer.color = UnityEngine.Color.yellow;
                    break;
                case AntColor.Purple:
                    cardRenderer.color = new UnityEngine.Color(0.5f, 0f, 0.5f);
                    break;
                case AntColor.White:
                    cardRenderer.color = UnityEngine.Color.white;
                    break;
                case AntColor.Pink:
                    cardRenderer.color = new UnityEngine.Color(1f, 0.75f, 0.8f);
                    break;
            }
        }
    }
}
