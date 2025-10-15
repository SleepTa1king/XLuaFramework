using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Manager : MonoBehaviour
{
    private static ResourceManager resourceM;

    public static ResourceManager ResourceM
    {
        get
        {
            return resourceM;
        }
    }

    private void Awake()
    {
        resourceM = this.gameObject.GetComponent<ResourceManager>();
    }
}
