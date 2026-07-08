using UnityEngine;

public class Spinner : MonoBehaviour
{
    public Vector3 rotateAngles;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Update()
    {
        transform.Rotate(rotateAngles);
    }
}
