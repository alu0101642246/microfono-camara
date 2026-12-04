using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class Recorder : MonoBehaviour
{
    //Declaración de una variable de tipo AudioSource para usar en el código
    AudioSource audioSource;

    // Start is called before the first frame update
    void Start()
    {
        //Recuperar el componente AudioSource que se agrega a los altavoces, se asigna a la variable de este tipo declarada anteriormente.
        audioSource = GetComponent<AudioSource>();
        //Iniciar la recogida de audio por el micrófono
        audioSource.clip = Microphone.Start("sof-soundwire Digital Microphone", true, 10, AudioSettings.outputSampleRate);

    }


    // Update is called once per frame
    void Update()
    {
        //En cada frame verificar si se ha pulsado la tecla para iniciar la recogida de audio desde el micrófono.
        if(Input.GetKey(KeyCode.R)){
            audioSource.Play();
            Debug.Log("Reproduciendo");
           
        }
        //En cada frame verificar si el usuario ha decidido parar el micrófono
        if (Input.GetKey(KeyCode.P)) {
            //Finalizar la captación de audio por el micrófono.
            Microphone.End("sof-soundwire Digital Microphone");
            audioSource.Stop();
            Debug.Log("Parado");       
        }
    }
}

