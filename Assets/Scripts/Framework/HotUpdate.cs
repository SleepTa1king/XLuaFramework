using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
using System;
using System.IO;
using Object = UnityEngine.Object;

public class HotUpdate : MonoBehaviour
{
    byte[] m_ReadPathFileListData;
    byte[] m_ServerFileListData;
    internal class DownFileInfo
    {
        public string url;
        public string fileName;
        public DownloadHandler fileData;
    }



    /// <summary>
    /// 下载单个文件
    /// </summary>
    /// <param name="url"></param>
    /// <returns></returns>
   IEnumerator DownloadFile(DownFileInfo info,Action<DownFileInfo> complete)
    {
        UnityWebRequest webRequest = UnityWebRequest.Get(info.url);
        yield return webRequest.SendWebRequest();
        if(webRequest.result == UnityWebRequest.Result.ProtocolError || webRequest.result == UnityWebRequest.Result.ConnectionError)
        {
            Debug.LogError($"文件下载出错{info.url}");
            yield break;
            //重试
        }
        info.fileData = webRequest.downloadHandler;
        complete?.Invoke(info);
        webRequest.Dispose();
    }

    /// <summary>
    /// 下载多个文件
    /// </summary>
    /// <param name="info"></param>
    /// <param name="complete"></param>
    /// <returns></returns>
    IEnumerator DownloadFile(List<DownFileInfo> infos, Action<DownFileInfo> complete,Action downloadAllComplete)
    {
        foreach(DownFileInfo info in infos)
        {
            yield return DownloadFile(info, complete);
        }
        downloadAllComplete?.Invoke();
    }

    /// <summary>
    /// 获取文件信息
    /// </summary>
    /// <returns></returns>
    private List<DownFileInfo> GetFileList(string fileData,string path)
    {
        string content = fileData.Trim().Replace("\r", "");
        string[] files = content.Split('\n');
        List<DownFileInfo> downFileInfos =  new List<DownFileInfo>(files.Length);
        for(int i=0;i<files.Length;i++)
        {
            string[] info = files[i].Split('|');
            DownFileInfo fileInfo = new DownFileInfo();
            fileInfo.fileName = info[1];
            fileInfo.url = Path.Combine(path, info[1]);
            downFileInfos.Add(fileInfo);
        }
        return downFileInfos;
    }

    private void Start()
    {
        if(IsFirstInstall())
        {
            ReleaseResources();
        }
        else
        {
            CheckUpdate();
        }
    }

    private bool IsFirstInstall()
    {
        //判断只读目录是否存在版本文件
        bool isExistedReadPath = FileUtil.IsExisted(Path.Combine(PathUtil.ReadPath, AppConst.FileListName));
        
        //判断读写目录是否存在版本文件
        bool isExistedReadWritePath = FileUtil.IsExisted(Path.Combine(PathUtil.ReadWritePath, AppConst.FileListName));

        return isExistedReadPath && isExistedReadWritePath;
    }

    private void ReleaseResources()
    {
        string url = Path.Combine(PathUtil.ReadPath,AppConst.FileListName);
        DownFileInfo info = new DownFileInfo();
        info.url = url;
        StartCoroutine(DownloadFile(info, OnDownloadReadPathFileListComplete));
    }

    private void OnDownloadReadPathFileListComplete(DownFileInfo file)
    {
        m_ReadPathFileListData = file.fileData.data;
        List<DownFileInfo> infos = GetFileList(file.fileData.text,PathUtil.ReadPath);
        StartCoroutine(DownloadFile(infos,OnReleaseFileComplete,OnReleaseAllFileComplete));
    }

    private void OnReleaseAllFileComplete()
    {
        FileUtil.WriteFile(Path.Combine(PathUtil.ReadWritePath, AppConst.FileListName), m_ReadPathFileListData);
        CheckUpdate();
    }

    private void OnReleaseFileComplete(DownFileInfo file)
    {
        Debug.Log($"{nameof(OnReleaseFileComplete)} : {file.url}");
        string writeFile = Path.Combine(PathUtil.ReadWritePath,file.fileName);
        FileUtil.WriteFile(writeFile, file.fileData.data);
    }

    private void CheckUpdate()
    {
        string url = Path.Combine(AppConst.ResourceUrl, AppConst.FileListName);
        DownFileInfo info = new DownFileInfo();
        info.url = url;
        StartCoroutine(DownloadFile(info, OnDownloadSeverFileListComplete));

    }

    private void OnDownloadSeverFileListComplete(DownFileInfo info)
    {
        m_ServerFileListData = info.fileData.data;
        List<DownFileInfo> fileInfos = GetFileList(info.fileData.text, AppConst.ResourceUrl);
        List<DownFileInfo> downListFiles = new List<DownFileInfo>();

        for(int i=0;i<fileInfos.Count;i++)
        {
            string localFile = Path.Combine(PathUtil.ReadWritePath, fileInfos[i].fileName);
            if(!FileUtil.IsExisted(localFile))
            {
                fileInfos[i].url = Path.Combine(AppConst.ResourceUrl,fileInfos[i].fileName);
                downListFiles.Add(fileInfos[i]);
            }
        }
        if(downListFiles.Count>0)
        {
            StartCoroutine(DownloadFile(fileInfos, OnUpdateFileComplete, OnUpdateAllFileComplete));
        }
        else
        {
            EnterGame();
        }
    }

    private void OnUpdateAllFileComplete()
    {
        FileUtil.WriteFile(Path.Combine(PathUtil.ReadWritePath, AppConst.FileListName), m_ServerFileListData);
        EnterGame();
    }

    private void OnUpdateFileComplete(DownFileInfo info)
    {
        Debug.Log($"{nameof(OnUpdateFileComplete)} : {info.url}");
        string writeFile = Path.Combine(PathUtil.ReadWritePath, info.fileName);
        FileUtil.WriteFile(writeFile, info.fileData.data);
    }
    private void EnterGame()
    {
        Manager.ResourceM.ParseVersionFile();
        Manager.ResourceM.LoadUI("TestUI", OnComplete);
    }

    private void OnComplete(Object obj)
    {
        GameObject go = Instantiate(obj) as GameObject;
        go.transform.SetParent(this.transform);
        go.SetActive(true);
        go.transform.localPosition = Vector3.zero;
    }

}
