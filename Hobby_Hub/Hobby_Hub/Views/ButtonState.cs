using System;
using System.Collections.Generic;
using System.Text;

namespace Hobby_Hub.Views
{
    public static class ButtonState
    {
        public static bool IsSearchButtonSelected { get; set; }
        public static bool IsChatButtonSelected { get; set; }
        public static bool IsEventsButtonSelected { get; set; }
        public static bool IsProfileButtonSelected { get; set; }

        static ButtonState()
        {
            IsSearchButtonSelected = false;
            IsChatButtonSelected = false;
            IsEventsButtonSelected = false;
            IsProfileButtonSelected = false;
        }
    }
}
