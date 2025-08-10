using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
public class TextChange3 : MonoBehaviour
{
    public PlayerMovement playerMovement;
    private TextMeshProUGUI tm;
    private void Awake()
    {
        tm = transform.GetComponent<TextMeshProUGUI>();
    }
    void Update()
    {
        tm.text = playerMovement.playerLaps.ToString() + "/3";
    }
}