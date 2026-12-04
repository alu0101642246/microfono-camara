using UnityEngine;

public class TV : MonoBehaviour
{
    Material tvMaterial;
    WebCamTexture webcamTexture;
    string savePath;
    int captureCounter = 1;

    void Start()
    {
        tvMaterial = GetComponent<Renderer>().material;
        webcamTexture = new WebCamTexture(WebCamTexture.devices[0].name);
        savePath = Application.persistentDataPath + "/";
        Debug.Log(webcamTexture.deviceName);
    }

    void Update()
    {
        if (Input.GetKey("s"))
        {
            tvMaterial.mainTexture = webcamTexture;
            webcamTexture.Play();
        }

        if (Input.GetKey("p"))
            webcamTexture.Stop();

        if (Input.GetKeyDown("x"))
        {
            Texture2D snapshot = new Texture2D(webcamTexture.width, webcamTexture.height);
            snapshot.SetPixels(webcamTexture.GetPixels());
            snapshot.Apply();
            System.IO.File.WriteAllBytes(savePath + captureCounter++ + ".png", snapshot.EncodeToPNG());
        }
    }
}
