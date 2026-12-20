using Melowrite;

public class SwapFlag : Flag
{
    public MeloFile song1;
    public MeloFile song2;

    public override void Touched()
    {
        MeloInstance original = Melo.Load(Audio.Music.File);
        bool swapped = Audio.Music.Track(0).Instrument != original.Track(0).Instrument;
        original.Unload();

        if (swapped)
            Audio.Music.CopyInstrumentsFrom(Audio.Music.File, 1);
        else if (Audio.Music.File == song1)
            Audio.Music.CopyInstrumentsFrom(song2, 1);
        else
            Audio.Music.CopyInstrumentsFrom(song1, 1);
    }
}
