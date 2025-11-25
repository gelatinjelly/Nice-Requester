using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Fungus;
using System;
using static TMPro.SpriteAssetUtilities.TexturePacker_JsonArray;

public class MasterMove : MonoBehaviour
{

    public Flowchart fl;
    public GameObject obj, obj_x, obj_y;
    public float speed;
    private int isMvEnd = 0;


    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        // Debug.Log(fl.GetBooleanVariable("Is_End"));
        if (fl.GetBooleanVariable("Is_End"))
        {
            DataController.Instance.gameData.CharacterUnlock = fl.GetIntegerVariable("CharacterUnlock");
            DataController.Instance.SaveGameData();
            if (isMvEnd == 0)
            {
                obj.transform.position = Vector3.MoveTowards(obj.transform.position, obj_x.transform.position, speed + 0.015f);
                if (obj.transform.position.x == obj_x.transform.position.x)
                    isMvEnd = 1;
            }
            if(isMvEnd == 1)
            {
                obj.transform.position = Vector3.MoveTowards(obj.transform.position, obj_y.transform.position, speed);
            }
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.name == "Door_col")
        {
            obj.transform.localPosition = new Vector3(72f, 95f, 0f);
            isMvEnd = 3;
            obj.transform.localScale = new Vector3(3f, 2.5f, 1); // 0.9 0.8 1 -> 3 2.5 1
        }
            
        
    }
}