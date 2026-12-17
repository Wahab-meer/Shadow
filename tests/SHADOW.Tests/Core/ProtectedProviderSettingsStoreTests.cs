using System.Text;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using SHADOW.Core;

namespace SHADOW.Tests.Core;

[TestClass]
public sealed class ProtectedProviderSettingsStoreTests
{
    [TestMethod]
    public void SaveAndLoad_RoundTripsSettingsWithoutWritingApiKeyInPlaintext()
    {
        var directory = Path.Combine(Path.GetTempPath(), "SHADOW-tests", Guid.NewGuid().ToString("N"));
        var path = Path.Combine(directory, "provider-settings.dat");
        const string secret = "never-write-this-secret";
        var store = new ProtectedProviderSettingsStore(path);
        var options = new ChatProviderOptions
        {
            BaseUri = new Uri("https://api.example.test/v1"),
            Model = "test-model",
            ApiKey = secret
        };

        try
        {
            store.Save(options);

            Assert.IsTrue(store.Exists);
            var encryptedFile = File.ReadAllBytes(path);
            Assert.IsFalse(Encoding.UTF8.GetString(encryptedFile).Contains(secret, StringComparison.Ordinal),
                "The encrypted settings file must not contain the API key in plaintext.");

            var loaded = store.Load();
            Assert.IsNotNull(loaded);
            Assert.AreEqual(options.BaseUri, loaded!.BaseUri);
            Assert.AreEqual(options.Model, loaded.Model);
            Assert.AreEqual(secret, loaded.ApiKey);
        }
        finally
        {
            store.Delete();
            if (Directory.Exists(directory))
                Directory.Delete(directory, recursive: true);
        }
    }

    [TestMethod]
    public void Load_ReturnsNullWhenSettingsDoNotExist()
    {
        var path = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"), "missing.dat");
        var store = new ProtectedProviderSettingsStore(path);

        Assert.IsNull(store.Load());
        Assert.IsFalse(store.Exists);
    }

    [TestMethod]
    public void Delete_RemovesSavedSettings()
    {
        var directory = Path.Combine(Path.GetTempPath(), "SHADOW-tests", Guid.NewGuid().ToString("N"));
        var path = Path.Combine(directory, "provider-settings.dat");
        var store = new ProtectedProviderSettingsStore(path);

        try
        {
            store.Save(new ChatProviderOptions
            {
                BaseUri = new Uri("https://api.example.test/v1"),
                Model = "test-model",
                ApiKey = "test-secret"
            });

            store.Delete();

            Assert.IsFalse(store.Exists);
            Assert.IsNull(store.Load());
        }
        finally
        {
            if (Directory.Exists(directory))
                Directory.Delete(directory, recursive: true);
        }
    }
}
