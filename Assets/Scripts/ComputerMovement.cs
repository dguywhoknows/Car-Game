using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Animations;

public class ComputerMovement : MonoBehaviour
{
    public static ComputerMovement Instance;
    private Rigidbody rb;
    public GameObject[] points;
    public float computerSpeed = 10f;
    [HideInInspector]
    public int index = 0;
    public float distance = 3f;
    public float maxSpeed = 20f;
    [HideInInspector]
    public int computerLaps = 0;
    public bool isActiveC = true;
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        Instance = this;
    }
    void Update()
    {
        if (isActiveC)
        {
            transform.LookAt(points[index].transform);
            rb.AddForce(transform.forward * computerSpeed);
            if (rb.velocity.magnitude > maxSpeed)
            {
                rb.velocity = rb.velocity.normalized * maxSpeed;
            }
        }
    }
    private void DoWhenGrass()
    {
        transform.position = new Vector3(points[index - 1].transform.position.x, points[index - 1].transform.position.y + 1, points[index - 1].transform.position.z);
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
        if (other.gameObject.tag == "Checkpoints" && other.gameObject == points[index])
        {
            index++;
            if (index >= points.Length)
            {
                index = 0;
                computerLaps++;
            }
        }
    }
}