namespace site.Data;

public class Article
{
    public int Id {get; private set;}
    public string Content {get;set;} = ""; 

    public Category? Category {get;set;}

    public int? CategoryId { get; set; }

}