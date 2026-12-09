using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using site.Data;

namespace site.Pages;

public class ContactModel : PageModel
{
    private readonly AppDbContext _db;
    public ContactModel(AppDbContext db)
    {
        _db = db;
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

    public void OnPost()                // exécuté quand on clique sur Envoyer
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
        _db.SaveChanges();
        Confirmation = $"Merci {Nom}, ton message a bien été reçu. On te recontacteras sur {Email}";
    }
}