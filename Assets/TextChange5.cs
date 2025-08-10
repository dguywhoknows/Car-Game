using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
public class TextChange5 : MonoBehaviour
{
    public GameManager gameManager;
    private TextMeshProUGUI tm;
    void Start()
    {
        tm = transform.GetComponent<TextMeshProUGUI>();
    }
    void Update()
    {
        tm.text = "Congratulations! Your position is " + gameManager.position;
    }
}