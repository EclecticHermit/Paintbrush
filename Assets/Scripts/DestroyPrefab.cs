using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DestroyPrefab : MonoBehaviour
{
    public GameObject saturn;
    void Update()
    {
        Destroy(saturn,3);
    }
}
