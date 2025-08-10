using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
public class TextChange2 : MonoBehaviour
{
    private TextMeshProUGUI tm;
    private void Awake()
    {
        tm = GetComponent<TextMeshProUGUI>();
    }
    void Update()
    {
        tm.text = "Time: " + (Mathf.Floor(Time.time * 10)/10.0f).ToString();
    }
}