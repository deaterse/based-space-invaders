using UnityEngine;
using System.Collections;

public class EnemyShooter : MonoBehaviour
{
    [SerializeField] private GameObject _bulletPrefab;
    [SerializeField] private Transform _bulletSpawn;
    [SerializeField] private float _fireCooldown;
    [SerializeField] private int _scoreReward;

    private EnemyManager _enemyManager;
    private ScoreManager _scoreManager;
    private int _health;
    public int Health{
        get => _health;
        private set
        {
            _health = value;
            if(_health <= 0)
            {
                Die();
            }
        }
    }

    public void Init(EnemyManager enemyManager, ScoreManager scoreManager)
    {
        _enemyManager = enemyManager;
        _scoreManager = scoreManager;
    }
    private void Die()
    {
        _enemyManager.RemoveEnemy(GetComponent<EnemyShooter>());
        _scoreManager.AddScore(_scoreReward);

        Destroy(gameObject);
    }
    
    public void ChangeHealth(int value)
    {
        Health += value;
    }

    public void Fire(Vector2 _direction)
    {
        GameObject _newBullet = Instantiate(_bulletPrefab, _bulletSpawn.position, Quaternion.identity);

        _newBullet.GetComponent<BulletScript>().Init(_direction);
    }

}
