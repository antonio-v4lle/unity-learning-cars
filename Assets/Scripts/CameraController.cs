using UnityEngine;

public class CameraController : MonoBehaviour
{
    public GameObject objective;

    public Vector3 offset = new(0, 5, -7);

    // Start is called before the first frame update
    private void Start()
    {
    }

    // Update is called once per frame
    private void Update()
    {
        transform.position = objective.transform.position + offset;
    }
}