using UnityEngine;

public class FaceTracking : MonoBehaviour
{
    private OVRFaceExpressions faceComponent;

    public void Start()
    {
        // ...
        faceComponent = FindFirstObjectByType<OVRFaceExpressions>();
        // ...
    }

    // Update is called once per frame
    void Update()
    {
        float LBlinkWeight = -1.0f;
        float RBlinkWeight = -1.0f;
        if (faceComponent)
        {
            faceComponent.TryGetFaceExpressionWeight(OVRFaceExpressions.FaceExpression.EyesClosedL, out LBlinkWeight);
            faceComponent.TryGetFaceExpressionWeight(OVRFaceExpressions.FaceExpression.EyesClosedR, out RBlinkWeight);

        }
    }
}
