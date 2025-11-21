using UnityEngine;

public class BulletScript : MonoBehaviour
{
    private Vector2 _flyDirection;
    
    [SerializeField] private float _flySpeed;
    [SerializeField] private int _damage = 10;

    public void Init(Vector2 _direction)
    {
        _flyDirection = _direction;

        if(_flyDirection == Vector2.down)
        {
            transform.rotation = Quaternion.Euler(0f, 0f, 180f);
        }
        else if(_flyDirection == Vector2.up)
        {
            transform.rotation = Quaternion.Euler(0f, 0f, 0f);
        }
    }

    private void Update()
    {
        transform.position += (Vector3) _flyDirection * _flySpeed * Time.deltaTime;
    }

    private void OnCollisionEnter2D(Collision2D _col)
    {
        if(!_col.gameObject.CompareTag("Player"))
        {
            if(_col.gameObject.CompareTag("Obstacle"))
            {
                DefendZone _defendZone = _col.gameObject.GetComponent<DefendZone>();
                _defendZone.ChangeHealth(-_damage);
            }
            else if(_col.gameObject.CompareTag("Enemy"))
            {
                EnemyShooter _enemy = _col.gameObject.GetComponent<EnemyShooter>();
                _enemy.ChangeHealth(-_damage);
            }

            Destroy(gameObject);
        }
        else
        {
            PlayerController _playerController = _col.gameObject.GetComponent<PlayerController>();

            _playerController.ChangeHealth(-_damage);
        }
    }
}
