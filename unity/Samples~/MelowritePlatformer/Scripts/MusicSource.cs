using Melowrite;
using UnityEngine;

public class MusicSource : MonoBehaviour
{
    public float minDistance = 20;
    public float falloff = 1;

    void LateUpdate()
    {
        if (Audio.GameOverPlaying)
            return;

        MeloBus master = Audio.Music.Master;
        MeloSpatial spatial = master.GetEffect<MeloSpatial>();

        if (spatial == null)
        {
            spatial = master.AddEffect<MeloSpatial>();
            spatial.MinDist = minDistance;
            spatial.Falloff = falloff;
        }

        Vector3 local = Camera.main.transform.InverseTransformPoint(transform.position);
        spatial.SetPositions(0, 0, 0, local.x, local.y, -local.z);
    }
}
