using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Range(0, 10)] [SerializeField] [Tooltip("Aceleración máxima")]
    public float maxCelerity = 10f; // 0-120 km/h en 10 segundos

    [Range(1, 200)] [SerializeField] [Tooltip("Velocidad máxima")]
    public float maxSpeed = 120f; // 120 Km/h : 33.33 m/s

    private float _celerity;

    private float _speed;

    private float horizontalInput, verticalInput;

    // Start is called before the first frame update
    private void Start()
    {
        // Edit from external IDE
    }

    // Update is called once per frame
    private void Update()
    {
        horizontalInput = Input.GetAxis("Horizontal");
        verticalInput = Input.GetAxis("Vertical");

        Debug.Log("[input] horizontal: " + horizontalInput);
        Debug.Log("[input] vertical: " + verticalInput);

        if (verticalInput > 0.3f || verticalInput < -0.3f)
        {
            if (verticalInput > 0f)
            {
                if (_celerity + verticalInput < maxCelerity)
                    _celerity += verticalInput;
                else
                    _celerity = maxCelerity;
            }
            else
            {
                if (_celerity + verticalInput > maxCelerity * -1)
                    _celerity += verticalInput;
                else
                    _celerity = maxCelerity * -1;
            }
        }
        else
        {
            if (_celerity - 1 > 0f)
                _celerity--;
            else if (_celerity - 1 < 0f) _celerity = 0f;
        }

        Debug.Log("[mov] Celeration: " + _celerity);

        _speed = _celerity * Time.deltaTime;

        Debug.Log("[mov] Speed: " + _speed);

        transform.Translate(_speed * Vector3.forward);

        if (_speed > 0.01f || _speed < -0.0f) transform.Rotate(_speed * Vector3.up * horizontalInput);
    }
}