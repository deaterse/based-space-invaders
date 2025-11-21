using UnityEngine;
using System;

using ChainSafe.Gaming.UnityPackage;
using ChainSafe.Gaming.UnityPackage.Connection;
using ChainSafe.Gaming.Web3;

public class InitializeGame : MonoBehaviour
{
    [SerializeField] private GameObject _startButton;

    private bool _isStarted;

    private void Update()
    {
        if (Web3Unity.Connected && !_isStarted)
        {
            InitGame();
        }
    }

    private void InitGame()
    {
        _startButton.SetActive(true);
        _isStarted = true;
    }
}



