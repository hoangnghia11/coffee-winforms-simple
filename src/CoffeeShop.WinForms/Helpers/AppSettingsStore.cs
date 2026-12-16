using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Nodes;
using CoffeeShop.Application.Common;

namespace CoffeeShop.WinForms.Helpers;

public static class AppSettingsStore
{
    public static void SaveQrSettings(AppSettings settings, string? configPath = null)
    {
        var path = Path.GetFullPath(configPath ?? Path.Combine(AppContext.BaseDirectory, "appsettings.json"));
        JsonObject root;

        if (File.Exists(path))
        {
            var raw = File.ReadAllText(path);
            if (string.IsNullOrWhiteSpace(raw))
            {
                root = new JsonObject();
            }
            else
            {
                var docOptions = new JsonDocumentOptions
                {
                    CommentHandling = JsonCommentHandling.Skip,
                    AllowTrailingCommas = true
                };
                root = JsonNode.Parse(raw, documentOptions: docOptions) as JsonObject ?? new JsonObject();
            }
        }
        else
        {
            root = new JsonObject();
        }

        var appSection = root["AppSettings"] as JsonObject ?? new JsonObject();
        appSection["BankCode"] = settings.BankCode.Trim();
        appSection["BankAccountNo"] = settings.BankAccountNo.Trim();
        appSection["BankAccountName"] = settings.BankAccountName.Trim();

        if (string.IsNullOrWhiteSpace(settings.CustomQrImagePath))
            appSection.Remove("CustomQrImagePath");
        else
            appSection["CustomQrImagePath"] = settings.CustomQrImagePath.Trim();

        root["AppSettings"] = appSection;

        var dir = Path.GetDirectoryName(path);
        if (!string.IsNullOrEmpty(dir))
            Directory.CreateDirectory(dir);

        var options = new JsonSerializerOptions
        {
            WriteIndented = true,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        };

        var tempPath = Path.Combine(
            string.IsNullOrEmpty(dir) ? AppContext.BaseDirectory : dir,
            $".{Path.GetFileName(path)}.{Guid.NewGuid():N}.tmp");

        try
        {
            File.WriteAllText(tempPath, root.ToJsonString(options));
            File.Move(tempPath, path, overwrite: true);
        }
        catch
        {
            try
            {
                if (File.Exists(tempPath))
                    File.Delete(tempPath);
            }
            catch
            {
                // Ignore temp file cleanup failures
            }
            throw;
        }
    }
}
