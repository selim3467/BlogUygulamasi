namespace BlogUygulama.Areas.Author.Models.DTOs
{
    public record AuthorUserEditDTO
    {
        public string Id { get; init; }
        public string Name { get; init; }
        public string Email { get; init; }
        public string UserName { get; init; }
    }
}
