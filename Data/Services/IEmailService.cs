using DeckMaster.Models;
using SendGrid;

namespace DeckMaster.Data.Services
{
    public interface IEmailService
    {
        Task<Response> SendSingleEmail(ComposeEmailModel payload);
    }
}

