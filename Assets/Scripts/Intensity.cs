using UnityEngine;

public class Intensity : MonoBehaviour
{
    float v = 1f;

    public Light[] lights;
    public Material materialLuz;

    void Start()
    {

    }

    void Update()
    {
        float val = Mathf.PerlinNoise(Time.time * v, Time.time * v);
        materialLuz.SetColor("_EmissionColor", new Color(val, val, val));
        foreach (Light l in lights)
        {
            l.intensity = val;
        }
        
    }
}
