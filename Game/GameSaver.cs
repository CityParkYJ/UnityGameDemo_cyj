using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using UnityEngine;

//通过一个 保存游戏 的单例类来实现数据的读取与保存
public class GameSaver : Singleton<GameSaver>
{
    // 一共能有几个存档，我们设置为5个
    protected static readonly int TotalSlots = 5;
    
    // 存档序列化的模式是什么
    public enum Mode
    {
        Binary,  //二进制
        JSON,
        PlayerPrefs
    }

    // 默认存档序列化的模式是二进制模式
    public Mode mode = Mode.Binary;
    // 默认的存档名字是save
    public string fileName = "save";
    // 默认的存档扩展名是data
    public string binaryFileExtension = "data";
    
    // 这就是我们在UISaveList里面用到的函数，它返回存档数据
    public virtual GameData[] LoadList()
    {
        // 首先我们读取 5 个存档的话就得有个列表来承载它们
        GameData[] list = new GameData[TotalSlots];

        for (int i = 0; i < TotalSlots; i++)
        {
            // 每个存档的数据都来读取一下
            GameData data = Load(i);
            // 如果存档有数据，即存档存在
            if (data != null)
                list[i] = data;  // 将存档数据存入列表
        }
        return list;
    }

    // 单个的读取
    public virtual GameData Load(int index)  //index(0~4):对应5个存档中的哪一个
    {
        // 用什么模式读取存档，每个模式都是不一样的
        switch (mode)
        {
            default:
            case Mode.Binary:
                return LoadBinary(index);
            case Mode.JSON:
                return LoadJson(index);
            case Mode.PlayerPrefs:
                return LoadPlayerPrefs(index);
        }
    }
    
    // 对应的要有保存
    public virtual void Save(GameData data, int index)
    {
        switch (mode)
        {
            default:
            case Mode.Binary:
                SaveBinary(data, index);
                break;
            case Mode.JSON:
                SaveJson(data, index);
                break;
            case Mode.PlayerPrefs:
                SavePlayerPrefs(data, index);
                break;
        }
    }
    
    // 我们读取存档的时候需要获取存档的路径，才能打开对应的文件
    protected virtual string GetFilePath(int index)
    {
        // 如果是json模式，那存档就是json文件，扩展名就是json，否则就按我们默认的来
        string extension = mode == Mode.JSON ? "json" : binaryFileExtension;
        // 返回存档路径
        return Application.persistentDataPath + $"/{fileName}_{index}.{extension}";
    }
    
    // 二进制读取
    protected virtual GameData LoadBinary(int index)
    {
        string path = GetFilePath(index);  // 存档路径
        // 如果这个文件存在
        if (File.Exists(path))
        {
            // 使用流对存档反序列化，然后返回
            FileStream stream = new FileStream(path,FileMode.Open,FileAccess.Read);
            BinaryFormatter formatter = new BinaryFormatter();
            object data = formatter.Deserialize(stream);
            stream.Close();
            return data as GameData;
        }
        // 存档不存在就返回空
        return null;
    }
    
    // 二进制保存
    protected virtual void SaveBinary(GameData data, int index)
    {
        string path = GetFilePath(index);
        FileStream stream = new FileStream(path,FileMode.Create,FileAccess.Write);  // 存的时候不能Open，因为有可能这个文件不存在
        BinaryFormatter formatter = new BinaryFormatter();
        formatter.Serialize(stream, data);
        stream.Close();
    }

    protected virtual GameData LoadJson(int index)
    {
        string path = GetFilePath(index);

        if (File.Exists(path))
        {
            // 这里用的是jsonUtility库，需要注意的是jsonUtility库不支持保存字典，所以存档内容里不要有字典类型的东西
            string json = File.ReadAllText(path);
            return JsonUtility.FromJson<GameData>(json);
        }
        return null;
    }

    protected virtual void SaveJson(GameData data, int index)
    {
        string path = GetFilePath(index);
        string json = JsonUtility.ToJson(data);
        File.WriteAllText(path, json);
    }

    protected virtual GameData LoadPlayerPrefs(int index)
    {
        // PlayerPrefs是Unity提供的存档类型，它是以map的形式保存的，但本质上还是json
        string key = index.ToString();
        if (PlayerPrefs.HasKey(key))
        {
            string json = PlayerPrefs.GetString(key);
            return JsonUtility.FromJson<GameData>(json);
        }
        return null;
    }

    protected virtual void SavePlayerPrefs(GameData data, int index)
    {
        string json = JsonUtility.ToJson(data);
        string key = index.ToString();
        PlayerPrefs.SetString(key, json);
        // 要注意的是，使用PlayerPrefs存数据时，只有在游戏关闭的时候才会存到硬盘上。
        // 如果游戏崩溃，那么数据就会丢失，所以要主动的让它进行储存。
        PlayerPrefs.Save();
    }
}
