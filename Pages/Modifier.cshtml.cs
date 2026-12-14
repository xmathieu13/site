using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using site.Data;

namespace site.Pages;

[Authorize(Roles = "Admin")]
public class ModifierModel : PageModel
{
    private readonly AppDbContext _db;

    public ModifierModel(AppDbContext db)
    {
        _db = db;
    }

    [BindProperty]
    [Required(ErrorMessage = "Texte manquant")]
    public string Texte {get;set;} ="";

    public async Task<IActionResult> OnGet(int id)
    {
        var message = await _db.Messages.FindAsync(id);
        if(message == null)
        {
            return NotFound();
        }
        Texte = message.Message;
        return Page();
    }

    public async Task <IActionResult> OnPost(int id)
    {
        var message = await _db.Messages.FindAsync(id);
        if (!ModelState.IsValid)
        {
            return Page();
        }
        if(message != null)
        {
            message.Message = Texte;
            //_db.Messages.Update(message);
            await _db.SaveChangesAsync();
        }
        
        return RedirectToPage("Messages",new {id=(int?)null});
    }
}