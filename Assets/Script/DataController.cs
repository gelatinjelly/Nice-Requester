using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;
using System;

public class DataController : MonoBehaviour
{
    // 싱글톤
    static GameObject _container;
    static DataController _instance;

    public static DataController Instance
    {
        get
        {
            if (_instance == null)
            {
                // 씬 전환 후 기존 인스턴스가 있는지 확인
                _instance = FindObjectOfType<DataController>();
                if (_instance == null)
                {
                    Debug.Log("No existing DataController found. Creating a new one...");

                    // 새 GameObject와 컴포넌트 생성
                    _container = new GameObject("DataController");
                    _instance = _container.AddComponent<DataController>();
                    DontDestroyOnLoad(_container);

                    Debug.Log($"New DataController created: {_container}, Instance: {_instance}");
                }
                else
                {
                    Debug.Log($"Existing DataController found: {_instance.gameObject.name}");
                }
            }
            return _instance;
        }
    }

    public string GameDataFileName = "Option.json";

    public GameData _gameData;
    public GameData gameData
    {
        get
        {
            if (_gameData == null)
            {
                LoadGameData();
                SaveGameData();
            }
            return _gameData;
        }
    }

    public void LoadGameData()
    {
        string filePath = Path.Combine(Application.persistentDataPath, GameDataFileName);

        if (File.Exists(filePath))
        {
            Debug.Log("불러오기 성공");
            string FromJsonData = File.ReadAllText(filePath);
            _gameData = JsonUtility.FromJson<GameData>(FromJsonData);
        }
        else
        {
            Debug.Log("새로운 파일 생성");
            _gameData = new GameData();
        }
    }

    public void SaveGameData()
    {
        string ToJsonData = JsonUtility.ToJson(gameData);
        string filePath = Path.Combine(Application.persistentDataPath, GameDataFileName);
        File.WriteAllText(filePath, ToJsonData);
        Debug.Log("저장 완료");
        Debug.Log($"파일 경로 : {filePath}");
        Debug.Log($"저장된 데이터: {ToJsonData}");
    }

    private void OnApplicationQuit()
    {
        SaveGameData();
    }

    void Awake()
    {
        // 중복 인스턴스 방지
        if (_instance != null && _instance != this)
        {
            Debug.Log("Duplicate DataController detected. Destroying this instance.");
            Destroy(this.gameObject);
            return;
        }

        _instance = this;
        DontDestroyOnLoad(this.gameObject); // 이 객체를 씬 전환 후에도 유지
    }

    void Start()
    {
        Debug.Log($"DataController started. _container: {_container}, _instance: {_instance}");
    }
}