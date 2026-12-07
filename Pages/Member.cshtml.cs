using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using WebMemberSystem_1.Models;


namespace WebMemberSystem_1.Pages

{
    [Authorize]
    public class MemberModel : PageModel
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public MemberModel(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }
        public int? MemberId { get; private set; }
        public string? Email { get; private set; }
        public async Task OnGetAsync()
        {
            var member = await _userManager.GetUserAsync(User);

            MemberId = member?.Id;
            Email = member?.Email;
        }
    }
}
