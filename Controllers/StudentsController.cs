using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Newtonsoft.Json;
using QuranCompetition.Business.Repositories;
using QuranCompetition.Shared.ViewModels.Categories;
using QuranCompetition.Shared.ViewModels.Users;
using static QuranCompetition.Shared.MainConstants;

namespace QuranCompetition.Controllers
{
    public class StudentsController(IStudentRepository repository, IPartsRepository partsRepository) : BaseController
    {
        private readonly IStudentRepository _repository = repository;
        private readonly IPartsRepository _partsRepository = partsRepository;


        [Authorize(Roles = Roles.Admin)]
        public IActionResult Index()
        {
            return View();
        }

        [Authorize(Roles = Roles.Admin)]
        public async Task<string> GetList()
        {
            try
            {
                var dtParams = GetDatatableParamsFromRequest();
                var jsonData = await _repository.GetList(dtParams);
                return JsonConvert.SerializeObject(jsonData);
            }
            catch (Exception ex)
            {
                await SaveError(ex, new { }, GetUserId());
                throw new Exception("An Error Occurred");
            }
        }

        [Authorize(Roles = Roles.Admin)]
        public async Task<IActionResult> Create()
        {
            try
            {
                await LoadViewBag();
                return View();
            }
            catch (Exception ex)
            {
                await SaveError(ex, new { }, GetUserId());
                throw new Exception("An Error Occurred");
            }
        }

        [Authorize(Roles = Roles.Admin)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(StudentAddViewModel model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    await LoadViewBag();
                    return View(model);
                }

                var result = await _repository.AddNew(model);
                if (result.IsSuccess)
                {
                    TempData[ResponseMessages.SuccessMessage] = "تمت اضافة الطالب بنجاح";
                    return RedirectToAction(nameof(Index));
                }
                TempData[ResponseMessages.ErrorMessage] = result.Message;
                await LoadViewBag();
                return View(model);
            }
            catch (Exception ex)
            {
                await SaveError(ex, model, GetUserId());
                throw new Exception("An Error Occurred");
            }
        }

        [AllowAnonymous]
        public async Task<IActionResult> CreateByLink()
        {
            try
            {
                await LoadViewBag();
                return View();
            }
            catch (Exception ex)
            {
                await SaveError(ex, new { }, GetUserId());
                throw new Exception("An Error Occurred");
            }
        }

        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateByLink(StudentAddViewModel model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    await LoadViewBag();
                    return View(model);
                }

                var result = await _repository.AddByLink(model);
                if (result.IsSuccess)
                {
                    TempData[ResponseMessages.SuccessMessage] = "تمت اضافة الطالب بنجاح";
                    return RedirectToAction(nameof(CreateByLink));
                }
                TempData[ResponseMessages.ErrorMessage] = result.Message;
                await LoadViewBag();
                return View(model);
            }
            catch (Exception ex)
            {
                await SaveError(ex, model, GetUserId());
                throw new Exception("An Error Occurred");
            }
        }



        [Authorize(Roles = Roles.Admin)]
        public async Task<IActionResult> Edit(long id)
        {
            try
            {
                var item = await _repository.FindById<StudentEditViewModel>(id);
                if (item == null)
                {
                    TempData[ResponseMessages.ErrorMessage] = "Student does not exist";
                    return RedirectToAction(nameof(Index));
                }
                await LoadViewBag();    
                return View(item);
            }
            catch (Exception ex)
            {
                await SaveError(ex, new { id }, GetUserId());
                throw new Exception("An Error Occurred");
            }
        }

        [Authorize(Roles = Roles.Admin)]
        [ValidateAntiForgeryToken]
        [HttpPost]
        public async Task<IActionResult> Edit(StudentEditViewModel model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    await LoadViewBag();
                    return View(model);
                }

                var result = await _repository.Update(model);
                if (result.IsSuccess)
                {
                    TempData[ResponseMessages.SuccessMessage] = "Student has been Updated successfully";
                    return RedirectToAction(nameof(Index));
                }
                TempData[ResponseMessages.ErrorMessage] = result.Message;
                await LoadViewBag();
                return View(model);
            }
            catch (Exception ex)
            {
                await SaveError(ex, new { model }, GetUserId());
                throw new Exception("An Error Occurred");
            }
        }

        [Authorize(Roles = Roles.Admin)]
        public async Task<IActionResult> Delete(long id)
        {
            try
            {
                var vehicleTyp = await _repository.FindById<StudentListViewModel>(id);
                if (vehicleTyp == null)
                {
                    TempData[ResponseMessages.ErrorMessage] = "Student does not exist";
                    return RedirectToAction(nameof(Index));
                }
                await LoadViewBag();
                return View(vehicleTyp);
            }
            catch (Exception ex)
            {
                await SaveError(ex, new { id }, GetUserId());
                throw new Exception("An Error Occurred");
            }
        }


        [Authorize(Roles = Roles.Admin)]
        public async Task<IActionResult> ConfirmDelete(long id)
        {
            try
            {
                var result = await _repository.Delete(id);

                if (result.IsSuccess)
                {
                    TempData[ResponseMessages.SuccessMessage] = "Student has been deleted successfully";
                    return RedirectToAction(nameof(Index));
                }
                TempData[ResponseMessages.ErrorMessage] = result.Message;
                var data = await _repository.FindById<StudentListViewModel>(id);
                return View(nameof(Delete), data);
            }
            catch (Exception ex)
            {
                await SaveError(ex, new { id }, GetUserId());
                throw new Exception("An Error Occurred");
            }
        }

        [Authorize(Roles = Roles.Admin)]
        private async Task LoadViewBag()
        {
            ViewBag.Parts = new SelectList(await _partsRepository.GetDropDown(), "Id", "Name");
        }

    }
}
