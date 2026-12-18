public class UnderwaterFlag : Flag
{
    public override void Touched()
    {
        Audio.Underwater = Audio.Underwater > 0.5f ? 0 : 1;
    }
}
