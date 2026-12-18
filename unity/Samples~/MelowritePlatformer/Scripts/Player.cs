using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

public class Player : MonoBehaviour
{
    public UnityEvent<int> coinCollected;

    public PlayerCamera playerCamera;
    public Transform model;
    public Animation animations;
    public GameObject headphones;
    public GameOver gameOver;
    public ParticleSystem particlesTrail;

    public float movementSpeed = 4.2f;
    public float jumpStrength = 7f;

    CharacterController controller;
    Vector3 movementVelocity;
    Vector3 velocity;
    float rotationDirection;
    float gravity;

    bool previouslyFloored;
    int footstep;
    string surface = "grass";

    bool jumpSingle = true;
    bool jumpDouble = true;

    int coins;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        Audio.SetHeadphones(0);
    }

    void Update()
    {
        if (Time.timeScale == 0f)
            return;

        float delta = Time.deltaTime;

        HandleControls();
        HandleGravity(delta);

        HandleEffects();

        Vector3 applied = Vector3.Lerp(velocity, movementVelocity, delta * 10);
        applied.y = -gravity;

        velocity = applied;
        controller.Move(velocity * delta);

        if (new Vector2(velocity.z, velocity.x).magnitude > 0)
            rotationDirection = Mathf.Atan2(velocity.x, velocity.z) * Mathf.Rad2Deg;

        transform.rotation = Quaternion.Euler(0, Mathf.LerpAngle(transform.eulerAngles.y, rotationDirection, delta * 10), 0);

        if (transform.position.y < -10)
            gameOver.Show();

        model.localScale = Vector3.Lerp(model.localScale, Vector3.one, delta * 10);

        if (controller.isGrounded && gravity > 2 && !previouslyFloored)
        {
            model.localScale = new Vector3(1.25f, 0.75f, 1.25f);
            Audio.PlaySpatial("Landing", surface, transform.position);
        }

        previouslyFloored = controller.isGrounded;
    }

    void HandleEffects()
    {
        ParticleSystem.EmissionModule trail = particlesTrail.emission;
        trail.enabled = false;

        if (controller.isGrounded)
        {
            AnimationState walk = animations["walk"];
            float speedFactor = new Vector2(velocity.x, velocity.z).magnitude / movementSpeed;

            if (speedFactor > 0.05f)
            {
                if (!animations.IsPlaying("walk"))
                    animations.CrossFade("walk", 0.1f);

                if (speedFactor > 0.3f)
                {
                    int step = (int)(Mathf.Repeat(walk.normalizedTime, 1f) * 2);

                    if (step != footstep)
                    {
                        footstep = step;
                        Audio.PlaySpatial("Footsteps", surface, transform.position);
                    }
                }

                if (speedFactor > 0.75f)
                    trail.enabled = true;
            }
            else if (!animations.IsPlaying("idle"))
            {
                animations.CrossFade("idle", 0.1f);
            }

            walk.speed = speedFactor;
        }
        else if (!animations.IsPlaying("jump"))
        {
            animations.CrossFade("jump", 0.1f);
        }
    }

    void HandleControls()
    {
        Vector3 input = Vector3.zero;

        input.x = Axis(KeyCode.A, KeyCode.D);
        input.z = Axis(KeyCode.S, KeyCode.W);

        input = Quaternion.Euler(0, playerCamera.transform.eulerAngles.y, 0) * input;

        if (input.magnitude > 1)
            input.Normalize();

        movementVelocity = input * movementSpeed;

        if (Input.GetKeyDown(KeyCode.Space) && (jumpSingle || jumpDouble))
            Jump();
    }

    void HandleGravity(float delta)
    {
        if (gravity > 0 && controller.isGrounded)
        {
            jumpSingle = true;
            gravity = 0;
        }

        gravity += 25 * delta;
    }

    void Jump()
    {
        Audio.PlaySpatial("Jump", surface, transform.position);

        gravity = -jumpStrength;

        model.localScale = new Vector3(0.5f, 1.5f, 0.5f);

        if (jumpSingle)
        {
            jumpSingle = false;
            jumpDouble = true;
        }
        else
        {
            jumpDouble = false;
        }
    }

    void OnControllerColliderHit(ControllerColliderHit hit)
    {
        if (hit.normal.y > 0.5f)
            surface = hit.collider.sharedMaterial != null ? hit.collider.sharedMaterial.name : "grass";
    }

    public void CollectCoin()
    {
        coins += 1;

        coinCollected.Invoke(coins);
    }

    public static void Reload()
    {
        Scene scene = SceneManager.GetActiveScene();
#if UNITY_EDITOR
        UnityEditor.SceneManagement.EditorSceneManager.LoadSceneInPlayMode(scene.path, new LoadSceneParameters(LoadSceneMode.Single));
#else
        SceneManager.LoadScene(scene.name);
#endif
    }

    static float Axis(KeyCode negative, KeyCode positive)
    {
        return (Input.GetKey(positive) ? 1f : 0f) - (Input.GetKey(negative) ? 1f : 0f);
    }
}
