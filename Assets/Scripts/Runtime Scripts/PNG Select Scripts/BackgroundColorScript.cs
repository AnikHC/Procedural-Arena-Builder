using UnityEngine;
using UnityEngine.UI;

public class BackgroundColorScript : MonoBehaviour
{
    [SerializeField] private Slider hue;
    [SerializeField] private Slider saturation;
    [SerializeField] private Slider value;
    [SerializeField] private new Camera camera;

    private void Update()
    {
        camera.backgroundColor = Color.HSVToRGB(hue.value,saturation.value,value.value);  
    }
}
