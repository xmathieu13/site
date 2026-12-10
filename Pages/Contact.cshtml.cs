using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using site.Data;
using site.Services;

namespace site.Pages;

public class ContactModel : PageModel
{
    private readonly AppDbContext _db;
    private readonly IHeureService  _iheureService;
    private readonly IConfiguration _configuration;
    public ContactModel(AppDbContext db,IHeureService iheureService, IConfiguration configuration)
    {
        _db = db;
        _iheureService = iheureService;
        _configuration = configuration;
    }
    [BindProperty]
    [Required(ErrorMessage = "Pas bon")]
    public string Nom{get;set;} ="";

    [BindProperty]
    [Required(ErrorMessage = "Pas bon")]
    public string Message { get; set; } = "";

    public string? Confirmation { get; set; }

    [BindProperty]
    [EmailAddress(ErrorMessage ="Un mail !! avec @")]
    [Required(ErrorMessage = "Pas bon")]
    public string Email {get;set;} ="";

    public async Task OnPost()               
    {
        if (!ModelState.IsValid)
        {
            return;
        }
        var message = new ContactMessage
        {
            Nom = Nom,
            Email = Email,
            Message = Message
        };
        _db.Messages.Add(message);
        await _db.SaveChangesAsync();
        var site = _configuration["Reglages:Nom"];
        Confirmation = $"Merci {Nom}, ton message a bien été reçu le {_iheureService.Maintenant()}. On te recontacteras sur {Email} depuis le site {site}";
    }
}