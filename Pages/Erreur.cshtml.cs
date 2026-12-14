using Microsoft.AspNetCore.Mvc.RazorPages;

namespace site.Pages;

public class Erreur : PageModel
{
    public string Message { get; set; } = "";
    public void OnGet(int code)
    {
        if (code == 404)
        {
            Message = "Erreur 404";
        }
        if (code == 500)
        {
            Message = "Erreur 500";
        }
    }
}