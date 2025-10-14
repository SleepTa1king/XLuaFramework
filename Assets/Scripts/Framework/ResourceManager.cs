using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;
using System;
using Object = UnityEngine.Object;

public class ResourceManager : MonoBehaviour
{
    internal class BundleInfo
    {
        public string AssetName;
        public string BundleName;
        public List<string> Dependencies;
    }

    /// <summary>
    /// 存放bundle信息的集合
    /// </summary>
    private Dictionary<string, BundleInfo> m_BundleInfos = new Dictionary<string, BundleInfo>();

    /// <summary>
    /// 解析版本文件
    /// </summary>
    private void ParseVersionFile()
    {
        //版本文件路径
        string url = Path.Combine(PathUtil.BundleResourcePath , AppConst.FileListName);
        string[] data =  File.ReadAllLines(url);
        for(int i = 0; i < data.Length; i++)
        {
            BundleInfo bundleInfo = new BundleInfo();
            string[] info = data[i].Split('|');
            bundleInfo.AssetName = info[0];
            bundleInfo.BundleName = info[1];
            bundleInfo.Dependencies = new List<string>(data.Length-2);
            for (int j = 2; j < info.Length; j++)
            {
                bundleInfo.Dependencies.Add(info[j]);
            }
            m_BundleInfos.Add(bundleInfo.AssetName, bundleInfo);
        }
    }

   /// <summary>
   /// 异步加载资源
   /// </summary>
   /// <param name="assetName">资源名</param>
   /// <param name="callback">回调函数</param>
   /// <returns></returns>
    IEnumerator LoadBundleAsync(string assetName,Action<Object> callback = null)
    {
        string bundleName = m_BundleInfos[assetName].BundleName;
        string bundlePath = Path.Combine(PathUtil.BundleResourcePath, bundleName);
        List<string> dependencies = m_BundleInfos[assetName].Dependencies;
        if(dependencies != null && dependencies.Count>0)
        {
            for(int i=0;i<dependencies.Count;i++)
            {
                yield return LoadBundleAsync(dependencies[i]);
            }
        }
        AssetBundleCreateRequest request = AssetBundle.LoadFromFileAsync(bundlePath);
        yield return request;
        
        AssetBundleRequest bundleRequest = request.assetBundle.LoadAssetAsync(assetName);
        yield return bundleRequest;

        if(callback != null && bundleRequest != null)
        {
            callback?.Invoke(bundleRequest.asset);
        }
    }

    
    private void LoadAsset(string assetName, Action<Object> callback = null)
    {
        if(AppConst.GameMode == GameMode.EditorMode)
        {
            EditorLoadAsset(assetName, callback);
        }

        StartCoroutine(LoadBundleAsync(assetName, callback));
    }

    /// <summary>
    /// 编辑器加载资源
    /// </summary>
    /// <param name="assetName"></param>
    /// <param name="callback"></param>
    private void EditorLoadAsset(string assetName, Action<Object> callback = null)
    {
        Object obj = UnityEditor.AssetDatabase.LoadAssetAtPath<Object>(assetName);
        if(obj == null)
        {
            Debug.Log($"{obj}does not exist!");
        }
        callback?.Invoke(obj);
    }

    public void LoadUI(string assetName, Action<Object> callback = null)
    {
        LoadAsset(PathUtil.GetUIPath(assetName), callback);

    }

    public void LoadSound(string assetName, Action<Object> callback = null)
    {
        LoadAsset(PathUtil.GetSoundPath(assetName), callback);

    }

    public void LoadMusic(string assetName, Action<Object> callback = null)
    {
        LoadAsset(PathUtil.GetMusicPath(assetName), callback);

    }

    public void LoadSprite(string assetName, Action<Object> callback = null)
    {
        LoadAsset(PathUtil.GetSpritePath(assetName), callback);

    }

    public void LoadScene(string assetName, Action<Object> callback = null)
    {
        LoadAsset(PathUtil.GetScenePath(assetName), callback);

    }

    public void Start()
    {
        ParseVersionFile();
        LoadUI("TestUI",OnComplete);
    }
    private void OnComplete(Object obj)
    {
        GameObject go = Instantiate(obj) as GameObject;
        go.transform.SetParent(this.transform);
        go.SetActive(true);
        go.transform.localPosition = Vector3.zero;
    }
}
