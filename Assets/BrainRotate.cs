using UnityEngine;
using TMPro;

public class BrainRotate : MonoBehaviour
{
    public float rotationSpeed = 30f;

    public TMP_Text buttonText;

    private bool isRotating = false;

    void Start()
    {
        buttonText.text = "Rotate Brain";
    }

    void Update()
{
    if (isRotating)
    {
        transform.Rotate(
            Vector3.up,
            rotationSpeed * Time.deltaTime,
            Space.World
        );
    }
}

    public void ToggleRotation()
{
    isRotating = !isRotating;

    Debug.Log("Rotate Button Pressed. Rotating = " + isRotating);

    if (isRotating)
        buttonText.text = "Stop Rotation";
    else
        buttonText.text = "Rotate Brain";
}
}