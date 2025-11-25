using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Pasue : MonoBehaviour
{
    public GameObject obj;
    // Update is called once per frame
    public void Menu() 
    {
        Time.timeScale = 0f;
        obj.SetActive(true);
        DataController.Instance.gameData.speed = 0;
    } 
    public void OnClickContinue()
    {
        Time.timeScale = 1f;
        obj.SetActive(false);
        DataController.Instance.gameData.speed = 0.05f;
    }
}
