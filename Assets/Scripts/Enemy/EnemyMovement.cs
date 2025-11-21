using UnityEngine;
using System.Collections.Generic;

public class EnemyMovement : MonoBehaviour
{
    [SerializeField] private float _speed = 1f;

    private Rigidbody2D _rb;
    private int _direction = 1;

    private void Init()
    {
        _rb = GetComponent<Rigidbody2D>();
    }

    private void Start()
    {
        Init();
    }

    private void FixedUpdate()
    {
        _rb.linearVelocity = new Vector2(_speed * _direction, _rb.linearVelocity.y);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.CompareTag("Obstacle"))
        {
            _direction *= -1;
        }
    }

    public void AddSpeed(float value)
    {
        _speed += value;
    }
}
