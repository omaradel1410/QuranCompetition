using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using QuranCompetition.Business.Repositories;
using QuranCompetition.Shared.ViewModels.Categories;
using static QuranCompetition.Shared.MainConstants;

namespace QuranCompetition.Controllers
{
    public class PartsController(IPartsRepository repository) : BaseController
    {
        #region Fields_Probs && Constructor
        private readonly IPartsRepository _repository = repository;
        #endregion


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
        public async Task<IActionResult> PartDetails(long id)
        {
            try
            {
                var partListViewModel = await _repository.FindById<PartListViewModel>(id);
                if (partListViewModel == null)
                {
                    TempData[ResponseMessages.ErrorMessage] = "الجزء غير متاح";
                    return RedirectToAction(nameof(Index));
                }
                return View(partListViewModel);
            }
            catch (Exception ex)
            {
                await SaveError(ex, new { id }, GetUserId());
                throw new Exception("An Error Occurred");
            }
        }

        [Authorize(Roles = Roles.Admin)]
        public async Task<string> PartDetailss(long id)
        {
            try
            {
                var dtParams = GetDatatableParamsFromRequest();
                var jsonData = await _repository.GetPartDetails(dtParams, id);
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
        public async Task<IActionResult> Create(PartAddViewModel model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return View(model);
                }

                var result = await _repository.AddNew(model);
                if (result.IsSuccess)
                {
                    TempData[ResponseMessages.SuccessMessage] = "تم اضافة الفئة بنجاح";
                    return RedirectToAction(nameof(Index));
                }
                TempData[ResponseMessages.ErrorMessage] = result.Message;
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
                var item = await _repository.FindById<PartEditViewModel>(id);
                if (item == null)
                {
                    TempData[ResponseMessages.ErrorMessage] = "هذا الجزء غير متاح";
                    return RedirectToAction(nameof(Index));
                }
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
        public async Task<IActionResult> Edit(PartEditViewModel model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return View(model);
                }

                var result = await _repository.Update(model);
                if (result.IsSuccess)
                {
                    TempData[ResponseMessages.SuccessMessage] = "تم تعديل الفئة بنجاح";
                    return RedirectToAction(nameof(Index));
                }
                TempData[ResponseMessages.ErrorMessage] = result.Message;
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
                var partListViewModel = await _repository.FindById<PartListViewModel>(id);
                if (partListViewModel == null)
                {
                    TempData[ResponseMessages.ErrorMessage] = "هذا الجزء غير متاح";
                    return RedirectToAction(nameof(Index));
                }
                return View(partListViewModel);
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
                    TempData[ResponseMessages.SuccessMessage] = "تم حذف الفئة بنجاح";
                    return RedirectToAction(nameof(Index));
                }
                TempData[ResponseMessages.ErrorMessage] = result.Message;
                var data = await _repository.FindById<PartListViewModel>(id);
                return View(nameof(Delete), data);
            }
            catch (Exception ex)
            {
                await SaveError(ex, new { id }, GetUserId());
                throw new Exception("An Error Occurred");
            }
        }
    }
}
