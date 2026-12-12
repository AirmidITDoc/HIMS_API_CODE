using HIMS.Core.Domain.Grid;
using HIMS.Data.DataProviders;
using HIMS.Data.DTO.Administration;
using HIMS.Data.DTO.OPPatient;
using HIMS.Data.Models;
using Microsoft.EntityFrameworkCore;
using HIMS.Core.Infrastructure;
using System.Transactions;

namespace HIMS.Services.Inventory
{
    public class LoginService : ILoginService
    {
        private readonly Data.Models.HIMSDbContext _context;
        public LoginService(HIMSDbContext HIMSDbContext)
        {
            _context = HIMSDbContext;
        }
        public virtual async Task<IPagedList<LoginGetMobileDto>> GetListAsyncg(GridRequestModel model)
        {
            return await DatabaseHelper.GetGridDataBySp<LoginGetMobileDto>(model, "ps_getMobileNo");
        }
        public virtual async Task<IPagedList<LoginManagerListDto>> GetListAsync(GridRequestModel model)
        {
            return await DatabaseHelper.GetGridDataBySp<LoginManagerListDto>(model, "ps_Rtrv_UserList");
        }
        public virtual async Task<IPagedList<LoginConfigUserWiseListDto>> GetListAsyncL(GridRequestModel model)
        {
            return await DatabaseHelper.GetGridDataBySp<LoginConfigUserWiseListDto>(model, "ps_M_LoginConfigListUserWise");
        }
        public virtual async Task<IPagedList<LoginStoreUserWiseListDto>> GetListAsyncLC(GridRequestModel model)
        {
            return await DatabaseHelper.GetGridDataBySp<LoginStoreUserWiseListDto>(model, "ps_M_LoginStoreUserWise");
        }
        public virtual async Task<IPagedList<UserCashCounterMasterDTO>> GetListAsyncLCashCounter(GridRequestModel model)
        {
            return await DatabaseHelper.GetGridDataBySp<UserCashCounterMasterDTO>(model, "ps_M_LoginCashCounterUserWise");
        }

        public virtual async Task<IPagedList<LoginAccessConfigListDto>> GetListAsyncLA(GridRequestModel model)
        {
            return await DatabaseHelper.GetGridDataBySp<LoginAccessConfigListDto>(model, "ps_M_LoginAccessConfigList");
        }
        public virtual async Task<IPagedList<LoginUnitUserWiseListDto>> GetListAsyncLU(GridRequestModel model)
        {
            return await DatabaseHelper.GetGridDataBySp<LoginUnitUserWiseListDto>(model, "ps_M_LoginUnitUserWise");
        }
        public virtual async Task InsertAsync(LoginManager objLogin, int UserId, string Username)
        {
            if (!string.IsNullOrWhiteSpace(objLogin.Password) && !PasswordHash.IsHash(objLogin.Password))
                objLogin.Password = PasswordHash.Create(objLogin.Password);
            using var scope = new TransactionScope(TransactionScopeOption.Required, new TransactionOptions { IsolationLevel = System.Transactions.IsolationLevel.ReadCommitted }, TransactionScopeAsyncFlowOption.Enabled);
            {
                _context.LoginManagers.Add(objLogin);
                await _context.SaveChangesAsync();

                scope.Complete();
            }
        }
        //public virtual async Task UpdateAsync(LoginManager objLogin, int UserId, string Username)
        //{
        //    using var scope = new TransactionScope(TransactionScopeOption.Required, new TransactionOptions { IsolationLevel = System.Transactions.IsolationLevel.ReadCommitted }, TransactionScopeAsyncFlowOption.Enabled);
        //    {
        //        // Delete details table realted records

        //        var lst = await _context.TLoginAccessDetails.Where(x => x.LoginId == objLogin.UserId).ToListAsync();
        //        if (lst.Count > 0)
        //        {
        //            _context.TLoginAccessDetails.RemoveRange(lst);
        //        }

