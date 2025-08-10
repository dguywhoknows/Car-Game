using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
public class TextChange : MonoBehaviour
{
    private TextMeshProUGUI tm;
    private Rigidbody PlayerRb;
    private void Awake()
    {
        tm = GetComponent<TextMeshProUGUI>();
        PlayerRb = GameObject.FindWithTag("Player").GetComponent<Rigidbody>();
    }
    void Update()
    {
        tm.text = (Mathf.Floor(PlayerRb.velocity.magnitude * 100)/10.0f).ToString() + " km/h";
    }
}