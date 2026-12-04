using UnityEngine;

public class Objetivo : MonoBehaviour
{
    public delegate void mensaje();
    public static event mensaje OnMiEvento;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Cubo"))
        {
            Debug.Log("El cubo llegó al objetivo");
            OnMiEvento();
        }
    }
}
