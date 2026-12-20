using Melowrite;
using UnityEngine;

public class SongFlag : Flag
{
    public MeloFile song1;
    public MeloFile song2;

    public override void Touched()
    {
        if (Audio.Music.File == song1)
            Audio.Music.SwitchSongCrossfade(song2, 0, 1, MeloSwitch.Beat);
        else
            Audio.Music.SwitchSongCrossfade(song1, 0, 1, MeloSwitch.Beat);
    }
}
