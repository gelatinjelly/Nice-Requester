using Fungus;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class choice : MonoBehaviour
{
    public GameObject FchatObj, dq, eq, tq;
    public Flowchart Fchat;
    // Start is called before the first frame update
    void Start()
    {

    }
    public void OnClickDgood()
    {
        Fchat.SetStringVariable("Dchoice", "good");
        DataController.Instance.gameData.Dchoice = "good";
        DataController.Instance.SaveGameData();
        dq.SetActive(false);
        FchatObj.SetActive(true);
    }
    public void OnClickDbad()
    {
        Fchat.SetStringVariable("Dchoice", "bad");
        DataController.Instance.gameData.Dchoice = "bad";
        DataController.Instance.SaveGameData();
        dq.SetActive(false);
        FchatObj.SetActive(true);
    }
    public void OnClickDprefect()
    {
        Fchat.SetStringVariable("Dchoice", "prefect");
        DataController.Instance.gameData.Dchoice = "prefect";
        DataController.Instance.SaveGameData();
        dq.SetActive(false);
        FchatObj.SetActive(true);
    }
    public void OnClickEgood()
    {
        Fchat.SetStringVariable("Echoice", "good");
        DataController.Instance.gameData.Echoice = "good";
        DataController.Instance.SaveGameData();
        eq.SetActive(false);
        FchatObj.SetActive(true);
    }
    public void OnClickEbad()
    {
        Fchat.SetStringVariable("Echoice", "bad");
        DataController.Instance.gameData.Echoice = "bad";
        DataController.Instance.SaveGameData();
        eq.SetActive(false);
        FchatObj.SetActive(true);
    }
    public void OnClickEprefect()
    {
        Fchat.SetStringVariable("Echoice", "prefect");
        DataController.Instance.gameData.Echoice = "prefect";
        DataController.Instance.SaveGameData();
        eq.SetActive(false);
        FchatObj.SetActive(true);
    }
    public void OnClickTgood()
    {
        Fchat.SetStringVariable("Tchoice", "good");
        DataController.Instance.gameData.Tchoice = "good";
        DataController.Instance.SaveGameData();
        tq.SetActive(false);
        FchatObj.SetActive(true);
    }
    public void OnClickTbad()
    {
        Fchat.SetStringVariable("Tchoice", "bad");
        DataController.Instance.gameData.Tchoice = "bad";
        DataController.Instance.SaveGameData();
        tq.SetActive(false);
        FchatObj.SetActive(true);
    }
    public void OnClickTprefect()
    {
        Fchat.SetStringVariable("Tchoice", "prefect");
        DataController.Instance.gameData.Tchoice = "prefect";
        DataController.Instance.SaveGameData();
        tq.SetActive(false);
        FchatObj.SetActive(true);
    }
}
