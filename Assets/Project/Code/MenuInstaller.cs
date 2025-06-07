using Audio;
using Storages.Level;
using Storages.Statistics;
using UnityEngine;
using Utils;
using Zenject;

public sealed class MenuInstaller : MonoInstaller
{
    public override void InstallBindings()
    {
        Container.Bind<SceneLoader>().FromComponentInHierarchy().AsSingle();

        Container.Bind<AudioSoundsHolder>().FromComponentInHierarchy().AsSingle();
        
        Container.Bind<AudioData>().AsSingle();
        Container.Bind<LevelData>().AsSingle();
        Container.Bind<StatsData>().AsSingle();
        
        Time.timeScale = 1;
    }
}