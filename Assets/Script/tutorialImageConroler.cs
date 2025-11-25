using Fungus;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class tutorialImageConroler : MonoBehaviour
{
    public Flowchart F1;
    public GameObject bookPanel, questUi, form, rank, level, reward, gildMaster, dquest, dewarfe, ealf, equest, tangker, tquest;
    // Start is called before the first frame update
    void Start()
    {
        DataController.Instance.LoadGameData();
        F1.SetIntegerVariable("CharacterUnlock", DataController.Instance.gameData.CharacterUnlock);
        if(DataController.Instance.gameData.CharacterUnlock == 8)
        {
            gildMaster.SetActive(false);
            dewarfe.SetActive(true);
        }

        if (F1.GetIntegerVariable("CharacterUnlock") == 9) dquest.SetActive(true);

        if (DataController.Instance.gameData.CharacterUnlock == 10)
        {
            gildMaster.SetActive(false);
            ealf.SetActive(true);
        }

        if (F1.GetIntegerVariable("CharacterUnlock") == 11) equest.SetActive(true);

        if (DataController.Instance.gameData.CharacterUnlock == 12)
        {
            gildMaster.SetActive(false);
            tangker.SetActive(true);
        }

        if (F1.GetIntegerVariable("CharacterUnlock") == 13) tquest.SetActive(true);
    }

    // Update is called once per frame
    void Update()
    {
        if (F1.GetBooleanVariable("sayBook")) bookPanel.SetActive(true);
        else bookPanel.SetActive(false);

        if (F1.GetBooleanVariable("sayQuests")) questUi.SetActive(true);
        else questUi.SetActive(false);

        if (F1.GetBooleanVariable("sayForm")) form.SetActive(true);
        else form.SetActive(false);

        if (F1.GetBooleanVariable("sayLevel")) level.SetActive(true);
        else level.SetActive(false);

        if (F1.GetBooleanVariable("sayReward")) reward.SetActive(true);
        else reward.SetActive(false);

        if (F1.GetBooleanVariable("sayRank")) rank.SetActive(true);
        else rank.SetActive(false);

        if (F1.GetIntegerVariable("CharacterUnlock") != DataController.Instance.gameData.CharacterUnlock)
        {
            DataController.Instance.gameData.CharacterUnlock = F1.GetIntegerVariable("CharacterUnlock");
            DataController.Instance.SaveGameData();
            if (F1.GetIntegerVariable("CharacterUnlock") == 8 || DataController.Instance.gameData.CharacterUnlock >= 9)
            {
                gildMaster.SetActive(false);
                dewarfe.SetActive(true);
            }

            if (F1.GetIntegerVariable("CharacterUnlock") == 9) dquest.SetActive(true);
 
            if (F1.GetIntegerVariable("CharacterUnlock") == 10)
            {
                dewarfe.SetActive(false);
                ealf.SetActive(true);
            }

            if (F1.GetIntegerVariable("CharacterUnlock") == 11) equest.SetActive(true);

            if (F1.GetIntegerVariable("CharacterUnlock") == 12)
            {
                ealf.SetActive(false);
                tangker.SetActive(true);
            }

            if (F1.GetIntegerVariable("CharacterUnlock") == 13) tquest.SetActive(true);
            if (F1.GetIntegerVariable("CharacterUnlock") == 14)
            {
                tangker.SetActive(false);

            }
        }

    }
}
