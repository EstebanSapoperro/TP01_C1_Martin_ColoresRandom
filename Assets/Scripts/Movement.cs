using UnityEngine;

public class Movement : MonoBehaviour
{
    [SerializeField] private float velocity = 10.0f;

    private float rotation = 10f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Debug.Log("listo para moverme, yes sir");
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKey(KeyCode.W))
            transform.localPosition += new Vector3(0, velocity * Time.deltaTime, 0);

        if (Input.GetKey(KeyCode.S))
            transform.localPosition += new Vector3(0, -velocity * Time.deltaTime, 0);

        if (Input.GetKey(KeyCode.D))
            transform.localPosition += new Vector3(velocity * Time.deltaTime, 0, 0);

        if (Input.GetKey(KeyCode.A))
            transform.localPosition += new Vector3(-velocity * Time.deltaTime, 0, 0);

        if (Input.GetKeyDown(KeyCode.E))
            transform.Rotate(new Vector3(0, 0, rotation));

        if (Input.GetKeyDown(KeyCode.Q))
            transform.Rotate(new Vector3(0,0, -rotation));



    }
}
