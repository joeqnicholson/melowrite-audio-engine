public class SpeakerPickup : Pickup
{
    protected override void Swap(Player player)
    {
        player.headphones.SetActive(false);
        music.enabled = true;
        Audio.SetHeadphones(0);
    }
}
