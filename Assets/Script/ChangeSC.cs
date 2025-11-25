using System;
using System.Collections;
using System.Threading;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.IO;
using Fungus;
using Unity.VisualScripting;

public class ChangeScene : MonoBehaviour
{
    public GameObject popup;

    public string transferMapName;
    //    Action onClickNewgame;
    public void OnClickChangeSC()
    {
       if (popup == null)
            SceneManager.LoadScene(transferMapName);

        if (this.gameObject.name == "Start" && DataController.Instance.gameData.CharacterUnlock == 0)
        {
            DataController.Instance.gameData.CharacterUnlock = 1;
            DataController.Instance.SaveGameData();
            SceneManager.LoadScene(transferMapName);
        }
        else if(this.gameObject.name == "Load" && 
            DataController.Instance.gameData.CharacterUnlock > 0 && 
            DataController.Instance.gameData.CharacterUnlock < 8)
        {
            SceneManager.LoadScene(transferMapName);
        }
        else if (this.gameObject.name == "Load" && 
            DataController.Instance.gameData.CharacterUnlock > 7 &&
            DataController.Instance.gameData.CharacterUnlock < 14)
        {
            SceneManager.LoadScene("Gild");
        }
        else if (this.gameObject.name == "Load" && DataController.Instance.gameData.CharacterUnlock == 14)
        {
            popup.SetActive(true);
        }
    }

    public void OnClickTitle()
    {
        SceneManager.LoadScene("Title");
    }

    public void OnClickYes()
    {
        popup.SetActive(false);
    }
}