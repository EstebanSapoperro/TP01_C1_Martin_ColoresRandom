using UnityEngine;

public class RandomColorComponent : MonoBehaviour
{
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
