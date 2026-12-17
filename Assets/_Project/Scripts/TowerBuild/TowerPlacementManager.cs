using UnityEngine;
using System.Collections.Generic;
using System;
using Factories;
using Config;
using Economy;
using Zenject;

namespace Towers
{
    public class TowerPlacementManager : MonoBehaviour
    {
        public event Action OnBuildPositionSelected;
        public event Action OnTowerBuilt;

        [SerializeField] private Transform _castle;

        private readonly List<TowerAttack> _towers = new List<TowerAttack>();
        private TowerFactory _towerFactory;
        private TowerBuildingConfig _buildingConfig;
        private Bank _bank;
        private Vector3 _selectedPosition;
        private bool _hasSelectedPosition;
        private bool _isPaused;

        [Inject]
        public void Construct(TowerFactory towerFactory, Bank bank, TowerBuildingConfig buildingConfig)
        {
            _towerFactory = towerFactory;
            _bank = bank;
            _buildingConfig = buildingConfig;
        }    

        public void BuildTower(int towerIndex)
        {
            if (_buildingConfig == null || !_hasSelectedPosition || _isPaused) return;
            if (towerIndex < 0 || towerIndex >= _buildingConfig.AvailableTowers.Length) return;

            TowerConfig config = _buildingConfig.AvailableTowers[towerIndex];

            if (!IsValidPosition(_selectedPosition)) return;
            if (!_bank.SpendMoney(config.Price)) return;

            TowerAttack towerAttack = _towerFactory.Create(config, _selectedPosition);
            _towers.Add(towerAttack);

            _hasSelectedPosition = false;
            OnTowerBuilt?.Invoke();
        }

        public void TrySelectGroundPosition(Vector3 position)
        {
            if (!IsValidPosition(position) || _isPaused) return;

            _selectedPosition = position;
            _hasSelectedPosition = true;

            OnBuildPositionSelected?.Invoke();
        }

        public void StopAllTowers()
        {
            foreach(TowerAttack tower in _towers)
            {
                if (tower != null) tower.StopAttack();
            }
        }

        public void StopPlacement()
        {
            _isPaused = true;
            CancelPlacement();
        }

        public void CancelPlacement()
        {
            _hasSelectedPosition = false;
        }

        private bool IsValidPosition(Vector3 position)
        {
            if (_buildingConfig == null || _castle == null) return false;
            if (FlatDistance(position, _castle.position) < _buildingConfig.MinDistanceFromCastle)
                return false;

            foreach (TowerAttack tower in _towers)
            {
                if (tower == null) continue;

                if (FlatDistance(position, tower.transform.position) < _buildingConfig.MinDistanceBetweenTowers)
                    return false;
            }

            return true;
        }

        private float FlatDistance(Vector3 a, Vector3 b)
        {
            a.y = 0f;
            b.y = 0f;

            return Vector3.Distance(a, b);
        }

    }
}