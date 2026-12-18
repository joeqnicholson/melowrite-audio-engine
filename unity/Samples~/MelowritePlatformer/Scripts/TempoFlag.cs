using UnityEngine;

public class TempoFlag : Flag
{
    public float speed = 1;

    public override void Touched()
    {
        Audio.SetSpeed(speed);
    }
}
