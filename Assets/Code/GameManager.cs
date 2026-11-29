using Code;
using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    private static GameManager _instance;
    public static GameManager Instance => _instance;

    private int _round = 1;
    public int Round => _round;
    [SerializeField] private int _health = 10;
    [SerializeField] private int cardSlots;
    public int CardSlots => cardSlots;

    public int Health
    {
        get => _health;
        set
        {
            _health = value;
            OnHealthChange.Invoke(_health);
        }
    }
    public void NextRound()
    {
        _round++;
        SaveGame();
        SceneManager.LoadScene("Map");
        OnRoundChange.Invoke(Round);
    }

    public void GoToShop()
    {
        SceneManager.LoadScene("Shop");
    }
    
    [SerializeField] private int _coins;

    public int Coins
    {
        get => _coins;
        set
        {
            _coins = value;
            OnCoinsChange.Invoke(_coins);
        }
    }

    private Card[] _inventory;

    public Card[] Inventory
    {
        get => _inventory;
        set
        {
            if (value.Length > cardSlots) return;

            _inventory = value;
        }
    }
    
    private const string _saveFile = "game.json";

    private SaveData? _saveData = null;
    public bool HasSavedGame => _saveData != null;
    
    private void Awake()
    {
        if (Instance)
        {
            Destroy(gameObject);
            return;
        }

        _inventory = new Card[0];
        _instance = this;
        DontDestroyOnLoad(this.gameObject);
        LoadGameFile();
    }
   
    public event Action<int> OnCoinsChange = delegate { };
    public event Action<int> OnRoundChange = delegate { };
    public event Action<int> OnHealthChange = delegate {};
    
    public void SaveGame()
    {
        string filepath = GetFilePath();

        try
        {
            File.WriteAllText(filepath, JsonUtility.ToJson(new SaveData(
                CardDataBase.instance.GetCardIDs(_inventory),
                Health,
                Coins,
                Round
                ), true));
        }
        catch (Exception e)
        {
            Debug.LogError($"Error: Could not save {filepath} : {e.Message}");
        }
    }

    public bool LoadGameFile()
    {
        string filepath = GetFilePath();
        try
        {
            Debug.Log("Found a saved game file");
            _saveData = JsonUtility.FromJson<SaveData>(File.ReadAllText(filepath));
            return true;
        }
        catch
        {
            Debug.Log("No game saved yet");
            return false;
        }
    }

    public bool LoadGame()
    {
        if (_saveData == null) return false;
        SaveData data = (SaveData)_saveData;
        _health = data.Health;
        _coins = data.Coins;
        _round = data.Round;
        _inventory = CardDataBase.instance.GetCards(data.CardIds);
        print("Loaded game with " + data.CardIds.Length+" cards");
        return true;
    }
    
    public struct SaveData
    {
        public int[] CardIds;
        public int Health;
        public int Coins;
        public int Round;

        public SaveData(int[] cardsIds, int health, int coins, int round)
        {
            CardIds = cardsIds;
            Health = health;
            Coins = coins;
            Round = round;
        }
    }

    private string GetFilePath()
    {
#if UNITY_EDITOR
        return _saveFile;
#else
            return Path.Combine(Application.persistentDataPath, _saveFile);
#endif
    }
}
