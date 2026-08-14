using LinkUpPro.Core.Application.DTOs.Email;
using LinkUpPro.Core.Application.Interfaces.Services;

namespace LinkUpPro.Core.Application.Interfaces.Services
{
    public interface IEmailService
    {
        Task SendAsync(EmailRequestDto emailRequestDto);
    }
}