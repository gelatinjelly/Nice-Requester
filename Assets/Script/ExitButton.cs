using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class ExitButton : MonoBehaviour
{
    public Slider BGMSlider;
    public Slider SFXSlider;
    public GameObject OptionPop;
    public void OnClickApply()
    {
        DataController.Instance.LoadGameData();
        BGMSlider.value = DataController.Instance.gameData.BGMSound;
        SFXSlider.value = DataController.Instance.gameData.EffectSound;
        OptionPop.SetActive(false);
    }
}
