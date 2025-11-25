using Fungus;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;


public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }
    public AudioSource Bgm, RainDrop, BodyDrop;

    bool isBgmPlaying = true, isRainDropPlaying = false, isBodydropPlaying = false;
    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public AudioMixer masterMixer;
    // Start is called before the first frame update
    void Start()
    {
        DontDestroyOnLoad(this);
        DataController.Instance.LoadGameData();
        masterMixer.SetFloat("BGM", DataController.Instance.gameData.BGMSound);
        masterMixer.SetFloat("SFX", DataController.Instance.gameData.EffectSound);
    }

    private void Update()
    {
        if(SceneManager.GetActiveScene().name == "Tutorial")
        {
            if (DataController.Instance.gameData.CharacterUnlock == 2 && !isBodydropPlaying)
            {
                BodyDrop.Play();
                isBodydropPlaying = true;
            }

            if (DataController.Instance.gameData.CharacterUnlock != 1 && isRainDropPlaying)
            {
                RainDrop.Pause();
                isRainDropPlaying = false;
            }

            if (DataController.Instance.gameData.CharacterUnlock >= 3 && !isBgmPlaying)
            {
                Bgm.Play();
                RainDrop.Pause();
                isRainDropPlaying=false;
                isBgmPlaying = true;
            }

            if (DataController.Instance.gameData.CharacterUnlock < 3 && isBgmPlaying)
            {

                Bgm.Pause();
                isBgmPlaying = false;
                RainDrop.Play();
                isRainDropPlaying = true;
            }
        }
    }
}
