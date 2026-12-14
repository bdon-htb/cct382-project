using UnityEngine;
using UnityEngine.InputSystem;

#if UNITY_EDITOR
[UnityEditor.InitializeOnLoad]
#endif
public class StickResponseProcessor : InputProcessor<Vector2>
{
    public float exponent = 2f;

    public override Vector2 Process(Vector2 value, InputControl control)
    {
        float magnitude = Mathf.Clamp01(value.magnitude);

        return value.normalized * Mathf.Pow(magnitude, exponent);
    }

    static StickResponseProcessor()
    {
        InputSystem.RegisterProcessor<StickResponseProcessor>();
    }

    [RuntimeInitializeOnLoadMethod(
        RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Initialize() { }
}