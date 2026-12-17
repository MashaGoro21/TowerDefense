using Economy;
using Enemies;
using Castle;
using Towers;
using Factories;
using Input;
using GameSession;
using Models;
using Config;
using UnityEngine;
using UI;
using Zenject;

namespace Installers {
    public class GameInstaller : MonoInstaller
    {
        [SerializeField] private Bank _bank;
        [SerializeField] private WaveManager _waveManager;
        [SerializeField] private EffectFactory _effectFactory;
        [SerializeField] private GameSessionManager _gameSessionManager;
        [SerializeField] private PlayerInputHandler _playerInputHandler;
        
        [SerializeField] private EnemyFactory _enemyFactory;
        [SerializeField] private EnemySpawner _enemySpawner;

        [SerializeField] private Castle.Castle _castle;
        [SerializeField] private CastleHealth _castleHealth;
        [SerializeField] private CastleClick _castleClick;
        [SerializeField] private CastleUpgradeManager _castleUpgradeManager;
        [SerializeField] private CastleConfig _castleConfig;

        [SerializeField] private TowerFactory _towerFactory;
        [SerializeField] private TowerPlacementManager _towerPlacementManager;
        [SerializeField] private TowerBuildingConfig _towerBuildingConfig;
        
        [SerializeField] private GameHUDView _gameHUDView;
        [SerializeField] private CastleUpgradeView _castleUpgradeView;
        [SerializeField] private TowerBuildView _towerBuildView;
        [SerializeField] private GameOverView _gameOverView;

        [SerializeField] private string _gameSceneName = "Game";
        [SerializeField] private string _menuSceneName = "MainMenu";

        public override void InstallBindings()
        {
            Container.BindInstance(_bank);
            Container.BindInstance(_waveManager);
            Container.BindInstance(_effectFactory);
            Container.BindInstance(_gameSessionManager);
            Container.BindInstance(_playerInputHandler);
            
            Container.BindInstance(_enemyFactory);
            Container.Bind<EnemyRegistry>().AsSingle();
            Container.BindInstance(_enemySpawner);
            
            Container.BindInstance(_castle);
            Container.BindInstance(_castleHealth);
            Container.BindInstance(_castleClick);
            Container.BindInstance(_castleUpgradeManager);
            Container.BindInstance(_castleConfig);
            
            Container.BindInstance(_towerFactory);
            Container.BindInstance(_towerPlacementManager);
            Container.BindInstance(_towerBuildingConfig);

            Container.Bind<RewardCalculator>().AsSingle();

            Container.BindInstance(_gameHUDView);
            Container.BindInterfacesAndSelfTo<GameHUDPresenter>().AsSingle();
            Container.BindInstance(_castleUpgradeView);
            Container.BindInterfacesAndSelfTo<CastleUpgradePresenter>().AsSingle();
            Container.BindInstance(_towerBuildView);
            Container.BindInterfacesAndSelfTo<TowerBuildPresenter>().AsSingle();
            Container.BindInstance(_gameOverView);
            Container.BindInterfacesAndSelfTo<GameOverPresenter>()
                .AsSingle()
                .WithArguments(_gameSceneName, _menuSceneName);
        }
    }
}