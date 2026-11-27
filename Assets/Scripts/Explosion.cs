using UnityEngine;
using UnityEngine.InputSystem;

public class Explosion : MonoBehaviour
{
    InputSystem_Actions controls;
    InputAction explode;
    Camera cam;

    void Awake()
    {

        controls = new InputSystem_Actions();
        // controls.Enable(); // can be ignored due to OnEnable method
        explode = controls.Player.Jump;
    }

    void Start()
    {
        cam = Camera.main;
        // cam.GetComponent<CameraController>().Shake(0.2f, 0.2f);
    }

    void Update()
    {
        if (explode.WasPressedThisFrame())
        {
            Debug.Log("Explode");
            GetComponent<ParticleSystem>().Play();
            cam.GetComponent<CameraController>().Shake(0.2f, 0.2f);
        }
    }

    void OnEnable()
    {
        controls.Enable();
    }

    void OnDisable()
    {
        controls.Disable();
    }

    void OnDestroy()
    {
        controls.Dispose();
    }
}
