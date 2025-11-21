using UnityEngine;
using System.Collections;

public class PlayerShooter : MonoBehaviour
{
    [SerializeField] protected GameObject _bulletPrefab;
    [SerializeField] protected float _fireCooldown;
    
    private bool _canFire = true;

    private void Update()
    {
        if(Input.GetMouseButtonDown(0) && _canFire)
        {
            Fire(Vector2.up);
        }
    }

    private void Fire(Vector2 _direction)
    {
        _canFire = false;

        GameObject _newBullet = Instantiate(_bulletPrefab, transform.position, Quaternion.identity);
        _newBullet.GetComponent<BulletScript>().Init(_direction);
        
        StartCoroutine(CooldownTimer());
    }

    private IEnumerator CooldownTimer()
    {
        yield return new WaitForSeconds(_fireCooldown);

        _canFire = true;
    }
}
