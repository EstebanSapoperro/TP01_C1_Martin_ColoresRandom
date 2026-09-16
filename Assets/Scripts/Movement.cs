using UnityEngine;

// Error: la consigna pide un segundo sprite que reutilice ESTE mismo script movido con las flechas, y en la escena SampleScene.unity solo hay un objeto 'Square'.
// Duplica el sprite en la escena, ponele el mismo componente Movement y expone las teclas como [SerializeField] private KeyCode para configurar WASD en uno y las flechas en el otro.
public class Movement : MonoBehaviour
{
    [SerializeField] private float velocity = 10.0f;

    private float rotation = 10f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Warning: Debug.Log de depuracion en la entrega.
        // Borralo, o envolvelo en #if UNITY_EDITOR ... #endif si lo queres conservar para probar.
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
