using UnityEngine;

public class Glow : MonoBehaviour
{
    public GameObject effects;
    public ParticleSystem firstGlow;
    public ParticleSystem secondGlow;
    public ParticleSystem[] starSystems;
    public float scale = 0.5f;

    float starTimer;
    float starInterval;
    bool collected;

    void Awake()
    {
        starInterval = Random.Range(0.025f, 0.065f);
    }

    void Update()
    {
        if (!collected && starSystems.Length > 0)
        {
            starTimer += Time.deltaTime;

            while (starTimer >= starInterval)
            {
                starTimer -= starInterval;
                starSystems[Random.Range(0, starSystems.Length)].Emit(1);
                starInterval = Random.Range(0.025f, 0.065f);
            }
        }
    }

    public void Collect()
    {
        if (!collected)
        {
            collected = true;
            effects.transform.SetParent(null, true);

            Stop(firstGlow);
            Stop(secondGlow);

            foreach (ParticleSystem star in starSystems)
                Stop(star);

            Burst(firstGlow, 4, 6);
            Burst(secondGlow, 4.8f, 6);

            if (starSystems.Length > 0)
            {
                int count = Random.Range(55, 76);

                for (int i = 0; i < count; i++)
                {
                    ParticleSystem.EmitParams particle = new ParticleSystem.EmitParams();
                    particle.startSize = Random.Range(1.8f, 2.6f) * scale;
                    starSystems[Random.Range(0, starSystems.Length)].Emit(particle, 1);
                }
            }

            Destroy(effects, 4);
        }
    }

    static void Stop(ParticleSystem system)
    {
        ParticleSystem.EmissionModule emission = system.emission;
        emission.rateOverTime = 0;
    }

    void Burst(ParticleSystem system, float size, int count)
    {
        ParticleSystem.EmitParams particle = new ParticleSystem.EmitParams();
        particle.startSize = size * scale;
        system.Emit(particle, count);
    }
}
