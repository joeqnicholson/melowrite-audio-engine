using UnityEngine;
using UnityEngine.UI;

public abstract class Flag : MonoBehaviour
{
    public string label;
    public Font font;
    public float labelHeight = 1.6f;
    public float spinSpeed = 1080;

    private Transform labelTransform;
    private float spinRemainder;

    void Start()
    {
        GameObject labelObject = new GameObject(label);

        Canvas canvas = labelObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.WorldSpace;

        labelObject.transform.SetParent(transform.parent);
        labelObject.transform.position = transform.position + Vector3.up * labelHeight;
        labelObject.transform.localScale = Vector3.one * 0.01f;

        GameObject background = new ("Background");
        background.transform.SetParent(labelObject.transform, false);

        Image image = background.AddComponent<Image>();
        image.color = Color.black;

        HorizontalLayoutGroup layout = background.AddComponent<HorizontalLayoutGroup>();
        layout.padding = new RectOffset(16, 16, 8, 8);

        ContentSizeFitter fitter = background.AddComponent<ContentSizeFitter>();
        fitter.horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
        fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        GameObject textObject = new ("Text");
        textObject.transform.SetParent(background.transform, false);

        Text text = textObject.AddComponent<Text>();
        text.text = label;
        text.font = font;
        text.fontSize = 48;
        text.color = Color.white;
        text.alignment = TextAnchor.MiddleCenter;

        labelTransform = labelObject.transform;
    }

    void Update()
    {
        if (spinRemainder > 0)
        {
            float step = spinSpeed * Time.deltaTime;

            if (step > spinRemainder)
                step = spinRemainder;

            transform.Rotate(0, step, 0);
            spinRemainder -= step;
        }
    }

    void LateUpdate()
    {
        labelTransform.rotation = Camera.main.transform.rotation;
    }

    private void OnTriggerEnter(Collider other)
    {
        Player player = other.GetComponent<Player>();

        if (player)
        {
            spinRemainder = 360;
            Audio.PlaySpatial("UI Cozy", "success", transform.position);
            Touched();
        }
    }

    public abstract void Touched();
}
