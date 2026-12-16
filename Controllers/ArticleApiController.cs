using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using site.Dtos;
using site.Services;

namespace site.Controllers;

[ApiController]
[Route("api/articles")]
public class ArticleApiController(ArticleService articleService) : ControllerBase
{
    
    [HttpGet]
    public async Task<ActionResult> GetAll(int pageNumber = 1)
    {
        var article = await articleService.AllArticles(pageNumber);
        var articleDtos = article.Articles.Select(a => new ArticleDto(a.Id, a.Content, a.Category?.Name)).ToList();
        var pageResult = new ArticlePAgeDto(articleDtos, article.TotalPages);
        return  Ok(pageResult);
    }
    
    [HttpPost]
    [Authorize(AuthenticationSchemes="Jwt",Roles = "Admin")]
    public async Task<ActionResult> CreateArticle(CreateArticleDto createArticleDto)
    {
        var result = await articleService.CreateArticle(createArticleDto.Content, createArticleDto.IdCategory);
        if (!result)
        {
            return new BadRequestResult();
        }
        return Ok();
    }
    [HttpGet("{id:int}")]
    public async Task<ActionResult> OneArticle(int id)
    {
        var article = await articleService.OneArticle(id);
        if (article == null)
        {
            return new NotFoundResult();
        }
        return Ok(new ArticleDto(article.Id, article.Content, article.Category?.Name));
    }

    [HttpPut("{id:int}")]
    [Authorize(AuthenticationSchemes="Jwt",Roles = "Admin")]
    public async Task<ActionResult> UpdateArticle(int id,CreateArticleDto dto)
    {
        var result = await articleService.UpdateArticle(id, dto.Content, dto.IdCategory);
        if (!result)
        {
            return  NotFound();
        }
        
        return NoContent();
    }
    [HttpDelete("{id:int}")]
    [Authorize(AuthenticationSchemes="Jwt",Roles = "Admin")]
    public async Task<ActionResult> DeleteArticle(int id)
    {
        var result = await articleService.DeleteArticle(id);
        if (!result)
        {
            return  NotFound();
        }
        
        return NoContent();
    }
}