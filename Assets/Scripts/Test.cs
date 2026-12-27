using UnityEngine;

public class Test : MonoBehaviour
{
    [SerializeField] Vector2 startPos;
    [SerializeField] Vector2 endPos;
    [SerializeField] float duration = 5f;
    [SerializeField] AnimationCurve curve;
    float t = 0f;

    void FixedUpdate()
    {
        t += Time.fixedDeltaTime;

        // float EaseIn(float t) => t * t;
        // transform.position = Vector2.Lerp(startPos, endPos, EaseIn(t / duration));

        // // !!! Lerp - also clamps values from 0 to 1, so to bypass lets use math !!!
        // transform.position = Vector2.Lerp(startPos, endPos, curve.Evaluate(t / duration));

        transform.position = (endPos - startPos) * curve.Evaluate(t / duration) + startPos;
    }

    void Update()
    {
        // for (int i = 0; i < 100; i++)
        // {
        //     Debug.Log("hello world!");
        // }
    }
}
