using UnityEngine;
using System.Collections;

public class PlayerController : MonoBehaviour
{
    private bool _isMoving;
    private Vector2 _targetPosition;
    private int _health = 100;
    
    public int Health
    {
        get => _health;
        private set
        {
            _health = value;

            if(value <= 0)
            {
                Die();
            }
        }
    }

    [SerializeField] private LayerMask _blockingLayer;
    [SerializeField] private float _horizontalSpeed;

    private void Update()
    {
        if(_isMoving) return;

        Vector2 _move = Vector2.zero;
        if(Input.GetKey(KeyCode.D))
        {
            _move = Vector2.right;
        }
        else if(Input.GetKey(KeyCode.A))
        {
            _move = Vector2.left;
        }

        if(_move != Vector2.zero)
        {
            Moving(_move);
        }
    }

    private void Die()
    {
        Destroy(gameObject);
    }

    public void ChangeHealth(int value)
    {
        Health += value;
    }

    private void Moving(Vector2 direction)
    {
        _targetPosition = new Vector2(transform.position.x, transform.position.y) + direction;

        Collider2D _hit = Physics2D.OverlapPoint(_targetPosition, _blockingLayer);
        
        if(_hit == null || _hit.gameObject == gameObject)
        {
            StartCoroutine(MoveTranslate());
        }
    }

    private IEnumerator MoveTranslate()
    {
        _isMoving = true;

        while(Vector2.Distance(transform.position, _targetPosition) > 0.01f)
        {
            transform.position = Vector2.MoveTowards(transform.position, _targetPosition, _horizontalSpeed * Time.deltaTime);

            yield return null;
        }
        transform.position = _targetPosition;

        _isMoving = false;
    }
}
