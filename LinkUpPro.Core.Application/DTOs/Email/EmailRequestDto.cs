

namespace LinkUpPro.Core.Application.DTOs.Email
{
    public class EmailRequestDto
    {
        public required string To { get; set; }
        public required string Subject { get; set; }
        public required string HtmlBody { get; set; }
    }
}
