using System.ComponentModel.DataAnnotations;

namespace site.Dtos;

public class CreateArticleDto
{
    [Required(ErrorMessage = "Contenu manquant")]
    public string Content { get; set; } = "";
    
    public int IdCategory { get; set; }
}