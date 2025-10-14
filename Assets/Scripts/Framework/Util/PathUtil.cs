using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PathUtil
{
    /// <summary>
    /// 需要打bundle的目录
    /// </summary>
    public static readonly string BuildResourcesPath = Application.dataPath + "/BuildResources/";

    /// <summary>
    /// bundle输出目录
    /// </summary>
    public static readonly string BundleOutPath = Application.streamingAssetsPath;

    /// <summary>
    /// bundle资源路径
    /// </summary>
    public static  string BundleResourcePath
    {
        get { return Application.streamingAssetsPath; }
    }

    /// <summary>
    /// 根目录
    /// </summary>
    public static readonly string AssetPath = Application.dataPath;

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
}
