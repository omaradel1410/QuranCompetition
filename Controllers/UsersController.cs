using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Newtonsoft.Json;
using QuranCompetition.Business.Repositories;
using QuranCompetition.Controllers;
using QuranCompetition.Shared.ViewModels.Users;
using static QuranCompetition.Shared.MainConstants;

namespace QuranCompetition.Controllers;

public class UsersController(IUsersRepository repository) : BaseController
{
    #region Fields_Probs && Constructor
    private readonly IUsersRepository _repository = repository;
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

    [AllowAnonymous]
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

    [AllowAnonymous]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateUserViewModel model, CancellationToken cancellationToken)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                await LoadViewBag();
                return View(model);
            }

            var result = await _repository.AddNewUser(model, GetUserId(), cancellationToken);
            if (result.IsSuccess)
            {
                TempData[ResponseMessages.SuccessMessage] = "تمت اضافة المستخدم بنجاح!";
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

    [Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> Edit(string id)
    {
        try
        {
            var item = await _repository.GetUserById(id);
            if (!item.IsSuccess)
            {
                TempData[ResponseMessages.ErrorMessage] = item.Message;
                return RedirectToAction(nameof(Index));
            }
            await LoadViewBag();
            return View(item.Data);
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
    public async Task<IActionResult> Edit(UpdateUserViewModel model, CancellationToken cancellationToken)
    {
        try
        {
            if (!ModelState.IsValid)
            {

                await LoadViewBag();
                return View(model);
            }

            var result = await _repository.UpdateUser(model,GetUserId(), cancellationToken);
            if (result.IsSuccess)
            {
                TempData[ResponseMessages.SuccessMessage] = "تمت تعديل المستخدم بنجاح";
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
    public async Task<IActionResult> Delete(string id)
    {
        try
        {
            var result = await _repository.GetUserById(id);
            if (!result.IsSuccess)
            {
                TempData[ResponseMessages.ErrorMessage] = result.Message;
                return RedirectToAction(nameof(Index));
            }
            return View(result.Data);
        }
        catch (Exception ex)
        {
            await SaveError(ex, new { id }, GetUserId());
            throw new Exception("An Error Occurred");
        }
    }


    [Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> ConfirmDelete(string id)
    {
        try
        {
            var result = await _repository.DeleteUser(id);

            if (result.IsSuccess)
            {
                TempData[ResponseMessages.SuccessMessage] = "تم مسح المستخدم بنجاح";
                return RedirectToAction(nameof(Index));
            }
            TempData[ResponseMessages.ErrorMessage] = result.Message;
            var resultDetails = await _repository.GetUserById(id);
            if (!resultDetails.IsSuccess)
            {
                TempData[ResponseMessages.ErrorMessage] = resultDetails.Message;
                return RedirectToAction(nameof(Index));
            }
            return View(nameof(Delete), resultDetails.Data);
        }
        catch (Exception ex)
        {
            await SaveError(ex, new { id }, GetUserId());
            throw new Exception("An Error Occurred");
        }
    }

    private async Task LoadViewBag()
    {

    }


}
