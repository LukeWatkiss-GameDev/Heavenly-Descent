using UnityEngine;

public class RagdollOnOff : MonoBehaviour
{
    Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.isKinematic = true;
    }


    public void RagdollOn()
    {
        rb.isKinematic = false;
    }
    public void RagdollOff()
    {
        rb.isKinematic = true;
    }
}
