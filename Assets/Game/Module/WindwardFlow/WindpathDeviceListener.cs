using System.Collections.Generic;
using System.Reflection;
using InputDeviceDetection;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

namespace Game.WindwardFlow
{
    // InputDeviceDetector 1.0.0 exposes neither runtime configuration nor hot-plug registration.
    // Keep that version-specific access here, outside the package and gameplay logic.
    internal sealed class WindpathDeviceListener
    {
        private readonly InputDeviceDetector detector;
        private readonly Dictionary<InputDevice, UnityEvent> routes;
        private readonly UnityEvent keyboard = new(), pad = new(), other = new();
        public bool IsKeyboard { get; private set; } = true;

        public WindpathDeviceListener(Transform parent)
        {
            var host = new GameObject("Windpath InputDeviceDetector");
            host.SetActive(false);
            host.transform.SetParent(parent, false);
            detector = host.AddComponent<InputDeviceDetector>();
            FieldInfo Field(string name) => typeof(InputDeviceDetector).GetField(name,
                BindingFlags.Instance | BindingFlags.NonPublic) ?? throw new System.MissingFieldException(name);
            Field("detectUIInputOnly").SetValue(detector, false);
            Field("onSwitchToKeyboard").SetValue(detector, keyboard);
            Field("onSwitchToGamepad").SetValue(detector, pad);
            Field("onSwitchToMouse").SetValue(detector, other);
            routes = (Dictionary<InputDevice, UnityEvent>)Field("deviceSwitchTable").GetValue(detector);
            host.SetActive(true);
        }

        public void Enable()
        {
            detector.enabled = true;
            keyboard.AddListener(UseKeyboard);
            pad.AddListener(UsePad);
            foreach (var device in InputSystem.devices) Register(device);
            InputSystem.onDeviceChange += DeviceChanged;
        }

        public void Disable()
        {
            InputSystem.onDeviceChange -= DeviceChanged;
            keyboard.RemoveListener(UseKeyboard);
            pad.RemoveListener(UsePad);
            if (detector) detector.enabled = false;
            IsKeyboard = true;
        }

        private void UseKeyboard() => IsKeyboard = true;
        private void UsePad() => IsKeyboard = false;
        private void Register(InputDevice device) =>
            routes[device] = device is Keyboard ? keyboard : device is Gamepad ? pad : other;

        private void DeviceChanged(InputDevice device, InputDeviceChange change)
        {
            if (change == InputDeviceChange.Removed || change == InputDeviceChange.Disconnected)
                routes.Remove(device);
            else if (change == InputDeviceChange.Added || change == InputDeviceChange.Reconnected)
                Register(device);
        }
    }
}
