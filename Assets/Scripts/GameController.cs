using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameController : MonoBehaviour
{
    [SerializeField] private QueueManager queueManager;
    [SerializeField] private WaitingSlot waitingSlot;
    public static GameController Instance;
    [SerializeField] private MapManager mapManager;
    [SerializeField] private Ant antPrefab;
    [SerializeField] private Transform holeTarget;
    [SerializeField] private AntPool antPool;
    private bool isGameEnded = false;
    private bool isCheckingGameState = false;
    private int activeAntCountGlobal;
    [SerializeField] private GameObject winPanel;
    [SerializeField] private GameObject losePanel;
    [SerializeField] private LevelBuilder levelBuilder;
    // Start is called before the first frame update

    private void Awake()
    {
        Instance = this;
        if(winPanel != null) winPanel.SetActive(false);
        if(losePanel != null) losePanel.SetActive(false);
    }

    private void ResetGameStateForLevelTransition()
    {
        isGameEnded = false;
        isCheckingGameState = false;
        activeAntCountGlobal = 0;

        if (winPanel != null)
        {
            winPanel.SetActive(false);
        }

        if (losePanel != null)
        {
            losePanel.SetActive(false);
        }

        if (waitingSlot != null)
        {
            waitingSlot.ClearAllCards();
        }

        if (antPool != null)
        {
            antPool.ClearPool();
        }
    }

    public void RestartLevel()
    {
        if (levelBuilder == null)
        {
            Debug.LogWarning("GameController: levelBuilder is null.");
            return;
        }

        ResetGameStateForLevelTransition();
        levelBuilder.RestartCurrentLevel();
    }

    public void LoadNextLevel()
    {
        if (levelBuilder == null)
        {
            Debug.LogWarning("GameController: levelBuilder is null.");
            return;
        }

        ResetGameStateForLevelTransition();
        levelBuilder.LoadNextLevel();
    }

    private void RequestCheckGameState()
    {
        if (isGameEnded) return;
        if (isCheckingGameState) return;

        StartCoroutine(CheckGameStateNextFrame());
    }

    private IEnumerator CheckGameStateNextFrame()
    {
        isCheckingGameState = true;

        yield return null;

        isCheckingGameState = false;

        CheckGameState();
    }

    private void CheckGameState()
    {
        if (isGameEnded) return;

        if (IsWin())
        {
            HandleWin();
            return;
        }

        if (IsLose())
        {
            HandleLose();
        }
    }

    private void HandleWin()
    {
        isGameEnded = true;
        Debug.Log("WIN");

        if(winPanel != null) winPanel.SetActive(true);
    }

    private void HandleLose()
    {
        isGameEnded = true;
        Debug.Log("LOSE");

        if(losePanel != null) losePanel.SetActive(true);
    }

    private bool IsWin()
    {
        if (mapManager.HasAnyBlockCell())
            return false;

        if (activeAntCountGlobal > 0)
            return false;

        return true;
    }

    private bool IsLose()
    {
        if (!mapManager.HasAnyBlockCell())
            return false;

        if (activeAntCountGlobal > 0)
            return false;

        List<Card> waitingCards = waitingSlot.GetCards();

        for (int i = 0; i < waitingCards.Count; i++)
        {
            Card card = waitingCards[i];
            if (card == null) continue;
            if (!card.HasAnt()) continue;

            if (mapManager.HasAnyCellForColor(card.Color))
            {
                return false;
            }
        }

        if (waitingSlot.HasFreeSlot())
        {
            return false;
        }

        return true;
    }
    public void OnCardClicked(Card card)
    {
        if (card == null) return;

        if (!queueManager.CanTakeCard(card)) return;

        if (!waitingSlot.HasFreeSlot()) return;

        queueManager.TryTakeCard(card);
        waitingSlot.AddCard(card);
        StartCoroutine(StartCardRoutine(card));
    }

    public IEnumerator StartCardRoutine(Card card)
    {
        if (card == null) yield break;
        int activeAntCount = 0;
        while (card != null && card.HasAnt())
        {
            List<BlockCell> targetCells = mapManager.ReserveCellsForSwarm(
                card.Color,
                card.transform.position,
                card.AntCount
            );

            if (targetCells == null || targetCells.Count == 0)
            {
                RequestCheckGameState();
                break;
            }

          //  int activeAntCount = 0;
            Vector2 baseSpawnPos = (Vector2)card.transform.position + new Vector2(0f, 1f);

            for (int i = 0; i < targetCells.Count; i++)
            {
                BlockCell targetCell = targetCells[i];
                if (targetCell == null) continue;

                if (i > 0)
                {
                    yield return new WaitForSeconds(0.2f);
                }

                List<GridNode> pathToCell = mapManager.FindPath(baseSpawnPos, targetCell.transform.position);
                if (pathToCell == null || pathToCell.Count == 0)
                {
                    Debug.Log("No path found to target cell: " + targetCell.name);
                    targetCell.Unreserve();
                    continue;
                }

                List<Vector3> worldPathToCell = mapManager.ConvertPathToWorldPositions(pathToCell);

                List<GridNode> pathToHole = mapManager.FindPath(targetCell.transform.position, holeTarget.position);
                if (pathToHole == null || pathToHole.Count == 0)
                {
                    continue;
                }

                List<Vector3> worldPathToHole = mapManager.ConvertPathToWorldPositions(pathToHole);

                Ant ant = antPool.GetAnt();
                Ant currentAnt = ant;
                BlockCell currentTargetCell = targetCell;

                currentAnt.transform.position = baseSpawnPos;
                currentAnt.Setup(card.Color);


                card.DecreaseAnt();

                if (!card.HasAnt() && waitingSlot.ContainsCard(card))
                {
                    waitingSlot.ReleaseCard(card);
                    RequestCheckGameState();
                }
                activeAntCount++;
                activeAntCountGlobal++;

                currentAnt.PlayTask(baseSpawnPos, worldPathToCell, worldPathToHole, currentTargetCell, () =>
                {
                    activeAntCount--;
                    activeAntCountGlobal--;
                    antPool.ReturnAnt(currentAnt);
                    RequestCheckGameState();
                    //   activeAntCount--;
                });
            }

            yield return null;
        }
    }
}
