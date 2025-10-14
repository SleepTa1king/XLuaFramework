using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

public class Test : MonoBehaviour
{
    public IEnumerator Start()
    {
        AssetBundleCreateRequest request = AssetBundle.LoadFromFileAsync(Application.streamingAssetsPath + "/ui/prefab/testui.prefab.ab");
        yield return request;
        AssetBundleCreateRequest dependency1 = AssetBundle.LoadFromFileAsync(Application.streamingAssetsPath + "/ui/res/pic/background.png.ab");
        yield return dependency1;
        AssetBundleCreateRequest dependency2 = AssetBundle.LoadFromFileAsync(Application.streamingAssetsPath + "/ui/res/pic/button_150.png.ab");
        yield return dependency2;
        AssetBundleRequest bundleRequest = request.assetBundle.LoadAssetAsync("Assets/BuildResources/UI/Prefab/TestUI.prefab");
        yield return bundleRequest;

        GameObject go = Instantiate(bundleRequest.asset) as GameObject;
        go.transform.SetParent(this.transform);
        go.SetActive(true);
        go.transform.localPosition = Vector3.zero;
    }

    
}
