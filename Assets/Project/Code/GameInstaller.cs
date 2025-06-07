using Audio;
using Game;
using Game.Basket.Animations;
using Game.Dot;
using Game.Missed;
using Game.Timer;
using Storages.Level;
using Storages.Statistics;
using UnityEngine;
using Utils;
using Zenject;

public sealed class GameInstaller : MonoInstaller
{
    public override void InstallBindings()
    {
        Container.Bind<SceneLoader>().FromComponentInHierarchy().AsSingle();
        Container.Bind<AudioSoundsHolder>().FromComponentInHierarchy().AsSingle();
        
        Container.Bind<AudioData>().AsSingle();
        Container.Bind<LevelData>().AsSingle();
        Container.Bind<StatsData>().AsSingle();

        Container.BindInterfacesAndSelfTo<GameTimerData>().AsSingle();

        Container.Bind<GameDot>().FromComponentsInHierarchy().AsCached();
        
        Container.Bind<Screwdriver>().FromComponentInHierarchy().AsSingle();
        Container.Bind<ColorsContainer>().FromComponentInHierarchy().AsSingle();

        Container.Bind<MissedBallsData>().AsSingle();
        Container.Bind<RightBallsData>().AsSingle();

        Time.timeScale = 1;
    }
}