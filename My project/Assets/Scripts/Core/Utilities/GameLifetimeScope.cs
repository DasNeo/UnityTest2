using System;
using System.Linq;
using System.Reflection;
using Core.Behaviours;
using Core.Interfaces;
using Core.Services;
using Systems.CityGeneration;
using Systems.Interaction;
using Systems.Interaction.Interfaces;
using Systems.Interaction.Services;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace Core.Utilities
{
    public class GameLifetimeScope : LifetimeScope
    {
        protected override void Configure(IContainerBuilder builder)
        {
            builder.Register<IGameSettingsService, GameSettingsService>(Lifetime.Singleton);
            builder.Register<ICameraService, CameraService>(Lifetime.Singleton);
            builder.Register<IInteractionService, InteractionService>(Lifetime.Singleton);
            builder.Register<IBuildingInteractionService, BuildingInteractionService>(Lifetime.Singleton);
            
            var playerInputActions = new PlayerInputActions();
            builder.Register<PlayerInputActions>(Lifetime.Singleton)
                .WithParameter(() => playerInputActions);
            
            builder.RegisterComponentInHierarchy<BuildingGenerator>();
            builder.RegisterComponentInHierarchy<GameBootstrapper>();
            builder.RegisterComponentInHierarchy<Camera>();
            
            // Get all types that implement IInteraction and are not interfaces or abstract classes
            //var interactions = Assembly.GetExecutingAssembly().GetTypes().Where(r =>
            //    typeof(IBuildingInteractionService).IsAssignableFrom(r) && !r.IsInterface && !r.IsAbstract).ToList();
            
            //var interactions = Assembly.GetExecutingAssembly().GetTypes().Where(r =>
            //    r.inter(typeof(IInteraction)) && !r.IsInterface && !r.IsAbstract).ToList();
            //foreach(var interaction in interactions)
            //    _ = Activator.CreateInstance(interaction);
        }

        public void Start()
        {
            // Resolve services to ensure they are instantiated even if not injected anywhere
            Container.Resolve<IGameSettingsService>();
            Container.Resolve<ICameraService>();
            Container.Resolve<IInteractionService>();
            Container.Resolve<IBuildingInteractionService>();
            Container.Resolve<PlayerInputActions>();
        }
    }
}
