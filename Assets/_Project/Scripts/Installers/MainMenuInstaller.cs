using Economy;
using UI;
using UnityEngine;
using Zenject;

namespace Installers
{
    public class MainMenuInstaller : MonoInstaller
    {
        [SerializeField] private MainMenuView _view;
        [SerializeField] private Bank _bank;
        [SerializeField] private string _gameSceneName = "Game";

        public override void InstallBindings()
        {
            Container.BindInstance(_view);
            Container.BindInstance(_bank);

            Container.BindInterfacesAndSelfTo<MainMenuPresenter>()
                .AsSingle()
                .WithArguments(_gameSceneName);
        }
    }
}