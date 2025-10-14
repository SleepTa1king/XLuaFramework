using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public enum GameMode
{
    EditorMode,
    PackageBundle,
    UpdateMode,
}
public class AppConst
{
    public const string BundleExtensions = "ab";
    public const string FileListName = "filelist.txt";

    public static GameMode GameMode = GameMode.EditorMode;
    /// <summary>
    /// 热更新资源地址
    /// </summary>
    public const string ResourceUrl = "http://127.0.0.1/AssetBundles";
}