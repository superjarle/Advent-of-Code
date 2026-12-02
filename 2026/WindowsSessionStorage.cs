using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;

namespace AdventOfCode2026;

internal static class WindowsSessionStore
{
    private const uint NoUserInterface = 1;
    private static string SessionPath => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "AdventOfCode", "session.dpapi");

    public static string? Read()
    {
        if (!OperatingSystem.IsWindows() || !File.Exists(SessionPath))
        {
            return null;
        }

        var plaintext = Transform(File.ReadAllBytes(SessionPath), encrypt: false);
        try
        {
            return Encoding.UTF8.GetString(plaintext);
        }
        finally
        {
            CryptographicOperations.ZeroMemory(plaintext);
        }
    }

    public static void PromptAndSave()
    {
        if (!OperatingSystem.IsWindows())
        {
            throw new IOException("Saving a session requires Windows. Set AOC_SESSION in your terminal instead.");
        }

        if (Console.IsInputRedirected)
        {
            throw new IOException("Run this command in an interactive terminal to enter the session cookie.");
        }

        Console.Write("Paste your Advent of Code session cookie and press Enter (input is hidden). ");
        var buffer = new StringBuilder();
        while (true)
        {
            var key = Console.ReadKey(intercept: true);
            if (key.Key == ConsoleKey.Enter)
            {
                break;
            }

            if (key.Key == ConsoleKey.Backspace && buffer.Length > 0)
            {
                buffer.Length--;
            }
            else if (!char.IsControl(key.KeyChar))
            {
                buffer.Append(key.KeyChar);
            }
        }

        Console.WriteLine();
        Save(buffer.ToString().Trim());
    }

    private static void Save(string session)
    {
        if (session.Length == 0)
        {
            throw new IOException("Enter the value of the session cookie from adventofcode.com.");
        }

        var plaintext = Encoding.UTF8.GetBytes(session);
        byte[] encrypted;
        try
        {
            encrypted = Transform(plaintext, encrypt: true);
        }
        finally
        {
            CryptographicOperations.ZeroMemory(plaintext);
        }

        var path = SessionPath;
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        var temporaryPath = $"{path}.{Guid.NewGuid():N}.tmp";
        try
        {
            File.WriteAllBytes(temporaryPath, encrypted);
            File.Move(temporaryPath, path, overwrite: true);
        }
        finally
        {
            File.Delete(temporaryPath);
        }
    }

    private static byte[] Transform(byte[] data, bool encrypt)
    {
        var pin = GCHandle.Alloc(data, GCHandleType.Pinned);
        DataBlob output = default;
        try
        {
            var input = new DataBlob { Length = data.Length, Data = pin.AddrOfPinnedObject() };
            var success = encrypt
                ? CryptProtectData(ref input, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero, NoUserInterface, out output)
                : CryptUnprotectData(ref input, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero, NoUserInterface, out output);
            if (!success)
            {
                var error = new Win32Exception(Marshal.GetLastWin32Error());
                throw new IOException($"Windows could not process the saved session. {error.Message}", error);
            }

            var result = new byte[output.Length];
            Marshal.Copy(output.Data, result, 0, result.Length);
            return result;
        }
        finally
        {
            pin.Free();
            if (output.Data != IntPtr.Zero)
            {
                if (!encrypt)
                {
                    Marshal.Copy(new byte[output.Length], 0, output.Data, output.Length);
                }

                LocalFree(output.Data);
            }
        }
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct DataBlob
    {
        public int Length;
        public IntPtr Data;
    }

    [DllImport("crypt32.dll", SetLastError = true, ExactSpelling = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool CryptProtectData(ref DataBlob input, IntPtr description, IntPtr entropy,
        IntPtr reserved, IntPtr prompt, uint flags, out DataBlob output);

    [DllImport("crypt32.dll", SetLastError = true, ExactSpelling = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool CryptUnprotectData(ref DataBlob input, IntPtr description, IntPtr entropy,
        IntPtr reserved, IntPtr prompt, uint flags, out DataBlob output);

    [DllImport("kernel32.dll", ExactSpelling = true)]
    private static extern IntPtr LocalFree(IntPtr memory);
}
