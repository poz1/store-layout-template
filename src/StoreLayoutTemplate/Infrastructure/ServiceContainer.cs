using System;
using System.Collections.Generic;
using StoreLayoutTemplate.Services;
using StoreLayoutTemplate.ViewModels;

namespace StoreLayoutTemplate.Infrastructure
{
    public class ServiceContainer
    {
        private static ServiceContainer _instance;
        private readonly Dictionary<Type, object> _services = new Dictionary<Type, object>();
        private readonly Dictionary<Type, Func<object>> _factories = new Dictionary<Type, Func<object>>();

        public static ServiceContainer Instance => _instance ??= new ServiceContainer();

        public void RegisterSingleton<T>(T instance)
        {
            _services[typeof(T)] = instance;
        }

        public void RegisterTransient<T>(Func<T> factory)
        {
            _factories[typeof(T)] = () => factory();
        }

        public T GetService<T>()
        {
            var type = typeof(T);
            
            if (_services.TryGetValue(type, out var service))
                return (T)service;
            
            if (_factories.TryGetValue(type, out var factory))
                return (T)factory();
            
            throw new InvalidOperationException($"Service of type {type.Name} is not registered.");
        }

        public static void Initialize()
        {
            var container = Instance;
            
            // Register services
            container.RegisterSingleton<INavigationService>(new NavigationService());
            
            // Register ViewModels as transient
            container.RegisterTransient<MainViewModel>(() => new MainViewModel(
                container.GetService<INavigationService>(), 
                null)); // ThemeService will be set later
            container.RegisterTransient<Page1ViewModel>(() => new Page1ViewModel());
            container.RegisterTransient<Page2ViewModel>(() => new Page2ViewModel());
            container.RegisterTransient<SettingsViewModel>(() => new SettingsViewModel(
                container.GetService<ThemeService>()));
        }
    }
}
