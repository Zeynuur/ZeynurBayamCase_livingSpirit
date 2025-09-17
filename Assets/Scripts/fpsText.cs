using UnityEngine;
using UnityEngine.UI;
using TMPro; 

public class FPSDisplayColor : MonoBehaviour
{
    public TMP_Text fpsText; 

    private float deltaTime = 0.0f;

    void Update()
    {
        // DeltaTime ile FPS hesaplama
        deltaTime += (Time.unscaledDeltaTime - deltaTime) * 0.1f;
        float fps = 1.0f / deltaTime;

        // FPS'i Text'e yaz
        fpsText.text = "FPS: " + Mathf.Ceil(fps).ToString();

        // FPS değerine göre renk ayarla
        if (fps >= 50)
            fpsText.color = Color.green;
        else if (fps >= 30)
            fpsText.color = Color.yellow;
        else
            fpsText.color = Color.red;
    }
}