using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterUnlock : MonoBehaviour
{
    public GameObject Lock, Unlock;
    public int isUnlock;
    void Start()
    {
        DataController.Instance.LoadGameData();
        if (isUnlock <= DataController.Instance.gameData.CharacterUnlock)
        {
            Lock.SetActive(false);
            Unlock.SetActive(true);
        }
    }
}
