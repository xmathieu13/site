using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using site.Data;
using Microsoft.EntityFrameworkCore;
namespace site.Pages;



[Authorize(Roles = "Admin")]
public class MessagesModel :PageModel
{   
    private readonly AppDbContext _db;

    public MessagesModel(AppDbContext db)
    {
        _db = db;
    }
    
    public List<ContactMessage> Messages{get;set;} = [];
    public ContactMessage ? Message = null;
    public async Task OnGet( int? id)
    {
        
        if (id != null)                  
        {
            Message = await _db.Messages.FindAsync(id);
            if (Message != null)
            {
                Messages.Add(Message); 
            }
              
        }
        else
        {
            Messages = await _db.Messages.ToListAsync();
        }
        
    }

    public async Task<IActionResult> OnPostSupprimer(int id)
    {
        Message = await _db.Messages.FindAsync(id);
        if (Message != null)                  
        {                             
            _db.Messages.Remove(Message);
            await _db.SaveChangesAsync();   
        }
        return RedirectToPage("Messages",new {id=(int?)null});
    }
}