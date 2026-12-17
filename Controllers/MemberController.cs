using Microsoft.AspNetCore.Mvc;
using MVC02.Services.Interfaces;
using MVC02.ViewModels.Member;

namespace MVC02.Controllers
{
    public class MemberController : Controller
    {
        private readonly IMemberService memberserice;
        private readonly IAttachmentService attachmentService;

        public MemberController(IMemberService memberserice,IAttachmentService attachmentService)
        {
            this.memberserice = memberserice;
            this.attachmentService = attachmentService;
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
            return View(result);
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
        #region Update Member

        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct = default)
        {
            var member = await memberserice.GetMemberToUpdateAsync (id, ct);
            if(member is null)
            {
                TempData["ErrorMessage"] = "Member Not Found";
                return RedirectToAction(nameof (Index));
            }
            return View(member);

        }

        [HttpPost]

        public async Task<IActionResult> Edit(int id, UpdateMemberViewModel updateMember, CancellationToken ct =default)
        {
            if(!ModelState.IsValid) return View(updateMember);
            var result = await memberserice.UpdateMemberAsync(id,updateMember, ct);
            if (!result)
            {
                ModelState.AddModelError(string.Empty, "Failed to Update Member");
                return View(updateMember);
            }
            TempData["SuccessMessage"] = "Member Updated Successfully";
            return RedirectToAction(nameof(Index));

        }

        #endregion

        #region Delete Member 

        [HttpGet]

        public async Task<ActionResult> Delete(int id)
        {
            var memberVM = await memberserice.GetMemberDetailsAsync(id);
            if(memberVM is null)
            {
                TempData["ErrorMessage"] = "Member Not Found";
                return RedirectToAction(nameof(Index));
            }
            return View(memberVM);
        }

        [HttpPost]

        public async Task<IActionResult> Delete(int id,CancellationToken ct =default)
        {
            var result = await memberserice.DeleteMemberAsync(id);

            if (result)
            {
                TempData["SuccessMessage"] = "Member Deleted Successfully";
            }
            else
            {
                TempData["ErrorMessage"] = "Can't Delete This Member";

            }

            return RedirectToAction(nameof(Index));
        }

        #endregion

        #region GetPhoto

        [HttpGet]
        public async Task<IActionResult> GetPhoto(int id, CancellationToken ct = default)
        {
            var photo = await memberserice.GetMemberPhotoAsync(id, ct);
            if (string.IsNullOrEmpty(photo)) return NotFound();
            var file = attachmentService.GetFile(photo, "MembersPhoto");
            if (photo is null) return NotFound();
            
            return File(file.Value.stream, file.Value.ContentType);
        }

        #endregion

    }
}
