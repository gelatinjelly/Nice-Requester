using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class OptionSave : MonoBehaviour
{
    //  AudioMixer masterMixer;
    public Slider BGMSlider;
    public Slider SFXSlider;
    public GameObject SavePop;
    public void OnClickOptionSave()
    {
        DataController.Instance.gameData.BGMSound = BGMSlider.value;
        DataController.Instance.gameData.EffectSound = SFXSlider.value;
        DataController.Instance.SaveGameData();
        SavePop.SetActive(true);
    }
}
