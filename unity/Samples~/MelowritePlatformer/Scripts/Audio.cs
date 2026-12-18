using Melowrite;
using UnityEngine;

public class Audio : MonoBehaviour
{
    public MeloFile sounds;
    public MeloFile music;
    public MeloFile gameOver;
    public MeloFile mix;

    static Audio instance;

    MeloInstance soundsInstance;
    MeloInstance musicInstance;
    MeloInstance gameOverInstance;
    MeloInstance uiInstance;
    MeloMix musicMix;
    MeloMix soundsMix;

    void Awake()
    {
        if (instance != null)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);

        soundsInstance = Melo.Load(sounds);
        musicInstance = Melo.Load(music);
        gameOverInstance = Melo.Load(gameOver);
        uiInstance = Melo.Load(sounds);
        musicMix = musicInstance.LoadMix(mix);
        soundsMix = soundsInstance.LoadMix(mix);
        musicInstance.PlayChunk();
    }

    public static void Play(string track, string pad)
    {
        instance.soundsInstance.TriggerPad(track, pad);
    }

    public static void PlayUI(string pad)
    {
        instance.uiInstance.TriggerPad("UI Cozy", pad);
    }

    public static void PlaySpatial(string track, string pad, Vector3 position)
    {
        instance.soundsInstance.TriggerSpatialPad(track, pad, position.x, position.y, -position.z);
    }

    public static void SetSpeed(float speed)
    {
        instance.musicInstance.Speed = speed;
    }

    public static void SetHeadphones(float value)
    {
        instance.musicMix.SetGameParam("headphones", value);
        instance.soundsMix.SetGameParam("headphones", value);
    }

    public static MeloFile PlayGameOver()
    {
        MeloInstance music = instance.musicInstance;
        MeloFile song = music.File;

        instance.gameOverInstance.CopyInstrumentsFrom(music);
        music.SwitchSong(instance.gameOverInstance, 0, MeloSwitch.Now);
        music.PlayChunk(0, false);

        return song;
    }

    public static void EndGameOver(MeloFile song)
    {
        instance.musicInstance.SwitchSong(song, 0, MeloSwitch.Now);
    }

    public static MeloInstance Music
    {
        get { return instance.musicInstance; }
    }

    public static bool GameOverPlaying
    {
        get { return instance.musicInstance.File == instance.gameOver; }
    }

    public static float Underwater
    {
        get { return instance.musicMix.GetGameParam("underwater"); }
        set
        {
            instance.musicMix.SetGameParam("underwater", value);
            instance.soundsMix.SetGameParam("underwater", value);
        }
    }

}
