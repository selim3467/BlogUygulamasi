namespace BlogUygulama.Areas.Author.Models.DTOs
{
    public record AuthorUserDTO
    {
        public string Id { get; init; }
        public string UserName { get; init; }
        public string Name { get; init; }
        public string Email { get; init; }
    }
}