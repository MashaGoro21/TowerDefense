using Services;
using System;
using GameSession;
using Zenject;

namespace UI
{
    public class GameOverPresenter : IInitializable, IDisposable
    {
        private readonly GameOverView _view;
        private readonly GameSessionManager _gameSessionManager;
        private readonly SceneLoaderService _sceneLoader;
        private readonly string _gameSceneName;
        private readonly string _menuSceneName;

        public GameOverPresenter(
            GameOverView view, 
            GameSessionManager gameSessionManager, 
            string gameSceneName, 
            string menuSceneName,
            SceneLoaderService sceneLoader)
        {
            _view = view;
            _gameSessionManager = gameSessionManager;
            _gameSceneName = gameSceneName;
            _menuSceneName = menuSceneName;
            _sceneLoader = sceneLoader;
        }

        public void Dispose()
        {
            _view.OnRestartClicked -= Restart;
            _view.OnReturnToMenuClicked -= ReturnToMenu;
            _gameSessionManager.OnGameOver -= ShowGameOver;
        }

        public void Initialize()
        {
            _view.OnRestartClicked += Restart;
            _view.OnReturnToMenuClicked += ReturnToMenu;
            _gameSessionManager.OnGameOver += ShowGameOver;

            if (_gameSessionManager.IsGameOver) ShowGameOver();
            else _view.ClosePanel();
        }

        private void ShowGameOver()
        {
            string wavesText = $"Waves survived: {_gameSessionManager.WavesCompleted}";

            string killsText = $"Enemies killed: {_gameSessionManager.EnemiesKilled}";

            string rewardText = $"Meta coins earned: {_gameSessionManager.Reward}";

            _view.ShowTitle(_gameSessionManager.IsVictory);
            _view.ShowResults(wavesText, killsText, rewardText);
            _view.HideHUD();
            _view.OpenPanel();
        }

        private void Restart()
        {
            _sceneLoader.LoadScene(_gameSceneName);
        }

        private void ReturnToMenu()
        {
            _sceneLoader.LoadScene(_menuSceneName);
        }
    }
}