        //        // Delete details table realted records
        //        var lsts = await _context.TLoginUnitDetails.Where(x => x.LoginId == objLogin.UserId).ToListAsync();
        //        if (lst.Count > 0)
        //        {
        //            _context.TLoginUnitDetails.RemoveRange(lsts);
        //        }
        //        // Delete details table realted records
        //        var lstd = await _context.TLoginStoreDetails.Where(x => x.LoginId == objLogin.UserId).ToListAsync();
        //        if (lst.Count > 0)
        //        {
        //            _context.TLoginStoreDetails.RemoveRange(lstd);
        //        }
        //        // Update header & detail table records
        //        _context.LoginManagers.Update(objLogin);
        //        _context.Entry(objLogin).State = EntityState.Modified;
        //        await _context.SaveChangesAsync();
        //        scope.Complete();
        //    }
        //}
        public virtual async Task UpdateAsync(LoginManager objLogin, int UserId, string Username, string[]? ignoreColumns = null)
        {
            using var scope = new TransactionScope(TransactionScopeOption.Required, new TransactionOptions { IsolationLevel = System.Transactions.IsolationLevel.ReadCommitted }, TransactionScopeAsyncFlowOption.Enabled);
            {  

                var existing = await _context.LoginManagers
                    .AsNoTracking().FirstOrDefaultAsync(x => x.UserId == objLogin.UserId);

                if (existing == null)
                    throw new Exception("Login record not found");
                _context.ChangeTracker.Clear();
                objLogin.AddedBy = existing.AddedBy;
                objLogin.UserToken = existing.UserToken;
                if (string.IsNullOrWhiteSpace(objLogin.Password))
                    objLogin.Password = existing.Password;
                else if (!PasswordHash.IsHash(objLogin.Password))
                    objLogin.Password = PasswordHash.Create(objLogin.Password);


                //  Delete related records
                var accessList = await _context.TLoginAccessDetails
                .Where(x => x.LoginId == objLogin.UserId)
                .ToListAsync();
                if (accessList.Any())
                    _context.TLoginAccessDetails.RemoveRange(accessList);

                var unitList = await _context.TLoginUnitDetails
                    .Where(x => x.LoginId == objLogin.UserId)
                    .ToListAsync();
                if (unitList.Any())
                    _context.TLoginUnitDetails.RemoveRange(unitList);

                var storeList = await _context.TLoginStoreDetails
                    .Where(x => x.LoginId == objLogin.UserId)
                    .ToListAsync();
                if (storeList.Any())
                    _context.TLoginStoreDetails.RemoveRange(storeList);

                // Delete related Cash Counter records
                var cashCounterList = await _context.TLoginCashCounterDetails
                    .Where(x => x.LoginId == objLogin.UserId)
                    .ToListAsync();

                if (cashCounterList.Any())
                    _context.TLoginCashCounterDetails.RemoveRange(cashCounterList);

                //  Attach entity
                _context.Attach(objLogin);
                _context.Entry(objLogin).State = EntityState.Modified;

                //  Ignore specific columns (AFTER attach)
                if (ignoreColumns != null && ignoreColumns.Length > 0)
                {
                    var entry = _context.Entry(objLogin);
                    foreach (var column in ignoreColumns)
                    {
                        entry.Property(column).IsModified = false;
                    }
                }

                objLogin.ModifiedBy = UserId;
                objLogin.ModifiedDate = DateTime.Now;
                await _context.SaveChangesAsync();
                scope.Complete();
            }
        }
        public virtual async Task CancelAsync(LoginManager objLogin, int CurrentUserId, string CurrentUserName)
        {
            using var scope = new TransactionScope(TransactionScopeOption.Required, new TransactionOptions { IsolationLevel = System.Transactions.IsolationLevel.ReadCommitted }, TransactionScopeAsyncFlowOption.Enabled);
            {
                // Update header table records
                LoginManager objLog = await _context.LoginManagers.FindAsync(objLogin.UserId);
                objLog.IsActive = false;
                //objLog.IsAdminMultiview = true;
                objLog.CreatedDate = objLogin.CreatedDate;
                objLog.CreatedBy = objLogin.CreatedBy;
                _context.LoginManagers.Update(objLog);
                _context.Entry(objLog).State = EntityState.Modified;
                await _context.SaveChangesAsync();

                scope.Complete();
            }
        }

        public virtual async Task updatepassAsync(LoginManager objLogin, int CurrentUserId, string CurrentUserName)
        {
            using var scope = new TransactionScope(
                TransactionScopeOption.Required,
                new TransactionOptions { IsolationLevel = IsolationLevel.ReadCommitted },
                TransactionScopeAsyncFlowOption.Enabled
            );

            LoginManager user = await _context.LoginManagers.FindAsync(objLogin.UserId);
            if (user != null)
            {
                user.UserName = objLogin.UserName;
                user.Password = PasswordHash.Create(objLogin.Password!);

                user.ModifiedBy = objLogin.ModifiedBy;
                user.ModifiedDate = objLogin.ModifiedDate;

                _context.Entry(user).State = EntityState.Modified;
                await _context.SaveChangesAsync();

                scope.Complete();
            }
        }
        //public virtual async Task updatepassAsync(LoginManager objLogin, int CurrentUserId, string CurrentUserName)
        //{
        //    using var scope = new TransactionScope(TransactionScopeOption.Required, new TransactionOptions { IsolationLevel = System.Transactions.IsolationLevel.ReadCommitted }, TransactionScopeAsyncFlowOption.Enabled);
        //    {
        //        // Update header table records
        //        LoginManager user = await _context.LoginManagers.FindAsync(objLogin.UserId);
        //        user.Password = user.Password;
        //        user.ModifiedDate = objLogin.ModifiedDate;
        //        user.ModifiedBy = objLogin.ModifiedBy;
        //        _context.LoginManagers.Update(user);
        //        _context.Entry(user).State = EntityState.Modified;
        //        await _context.SaveChangesAsync();

        //        scope.Complete();
        //    }
        //}

    }
}