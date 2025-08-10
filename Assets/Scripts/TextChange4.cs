using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
public class TextChange4 : MonoBehaviour
{
    public GameManager gameManager;
    private TextMeshProUGUI tm;
    private void Awake()
    {
        tm = transform.GetComponent<TextMeshProUGUI>();
    }
    void Update()
    {
        tm.text = gameManager.position;
    }
}