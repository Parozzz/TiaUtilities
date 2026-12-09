
namespace TiaUtilities.Resources
{
    public static class ImageResources
    {
        private const string FOLDER = "Resources/Images";

        public static Image ALIAS_GENERATOR { get => GetImage("AliasGenerator.png"); }
        public static Image ALARM_GENERATOR { get => GetImage("AlarmGenerator.png"); }
        public static Image DUPLICATE_DB { get => GetImage("DuplicateDB.png"); }

        public static Image TICK_7138168_007435 { get => GetImage("tick-7138168-007435.png"); }
        public static Image CROSS_1364737_B8192C { get => GetImage("cross-1364737-b8192c.png"); }

        public static Image A_TO_Z_72773 { get => GetImage("a-to-z-72773.png"); }
        public static Image ADD_501366_007435 { get => GetImage("add-501366-007435.png"); }
        public static Image CLOSE_193002 { get => GetImage("close-193002.png"); }
        public static Image CLOSE_193002_FF001C { get => GetImage("close-193002-FF001C.png"); }
        public static Image EDIT_562275 { get => GetImage("edit-562275.png"); }
        public static Image PLAY_GREEN => GetImage("play-6444203-007435.png");
        public static Image TRANSFER { get => GetImage("noun-transfer-7710063.png"); }
        public static Image EFFECT { get => GetImage("effect_4433833.png"); }
        public static Image SEARCH { get => GetImage("search_8180752.png"); }
        public static Image DROPDOWN { get => GetImage("dropdown_6972189.png"); }
        public static Image DELETE => GetImage("delete_8439989.png");
        public static Image DELETE_RED => GetImage("delete_8439989_FF001C.png");
        public static Image DUPLICATE => GetImage("duplicate_7573756.png");
        public static Image RENAME => GetImage("rename_6778502.png");
        public static Image SAVE = GetImage("noun-save-2433498.png");

        public static Image DOUBLE_ARROW_DOWN_3134107 { get => GetImage("double-arrow-down-3134107.png"); }
        public static Image DOUBLE_ARROW_UP_3134107 { get => GetImage("double-arrow-up-3134107.png"); }

        public static Image DRAG_8187494 { get => GetImage($"drag-8187494.png"); }

        public static Image QUESTION_MARK_8412400_007435 { get => GetImage("questionmark_8412440_007435.png"); }

        private static Image GetImage(string imageName)
        {
            return Image.FromFile($"{FOLDER}/{imageName}");
        }
    }
}
