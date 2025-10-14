using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEditor;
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
        string[] files = Directory.GetFiles(PathUtil.BuildResourcesPath,"*",SearchOption.AllDirectories);
        for(int i=0;i<files.Length;i++)
        {
            if (files[i].EndsWith("meta"))
            {
                continue;
            }
            AssetBundleBuild assetBundle = new AssetBundleBuild();

            string fileName = PathUtil.GetStandardPath(files[i]);
            Debug.Log("file:"+ fileName);

            string assetName = PathUtil.GetUnityPath(fileName);
            assetBundle.assetNames = new string[] { assetName };
            string bundleName = fileName.Replace(PathUtil.BuildResourcesPath, "").ToLower();
            assetBundle.assetBundleName = bundleName + ".ab";
            assetBundleBuilds.Add(assetBundle);
        }
        if(Directory.Exists(PathUtil.BundleOutPath))
        {
            Directory.Delete(PathUtil.BundleOutPath, true);
        }
        Directory.CreateDirectory(PathUtil.BundleOutPath);

        BuildPipeline.BuildAssetBundles(PathUtil.BundleOutPath, assetBundleBuilds.ToArray(),BuildAssetBundleOptions.None, BuildTarget.StandaloneWindows);

    }
}
