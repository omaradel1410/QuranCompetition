using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuranCompetition.Business.Extensions;
using QuranCompetition.Shared;
using QuranCompetition.Shared.ViewModels.Datatable;

namespace QuranCompetition.Controllers
{
    [Authorize]
    public class BaseController : Controller
    {
        /// <summary>
        /// Logs an error to the cloud and console.
        /// </summary>
        /// <param name="param">The parameter associated with the error.</param>
        /// <param name="ex">The exception to log.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        protected async Task SaveError(Exception ex, object param, string logId)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(ex.Message);
            Console.ForegroundColor = ConsoleColor.Black;
            var data = new
            {
                Param = param,
                UserId = logId,
            };
            Console.WriteLine(ex.Message);
        }

        protected DataTableParamsViewModel GetDatatableParamsFromRequest()
        {
            return new DataTableParamsViewModel
            {
                Draw = Convert.ToInt32(HttpContext.Request.Query[MainConstants.DataTableParams.Draw]),
                SearchValue = HttpContext.Request.Query[MainConstants.DataTableParams.Search],
                Start = HttpContext.Request.Query[MainConstants.DataTableParams.Start],
                Length = HttpContext.Request.Query[MainConstants.DataTableParams.Length],
                SortColumn = HttpContext.Request.Query[MainConstants.DataTableParams.Order],
                SortColumnDirection = HttpContext.Request.Query[MainConstants.DataTableParams.OrderDir]
            };
        }
        protected string GetUserId()
        {
            return User.Identity?.GetUserId() ?? string.Empty;
        }
        //protected long? GetUserSellerId()
        //{
        //    return User.Identity?.GetUserSellerId();
        //}

    }
}
