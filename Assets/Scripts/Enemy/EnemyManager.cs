using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class EnemyManager : MonoBehaviour
{
    private EnemyShooter[,] _enemiesGrid = new EnemyShooter[3, 7];
    private float _fireCooldown = 3f;

    [SerializeField] private List<GameObject> _enemyPrefabs = new List<GameObject>();
    [SerializeField] private ScoreManager _scoreManager;
    [SerializeField] private EnemyMovement _enemyMovement;

    private void Start()
    {
        SpawnEnemies();
    }

    IEnumerator FindingFire()
    {
        while(true)
        {
            EnemyShooter randomEnemy = RandomEnemy();
            
            if(randomEnemy != null)
            {
                randomEnemy.Fire(Vector2.down);
            }
            else
            {
                _enemyMovement.AddSpeed(0.1f);
                _fireCooldown -= 0.1f;
                
                SpawnEnemies();
            }


            yield return new WaitForSeconds(_fireCooldown);
        }
    }

    private void SpawnEnemies()
    {
        StopAllCoroutines();

        int _rows = _enemiesGrid.GetLength(0);
        int _columns =_enemiesGrid.GetLength(1);

        float _spacing = 1.5f;
        float _totalWidth = (_columns - 1) * 1.5f;

        float _startX = -_totalWidth / 2;
        float _startY = transform.position.y;

        for(int _row = 0; _row < _rows; _row++)
        {
            for(int _col = 0; _col < _columns; _col++)
            {
                Vector2 _enemyPosition = new Vector2(_startX + _col * 1.5f, _startY - _row * 1.5f);

                EnemyShooter _newEnemy = NewEnemy(_enemyPosition, _enemyPrefabs[_row]);

                _enemiesGrid[_row, _col] = _newEnemy;
            }
        }

        StartCoroutine(FindingFire());
    }

    private EnemyShooter NewEnemy(Vector2 position, GameObject prefab)
    {
        GameObject _newEnemy = Instantiate(prefab, position, Quaternion.identity);

        _newEnemy.GetComponent<EnemyShooter>().Init(GetComponent<EnemyManager>(), _scoreManager);
        _newEnemy.transform.parent = this.transform;

        return _newEnemy.GetComponent<EnemyShooter>();
    }

    private EnemyShooter RandomEnemy()
    {
        int _rows = _enemiesGrid.GetLength(0);
        int _columns = _enemiesGrid.GetLength(1);

        List<EnemyShooter> _exposedEnemies = new List<EnemyShooter>();
        
        for (int _row = 0; _row < _rows; _row++)
        {
            for (int _col = 0; _col < _columns; _col++)
            {
                if (_enemiesGrid[_row, _col] != null)
                {
                    bool _isExposed = IsEnemyExposed(_row, _col);

                    if (_isExposed)
                    {
                        _exposedEnemies.Add(_enemiesGrid[_row, _col]);
                    }
                }
            }
        }

        return _exposedEnemies.Count > 0 ? 
            _exposedEnemies[Random.Range(0, _exposedEnemies.Count)] : 
            null;
    }

    public void RemoveEnemy(EnemyShooter enemy)
    {
        for (int _row = 0; _row < _enemiesGrid.GetLength(0); _row++)
        {
            for (int _col = 0; _col < _enemiesGrid.GetLength(1); _col++)
            {
                if (_enemiesGrid[_row, _col] == enemy)
                {
                    _enemiesGrid[_row, _col] = null;
                    return;
                }
            }
        }
    }

    private bool IsEnemyExposed(int row, int col)
    {
        if (row == _enemiesGrid.GetLength(0) - 1) 
            return true;

        for (int checkRow = row + 1; checkRow < _enemiesGrid.GetLength(0); checkRow++)
        {
            if (_enemiesGrid[checkRow, col] != null)
            {
                return false;
            }
        }

        return true;
    }
}
