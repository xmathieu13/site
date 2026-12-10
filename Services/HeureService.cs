using System.Globalization;

namespace site.Services;

public class HeureService : IHeureService
{
    public string Maintenant()
    {
        return DateTime.Now.ToString("dd/MM/yyyy HH:mm",new CultureInfo("fr-FR"));
    }
}