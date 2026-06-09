namespace BlogUygulama.Areas.Author.Models.DTOs
{
    public record AuthorCategoryEditDTO
    {
        public int Id { get; init; }
        public string Name { get; init; }
    }
}