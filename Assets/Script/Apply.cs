using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Aply : MonoBehaviour
{
    public GameObject SavePop;
    public GameObject OptionPop;
    public void OnClickApply()
    {
        SavePop.SetActive(false);
        OptionPop.SetActive(false);
    }
}
