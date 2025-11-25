using Fungus;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public class PlayerMove : MonoBehaviour
{
    SpriteRenderer spriteRenderer;
    Animator animator;

    public GameObject obj; // 바뀔 이미지 오브젝트
    
    private Vector3 vector;


    // Start is called before the first frame update
    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetAxisRaw("Horizontal") != 0 || Input.GetAxisRaw("Vertical") != 0)
        {
            vector.Set(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"), transform.position.z);

            if(vector.x != 0)
            {
                transform.Translate(vector.x * DataController.Instance.gameData.speed, 0, 0);

            } else if (vector.y != 0)
            {
                transform.Translate(0, vector.y * DataController.Instance.gameData.speed, 0);
            }
        }

        if (Input.GetButtonDown("Horizontal"))
            spriteRenderer.flipX = Input.GetAxisRaw("Horizontal") == 1;

        if (Input.GetKeyDown(KeyCode.W))
        {
            animator.SetBool("isUp", true);
            animator.SetBool("isDown", false);
            animator.SetBool("isLeftRight", false);
        }

        if (Input.GetKeyDown(KeyCode.S))
        {
            animator.SetBool("isDown", true);
            animator.SetBool("isUp", false);
            animator.SetBool("isLeftRight", false);
        }

        if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.D))
        {
            animator.SetBool("isLeftRight", true);
            animator.SetBool("isUp", false);
            animator.SetBool("isDown", false);
        }
    }

}
