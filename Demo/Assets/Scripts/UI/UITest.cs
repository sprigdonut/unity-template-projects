using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UITest : MonoBehaviour
{
    public uint count = 0;
    public void OnButtonClicked()
    {
        count++;
        Debug.Log($"Hello World! Count: {count}");
    }
}
