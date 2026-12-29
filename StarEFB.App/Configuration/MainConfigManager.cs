using osu.Framework.Allocation;
using osu.Framework.Configuration;
using osu.Framework.Platform;
using StarEFB.App.Enums.Skinning;
using StarEFB.App.Enums.System;
using System;
using System.Runtime.Versioning;
using System.Security.Cryptography;
using System.Text;

public partial class MainConfigManager(Storage storage) : IniConfigManager<MainSettings>(storage), IDependencyInjectionCandidate
{
  private const int NONCE_SIZE = 12;
  private const int TAG_SIZE = 16;

  protected override void InitialiseDefaults()
  {
    SetDefault<string>(MainSettings.ApiKey, string.Empty);
    SetDefault<Theme>(MainSettings.SelectedTheme, Theme.Automatic);
    SetDefault<GenericTheme>(MainSettings.SelectedGenericTheme, GenericTheme.Dark);
  }

  public void SetApiKey(string plainTextKey)
  {
    if (string.IsNullOrEmpty(plainTextKey))
    {
      SetValue(MainSettings.ApiKey, string.Empty);
      return;
    }

    byte[] plainBytes = Encoding.UTF8.GetBytes(plainTextKey);
    byte[] protectedBytes = OperatingSystem.IsWindows()
        ? ProtectWindows(plainBytes)
        : ProtectCrossPlatform(plainBytes);

    SetValue(MainSettings.ApiKey, Convert.ToBase64String(protectedBytes));
  }

  public string GetApiKey()
  {
    string encodedKey = Get<string>(MainSettings.ApiKey);

    if (string.IsNullOrEmpty(encodedKey))
      return string.Empty;

    try
    {
      byte[] protectedBytes = Convert.FromBase64String(encodedKey);
      byte[] plainBytes = OperatingSystem.IsWindows()
          ? UnprotectWindows(protectedBytes)
          : UnprotectCrossPlatform(protectedBytes);

      return Encoding.UTF8.GetString(plainBytes);
    }
    catch (Exception)
    {
      // Returns empty if the config was tampered with, corrupted, or copied from another machine/user
      return string.Empty;
    }
  }

  [SupportedOSPlatform("windows")]
  private static byte[] ProtectWindows(byte[] data)
  {
    return ProtectedData.Protect(data, null, DataProtectionScope.CurrentUser);
  }

  [SupportedOSPlatform("windows")]
  private static byte[] UnprotectWindows(byte[] data)
  {
    return ProtectedData.Unprotect(data, null, DataProtectionScope.CurrentUser);
  }

  private static byte[] ProtectCrossPlatform(byte[] plainBytes)
  {
    byte[] key = DeriveMachineKey();
    byte[] nonce = RandomNumberGenerator.GetBytes(NONCE_SIZE);
    byte[] cipherBytes = new byte[plainBytes.Length];
    byte[] tag = new byte[TAG_SIZE];

    using AesGcm aes = new(key, TAG_SIZE);
    aes.Encrypt(nonce, plainBytes, cipherBytes, tag);

    // Layout: [12-byte Nonce] + [16-byte Auth Tag] + [Ciphertext]
    byte[] combined = new byte[NONCE_SIZE + TAG_SIZE + cipherBytes.Length];
    Buffer.BlockCopy(nonce, 0, combined, 0, NONCE_SIZE);
    Buffer.BlockCopy(tag, 0, combined, NONCE_SIZE, TAG_SIZE);
    Buffer.BlockCopy(cipherBytes, 0, combined, NONCE_SIZE + TAG_SIZE, cipherBytes.Length);

    return combined;
  }

  private static byte[] UnprotectCrossPlatform(byte[] combined)
  {
    if (combined.Length < NONCE_SIZE + TAG_SIZE)
      throw new CryptographicException("Invalid encrypted payload.");

    byte[] key = DeriveMachineKey();
    byte[] nonce = new byte[NONCE_SIZE];
    byte[] tag = new byte[TAG_SIZE];
    int cipherLength = combined.Length - NONCE_SIZE - TAG_SIZE;
    byte[] cipherBytes = new byte[cipherLength];
    byte[] plainBytes = new byte[cipherLength];

    Buffer.BlockCopy(combined, 0, nonce, 0, NONCE_SIZE);
    Buffer.BlockCopy(combined, NONCE_SIZE, tag, 0, TAG_SIZE);
    Buffer.BlockCopy(combined, NONCE_SIZE + TAG_SIZE, cipherBytes, 0, cipherLength);

    using AesGcm aes = new(key, TAG_SIZE);
    aes.Decrypt(nonce, cipherBytes, tag, plainBytes);

    return plainBytes;
  }

  private static byte[] DeriveMachineKey()
  {
    // Ties encryption to the current user and machine so copying the .ini file elsewhere invalidates it
    string material = $"{Environment.MachineName}:{Environment.UserName}:MainConfigManager";
    return SHA256.HashData(Encoding.UTF8.GetBytes(material));
  }
}
