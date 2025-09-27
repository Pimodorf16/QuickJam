using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Blocks : MonoBehaviour
{
    public enum DestroyInput { Input1, Input2 }

    public DestroyInput destroyInput;

    public GameObject block;

    private void Awake()
    {
        block = GetComponent<GameObject>();

        int rng = Random.Range(0,2);

        if(rng == 0)
        {
            destroyInput = DestroyInput.Input1;
        }
        else
        {
            destroyInput = DestroyInput.Input2;
        }
    }

    public void DestroyBlock()
    {
        GameObject.Destroy(block);
    }

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
