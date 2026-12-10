using Microsoft.AspNetCore.Mvc;
using MVC02.Services.Interfaces;
using MVC02.ViewModels.Member;

namespace MVC02.Controllers
{
    public class MemberController : Controller
    {
        private readonly IMemberService memberserice;

        public MemberController(IMemberService memberserice)
        {
            this.memberserice = memberserice;
        }
        #region Get All Members
        public async Task<IActionResult> Index(CancellationToken ct =default)
        {
            var result = await memberserice.GetAllMembersAsync(ct);
            return View(result);
        }


        #endregion

        #region Member Details
        public async Task<IActionResult> Details(int id, CancellationToken ct=default) 
        {
            var result = await memberserice.GetMemberDetailsAsync(id, ct);
            if (result is null)
            {
                TempData["ErrorMessage"] = "Member Not Found";
                return RedirectToAction(nameof(Index));
            }
            return View(result );
        }


        #endregion

        #region Create Member
        //Show Member Registration Form
        //GET
        [HttpGet]
        public ActionResult Create() 
        {
            return View();
        }
        [HttpPost]
        public async Task<ActionResult> Create(CreateMemberViewModel newMember, CancellationToken ct =default)
        {
            //Check ModelState
            if(!ModelState.IsValid) return View(newMember);
            //create
            var result = await memberserice.AddAsync(newMember,ct);
            if (!result)
            {
                ModelState.AddModelError(string.Empty, "Failed to Add Member");
                return View(newMember);
            }
            TempData["SuccessMessage"] = "Member Created Successfully";
            return RedirectToAction(nameof(Index));
        }

        #endregion

    }
}
