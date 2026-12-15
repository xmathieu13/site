using site.Data;

namespace site.Services;

public record PagesResult(List<Article> Articles, int TotalPages);