using UnityEngine;

public class CameraController : MonoBehaviour
{
    public GameObject target; // also [SerializeField]
    Vector3 prevPos;

    float shakeDuration = 0f;
    float shakeTimeLeft = 0f;
    float shakeStrength = 1f;

    void Awake()
    {
        prevPos = transform.position;
    }

    public void Shake(float duration, float strength)
    {
        shakeDuration = shakeTimeLeft = duration;
        shakeStrength = strength;
    }

    void LateUpdate()
    {
        Vector3 newPos = prevPos;
        if (target)
        {
            newPos = target.transform.position;
            newPos.z = transform.position.z;
        }
        transform.position = prevPos = newPos;

        if (shakeTimeLeft <= 0f)
        {
            return;
        }
        float fade = shakeTimeLeft / shakeDuration;
        Vector3 offset = Random.insideUnitCircle * shakeStrength * fade;
        transform.position += offset;
        shakeTimeLeft -= Time.deltaTime; // subtracted after shake, to not get negative values
    }
}
