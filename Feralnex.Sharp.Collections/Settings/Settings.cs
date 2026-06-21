using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Feralnex.Sharp.Collections
{
    public static partial class Settings
    {
        private static Lazy<Dictionary<Type, object>> _settings;

        static Settings()
        {
            _settings = new Lazy<Dictionary<Type, object>>(Create);
            _gate = Gate.Closed;

            AppDomain.CurrentDomain.ProcessExit += OnProcessExit;
        }

        private static Dictionary<Type, object> Create()
            => new Dictionary<Type, object>();

        public static bool TryAdd<TSettings>(TSettings settings)
            where TSettings : class
        {
            ArgumentNullException.ThrowIfNull(settings);

            return _settings.Value.TryAdd(typeof(TSettings), settings);
        }

        public static bool TryRemove<TSettings>()
            => _settings.Value.Remove(typeof(TSettings));

        public static bool Contains<TSettings>()
            => _settings.Value.ContainsKey(typeof(TSettings));

        public static bool TryGet<TSettings>(out TSettings? settings)
            where TSettings : class
        {
            if (_settings.Value.TryGetValue(typeof(TSettings), out object? value) && value is TSettings castedValue)
            {
                settings = castedValue;

                return true;
            }

            settings = default;

            return false;
        }

        public static bool DangerousTryGet<TSettings>(out TSettings? settings)
            where TSettings : class
        {
            if (_settings.Value.TryGetValue(typeof(TSettings), out object? value))
            {
                settings = Unsafe.As<TSettings>(value);

                return true;
            }

            settings = default;

            return false;
        }

        public static void Clear()
            => _settings.Value.Clear();

        private static bool TryAdd(ISettings settings)
            => _settings.Value.TryAdd(settings.Type, settings.Content);

        private static void OnProcessExit(object? sender, EventArgs eventArgs)
        {
            AppDomain.CurrentDomain.ProcessExit -= OnProcessExit;

            _settings.Value.Clear();
        }
    }
}
