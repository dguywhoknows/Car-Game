using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
public class GameManager : MonoBehaviour
{
    [HideInInspector]
    public string position = string.Empty;
    public static GameManager Instance;
    public string finalPosition = string.Empty;
    public TextChange5 tc5;
    private void Awake()
    {
        Instance = this;
    }
    void Update()
    {
        if (PlayerMovement.Instance.playerLaps > ComputerMovement.Instance.computerLaps)
        {
            position = "1/2";
        }
        else if (ComputerMovement.Instance.computerLaps > PlayerMovement.Instance.playerLaps)
        {
            position = "2/2";
        }
        else if (PlayerMovement.Instance.index > ComputerMovement.Instance.index)
        {
            position = "1/2";
        }
        else if (ComputerMovement.Instance.index > PlayerMovement.Instance.index)
        {
            position = "2/2";
        }
        else if (Vector3.Distance(PlayerMovement.Instance.transform.position, PlayerMovement.Instance.checkpoints
            [(int)Mathf.Clamp(PlayerMovement.Instance.index + 1, 0, PlayerMovement.Instance.checkpoints.Length - 1)].transform.position)
            < Vector3.Distance(ComputerMovement.Instance.transform.position, ComputerMovement.Instance.points
            [(int)Mathf.Clamp(ComputerMovement.Instance.index + 1, 0, ComputerMovement.Instance.points.Length - 1)].transform.position))
        {
            position = "1/2";
        }
        else
        {
            position = "2/2";
        }
        if (PlayerMovement.Instance.playerLaps > ComputerMovement.Instance.computerLaps && PlayerMovement.Instance.playerLaps >= 3)
        {
            DoWhenWin();
            finalPosition = "1/2";
        }
        else if (ComputerMovement.Instance.computerLaps >= 3)
        {
            ComputerMovement.Instance.isActiveC = false;
            DoWhenLoss();
        }
    }
    void DoWhenWin()
    {
        PlayerMovement.Instance.isActive = false;
        tc5.gameObject.SetActive(true);
    }
    void DoWhenLoss()
    {
        PlayerMovement.Instance.isActive = false;
    }
}