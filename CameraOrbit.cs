using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraOrbit : MonoBehaviour
{
    public Transform target;
    public float orbitSpeed = 10f; 
    public float distance = 5f; 

    private float currentAngle = 0f;
    private float height = 0f;
    private float mouseX = 0f;
    public float heightParameter = 0.1f;
    public float mouseX_Parameter = 1.0f;
    public GameObject UserInsert;
    public GameObject Settings;

    void Update()
    {
        if (target != null)
        {
            if (!UserInsert.gameObject.activeSelf && !Settings.gameObject.activeSelf)
            {
                mouseX = Input.GetAxis("Mouse X") * mouseX_Parameter;//mouse input 
            }
            height = Mathf.Sin(Time.time) * heightParameter;
            Vector3 offset = new Vector3(0, height, -distance);
            currentAngle += orbitSpeed * Time.deltaTime + mouseX;
            Quaternion rotation = Quaternion.Euler(0, currentAngle, 0);
            transform.position = target.position + rotation * offset;
            transform.LookAt(target);
        }
    }
}