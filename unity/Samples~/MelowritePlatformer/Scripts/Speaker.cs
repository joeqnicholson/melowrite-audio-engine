using Melowrite;
using UnityEngine;

public class Speaker : MonoBehaviour
{
    public Transform model;
    public ParticleSystem rings;
    public float bounceHeight = 0.15f;
    public Vector3 stretch = new Vector3(0.92f, 1.12f, 0.92f);

    void Start()
    {
        Audio.Music.OnBeat += Beat;
    }

    void OnDestroy()
    {
        Audio.Music.OnBeat -= Beat;
    }

    void Beat(int bar, int beat)
    {
        if (Audio.Music.Master.HasEffect<MeloSpatial>())
        {
            model.localPosition = Vector3.up * bounceHeight;
            model.localScale = stretch;
            rings.Emit(1);
        }
    }

    void Update()
    {
        float delta = Time.deltaTime;

        model.localPosition = Vector3.Lerp(model.localPosition, Vector3.zero, delta * 10);
        model.localScale = Vector3.Lerp(model.localScale, Vector3.one, delta * 10);
    }
}
