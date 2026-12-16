using site.Dtos;

namespace site.Services;

public record ArticlePAgeDto(List<ArticleDto> Articles, int PageTotal);