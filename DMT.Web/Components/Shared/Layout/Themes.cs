using MudBlazor;

namespace DMT.Web.Components.Shared.Layout;

public static class Themes
{
    public static MudTheme Default
    {
        get
        {
            return new MudTheme
            {
                PaletteLight = new PaletteLight
                {
                    Primary = Colors.Indigo.Default,
                    Secondary = Colors.Amber.Default,
                    AppbarBackground = Colors.Indigo.Darken3,
                    DrawerBackground = Colors.Gray.Lighten4,
                    DrawerText = Colors.Gray.Darken3,
                    Background = Colors.Gray.Lighten5
                }
            };
        }
    }
}
