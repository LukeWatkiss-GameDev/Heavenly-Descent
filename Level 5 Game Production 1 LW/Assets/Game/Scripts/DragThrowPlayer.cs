using UnityEngine;

public class DragThrowPlayer : MonoBehaviour
{
    public Vector3 throwVector;
    Rigidbody rb;
    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void OnMouseDown()
    {
        Debug.Log("mouse click");
        CalculateThrow();
    }

    void OnMouseDrag()
    {
        Debug.Log("mouse drag");
        CalculateThrow();
    }
    // Update is called once per frame
    void Update()
    {
        
    }

    void CalculateThrow()
    {
        Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);

        Vector2 distance = mousePos - transform.position;

        throwVector = -distance.normalized*100;
    }

    void OnMouseUp()
    {
        Throw();
    }

    void Throw()
    {
        rb.AddForce(throwVector *2);
    }
}
