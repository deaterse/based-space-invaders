using UnityEngine;

public class DefendZone : MonoBehaviour
{
    [SerializeField] private int _health;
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

    private void Die()
    {
        Destroy(gameObject);
    }

    public void ChangeHealth(int value)
    {
        Health += value;
    }
}
