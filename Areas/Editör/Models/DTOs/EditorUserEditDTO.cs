namespace BlogUygulama.Areas.Editör.Models.DTOs
{
    public record EditorUserEditDTO
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string UserName { get; set; }
        public string Email { get; set; }

        public List<string> Roles { get; set; } = new(); // Tüm roller
        public List<string> SelectedRoles { get; set; } = new(); // Seçilen roller
        public string? RoleInfo { get; set; } 
    }
}
