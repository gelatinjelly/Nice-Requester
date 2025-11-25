using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DondistoridOBJ : MonoBehaviour
{
    public GameObject Object;
    // Start is called before the first frame update
    void Start()
    {
        DontDestroyOnLoad(this);
    }
}
