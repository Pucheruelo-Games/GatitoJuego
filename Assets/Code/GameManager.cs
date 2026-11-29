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
        SaveGame();
        SceneManager.LoadScene("Map");
    }

    public void RoundEnd()
    {
        _round++;
        SaveGame();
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
    public bool HasSavedGame => _saveData != null;
    
    private void Awake()
    {
        if (Instance)
        {
            Destroy(gameObject);
            return;
        }

        _inventory = new CardData[0];
        _instance = this;
        DontDestroyOnLoad(this.gameObject);
    }

    public event Action<int> OnCoinsChange = delegate { };
    public event Action<int> OnHealthChange = delegate {};
    
    public void SaveGame()
    {
        string filepath = GetFilePath();

        try
        {
            File.WriteAllText(filepath, JsonUtility.ToJson(new SaveData(
                InventoryToSaveData(_inventory),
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
        _inventory = InventoryFromSaveData(data.Inventory);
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

        public SaveData(CardSaveData[] inventory, int health, int coins, int round)
        {
            Inventory = inventory;
            Health = health;
            Coins = coins;
            Round = round;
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
