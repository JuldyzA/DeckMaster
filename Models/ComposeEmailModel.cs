using Microsoft.AspNetCore.Mvc;

namespace DeckMaster.Models
{
    public class ComposeEmailModel : Controller
    {
        public string? Subject { get; set; }
        public string? Email { get; set; }
        public string? Body { get; set; }

    }
}
