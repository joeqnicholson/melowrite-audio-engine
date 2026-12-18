using Melowrite;

public class Headphones : Pickup
{
    protected override void Swap(Player player)
    {
        player.headphones.SetActive(true);
        music.enabled = false;
        Audio.Music.Master.RemoveEffect<MeloSpatial>();
        Audio.SetHeadphones(1);
    }
}
