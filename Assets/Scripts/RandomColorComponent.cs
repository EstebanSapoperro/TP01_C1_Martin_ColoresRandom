using UnityEngine;

public class RandomColorComponent : MonoBehaviour
{
    // Suggestion: 'expantion' esta mal escrito, va 'expansion'. Y 'ActualColor' arranca en mayuscula siendo un campo privado.
    // Renombralos a 'expansion' y 'spriteRenderer' para respetar camelCase y decir que es cada cosa.
    [SerializeField] private float expantion = 0.5f;
    [SerializeField] private SpriteRenderer ActualColor;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ActualColor = GetComponent<SpriteRenderer>();
    }

    // Update is called once per frame
    void Update()
    {


        if (Input.GetKeyDown(KeyCode.R))
        {
            
            
            // Suggestion: el cambio de escala es una prueba tuya, no lo pide la consigna, y queda mezclado con el cambio de color.
            // Si lo queres dejar, separalo en otro script (por ejemplo ScalePulse) asi este archivo hace una sola cosa.
            //aqui queria probar como funcionaba con otras propiedades, como la rotacion, o la escala
           transform.localScale += new Vector3(expantion, expantion, 0);


        }

        //  y aqui regreso a la escala anterior con el keyup, el anterior lo hice con el keydown
        if (Input.GetKeyUp(KeyCode.R))
        { 

            transform.localScale -= new Vector3(expantion, expantion, 0);
            ActualColor.color = new Color(Random.value, Random.value, Random.value);
        }

    }
}
