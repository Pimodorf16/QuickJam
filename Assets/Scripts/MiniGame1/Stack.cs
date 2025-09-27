using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Stack : MonoBehaviour
{
    public List<GameObject> blockStack = new List<GameObject>();

    public GameObject blockPrefab;

    private void Update()
    {
        
    }

    public void AddBlock()
    {
        GameObject newBlock = Instantiate(blockPrefab);
        Enqueue(newBlock);
    }

    public void RemoveBlock()
    {
        GameObject block = Dequeue();
        block.GetComponent<Blocks>().DestroyBlock();
    }

    public void Enqueue(GameObject block)
    {
        blockStack.Add(block);
    }

    public GameObject Dequeue()
    {
        if(blockStack.Count == 0)
        {
            return null;
        }

        GameObject block = blockStack[0];

        blockStack.RemoveAt(0);

        return block;
    }
}
