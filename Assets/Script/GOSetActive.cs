using Fungus;
using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class Active : MonoBehaviour
{
    public GameObject start, story, FdOut, FdOut2, gotoRoom, BKSC, F_img, badcol, tuto, ftuto, F_img2, F_img3;
    public  Flowchart fRain, fStart, fStory, fNextDay, fTuto;
    private GameObject Target1;
    private GameObject Target2;
    private int cnt = 0;
    private bool isSaying = false;

    // Start is called before the first frame update
    void Start()
    {
        DataController.Instance.LoadGameData();
        fRain.SetIntegerVariable("CharacterUnlock", DataController.Instance.gameData.CharacterUnlock);

        // Player 태그를 가진 유닛 값을 저장
        Target1 = GameObject.FindGameObjectWithTag("Player");

        // GildMS 태그를 가진 유닛 값을 저장
        Target2 = GameObject.FindGameObjectWithTag("GildMS");
        
        if (fRain.GetIntegerVariable("CharacterUnlock") == 2)
        {
            start.SetActive(true);
        }

        if (fRain.GetIntegerVariable("CharacterUnlock") == 3)
        {
            FdOut.SetActive(true);
            Target2.transform.localPosition = new Vector3(72f, 95f, 0f); // 길드장 좌표 이동
            Target2.transform.localScale = new Vector3(3f, 2.5f, 1); // 길드장 크기 조정
            Target1.transform.localPosition = new Vector3(72f, 85f, 0f); // 플레이어 좌표 이동
            Target1.transform.localScale = new Vector3(3f, 2.5f, 1); // 플레이어 크기 조정
            F_img.SetActive(false);
            story.SetActive(true);
            start.SetActive(false);
        }

        if(fRain.GetIntegerVariable("CharacterUnlock") == 4 || fRain.GetIntegerVariable("CharacterUnlock") == 5)
        {
            Target2.transform.localPosition = new Vector3(72f, 95f, 0f); // 길드장 좌표 이동
            Target2.transform.localScale = new Vector3(3f, 2.5f, 1); // 길드장 크기 조정
            Target1.transform.localPosition = new Vector3(72f, 85f, 0f); // 플레이어 좌표 이동
            Target1.transform.localScale = new Vector3(3f, 2.5f, 1); // 플레이어 크기 조정
            F_img.SetActive(false);
            story.SetActive(true);
        }

        if (fRain.GetIntegerVariable("CharacterUnlock") == 6)
        {
            Target2.transform.localPosition = new Vector3(72f, 95f, 0f); // 길드장 좌표 이동
            Target2.transform.localScale = new Vector3(3f, 2.5f, 1); // 길드장 크기 조정
        }

        if (fRain.GetIntegerVariable("CharacterUnlock") == 7)
        {
            ftuto.SetActive(true);
            Target2.transform.localPosition = new Vector3(72f, 95f, 0f); // 길드장 좌표 이동
            Target2.transform.localScale = new Vector3(3f, 2.5f, 1); // 길드장 크기 조정
            Target1.transform.localPosition = new Vector3(72f, 85f, 0f); // 플레이어 좌표 이동
            Target1.transform.localScale = new Vector3(3f, 2.5f, 1); // 플레이어 크기 조정
        }
    }

    // Update is called once per frame
    void Update()
    {
        if(fRain.GetBooleanVariable("IsSay") == true && !isSaying)
        {
            DataController.Instance.gameData.speed = 0;
            isSaying = true;
        }

        if(fRain.GetBooleanVariable("IsSay") == false && isSaying)
        {
            DataController.Instance.gameData.speed = 0.1f;
            isSaying = false;
        }

        // 길드장과의 대화가 끝나면  길즈장 이미지 비활성화
        if (fStory.GetBooleanVariable("TalkEnd"))
        {
            Target2.SetActive(false);
            DataController.Instance.gameData.CharacterUnlock = fRain.GetIntegerVariable("CharacterUnlock");
            DataController.Instance.SaveGameData();
        } 
            //Target2.transform.localPosition = new Vector3(10f, 9f, 0f);


        // 다음날로 넘어가는 화면 전환
        if (fNextDay.GetBooleanVariable("IsND"))
        {
            BKSC.SetActive(true);
        }

        // 검은화면 비활성화
        if (fNextDay.GetBooleanVariable("IsND").Equals(false)) BKSC.SetActive(false);

        if(fRain.GetIntegerVariable("CharacterUnlock") != DataController.Instance.gameData.CharacterUnlock)
        {
            DataController.Instance.gameData.CharacterUnlock = fRain.GetIntegerVariable("CharacterUnlock");
            DataController.Instance.SaveGameData();
        }

        if (fTuto.GetBooleanVariable("move")) SceneManager.LoadScene("Gild");

        if(fRain.GetIntegerVariable("CharacterUnlock") == 6)
        {
            Target2.SetActive(true);
            tuto.SetActive(true);
        }
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        /*if (Input.GetKeyDown(KeyCode.F)&&collision.gameObject.tag == "Player")
        {
            GmObj.SetActive(true);
        }*/

        // 길드에서 길드장과의 대화
        if (collision.gameObject.name == "talk_ch" && SceneManager.GetActiveScene().name == "Tutorial" && Input.GetKeyDown(KeyCode.F))
        {
            // F이미지 비활성화 후 대화창 활성화
            F_img.SetActive(false);
            collision.gameObject.SetActive(false);
            story.SetActive(true);

        }

        // 방으로 이동시 페이드 이펙트 및 좌표 이동
        if (collision.gameObject.name == "goto_room" && SceneManager.GetActiveScene().name == "Tutorial" && Input.GetKeyDown(KeyCode.F))
        {
            // 페이드 이펙트 활성화 후 플레이어 좌표 이동 및 크기 조절
            gotoRoom.SetActive(true);
            Target1.transform.localPosition = new Vector3(10f, 9f, 0f);
            Target1.transform.localScale = new Vector3(1f, 1f, 1); // 플레이어 크기 조정
            badcol.SetActive(true);
        }


        // 침대에서의 상호작용
        if (collision.gameObject.name == "Bad_col" && SceneManager.GetActiveScene().name == "Tutorial" && Input.GetKeyDown(KeyCode.F))
        {
            // 침대에서 F키를 누르면 다음날로 넘기기
            if (fNextDay.GetBooleanVariable("IsStart") == false)
            {
                fNextDay.SetBooleanVariable("IsStart", true);
                badcol.SetActive(false);
                F_img3.SetActive(false);
                tuto.SetActive(true);
                // Fb2.SetBooleanVariable("IsStart", );
            }
        }
        if (collision.gameObject.name == "tuto" && SceneManager.GetActiveScene().name == "Tutorial" && Input.GetKeyDown(KeyCode.F))
        {
            ftuto.SetActive(true);
            tuto.SetActive(false);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // 길드로 이동
        if (collision.gameObject.name == "Door_col" && SceneManager.GetActiveScene().name == "Tutorial")
        {
            // 방에서 나가면 자동으로 길드로 이동
            if (cnt == 0) FdOut.SetActive(true);
            if (cnt == 1) FdOut2.SetActive(true);
            cnt++;
            Target1.transform.localPosition = new Vector3(55f, 65f, 0f); // 플레이어 좌표 이동
            Target1.transform.localScale = new Vector3(3f, 2.5f, 1); // 플레이어 크기 조정
        }

        // F이미지 활성화
        if (collision.gameObject.name == "talk_ch" && SceneManager.GetActiveScene().name == "Tutorial")
        {
            // 대화 하기 전이라면 F이미지 활성화
            if (fStory.GetBooleanVariable("TalkEnd") == false)
                F_img.SetActive(true);
        }

        if (collision.gameObject.name == "Bad_col" && SceneManager.GetActiveScene().name == "Tutorial")
        {
            F_img3.SetActive(true);
        }

        if (collision.gameObject.name == "goto_room" && SceneManager.GetActiveScene().name == "Tutorial")
        {
            F_img2.SetActive(true);
        }

        if (collision.gameObject.name == "tuto" && SceneManager.GetActiveScene().name == "Tutorial")
        {
            F_img.SetActive(true);
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.name == "goto_room" && SceneManager.GetActiveScene().name == "Tutorial")
        {
            F_img2.SetActive(false);
        }

        if (collision.gameObject.name == "Bad_col" && SceneManager.GetActiveScene().name == "Tutorial")
        {
            F_img3.SetActive(false);
        }
    }
}
