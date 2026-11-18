using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class SaveSystem : MonoBehaviour
{
    [HideInInspector] DataSC dataCtr;
    string path;
    void Awake()
    {
        path = Application.persistentDataPath + "/data.json";
        dataCtr = GameObject.Find("GenMN").GetComponent<DataSC>();
    }
    private void Start()
    {
        print("in start SaveSys");
        dataCtr.OnLoadMorpinos();
    }
    #region Handle Save JSON
    public void OnSaveCreep(int[] array)
    {
        MorpinosData data = Load();
        data.creeplingOnScreen = array;

        string json = JsonUtility.ToJson(data, true);
        File.WriteAllText(path, json);
    }
    public void OnSaveAra(int[] array)
    {
        MorpinosData data = Load();
        data.araOnscreen = array;

        string json = JsonUtility.ToJson(data, true);
        File.WriteAllText(path, json);
    }
    public void OnSaveTerror(int[] array)
    {
        MorpinosData data = Load();
        data.terrorOnScreen = array;

        string json = JsonUtility.ToJson(data, true);
        File.WriteAllText(path, json);
    }
    public void OnSaveDraki(int[] array)
    {
        MorpinosData data = Load();
        data.drakiOnScreen = array;

        string json = JsonUtility.ToJson(data, true);
        File.WriteAllText(path, json);
    }
    public void OnSaveMega(int[] array)
    {
        MorpinosData data = Load();
        data.megaOnScreen = array;

        string json = JsonUtility.ToJson(data, true);
        File.WriteAllText(path, json);
    }
    public void OnSavePrima(int[] array)
    {
        MorpinosData data = Load();
        data.primaOnScreen = array;

        string json = JsonUtility.ToJson(data, true);
        File.WriteAllText(path, json);
    }
    public void OnSaveGigant(int[] array)
    {
        MorpinosData data = Load();
        data.gigantOnScreen = array;

        string json = JsonUtility.ToJson(data, true);
        File.WriteAllText(path, json);
    }
    public void OnSaveTerra(int[] array)
    {
        MorpinosData data = Load();
        data.terraOnScreen = array;

        string json = JsonUtility.ToJson(data, true);
        File.WriteAllText(path, json);
    }
    public void OnSaveDefStruct(int type)
    {
        MorpinosData data = Load();
        if (type == 0) data.protectpinosOnScreen += 1;
        else if (type == 1) data.protectpinosOnScreen += 1;
    }
    public void OnSaveStruct(int order, int amount)
    {
        MorpinosData data = Load();
        if (order == 0)
        {
            data.imperatosOnScreen = amount;
        }
        else if(order == 1)
        {
            data.nuclepinosOnScreen = amount;
        }
        else if(order == 2)
        {
            data.genopinosOnScreen = amount;
        }
        else if (order == 3)
        {
            data.absorpinosOnScreen = amount;
        }
        string json = JsonUtility.ToJson(data, true);
        File.WriteAllText(path, json);
    }
    public void OnReset()
    {
        MorpinosData data = Load();
        int[]a = { 0, -1, -1, -1, -1, -1, -1, -1, -1, -1 };
        int[]b = { -1, -1, -1, -1, -1 };
        int[]c = { -1, -1, -1, -1, -1 };
        int[] d = { -1, -1, -1 };

        OnSaveCreep(a);
        OnSaveAra(b);
        OnSaveTerror(b);
        OnSaveDraki(d);
        OnSavePrima(c);
        OnSaveMega(c);
        OnSaveGigant(d);
        OnSaveTerra(d);

        print(string.Join(", ", data.creeplingOnScreen));

        Application.Quit();
    }
    #endregion
    public MorpinosData Load()
    {
        if (File.Exists(path))
        {
            string json = File.ReadAllText(path);
            return JsonUtility.FromJson<MorpinosData>(json);
        }
        else
        {
            // 1. Create default data
            MorpinosData defaultData = new MorpinosData();

            // 2. THIS creates and saves the file to your hard drive so it's there next time!
            string json = JsonUtility.ToJson(defaultData, true);
            File.WriteAllText(path, json);

            return new MorpinosData();
        }
    }
}
