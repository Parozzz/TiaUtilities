using TiaUtilities.Generation.GridHandler.Data;
using TiaUtilities.Generation.Placeholders;
using TiaUtilities.Generation.GridHandler;
using TiaUtilities.Generation.Alarms.Configurations;
using TiaUtilities.Generation.Alarms.Data;
using TiaUtilities.Generation.Alarms.Template;
using TiaUtilities.Generation.GridHandler.CustomColumns.SuggestionColumn;
using TiaUtilities.JSScript;

namespace TiaUtilities.Generation.Alarms.Module.Tab
{
    public class AlarmGenTab : ICleanable, ISaveable<AlarmGenTabSave>
    {
        private readonly MultiGridOperationHandler multiGrid;
        private readonly AlarmGenModule module;
        private readonly AlarmMainConfiguration mainConfig;
        private readonly AlarmGenTemplateContainer templateContainer;

        public string Name { get => this.TabPage.Text; set => this.TabPage.Text = value; }
        public TabPage TabPage { get; init; }
        public AlarmTabConfiguration TabConfig { get; init; }

        private readonly GridDataPreviewer<DeviceRowData> deviceDataPreview;
        private readonly GridHandler<DeviceRowData> deviceGridHandler;

        public List<DeviceRowData> DeviceDataList { get => [.. deviceGridHandler.DataSource.GetNotEmptyClonedDataDict().Keys]; } //Return CLONED data, otherwise operations on the xml generation will affect the table!

        private bool dirty = false;

        public AlarmGenTab(MultiGridOperationHandler multiGrid, AlarmGenModule module, AlarmMainConfiguration mainConfig, AlarmGenTemplateContainer templateHandler, TabPage tabPage)
        {
            this.module = module;
            this.multiGrid = multiGrid;
            this.mainConfig = mainConfig;
            this.templateContainer = templateHandler;
            this.TabPage = tabPage;

            this.TabConfig = new();
            GenUtils.CopyJsonFieldsAndProperties(MainForm.ProgramSettingsV1.PresetAlarmTabConfiguration, this.TabConfig);
            
            AlarmGenPlaceholdersHandler placeholdersHandler = new(mainConfig, this.TabConfig);
            this.deviceDataPreview = new();
            this.deviceGridHandler = new(MainForm.ProgramSettingsV1.GridSettings, this.multiGrid, this.deviceDataPreview, placeholdersHandler) { InitializeRowCount = AlarmGenModule.DEVICE_GRID_ROW_COUNT };
        }

        public void Init()
        {
            #region DEVICE_GRID_SETUP
            this.deviceGridHandler.ExcelDragPreview += (sender, args) => GridUtils.DragPreview(args, deviceGridHandler);
            this.deviceGridHandler.ExcelDragDone += (sender, args) => GridUtils.DragDone(args, deviceGridHandler);

            SuggestionTextBoxColumn templateSuggestionColumn = new() { ItemsCallback = () => templateContainer.Select(t => t.Name) };

            //COLUMNS
            this.deviceGridHandler.Columns.AddTextBox(DeviceRowData.NAME, 125);
            this.deviceGridHandler.Columns.Add(templateSuggestionColumn, DeviceRowData.TEMPLATE, 200);
            this.deviceGridHandler.Columns.AddTextBox(DeviceRowData.PLACEHOLDERS, 300);
            this.deviceGridHandler.Columns.AddTextBox(DeviceRowData.DESCRIPTION, 0);

            this.deviceGridHandler.Init();
            this.deviceDataPreview.Function = (column, deviceData) => null;

            this.deviceGridHandler.ScriptVariableList.Add(JSScriptVariable.ReadOnlyValue("tabName", () => this.TabPage.Text));
            #endregion

            this.TabPage.TextChanged += (sender, args) => this.dirty = true;
            this.Translate();
        }

        public void Selected()
        {
            this.multiGrid.SetActiveGrid(this.deviceGridHandler);
        }

        private void Translate()
        {
            //
        }

        public bool IsDirty() => this.dirty || this.TabConfig.IsDirty() || this.deviceGridHandler.IsDirty();
        public void Wash()
        {
            this.dirty = false;
            this.TabConfig.Wash();
            this.deviceGridHandler.Wash();
        }

        public AlarmGenTabSave CreateSave()
        {
            AlarmGenTabSave save = new()
            {
                TabConfig = TabConfig,
                Name = TabPage.Text,
                DeviceGrid = deviceGridHandler.CreateSave()
            };

            GenUtils.CopyJsonFieldsAndProperties(TabConfig, save.TabConfig);
            return save;
        }

        public void LoadSave(AlarmGenTabSave save)
        {
            this.TabPage.Text = save.Name;
            GenUtils.CopyJsonFieldsAndProperties(save.TabConfig, TabConfig);

            this.deviceGridHandler.LoadSave(save.DeviceGrid);
        }

        public void ParseTemplateRenamed(string oldName, string newName)
        {
            var indexes = this.deviceGridHandler.DataSource.GetNotEmptyIndexes();
            foreach (var index in indexes)
            {
                var data = this.deviceGridHandler.DataSource[index];
                if(oldName.Equals(data.Template))
                {
                    data.Template = newName;
                }
            }

            this.deviceGridHandler.ViewManipulator.Refresh();
        }

        public Control GetGridControl() => this.deviceGridHandler.GetControl();
    }
}
