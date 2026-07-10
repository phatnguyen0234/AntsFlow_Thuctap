using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AntPool : MonoBehaviour
{
    [SerializeField] private Ant antPrefab;
    private Queue<Ant> antPool = new Queue<Ant>();
    private int poolSize = 10;

    void Start()
    {
        for (int i = 0; i < poolSize; i++)
        {
            Ant ant = Instantiate(antPrefab);
            ant.gameObject.SetActive(false);
            antPool.Enqueue(ant);
        }
    }

    public Ant GetAnt()
    {
        if (antPool.Count > 0)
        {
            Ant ant = antPool.Dequeue();
            ant.gameObject.SetActive(true);
            return ant;
        }
        else
        {
            Ant ant = Instantiate(antPrefab);
            return ant;
        }
    }


    public void ReturnAnt(Ant ant)
    {
        ant.gameObject.SetActive(false);
        antPool.Enqueue(ant);
    }

    public void ClearPool()
    {
        while (antPool.Count > 0)
        {
            Ant ant = antPool.Dequeue();
            Destroy(ant.gameObject);
        }
    }
}
