using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEditor;
using System.Linq;

public class BuildTool : Editor
{
    [MenuItem("Tools/BuildBundleWindows")]
    static void BuildWindowsBunlde()
    {
        Build(BuildTarget.StandaloneWindows);
    }

    [MenuItem("Tools/BuildBundleAndroid")]
    static void BuildAndroidBunlde()
    {
        Build(BuildTarget.Android);
    }

    [MenuItem("Tools/BuildBundleIOS")]
    static void BuildIOSBunlde()
    {
        Build(BuildTarget.iOS);
    }
    static void Build(BuildTarget target)
    {
        
        List<AssetBundleBuild> assetBundleBuilds = new List<AssetBundleBuild>();
        //文件信息列表
        List<string> bundleInfos = new List<string>();

        string[] files = Directory.GetFiles(PathUtil.BuildResourcesPath, "*", SearchOption.AllDirectories);
        for (int i = 0; i < files.Length; i++)
        {
            if (files[i].EndsWith("meta"))
            {
                continue;
            }
            AssetBundleBuild assetBundle = new AssetBundleBuild();

            string fileName = PathUtil.GetStandardPath(files[i]);
            Debug.Log($"file:{fileName}" );

            string assetName = PathUtil.GetUnityPath(fileName);
            assetBundle.assetNames = new string[] { assetName };
            string bundleName = fileName.Replace(PathUtil.BuildResourcesPath, "").ToLower();
            assetBundle.assetBundleName = bundleName + ".ab";
            assetBundleBuilds.Add(assetBundle);

            List<string> dependencyInfo = GetDependencies(assetName);
            string bundleInfo = assetName + "|" + bundleName + ".ab";
            if (dependencyInfo.Count > 0)
            {
                bundleInfo = bundleInfo + "|" + string.Join("|", dependencyInfo);
            }
            bundleInfos.Add(bundleInfo);
        }

        if (Directory.Exists(PathUtil.BundleOutPath))
        {
            Directory.Delete(PathUtil.BundleOutPath, true);
        }
        Directory.CreateDirectory(PathUtil.BundleOutPath);

        BuildPipeline.BuildAssetBundles(PathUtil.BundleOutPath, assetBundleBuilds.ToArray(), BuildAssetBundleOptions.None, BuildTarget.StandaloneWindows);
        File.WriteAllLines(PathUtil.BundleOutPath + "/" + AppConst.FileListName, bundleInfos);
        Debug.Log("AssetBundle 打包和文件清单生成成功！");
        AssetDatabase.Refresh();
    }

    /// <summary>
    /// 获取依赖文件列表
    /// </summary>
    /// <param name="curFile"></param>
    /// <returns></returns>
    public static List<string> GetDependencies(string curFile)
    {
        List<string> dependencies = new List<string>();
        string[] files = AssetDatabase.GetDependencies(curFile);
        dependencies = files.Where(file =>
        {
            return !file.EndsWith(".cs") &&
                   !file.Equals(curFile) &&
                   !file.StartsWith("Assets/TextMesh Pro/") &&
                   !file.StartsWith("Library/") &&
                   file.StartsWith("Assets/");

        }).ToList();
            return dependencies;
    }
}
