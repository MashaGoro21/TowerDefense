using Services;
using System.ComponentModel;
using UnityEngine;
using Zenject;

namespace Installers
{
    public class ProjectInstaller : MonoInstaller
    {
        public override void InstallBindings()
        {
            Container.Bind<SceneLoaderService>().AsSingle();
        }
    }
}