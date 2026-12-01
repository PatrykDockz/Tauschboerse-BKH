using TauschboerseBKH.Models;

namespace TauschboerseBKH.Services;

internal static class Sitzung
{
    public static Nutzer? Nutzer { get; set; }

    public static bool IstAngemeldet => Nutzer is not null;
}
