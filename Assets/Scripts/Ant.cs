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
        if (spriteRenderer == null) return;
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
    public void PlayTask(Vector3 start, List<Vector3> pathToCell, List<Vector3> pathToHole, BlockCell targetCell, System.Action onComplete)
    {
        StopAllCoroutines();
        transform.position = start;

        if (carriedBlockVisual != null)
            carriedBlockVisual.SetActive(false);

        StartCoroutine(TaskRoutine(pathToCell, pathToHole, targetCell, onComplete));
    }

    private Vector3 GetAvoidanceDirection()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, avoidanceRadius);
        Vector3 avoidance = Vector3.zero;

        foreach (Collider2D hit in hits)
        {
            if (hit == null) continue;

            Ant otherAnt = hit.GetComponent<Ant>();
            if (otherAnt == null) continue;
            if (otherAnt == this) continue;

            Vector3 away = transform.position - otherAnt.transform.position;
            float distance = away.magnitude;

            if (distance <= 0.001f) continue;

            avoidance += away.normalized / distance;
        }

        return avoidance.normalized;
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
        if (moveSpeed <= 0f)
        {
            transform.position = target;
            yield break;
        }

        while (Vector3.Distance(transform.position, target) > 0.05f)
        {
            Vector3 moveDir = (target - transform.position).normalized;
            Vector3 avoidDir = GetAvoidanceDirection();

            Vector3 finalDir = moveDir + avoidDir * avoidanceStrength;

            if (finalDir.sqrMagnitude <= 0.001f)
            {
                finalDir = moveDir;
            }

            finalDir.Normalize();

            transform.position += finalDir * moveSpeed * Time.deltaTime;

            yield return null;
        }

        transform.position = target;
    }
}
