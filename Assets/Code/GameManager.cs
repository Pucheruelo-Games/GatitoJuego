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
    [SerializeField] private CardDataBase cardDataBse;
    public int CardSlots => cardSlots;
    private bool _paused = false;
    public bool Paused => _paused;
    
    private int _startHealth;
    private int _startCoins;
    private int _startRound;
    private bool _inShop = false;
    public int HighRound => _saveData == null ? 0 : Mathf.Max(Round, ((SaveData)_saveData).HighRound);

    public int Health
    {
        get => _health;
        set
        {
            if (_health <= 0) return;
            _health = value < 0 ? 0 : value;
            OnHealthChange.Invoke(_health);
            if (_health <= 0)
            {
                SaveGame();
            }
        }
    }
    public void NextRound()
    {
        _inShop = false;
        SaveGame();
        Resume();
        SceneManager.LoadScene("Map");
    }

    public void RoundEnd()
    {
        _inShop = true;
        _round++;
        SaveGame();
        Resume();
        SceneManager.LoadScene("Shop");
    }

    public void Return()
    {
        _inShop = false;
        Resume();
        SceneManager.LoadScene("MainMenu");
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

    public void Pause()
    {
        Time.timeScale = 0;
        _paused = true;
    }

    public void Resume()
    {
        Time.timeScale = 1;
        _paused = false;
    }

    private CardData[] _inventory;

    public CardData[] Inventory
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
    public bool HasSavedGame => _saveData != null && ((SaveData)_saveData).Health > 0;
    
    private void Awake()
    {
        if (Instance)
        {
            Destroy(gameObject);
            return;
        }

        _inventory = new CardData[]{};
        _instance = this;
        DontDestroyOnLoad(this.gameObject);
        _startHealth = Health;
        _startCoins = Coins;
        _startRound = Round;
    }

    public event Action<int> OnCoinsChange = delegate { };
    public event Action<int> OnHealthChange = delegate {};
    
    public void SaveGame()
    {
        LoadGameFile();
        string filepath = GetFilePath();

        _saveData = new SaveData(InventoryToSaveData(_inventory), Health, Coins, Round, HighRound, _inShop);
        
        try
        {
            File.WriteAllText(filepath, JsonUtility.ToJson(_saveData, true));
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

    public void NewGame()
    {
        _health = _startHealth;
        _coins = _startCoins;
        _round = _startRound;
        _inventory = new CardData[]{};
        SceneManager.LoadScene("Map");
    }

    public bool LoadGame()
    {
        if (_saveData == null) return false;
        SaveData data = (SaveData)_saveData;
        _health = data.Health;
        _coins = data.Coins;
        _round = data.Round;
        _inventory = InventoryFromSaveData(data.Inventory);
        _inShop = data.InShop;
        if (_inShop) SceneManager.LoadScene("Shop");
        else  SceneManager.LoadScene("Map");
        print("Loaded game with " + data.Inventory.Length+" cards");
        
        return true;
    }

    private CardSaveData[] InventoryToSaveData(CardData[] inventory)
    {
        List<CardSaveData> data = new();
        foreach (CardData cd in inventory)
        {
            data.Add(new CardSaveData(cardDataBse.GetCardID(cd.Card),cd.Level));
        }
        return data.ToArray();
    }

    private CardData[] InventoryFromSaveData(CardSaveData[] saveData)
    {
        List<CardData> data = new();
        if (saveData == null) return data.ToArray();;
        foreach (CardSaveData csd in saveData)
        {
            data.Add(new CardData(cardDataBse.GetCard(csd.ID),csd.Level));
        }
        return data.ToArray();
    }
    
    [Serializable]
    private struct SaveData
    {
        public CardSaveData[] Inventory;
        public int Health;
        public int Coins;
        public int Round;
        public int HighRound;
        public bool InShop;

        public SaveData(CardSaveData[] inventory, int health, int coins, int round, int hi, bool inShop)
        {
            Inventory = inventory;
            Health = health;
            Coins = coins;
            Round = round;
            HighRound = hi;
            InShop = inShop;
        }
    }
    
    [Serializable]
    private struct CardSaveData
    {
        public int ID;
        public int Level;

        public CardSaveData(int id, int level)
        {
            ID = id;
            Level = level;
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
