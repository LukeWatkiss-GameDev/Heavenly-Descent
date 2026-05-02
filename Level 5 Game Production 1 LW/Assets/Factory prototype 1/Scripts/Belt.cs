using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Belt : MonoBehaviour
{
    public Transform endPoint;
    public float beltSpeed;

    void OnTriggerStay(Collider other)
    {
        //Debug.Log("moving : " + other);
        other.transform.position = Vector3.MoveTowards(other.transform.position, endPoint.position, beltSpeed * Time.deltaTime);
    }
}
