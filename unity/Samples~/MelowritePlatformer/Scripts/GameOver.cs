using Melowrite;
using UnityEngine;

public class GameOver : MonoBehaviour
{
    public float fadeTime = 1;

    CanvasGroup group;
    MeloFile song;

    public void Show()
    {
        if (gameObject.activeSelf)
            return;

        gameObject.SetActive(true);
        group = GetComponent<CanvasGroup>();
        group.alpha = 0;
        song = Audio.PlayGameOver();
    }

    void Update()
    {
        if (Time.timeScale == 0f)
            return;

        group.alpha = Mathf.MoveTowards(group.alpha, 1, Time.deltaTime / fadeTime);

        if (Input.GetKeyDown(KeyCode.Space))
        {
            Audio.EndGameOver(song);
            Player.Reload();
        }
    }
}
