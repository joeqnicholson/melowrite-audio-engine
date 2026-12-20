using UnityEngine;

public abstract class Pickup : MonoBehaviour
{
    public MusicSource music;
    public Pickup other;

    void OnTriggerEnter(Collider collider)
    {
        Player player = collider.GetComponent<Player>();

        if (player != null)
        {
            Audio.PlayUI("confirm");
            Swap(player);
            gameObject.SetActive(false);
            other.gameObject.SetActive(true);
        }
    }

    void Update()
    {
        transform.Rotate(0, 2 * Mathf.Rad2Deg * Time.deltaTime, 0);
    }

    protected abstract void Swap(Player player);
}
