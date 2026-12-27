using UnityEngine;

public class Test : MonoBehaviour
{
    [SerializeField] Vector2 startPos;
    [SerializeField] Vector2 endPos;
    [SerializeField] float duration = 5f;

    [SerializeField] AnimationCurve curve;

    float t = 0;

    void FixedUpdate()
    {
        t += Time.fixedDeltaTime;

        // float EaseIn(float t) => t * t;
        // transform.position = Vector2.Lerp(startPos, endPos, EaseIn(t / duration));

        transform.position = Vector2.Lerp(startPos, endPos, curve.Evaluate(t / duration));
    }

    void Update()
    {
        // for (int i = 0; i < 100; i++)
        // {
        //     Debug.Log("hello world!");
        // }
    }
}
