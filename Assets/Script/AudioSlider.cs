using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class AudioSlider : MonoBehaviour
{
    public AudioMixer masterMixer;
    public Slider audioSlider;

    public void AudioControl()
    {
        float sound = audioSlider.value;

        if (audioSlider.name == "BGMSilder")
        {
            if (sound == -40f) masterMixer.SetFloat("BGM", -80);
            else masterMixer.SetFloat("BGM", sound);
        }

        if (audioSlider.name == "SFXSilder")
        {
            if (sound == -40f) masterMixer.SetFloat("SFX", -80);
            else masterMixer.SetFloat("SFX", sound);
        }
    }

    // Start is called before the first frame update
    void Start()
    {
        DataController.Instance.LoadGameData();
        masterMixer.SetFloat("BGM", DataController.Instance.gameData.BGMSound);
        if (audioSlider.name == "BGMSilder") { audioSlider.value = DataController.Instance.gameData.BGMSound; }

        masterMixer.SetFloat("SFX", DataController.Instance.gameData.EffectSound);
        if (audioSlider.name == "SFXSilder") { audioSlider.value = DataController.Instance.gameData.EffectSound; }
    }
}
