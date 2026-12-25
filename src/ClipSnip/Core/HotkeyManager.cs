using System;
using System.Collections.Generic;
using System.Windows.Interop;
using ClipSnip.Native;

namespace ClipSnip.Core
{
    public sealed class HotkeyManager : IDisposable
    {
        public const int IdCapture = 1001;
        public const int IdHistory = 1002;

        private readonly HwndSource _source;
        private readonly Dictionary<int, Action> _callbacks = new Dictionary<int, Action>();
        private bool _disposed;

        public HotkeyManager()
        {
            var parameters = new HwndSourceParameters("ClipSnipHotkeySink")
            {
                Width = 0,
                Height = 0,
                WindowStyle = 0
            };

            _source = new HwndSource(parameters);
            _source.AddHook(WndProc);
        }

        public bool Register(int id, uint modifiers, uint virtualKey, Action callback)
        {
            if (_disposed) return false;

            bool ok = NativeMethods.RegisterHotKey(
                _source.Handle,
                id,
                modifiers | NativeMethods.MOD_NOREPEAT,
                virtualKey);

            if (ok)
            {
                _callbacks[id] = callback;
            }

            return ok;
        }

        private IntPtr WndProc(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
        {
            if (msg == NativeMethods.WM_HOTKEY)
            {
                int id = wParam.ToInt32();
                if (_callbacks.TryGetValue(id, out Action? action))
                {
                    handled = true;
                    action?.Invoke();
                }
            }

            return IntPtr.Zero;
        }

        public void Dispose()
        {
            if (_disposed) return;
            _disposed = true;

            foreach (int id in _callbacks.Keys)
            {
                NativeMethods.UnregisterHotKey(_source.Handle, id);
            }

            _callbacks.Clear();
            _source.RemoveHook(WndProc);
            _source.Dispose();
        }
    }
}
