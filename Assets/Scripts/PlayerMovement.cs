using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
public class PlayerMovement : MonoBehaviour
{
    public static PlayerMovement Instance;
    private Rigidbody rb;
    public float moveSpeed;
    public Vector3 rotationToAddLeft = new Vector3(0f, 10f, 0f);
    public Vector3 rotationToAddRight = new Vector3(0f, -10f, 0f);
    public GameObject[] checkpoints;
    //[HideInInspector]
    public int index = 0;
    public RectTransform nitroUI;
    private float nitro = 0f;
    [HideInInspector]
    public int playerLaps = 0;
    public bool isActive = true;
    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        Instance = this;
    }
    void Update()
    {
        if (isActive)
        {
            rb.AddForce(transform.forward * moveSpeed);
            if (Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.A))
            {
                transform.Rotate(rotationToAddLeft);
                moveSpeed = 7f;
            }
            else if (Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.D))
            {
                transform.Rotate(rotationToAddRight);
                moveSpeed = 7f;
            }
            if (Input.GetKeyUp(KeyCode.LeftArrow) || Input.GetKeyUp(KeyCode.A) || Input.GetKeyUp(KeyCode.RightArrow) || Input.GetKeyUp(KeyCode.D))
            {
                moveSpeed = 14f;
            }
            Nitro();
        }
    }
    private void Nitro()
    {
        if (nitro < 4.5)
        {
            nitro += 0.01f;
        }
        if (Input.GetKey(KeyCode.Space) && nitro >= 1.25)
        {
            nitro -= 0.05f;
            if (ComputerMovement.Instance.computerSpeed > 5)
            {

                ComputerMovement.Instance.computerSpeed -= 1.5f * nitro;
            }
        }
        else
        {
            ComputerMovement.Instance.computerSpeed = 15f;
        }
        nitroUI.sizeDelta = new Vector2(nitro*100, 66f);
    }
    private void DoWhenGrass()
    {
        transform.position = new Vector3(checkpoints[(index - 1) % checkpoints.Length].transform.position.x, checkpoints[(index - 1) % checkpoints.Length].transform.position.y + 1, checkpoints[(index - 1) % checkpoints.Length].transform.position.z);
        transform.rotation = Quaternion.Euler(0f, 0f, 0f);
    }
    private void waiter()
    {
        this.GetType();
    }
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "Grass")
        {
            Invoke("waiter", 3f);
            if (collision.gameObject.tag == "Grass")
            {
                DoWhenGrass();
            }
        }
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Checkpoints" && other.gameObject == checkpoints[index])
        {
            index++;
            if (index >= checkpoints.Length)
            {
                index = 0;
                playerLaps += 1;
            }
        }
    }
}