using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using UnityEngine;

public class Ant : MonoBehaviour
{
    [SerializeField] private float moveSpeed;
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private GameObject carriedBlockVisual;
    [SerializeField] private MapManager mapManager;
    private AntColor color;
    [SerializeField] private float avoidanceRadius;
    [SerializeField] private float avoidanceStrength;

    public AntColor Color { get; private set; }

    private void Awake()
    {
        mapManager = FindObjectOfType<MapManager>();
    }
    public void Setup(AntColor newColor)
    {
        color = newColor;
        UpdateVisual();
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
    public void PlayTask(Vector3 start, List<Vector3> pathToCell, List<Vector3> pathToHole, BlockCell targetCell, System.Action onComplete)
    {
        StopAllCoroutines();
        transform.position = start;

        if (carriedBlockVisual != null) carriedBlockVisual.SetActive(false);

        StartCoroutine(TaskRoutine(pathToCell, pathToHole, targetCell, onComplete));
    }

    
    private IEnumerator TaskRoutine(List<Vector3> pathToCell, List<Vector3> pathToHole, BlockCell targetCell, System.Action onComplete)
    {
        if (targetCell == null)
        {
            onComplete?.Invoke();
            yield break;
        }


        if (pathToCell == null || pathToCell.Count == 0)
        {
            onComplete?.Invoke();
            yield break;
        }

        yield return StartCoroutine(MoveByWaypoints(pathToCell));

        targetCell.RemoveVisual();
        mapManager.ClearBlockCellNode(targetCell);

        if (carriedBlockVisual != null)
            carriedBlockVisual.SetActive(true);

        if (pathToHole != null && pathToHole.Count > 0)
        {
            yield return StartCoroutine(MoveByWaypoints(pathToHole));
        }

        if (carriedBlockVisual != null)
            carriedBlockVisual.SetActive(false);

        onComplete?.Invoke();
    }

    private IEnumerator MoveByWaypoints(List<Vector3> points)
    {
        if (points == null || points.Count == 0)
            yield break;

        for (int i = 0; i < points.Count; i++)
        {
            yield return StartCoroutine(MoveToPosition(transform.position, points[i]));
        }
    }

    private IEnumerator MoveToPosition(Vector3 start, Vector3 target)
    {
        if(moveSpeed <= 0f)
        {
            transform.position = target;
            yield break;
        }   
        
        float distance = Vector3.Distance(start, target);

        if (distance < 0.001f)
        {
            transform.position = target;
            yield break;
        }

        float duration = distance / moveSpeed;
        float elapsed = 0f;

        while(elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            transform.position = Vector3.Lerp(start, target, t);
            yield return null;
        } 
        transform.position = target;
    }
}
