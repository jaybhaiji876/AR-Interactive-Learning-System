using UnityEngine;

public class ARTouchControls : MonoBehaviour
{
    public float rotationSpeed = 0.4f;
    public float minScale = 0.3f;
    public float maxScale = 3.0f;
    public float zoomSpeed = 0.01f;

    void Update()
    {
        // 1. ONE-FINGER SWIPE TO ROTATE
        if (Input.touchCount == 1)
        {
            Touch touch = Input.GetTouch(0);
            if (touch.phase == TouchPhase.Moved)
            {
                transform.Rotate(0f, -touch.deltaPosition.x * rotationSpeed, 0f, Space.Self);
            }
        }

        // 2. TWO-FINGER PINCH TO ZOOM
        if (Input.touchCount == 2)
        {
            Touch touchZero = Input.GetTouch(0);
            Touch touchOne = Input.GetTouch(1);

            Vector2 touchZeroPrevPos = touchZero.position - touchZero.deltaPosition;
            Vector2 touchOnePrevPos = touchOne.position - touchOne.deltaPosition;

            float prevTouchDeltaMag = (touchZeroPrevPos - touchOnePrevPos).magnitude;
            float touchDeltaMag = (touchZero.position - touchOne.position).magnitude;
            float deltaMagnitudeDiff = prevTouchDeltaMag - touchDeltaMag;

            float newScaleFactor = transform.localScale.x - (deltaMagnitudeDiff * zoomSpeed);
            newScaleFactor = Mathf.Clamp(newScaleFactor, minScale, maxScale);

            transform.localScale = new Vector3(newScaleFactor, newScaleFactor, newScaleFactor);
        }
    }
}
