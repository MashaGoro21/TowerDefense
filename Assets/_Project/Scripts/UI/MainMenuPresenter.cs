using System;
using Economy;
using Services;
using Zenject;

namespace UI
{
    public class MainMenuPresenter : IInitializable, IDisposable
    {
        private readonly MainMenuView _view;
        private readonly Bank _bank;
        private readonly SceneLoaderService _sceneLoader;
        private readonly string _gameSceneName;

        public MainMenuPresenter(MainMenuView view, Bank bank, string gameSceneName, SceneLoaderService sceneLoader)
        {
            _view = view;
            _bank = bank;
            _gameSceneName = gameSceneName;
            _sceneLoader = sceneLoader;
        }

        public void Initialize()
        {
            _view.OnStartGameClicked += StartGame;
            _bank.OnMoneyChanged += UpdateMoney;

            UpdateMoney();
        }

        public void Dispose()
        {
            _view.OnStartGameClicked -= StartGame;
            _bank.OnMoneyChanged -= UpdateMoney;
        }

        private void UpdateMoney()
        {
            string text = _bank.Money.ToString();
            _view.ShowMoney(text);
        }

        private void StartGame()
        {
            _sceneLoader.LoadScene(_gameSceneName);
        }
    }
}