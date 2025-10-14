using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PathUtil
{

    /// <summary>
    /// 根目录
    /// </summary>
    public static readonly string AssetPath = Application.dataPath;

    /// <summary>
    /// 需要打bundle的目录
    /// </summary>
    public static readonly string BuildResourcesPath = Application.dataPath + "/BuildResources/";

    /// <summary>
    /// bundle输出目录
    /// </summary>
    public static readonly string BundleOutPath = Application.streamingAssetsPath;

    /// <summary>
    /// 只读目录
    /// </summary>
    public static readonly string ReadPath = Application.streamingAssetsPath;

    /// <summary>
    /// 可读写目录
    /// </summary>
    public static readonly string ReadWritePath = Application.persistentDataPath;


    /// <summary>
    /// bundle资源路径
    /// </summary>
    public static  string BundleResourcePath
    {
        get 
        { 
            if(AppConst.GameMode == GameMode.UpdateMode)
            {
                return Application.persistentDataPath;
            }
            return Application.streamingAssetsPath; 
        }
    }

  

    /// <summary>
    /// 获取Unity相对路径
    /// </summary>
    /// <param name="path"></param>
    /// <returns></returns>
    public static string GetUnityPath(string path)
    {
        if(path == null)
        {
            return string.Empty;
        }
        return path.Substring(path.IndexOf("Assets"));
    }
        
    public static string GetStandardPath(string path)
    {
        if(path == null)
        {
            return string.Empty ;
        }
        return path.Trim().Replace("\\", "/");
    }

    public static string GetLuaPath(string name)
    {
        return string.Format($"Assets/BuildResources/LuaScripts/{name}.bytes");
    }

    public static string GetUIPath(string name)
    {
        return string.Format($"Assets/BuildResources/UI/Prefab/{name}.prefab");
    }

    public static string GetMusicPath(string name)
    {
        return string.Format($"Assets/BuildResources/Audio/Music/{name}");
    }

    public static string GetSoundPath(string name)
    {
        return string.Format($"Assets/BuildResources/Audio/Sound/{name}");
    }

    public static string GetEffectPath(string name)
    {
        return string.Format($"Assets/BuildResources/Effect/Prefab/{name}.prefab");
    }

    public static string GetSpritePath(string name)
    {
        return string.Format($"Assets/BuildResources/Sprites/{name}");
    }

    public static string GetScenePath(string name)
    {
        return string.Format($"Assets/BuildResources/Scene/{name}.Unity");
    }

}
