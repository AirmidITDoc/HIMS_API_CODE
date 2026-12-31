using HIMS.Core.Domain.Grid;
using HIMS.Data.Models;
using System.Linq.Expressions;
using HIMS.Core.Domain.Grid;

namespace HIMS.Services.Administration
{
    public partial interface IWhatsAppEmailService
    {
        Task InsertAsync(TWhatsAppSmsOutgoing ObjWhatsApp, long Id, int UserId, string Username); //ReportRequestModel model, 
        Task InsertEmailAsync(TMailOutgoing ObjEmail, long Id, int UserId, string Username); //ReportRequestModel model, 
        Task InsertMailVimal(TMailOutgoing ObjEmail);
        //Task<IPagedList<TModel>> GetAllPagedAsync(GridRequestModel objGrid, IQueryable<TModel> query = null, Func<IQueryable<TModel>, IQueryable<TModel>> func = null);
    }
}
