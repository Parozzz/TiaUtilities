using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using Newtonsoft.Json.Linq;
using System.Runtime.CompilerServices;
using TiaUtilities.Generation.Alarms;
using TiaUtilities.Generation.IO;
using TiaUtilities.Utility;
using TiaUtilities.Utility.Helpers;

namespace TiaUtilities
{
    public static class SavesLoader
    {
        private class SaveFile
        {
            [JsonProperty] public string? Type { get; set; }
            [JsonProperty] public int? Version { get; set; }
            [JsonProperty] public object? @Object { get; set; }
        }

        private static readonly Dictionary<Type, string> TYPE_TO_ID_DICT = [];
        private static readonly Dictionary<string, Type> ID_TO_TYPE_DICT = [];
        private static void RegisterType(Type type, string ID)
        {
            if (ID_TO_TYPE_DICT.ContainsKey(ID) || TYPE_TO_ID_DICT.ContainsKey(type))
            {
                throw new InvalidOperationException($"Trying to register the same type {ID}_{type.Name} twice for SaveLoader.");
            }

            TYPE_TO_ID_DICT.Add(type, ID);
            ID_TO_TYPE_DICT.Add(ID, type);
        }

        static SavesLoader()
        {
            SavesLoader.RegisterType(typeof(ProgramSettingsV1), "ProgramSettings");
            SavesLoader.RegisterType(typeof(AlarmGenSaveV1), "AlarmGeneration");
            SavesLoader.RegisterType(typeof(IOGenSaveV1), "IOGeneration");
        }

        private static JsonSerializer CreateJSONSerializer()
        {
            return new()
            {
                NullValueHandling = NullValueHandling.Ignore,
                DefaultValueHandling = DefaultValueHandling.Include,
                Formatting = Formatting.Indented,
                Converters = { new JavaScriptDateTimeConverter() }
            };
        }

        private static void FixExtesion(ref string filePath, string extension)
        {
            var filePathExtension = Path.GetExtension(filePath);
            if (string.IsNullOrEmpty(filePathExtension))
            {
                filePath += "." + extension;
            }
        }

        public static bool CreateFileAndSave(
            object obj,
            int version,
            string filePath,
            [CallerFilePath] string callerFilePath = "")
        {
            if (!CreateFileWithDirectory(filePath))
            {
                return false;
            }

            var localFilePath = filePath;
            return Save(obj, version, ref localFilePath, callerFilePath: callerFilePath);
        }

        public static bool Save(
            object obj,
            int version,
            ref string? filePath,
            bool showFileDialog = false,
            [CallerFilePath] string callerFilePath = ""
        )
        {
            CursorHelper.Change(Cursors.WaitCursor);

            try
            {
                var type = obj.GetType();
                if (!TYPE_TO_ID_DICT.TryGetValue(type, out string? typeID) || typeID == null)
                {
                    throw new InvalidOperationException($"Trying to save the type {type} that has not been registered inside SaveLoader.");
                }

                if (!File.Exists(filePath) || showFileDialog)
                {
                    if (!showFileDialog)
                    {
                        throw new ArgumentException("File path invalid while saving without opening file dialog. Path: " + filePath);
                    }

                    var (result, fileDialog) = FileDialogHelper.Open(FileExtensionHelper.JSON,
                        customId: Path.GetFileName(callerFilePath),
                        options: new()
                        {
                            CheckFileExists = false,
                            CheckPathExists = true,
                            FilePath = filePath,
                        });
                    if (result != DialogResult.OK)
                    {
                        return false;
                    }

                    filePath = fileDialog.FileName;
                }

                if (string.IsNullOrEmpty(filePath))
                {
                    return false;
                }

                FixExtesion(ref filePath, $"{FileExtensionHelper.JSON}");
                if (!CreateFileWithDirectory(filePath)) //This is just to throw an exception in case the path is wrong!
                {
                    return false;
                }

                SaveFile saveFile = new() { Type = typeID, Version = version, Object = obj, };

                var jObject = JObject.FromObject(saveFile, SavesLoader.CreateJSONSerializer());
                File.WriteAllText(filePath, jObject.ToString());

                return true;
            }
            catch (Exception ex)
            {
                Utils.ShowExceptionMessage(ex);
            }
            finally
            {
                CursorHelper.Restore();
            }

            return false;
        }

        private static bool CreateFileWithDirectory(string filePath)
        {
            try
            {
                var directoryName = Path.GetDirectoryName(filePath);
                if (string.IsNullOrEmpty(directoryName))
                {
                    return false;
                }

                Directory.CreateDirectory(directoryName);
                File.Create(filePath).Close();
                return true;
            }
            catch { }

            return false;
        }

        private static bool LoadSetup(
            ref string? filePath,
            bool showFileDialog = true,
            [CallerFilePath] string callerFilePath = "")
        {
            if (showFileDialog)
            {
                var (result, fileDialog) = FileDialogHelper.Open(FileExtensionHelper.JSON,
                    customId: callerFilePath,
                    options: new()
                    {
                        CheckFileExists = true,
                        CheckPathExists = true,
                        FilePath = filePath,
                    });
                if (result != DialogResult.OK)
                {
                    return false;
                }

                filePath = fileDialog.FileName;
            }

            if (string.IsNullOrEmpty(filePath) || !File.Exists(filePath))
            {
                return false;
            }

            FixExtesion(ref filePath, $"{FileExtensionHelper.JSON}");

            return true;
        }

        public static object? LoadWithDialog(
            ref string? filePath,
            [CallerFilePath] string callerFilePath = "")
        {
            try
            {
                var loadOK = LoadSetup(ref filePath, showFileDialog: true, callerFilePath: callerFilePath);
                if (!loadOK || string.IsNullOrEmpty(filePath))
                {
                    return default;
                }

                return Load(filePath);
            }
            catch (Exception ex)
            {
                Utils.ShowExceptionMessage(ex);
            }

            return default;
        }

        public static object? LoadWithoutDialog(string filePath, [CallerFilePath] string callerFilePath = "")
        {
            try
            {
                var localFilePath = filePath;

                var loadOK = LoadSetup(ref localFilePath, showFileDialog: false, callerFilePath);
                if (!loadOK || string.IsNullOrEmpty(filePath))
                {
                    return default;
                }

                return Load(filePath);
            }
            catch (Exception ex)
            {
                Utils.ShowExceptionMessage(ex);
            }

            return default;
        }

        private static object? Load(string filePath)
        {
            using StreamReader sr = new(filePath);
            using JsonTextReader jReader = new(sr);

            var saveFile = SavesLoader.CreateJSONSerializer().Deserialize<SaveFile>(jReader);

            jReader.Close();
            sr.Close();

            if (saveFile == null || saveFile.Type == null || saveFile.Object == null)
            {
                return default;
            }

            if (!ID_TO_TYPE_DICT.TryGetValue(saveFile.Type, out Type? type) || type == null)
            {
                throw new InvalidOperationException("Trying to Load a Save that has not been registered");
            }

            return ((JObject)saveFile.Object).ToObject(type);
        }
    }
}
