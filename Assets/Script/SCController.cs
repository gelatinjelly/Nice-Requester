using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class SCController : MonoBehaviour
{
    FullScreenMode screenMode;
    public Dropdown resolutionDropdown;
    public Toggle fullscreenBtn;
    List<Resolution> resolutions = new List<Resolution>();
    public int resolutionIndex;

    // Start is called before the first frame update
    void Start()
    {
        DataController.Instance.LoadGameData();
        initUI();
        Screen.SetResolution(resolutions[DataController.Instance.gameData.resolutionIndex].width,
            resolutions[DataController.Instance.gameData.resolutionIndex].height,
            DataController.Instance.gameData.isFull);
        resolutionDropdown.onValueChanged.AddListener(DropboxOptionChange);
        fullscreenBtn.onValueChanged.AddListener(FullScreenBtn);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void initUI()
    {
        for (int i = 0; i < Screen.resolutions.Length; i++)
        {
            if (Mathf.CeilToInt((Screen.resolutions[i].refreshRateRatio).numerator*0.001f) == 60) 
                resolutions.Add(Screen.resolutions[i]);
        }

        resolutionDropdown.options.Clear();

        int optionNum = 0;

        foreach (Resolution item in resolutions)
        {
            Dropdown.OptionData option = new Dropdown.OptionData();
            option.text = item.width + "x" + item.height;
            resolutionDropdown.options.Add(option);

            if (item.width == Screen.width && item.height == Screen.height) resolutionDropdown.value = optionNum;
            optionNum++;
        }
        resolutionDropdown.RefreshShownValue();
        fullscreenBtn.isOn = DataController.Instance.gameData.isFull;
        // fullscreenBtn.isOn = Screen.fullScreenMode.Equals(FullScreenMode.FullScreenWindow) ? true : false;
    }

    public void DropboxOptionChange(int x)
    {
        resolutionIndex = x;
        Screen.SetResolution(resolutions[resolutionIndex].width, resolutions[resolutionIndex].height, screenMode);
        DataController.Instance.gameData.resolutionIndex = resolutionIndex;
        DataController.Instance.SaveGameData();
    }

    public void FullScreenBtn(bool isFull)
    {
        screenMode = isFull ? FullScreenMode.FullScreenWindow : FullScreenMode.Windowed;
        Screen.SetResolution(resolutions[resolutionIndex].width, resolutions[resolutionIndex].height, screenMode);
        DataController.Instance.gameData.isFull = isFull;
        DataController.Instance.SaveGameData();
    }
}
