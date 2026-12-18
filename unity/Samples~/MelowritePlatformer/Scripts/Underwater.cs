using UnityEngine;

public class Underwater : MonoBehaviour
{
    void Update()
    {
        float amount = Audio.Underwater;

        Shader.SetGlobalFloat("_Underwater", float.IsNaN(amount) ? 0 : amount);
    }
}
