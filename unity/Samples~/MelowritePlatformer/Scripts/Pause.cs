using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class Pause : MonoBehaviour
{
    public GameObject menu;
    public Button resume;
    public Button quit;

    GameObject selected;

    void Start()
    {
        menu.SetActive(false);

        resume.onClick.AddListener(Toggle);
        quit.onClick.AddListener(Quit);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
            Toggle();

        GameObject current = EventSystem.current.currentSelectedGameObject;

        if (current != null && current != selected)
            Audio.PlayUI("select");

        selected = current;
    }

    void Toggle()
    {
        bool paused = !menu.activeSelf;

        menu.SetActive(paused);
        Time.timeScale = paused ? 0f : 1f;
        Cursor.lockState = paused ? CursorLockMode.None : CursorLockMode.Locked;

        if (paused)
        {
            resume.Select();
        }
        else
        {
            EventSystem.current.SetSelectedGameObject(null);
            Audio.PlayUI("close");
        }
    }

    void Quit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
