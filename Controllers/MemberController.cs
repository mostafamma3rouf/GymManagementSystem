using GymManagementSystem.Services.Classes;
using GymManagementSystem.Services.Interfaces;
using GymManagementSystem.ViewModels.Member;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementSystem.Controllers
{
    public class MemberController : Controller
    {
        private readonly IMemberService memberService;
        private readonly IAttachmentService attachmentService;

        public MemberController(IMemberService memberService,
                                IAttachmentService attachmentService)
        {
            this.memberService = memberService;
            this.attachmentService = attachmentService;
        }

        #region Get All Members
        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            var memberVM = await memberService.GetAllMemberVMAsync(ct);
            return View(memberVM);
        }

        #endregion

        #region Get Member Details
        public IActionResult Details(int id, CancellationToken ct = default)
        {
            var memberDetails = memberService.GetMemberDetailsAsync(id, ct).Result;
            if (memberDetails is null)
            {
                TempData["ErrorMessage"] = "Member not found";
                return RedirectToAction(nameof(Index));
            }

            return View(memberDetails);
        }

        #endregion

        #region Create Members
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateMemberViewModel newMember, CancellationToken ct = default)
        {
            if (!ModelState.IsValid) return View(newMember);

            var result = await memberService.AddMemberAsync(newMember, ct);
            if (!result)
            {
                ModelState.AddModelError(string.Empty, "Faild to create member");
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
            var member = await memberService.GetMemberToUpdateAsync(id, ct);
            if (member is null)
            {
                TempData["ErrorMessage"] = "Member not found";
                return RedirectToAction(nameof(Index));
            }

            return View(member);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, UpdateMemberViewModel updateMemberVM, CancellationToken ct = default)
        {
            if(!ModelState.IsValid) return View(updateMemberVM);

            var result = await memberService.UpdateMemberAsync(id, updateMemberVM, ct);
            if (!result)
            {
                ModelState.AddModelError(string.Empty, "Faild to update member");
                return View(updateMemberVM);
            }

            TempData["SuccessMessage"] = "Member Updated Successfully";
            return RedirectToAction(nameof(Index));
        }
        #endregion

        #region Delete Member
        [HttpGet]
        public async Task<IActionResult> Delete(int id, CancellationToken ct = default)
        {
            var memberVM = await memberService.GetMemberDetailsAsync(id, ct);
            if(memberVM is null)
            {
                TempData["ErrorMessage"] = "Member Not Found";
                return RedirectToAction(nameof(Index));
            }

            return View(memberVM);
        }

        [HttpPost]
        public async Task<IActionResult> Deleteconfirmid(int id, CancellationToken ct = default)
        {
            var result = await memberService.DeleteMemberAsync(id, ct);
            if (result)
            {
                TempData["SuccessMessage"] = "Member deleted successfully";
            }
            else
            {
                TempData["ErrorMessage"] = "Cannot delete this member";
            }

            return RedirectToAction(nameof(Index));
        }
        #endregion

        #region Get The File
        [HttpGet]
        public async Task<IActionResult> Picture(int id, CancellationToken ct = default)
        {
            var photo = await memberService.GetMemberPhotoAsync(id, ct);
            if (string.IsNullOrEmpty(photo)) return NotFound();

            var file = attachmentService.GetFile(photo, "MemberPhotos");
            if (file is null) return NotFound();

            return File(file.Value.stream, file.Value.ContentType);
        }
        #endregion
    }
}
