using DocumentFormat.OpenXml.Spreadsheet;
using Newtonsoft.Json;
using System.Runtime.CompilerServices;

namespace TiaUtilities.Utility.Helpers
{
    public class FileDialogHelper
    {
        public class FileOptions
        {
            public bool? CheckPathExists { get; set; }
            public bool? CheckFileExists { get; set; }
            public bool? Multiselect { get; set; }
            public string? FilePath { get; set; }
        }

        private class DirectoryItem
        {
            public string CallerMemberName { get; set; } = "";
            public string CallerFileName { get; set; } = "";
            public string CustomId { get; set; } = "";
            public string? Directory { get; set; } = "";
        }

        private static string SavedDirectoriesFilePath => Program.SettingsDirectory + $"/FileDialogDirectories.{FileExtensionHelper.JSON}";


        public static (DialogResult, FileDialog) Open(FileExtensionHelper.Extension defaultExt,
            IWin32Window? win32Window = null,
            string customId = "",
            FileOptions? options = null,
            [CallerMemberName] string callerMemberName = "",
            [CallerFilePath] string callerFilePath = "",
            params FileExtensionHelper.Extension[] extensionParams)
        {
            var callerFileName = Path.GetFileName(callerFilePath);

            List<DirectoryItem> fileItems = [];
            DirectoryItem? fileItem = null;

            bool hasFileOption = options?.FilePath != null;
            if (!hasFileOption)
            {
                fileItems = FileDialogHelper.GetDirectoryItems();
                fileItem = fileItems.FirstOrDefault(i =>
                    i.CallerMemberName == callerMemberName &&
                    i.CallerFileName == callerFileName &&
                    (string.IsNullOrWhiteSpace(i.CustomId) || i.CustomId == customId)
                );
            }

            List<FileExtensionHelper.Extension> extensions = [defaultExt];
            extensions.AddRange(extensionParams);

            string filter = string.Empty;
            foreach (var extension in extensions)
            {
                filter += $"{extension.Description} (*.{extension.Main})|*.{extension.Main}";
            }

            OpenFileDialog dialog = new()
            {
                DefaultExt = defaultExt.Main,
                AddExtension = true,
                Filter = filter,
                InitialDirectory = fileItem?.Directory ?? Path.GetDirectoryName(options?.FilePath) ?? "",

                CheckFileExists = options?.CheckFileExists ?? false,
                CheckPathExists = options?.CheckPathExists ?? false,
                Multiselect = options?.Multiselect ?? true,
            };

            var result = dialog.ShowDialog(win32Window);
            if (result == DialogResult.OK)
            {
                if (!hasFileOption)
                {
                    var directoryPath = Path.GetDirectoryName(dialog.FileName);
                    FileDialogHelper.AddOrNotAndSaveDirectoryItems(callerMemberName, callerFileName, customId, directoryPath, fileItem, fileItems);
                }
            }

            return (result, dialog);
        }

        public static (DialogResult, FolderBrowserDialog) OpenFolder(
                [CallerMemberName] string callerMemberName = "",
                [CallerFilePath] string callerFilePath = "",
                string customId = "",
                IWin32Window? win32Window = null)
        {
            var callerFileName = Path.GetFileName(callerFilePath);

            var fileItems = FileDialogHelper.GetDirectoryItems();
            var fileItem = fileItems.FirstOrDefault(i =>
                i.CallerMemberName == callerMemberName &&
                i.CallerFileName == callerFileName &&
                (string.IsNullOrWhiteSpace(i.CustomId) || i.CustomId == customId)
            );

            FolderBrowserDialog dialog = new()
            {
                AutoUpgradeEnabled = true,
                ShowNewFolderButton = true,
                InitialDirectory = fileItem?.Directory ?? "",
            };

            var result = dialog.ShowDialog(win32Window);
            if (result == DialogResult.OK)
            {
                FileDialogHelper.AddOrNotAndSaveDirectoryItems(callerMemberName, callerFileName, customId, dialog.SelectedPath, fileItem, fileItems);
            }

            return (result, dialog);
        }

        private static List<DirectoryItem> GetDirectoryItems()
        {
            List<DirectoryItem> fileItems;

            var path = FileDialogHelper.SavedDirectoriesFilePath;
            if (!File.Exists(path))
            {
                fileItems = [];
                File.WriteAllText(path, JsonConvert.SerializeObject(fileItems));
            }
            else
            {
                var jsonString = File.ReadAllText(path);
                if (jsonString.Length <= 0)
                {
                    fileItems = [];
                }
                else
                {
                    var deserializedFileItems = JsonConvert.DeserializeObject<List<DirectoryItem>>(jsonString);
                    fileItems = deserializedFileItems ?? [];
                }
            }

            return fileItems;
        }

        private static void AddOrNotAndSaveDirectoryItems(string callerMemberName,
            string callerFileName,
            string customId,
            string? directoryPath,
            DirectoryItem? item,
            List<DirectoryItem> items)
        {
            if (directoryPath == null || string.IsNullOrWhiteSpace(directoryPath))
            {
                if (item != null)
                {
                    items.Remove(item);
                }
            }
            else
            {
                if (item == null)
                {
                    item = new() { CallerMemberName = callerMemberName, CallerFileName = callerFileName, CustomId = customId };
                    items.Add(item);
                }

                item.Directory = directoryPath;
            }


            var serializedJson = JsonConvert.SerializeObject(items, Formatting.Indented);
            File.WriteAllTextAsync(FileDialogHelper.SavedDirectoriesFilePath, serializedJson);
        }

    }
}
