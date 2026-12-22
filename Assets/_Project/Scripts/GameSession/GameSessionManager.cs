using Models;
using Castle;
using Enemies;
using Economy;
using Input;
using Config;
using Towers;
using System;
using UnityEngine;
using Zenject;

namespace GameSession
{
    public class GameSessionManager : MonoBehaviour
    {
        public event Action OnGameOver;

        public bool IsGameOver { get; private set; }
        public bool IsVictory { get; private set; }
        public int WavesCompleted { get; private set; }
        public int EnemiesKilled { get; private set; }
        public int Reward { get; private set; }

        [SerializeField] private GameOverConfig _config;
        
        private CastleHealth _castleHealth;
        private Castle.Castle _castle;
        private TowerPlacementManager _towerPlacementManager;
        private WaveManager _waveManager;
        private Bank _bank;
        private PlayerInputHandler _playerInputHandler;
        private CastleUpgradeManager _castleUpgradeManager;
        private RewardCalculator _rewardCalculator;

        private void Awake()
        {
            _castleHealth.OnDestroyed += HandleDefeat;
            _waveManager.OnAllWavesCompleted += HandleVictory;
        }

        private void OnDestroy()
        {
            _castleHealth.OnDestroyed -= HandleDefeat;
            _waveManager.OnAllWavesCompleted -= HandleVictory;
        }

        private void HandleVictory()
        {
            HandleGameOver(true);
        }

        private void HandleDefeat()
        {
            HandleGameOver(false);
        }

        private void HandleGameOver(bool isVictory)
        {
            if (IsGameOver) return;

            IsGameOver = true;
            IsVictory = isVictory;

            _waveManager.StopWaves();
            _castle.StopAttack();
            _towerPlacementManager.StopAllTowers();
            _towerPlacementManager.StopPlacement();
            _castleUpgradeManager.StopUpgrades();
            _playerInputHandler.StopInput();

            WavesCompleted = _waveManager.WavesCompleted;
            EnemiesKilled = _waveManager.TotalEnemiesKilled;

            Reward = _rewardCalculator.Calculate(
                WavesCompleted,
                EnemiesKilled,
                _config.MoneyPerWave,
                _config.MoneyPerKill
            );

            _bank.AddMoney(Reward);
            OnGameOver?.Invoke();
        }

        [Inject]
        public void Construct(
            CastleHealth castleHealth,
            Castle.Castle castle,
            TowerPlacementManager towerPlacementManager,
            WaveManager waveManager,
            Bank bank,
            PlayerInputHandler playerInputHandler,
            CastleUpgradeManager castleUpgradeManager,
            RewardCalculator rewardCalculator)
        {
            _castleHealth = castleHealth;
            _castle = castle;
            _towerPlacementManager = towerPlacementManager;
            _waveManager = waveManager;
            _bank = bank;
            _playerInputHandler = playerInputHandler;
            _castleUpgradeManager = castleUpgradeManager;
            _rewardCalculator = rewardCalculator;
        }
    }
}