using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float _force = 5f;
    [SerializeField] private float _speed = 5f;
    [SerializeField] private float _mass = 1f;

    private Rigidbody _rb;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody>();
    }

    private void FixedUpdate()
    {
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");
        Vector3 move = new Vector3(h, 0f, v) * _speed;

        if (_rb != null)
            _rb.AddForce(move * _force);
        else
            transform.Translate(move * Time.fixedDeltaTime, Space.World);
    }
}