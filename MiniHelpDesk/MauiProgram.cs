
/*************************************************************************
 * nazwa klasy:
 * MauiProgram
 *
 * opis:
 * Klasa konfiguruje aplikację MAUI i odpowiada za jej uruchomienie.
 *
 * pola / właściwości:
 * Brak własnych pól i właściwości.
 *
 * autor:
 * Miłosz Szczypior
 *************************************************************************/

namespace MiniHelpDesk;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();

        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

        return builder.Build();
    }
}
