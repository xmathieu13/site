using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using site.Data;

namespace site.Pages;



public class MessagesModel :PageModel
{   
    private readonly AppDbContext _db;

    public MessagesModel(AppDbContext db)
    {
        _db = db;
    }
    
    public List<ContactMessage> Messages{get;set;} = [];
    public ContactMessage ? Message = null;
    public void OnGet( int? id)
    {
        Message = _db.Messages.Find(id);
        if (Message != null)                  
        {                             
            Messages.Add(Message);   
        }
        else
        {
            Messages = _db.Messages.ToList();
        }
        
    }

    public IActionResult OnPostSupprimer(int id)
    {
        Message = _db.Messages.Find(id);
        if (Message != null)                  
        {                             
            _db.Messages.Remove(Message);
            _db.SaveChanges();   
        }
        return RedirectToPage("Messages",new {id=(int?)null});
    }
}