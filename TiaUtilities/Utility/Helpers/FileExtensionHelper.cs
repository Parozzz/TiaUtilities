using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TiaUtilities.Utility.Helpers
{
    public static class FileExtensionHelper
    {
        public class Extension(string Description, string MainExtension, params string[] OtherExtensions)
        {
            public string Main { get; init; } = MainExtension;
            public string[] Others { get; init; } = OtherExtensions;
            public string Description { get; init; } = Description;

            public string GetExtensions() => $"*.{this.Main}," + String.Join(",", this.Others.Select(x => $"*.{x}"));

            public override string ToString() => this.Main;
        }

        public readonly static Extension XML = new("Xml Files", "xml");
        public readonly static Extension JSON = new("JSON Files", "json");

        public readonly static Extension SVG = new("Vector Files", "svg");

        public readonly static Extension EXCEL = new("Excel Files", "xlsx", "xls");
    }
}
