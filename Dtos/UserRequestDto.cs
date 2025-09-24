namespace TSVNET.Dtos
{
    public class UserRequestDto
    {
        public string CompanyCode { get; set; } = null!;
        public string Id { get; set; } = null!;
        public string UserName { get; set; } = null!;
        public string? Password { get; set; }
        public string? Email { get; set; }
        public string? Authority { get; set; }
        public string? PositionLevel { get; set; }
        public string? JobTitle { get; set; }
    }
}
