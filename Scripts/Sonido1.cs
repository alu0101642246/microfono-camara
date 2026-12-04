using UnityEngine;

public class Sonido1 : MonoBehaviour
{
    public AudioClip clip;
    AudioSource audio;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Objetivo.OnMiEvento += miRespuesta;
        audio = GetComponent<AudioSource>();
        audio.clip = clip;
    }

    // Update is called once per frame
    void Update()
    {

    }

    void miRespuesta()
    {
        audio.Play();
        Debug.Log("Se ha reproducido");
    }

    void OnDestroy()
    {
        Objetivo.OnMiEvento -= miRespuesta;
    }
}
