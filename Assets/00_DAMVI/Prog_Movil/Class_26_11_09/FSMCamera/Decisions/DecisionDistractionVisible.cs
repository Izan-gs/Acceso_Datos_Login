using UnityEngine;

[CreateAssetMenu(
    fileName = "Dec_DistractionVisible.asset",
    menuName = "FSM/Camera/Decisions/Distraction Visible"
)]
public class DecisionDistractionVisible : FSMDecision
{
    public override bool Decide(FSMController controller)
    {
        FSMCameraController camera = controller.GetComponent<FSMCameraController>();

        bool isVisible = false;

        if (camera != null && camera.cameraTransform != null && camera.distractionPoint != null)
        {
            if (camera.distractionPoint.gameObject.activeInHierarchy)
            {
                Vector3 direction = camera.distractionPoint.position - camera.cameraTransform.position;

                float distance = direction.magnitude;

                float dot = Vector3.Dot(
                    camera.cameraTransform.forward,
                    direction.normalized
                );

                float minDot = Mathf.Cos(camera.fieldOfView * 0.5f * Mathf.Deg2Rad);

                isVisible = distance <= camera.viewDistance && dot >= minDot;
            }
        }

        return isVisible;
    }
}
