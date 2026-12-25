using System;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;

namespace ClipSnip.Core
{
    /// <summary>
    /// Creates or removes a Windows desktop shortcut (.lnk) using built-in
    /// WScript.Shell COM late binding (zero third-party dependencies).
    /// </summary>
    public static class ShortcutHelper
    {
        private const string ShortcutFileName = "ClipSnip.lnk";

        public static string DesktopShortcutPath => Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory),
            ShortcutFileName);

        public static bool Exists()
        {
            try
            {
                return File.Exists(DesktopShortcutPath);
            }
            catch
            {
                return false;
            }
        }

        public static bool Create()
        {
            string exePath = Process.GetCurrentProcess().MainModule?.FileName ?? string.Empty;
            if (string.IsNullOrEmpty(exePath) || !File.Exists(exePath))
            {
                return false;
            }

            object? shell = null;
            object? shortcut = null;
            try
            {
                Type? shellType = Type.GetTypeFromProgID("WScript.Shell");
                if (shellType == null) return false;

                shell = Activator.CreateInstance(shellType);
                if (shell == null) return false;

                shortcut = shellType.InvokeMember(
                    "CreateShortcut",
                    BindingFlags.InvokeMethod,
                    null,
                    shell,
                    new object[] { DesktopShortcutPath });

                if (shortcut == null) return false;

                Type shortcutType = shortcut.GetType();
                shortcutType.InvokeMember("TargetPath", BindingFlags.SetProperty, null, shortcut, new object[] { exePath });
                shortcutType.InvokeMember("WorkingDirectory", BindingFlags.SetProperty, null, shortcut, new object[] { Path.GetDirectoryName(exePath) ?? string.Empty });
                shortcutType.InvokeMember("IconLocation", BindingFlags.SetProperty, null, shortcut, new object[] { $"{exePath},0" });
                shortcutType.InvokeMember("Description", BindingFlags.SetProperty, null, shortcut, new object[] { Strings.ShortcutDescription });
                shortcutType.InvokeMember("Save", BindingFlags.InvokeMethod, null, shortcut, null);

                return true;
            }
            catch
            {
                return false;
            }
            finally
            {
                if (shortcut != null && Marshal.IsComObject(shortcut))
                {
                    Marshal.FinalReleaseComObject(shortcut);
                }

                if (shell != null && Marshal.IsComObject(shell))
                {
                    Marshal.FinalReleaseComObject(shell);
                }
            }
        }

        public static bool Remove()
        {
            try
            {
                if (File.Exists(DesktopShortcutPath))
                {
                    File.Delete(DesktopShortcutPath);
                }

                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
