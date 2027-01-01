using HIMS.Core.Domain.Grid;
using HIMS.Core.Infrastructure;
using HIMS.Data;
using HIMS.Data.DataProviders;
using HIMS.Data.DTO.Inventory;
using HIMS.Data.DTO.OPPatient;
using HIMS.Data.Extensions;
using HIMS.Data.Models;
using HIMS.Services.Utilities;
using LinqToDB;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using System.Data;
using System.Transactions;


namespace HIMS.Services.Inventory
{
    public class BillingService : IBillingService
    {
        private readonly Data.Models.HIMSDbContext _context;
        public BillingService(HIMSDbContext HIMSDbContext)
        {
            _context = HIMSDbContext;
        }
        public virtual async Task<IPagedList<BillingServiceDto>> GetListAsync(GridRequestModel model)
        {
            return await DatabaseHelper.GetGridDataBySp<BillingServiceDto>(model, "ps_Rtrv_ServiceList_Pagn");
        }
        public virtual async Task<IPagedList<PackageDetListDto>> GetListAsyncD(GridRequestModel model)
        {
            return await DatabaseHelper.GetGridDataBySp<PackageDetListDto>(model, "m_Retrieve_PackageDetails");
        }
        public virtual async Task<IPagedList<PackageServiceInfoListDto>> GetListAsync1(GridRequestModel model)
        {
            return await DatabaseHelper.GetGridDataBySp<PackageServiceInfoListDto>(model, "ps_Rtrv_PackageServiceInfo");
        }
        public virtual async Task<IPagedList<PackageServiceInfoListDto>> ListAsync(GridRequestModel model)
        {
            return await DatabaseHelper.GetGridDataBySp<PackageServiceInfoListDto>(model, "m_Rtrv_ServiceClassdetail");
        }
        public virtual async Task<IPagedList<CouponTemplateDetailsDto>> CouponTemplateDetailsListAsync(GridRequestModel model)
        {
            return await DatabaseHelper.GetGridDataBySp<CouponTemplateDetailsDto>(model, "ps_Rtrv_MCouponTemplateDetails");
        }
        public virtual async Task<IPagedList<ServicePackageDto>> PackageServiceListAsync(GridRequestModel model)
        {
            return await DatabaseHelper.GetGridDataBySp<ServicePackageDto>(model, "ps_Rtrv_PackageServiceList");
        }

        public virtual async Task InsertCouponTemplateAsync(List<MCouponTemplateDetail> couponTemplates, int UserId, string Username)
        {
            using var scope = new TransactionScope(TransactionScopeOption.Required, new TransactionOptions { IsolationLevel = System.Transactions.IsolationLevel.ReadCommitted }, TransactionScopeAsyncFlowOption.Enabled);

            if (couponTemplates.Count > 0)
            {
                var couponServiceIds = couponTemplates.Select(x => x.CouponServiceId).Distinct().ToList();
                var existingCouponTemplates = await _context.MCouponTemplateDetails
                    .Where(x => couponServiceIds.Contains(x.CouponServiceId))
                    .ToListAsync();

                if (existingCouponTemplates.Count > 0)
                    _context.MCouponTemplateDetails.RemoveRange(existingCouponTemplates);
            }

            foreach (var couponTemplate in couponTemplates)
            {
                couponTemplate.CouponTemplateId = 0;
                couponTemplate.CreatedBy = UserId;
                couponTemplate.CreatedDate = AppTime.Now;
                couponTemplate.ModifiedBy = null;
                couponTemplate.ModifiedDate = null;
                _context.MCouponTemplateDetails.Add(couponTemplate);
            }

            await _context.SaveChangesAsync();

            var serviceIdsToUpdate = couponTemplates
                .Where(x => x.CouponServiceId.HasValue && x.CouponServiceId > 0)
                .Select(x => x.CouponServiceId!.Value)
                .Distinct()
                .ToList();
            var services = await _context.ServiceMasters
                .Where(x => serviceIdsToUpdate.Contains(x.ServiceId))
                .ToListAsync();

            foreach (var couponTemplate in couponTemplates.Where(x => x.CouponServiceId.HasValue && x.CouponServiceId > 0))
            {
                var service = services.FirstOrDefault(x => x.ServiceId == couponTemplate.CouponServiceId);
                if (service != null)
                {
                    service.PackageType = couponTemplate.PackageType;
                    service.PackageExpDays = couponTemplate.CouponDays;
                }
            }

            if (services.Count > 0)
                await _context.SaveChangesAsync();

            scope.Complete();
        }

        public virtual async Task<bool> UpdateCouponTemplateAsync(List<MCouponTemplateDetail> couponTemplates, int UserId)
        {
            var couponTemplateIds = couponTemplates.Select(x => x.CouponTemplateId).ToList();
            if (couponTemplateIds.Any(id => id <= 0) || couponTemplateIds.Distinct().Count() != couponTemplateIds.Count)
                return false;

            using var scope = new TransactionScope(TransactionScopeOption.Required, new TransactionOptions { IsolationLevel = System.Transactions.IsolationLevel.ReadCommitted }, TransactionScopeAsyncFlowOption.Enabled);

            var existingCouponTemplates = await _context.MCouponTemplateDetails
                .Where(x => couponTemplateIds.Contains(x.CouponTemplateId))
                .ToListAsync();

            if (existingCouponTemplates.Count != couponTemplates.Count)
                return false;

            foreach (var couponTemplate in couponTemplates)
            {
                var existing = existingCouponTemplates.Single(x => x.CouponTemplateId == couponTemplate.CouponTemplateId);
                existing.CouponName = couponTemplate.CouponName;
                existing.CouponDescription = couponTemplate.CouponDescription;
                existing.CouponDays = couponTemplate.CouponDays;
                existing.GroupId = couponTemplate.GroupId;
                existing.SubGroupId = couponTemplate.SubGroupId;
                existing.ServiceId = couponTemplate.ServiceId;
                existing.DiscPer = couponTemplate.DiscPer;
                existing.DiscAmount = couponTemplate.DiscAmount;
                existing.Qty = couponTemplate.Qty;
                existing.Price = couponTemplate.Price;
                existing.CouponEncounterCount = couponTemplate.CouponEncounterCount;
                existing.CouponPrice = couponTemplate.CouponPrice;
                existing.PackageType = couponTemplate.PackageType;
                existing.ModifiedBy = UserId;
                existing.ModifiedDate = AppTime.Now;
                existing.CouponServiceId = couponTemplate.CouponServiceId;
            }

            await _context.SaveChangesAsync();

            var serviceData = couponTemplates.FirstOrDefault(x => x.ServiceId.HasValue && x.ServiceId > 0);
            if (serviceData != null)
            {
                var service = await _context.ServiceMasters
                    .FirstOrDefaultAsync(x => x.ServiceId == serviceData.ServiceId);

                if (service != null)
                {
                    service.PackageType = serviceData.PackageType;
                    service.PackageExpDays = serviceData.CouponDays;
                    await _context.SaveChangesAsync();
                }
            }

            scope.Complete();
            return true;
        }

        public virtual async Task InsertAsync(ServiceMaster objService, int UserId, string Username, int OldTariffId)
        {
            using var scope = new TransactionScope(TransactionScopeOption.Required, new TransactionOptions { IsolationLevel = System.Transactions.IsolationLevel.Serializable }, TransactionScopeAsyncFlowOption.Enabled);

            const string serviceCodePrefix = "SER";
            var existingServiceCodes = await _context.ServiceMasters
                .Where(x => !string.IsNullOrEmpty(x.ServiceCode) && x.ServiceCode.StartsWith(serviceCodePrefix))
                .Select(x => x.ServiceCode!)
                .ToListAsync();

            var lastSequenceNumber = existingServiceCodes
                .Select(code => int.TryParse(code.Substring(serviceCodePrefix.Length), out var number) ? number : 0)
                .DefaultIfEmpty(0)
                .Max();
            objService.ServiceCode = $"{serviceCodePrefix}{lastSequenceNumber + 1:D3}";

            _context.ServiceMasters.Add(objService);
            await _context.SaveChangesAsync();

            if (_context.Database.GetDbConnection().State != ConnectionState.Open)
                await _context.Database.OpenConnectionAsync();

            DatabaseHelper odal = new();
            odal.SetConnection(_context.Database.GetDbConnection());          
            if (_context.Database.CurrentTransaction != null)
                odal.SetTransaction(_context.Database.CurrentTransaction.GetDbTransaction()); 

            string[] allowedKeys = { "OldTariffId" };
            var entity = objService.ToDictionary();
            foreach (var rProperty in entity.Keys.ToList())
            {
                if (!allowedKeys.Contains(rProperty))
                    entity.Remove(rProperty);
            }

            entity["OldTariffId"] = OldTariffId;

            odal.ExecuteNonQueryNew("ps_Assign_Service", CommandType.StoredProcedure, "", entity);

            scope.Complete();
        }


        public virtual async Task UpdateAsync(ServiceMaster objService, int userId, string username, int tariffId, string[]? ignoreColumns = null)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var existingService = await _context.ServiceMasters.FirstOrDefaultAsync(x => x.ServiceId == objService.ServiceId);

                if (existingService == null)
                    throw new Exception("Service not found");

                //  Update parent values
                _context.Entry(existingService).CurrentValues.SetValues(objService);

                // Ignore specific columns
                if (ignoreColumns?.Length > 0)
                {
                    foreach (var column in ignoreColumns)
                    {
                        _context.Entry(existingService).Property(column).IsModified = false;
                    }
                }

                //  Delete old ServiceDetail records
                var oldDetails = await _context.ServiceDetails
                    .Where(x => x.ServiceId == objService.ServiceId && x.TariffId == tariffId).ToListAsync();

                _context.ServiceDetails.RemoveRange(oldDetails);

                // Insert new ServiceDetail records
                if (objService.ServiceDetails != null && objService.ServiceDetails.Any())
                {
                    foreach (var detail in objService.ServiceDetails)
                    {
                        detail.ServiceDetailId = 0;

                        detail.ServiceId = objService.ServiceId;
                        detail.TariffId = tariffId;

                        _context.ServiceDetails.Add(detail);
                    }
                }

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public virtual async Task CancelAsync(ServiceMaster objService, int CurrentUserId, string CurrentUserName)
        {
            using var scope = new TransactionScope(TransactionScopeOption.Required, new TransactionOptions { IsolationLevel = System.Transactions.IsolationLevel.ReadCommitted }, TransactionScopeAsyncFlowOption.Enabled);
            {
                // Update header table records
                ServiceMaster objBilling = await _context.ServiceMasters.FindAsync(objService.ServiceId);
                objBilling.IsActive = false;
                objBilling.CreatedDate = objService.CreatedDate;
                objBilling.CreatedBy = objService.CreatedBy;
                _context.ServiceMasters.Update(objBilling);
                _context.Entry(objBilling).State = EntityState.Modified;
                await _context.SaveChangesAsync();

                scope.Complete();
            }
        }
        public virtual async Task<List<ServiceMaster>> GetAllRadiologyTest()
        {
            var query = from M in _context.ServiceMasters
                        where M.IsActive == true
                        orderby M.ServiceId
                        select M;

            return await query.ToListAsync();
        }


        public virtual async Task<List<BillingServiceListDto>> GetServiceListwithGroupWise(int TariffId, int ClassId, string isPathRad, string ServiceName)
        {
            // If serviceName is '%' (wildcard), set it to null for filtering
            if (ServiceName == "%")
            {
                ServiceName = null;
            }

            // Start constructing the query
            var query = _context.ServiceMasters
                .Join(_context.GroupMasters, service => service.GroupId, group => group.GroupId, (service, group) => new { service, group })
                .Join(_context.ServiceDetails, sg => sg.service.ServiceId, detail => detail.ServiceId, (sg, detail) => new { sg.service, sg.group, detail })
                .Where(x => (string.IsNullOrEmpty(ServiceName) || x.service.ServiceName.Contains(ServiceName)) // Handle ServiceName condition
                            && x.detail.TariffId == TariffId
                            && x.detail.ClassId == ClassId
                            && x.service.IsActive == true) // Only active services
                .Select(x => new BillingServiceListDto
                {
                    ServiceId = x.service.ServiceId,
                    ServiceName = x.service.ServiceName,
                    Price = x.detail.ClassRate,
                    IsPathology = x.service.IsPathology,
                    IsRadiology = x.service.IsRadiology,
                    TariffId = x.detail.TariffId
                });

            // Filter based on IsPathRad value
            if (isPathRad == "1") // Pathology
            {
                query = query.Where(x => x.IsPathology == 1);
            }
            else if (isPathRad == "2") // Radiology
            {
                query = query.Where(x => x.IsRadiology == 1);
            }
            else // Neither pathology nor radiology
            {
                query = query.Where(x => x.IsPathology == 0 && x.IsRadiology == 0);
            }

            // Return the results
            return await query.ToListAsync();
        }





        public virtual List<BillingServiceDtoList> GetServicewithGroupWiseList(int TariffId, int ClassId, string SrvcName)
        {

            DatabaseHelper sql = new();
            SqlParameter[] para = new SqlParameter[3];

            para[0] = new SqlParameter("@TariffId", TariffId);
            para[1] = new SqlParameter("@ClassId", ClassId);
            para[2] = new SqlParameter("@SrvcName", SrvcName);


            return sql.FetchListBySP<BillingServiceDtoList>("m_Rtrv_ServicesList", para);
        }

        public virtual void UpdateDifferTariff(ServiceDetail ObjServiceDetail, long OldTariffId, long NewTariffId, int UserId, string UserName)
        {
            DatabaseHelper odal = new();

            string[] detailEntity = { "ServiceDetailId", "ServiceId", "ClassId", "ClassRate", "TariffId", "DiscountAmount", "DiscountPercentage", "Service", "PatientRate", "Cprate" };
            var sEntity = ObjServiceDetail.ToDictionary();

            foreach (var rProperty in detailEntity)
            {
                sEntity.Remove(rProperty);
            }

            // Add parameters manually
            sEntity["OldTariffId"] = OldTariffId;
            sEntity["NewTariffId"] = NewTariffId;
            odal.ExecuteNonQuery("ps_Assign_Servicesto_DifferTraiff", CommandType.StoredProcedure, sEntity);
        }
        public virtual void InsertS(ServiceWiseCompanyCode ObjServiceWiseCompanyCode, int UserId, string UserName)
        {
            using var scope = new TransactionScope(TransactionScopeOption.Required, new TransactionOptions { IsolationLevel = System.Transactions.IsolationLevel.ReadCommitted }, TransactionScopeAsyncFlowOption.Enabled);

            DatabaseHelper odal = new();

            string[] SEntity = { "ServiceDetCompId", "ServiceId", "CompanyCode", "CompanyServicePrint", "IsInclusionOrExclusion", "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" };
            var Entity = ObjServiceWiseCompanyCode.ToDictionary();

            foreach (var rProperty in SEntity)
            {
                Entity.Remove(rProperty);
            }

            odal.ExecuteNonQuery("ps_insert_ServiceWiseCompanyCode", CommandType.StoredProcedure, Entity);
            scope.Complete();

        }
        public virtual async Task<List<ServiceMasterDTO>> GetServiceListwithTraiff(int TariffId, string ServiceName, long SubGroupId, long GroupId, long ClassId)
        {
            var qry = from s in _context.ServiceMasters
                      join d in _context.ServiceDetails on s.ServiceId equals d.ServiceId
                      where s.IsActive == true
                            && (ServiceName == "" || s.ServiceName.Contains(ServiceName))
                            && (TariffId == 0 || d.TariffId == TariffId)
                            && (SubGroupId == 0 || s.SubGroupId == SubGroupId)
                            && (GroupId == 0 || s.GroupId == GroupId)
                            && (ClassId == 0 || d.ClassId == ClassId)
                      select new ServiceMasterDTO()
                      {
                          ServiceId = s.ServiceId,
                          GroupId = s.GroupId,
                          ServiceShortDesc = s.ServiceShortDesc,
                          ServiceName = s.ServiceName,
                          ClassRate = d.ClassRate ?? 0,
                          TariffId = d.TariffId ?? 0,
                          ClassId = d.ClassId ?? 0,
                          IsEditable = s.IsEditable,
                          CreditedtoDoctor = s.CreditedtoDoctor,
                          IsPathology = s.IsPathology,
                          IsRadiology = s.IsRadiology,
                          IsActive = s.IsActive,
                          PrintOrder = s.PrintOrder,
                          IsPackage = s.IsPackage,
                          DoctorId = s.DoctorId,
                          IsDocEditable = s.IsDocEditable
                      };

            return await qry.Take(50).ToListAsync();

        }
        public virtual void Insert(List<MPackageDetail> ObjMPackageDetail, int UserId, string Username, long? PackageTotalDays, long? PackageIcudays, decimal? PackageMedicineAmount, decimal? PackageConsumableAmount)
        {
            DatabaseHelper odal = new();
            var tokensObj = new
            {
                ServiceId = Convert.ToInt32(ObjMPackageDetail[0].ServiceId)

            };
            odal.ExecuteNonQuery("Delete_PackageDetails", CommandType.StoredProcedure, tokensObj.ToDictionary());
            foreach (var item in ObjMPackageDetail)
            {

                string[] AEntity = { "PackageId","CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" };
                var Pentity = item.ToDictionary();
                foreach (var rProperty in AEntity)
                {
                    Pentity.Remove(rProperty);
                }
                Pentity["PackageTotalDays"] = PackageTotalDays;
                Pentity["PackageIcudays"] = PackageIcudays;
                Pentity["PackageMedicineAmount"] = PackageMedicineAmount;
                Pentity["PackageConsumableAmount"] = PackageConsumableAmount;
                Pentity["CreatedBy"] = UserId;

                odal.ExecuteNonQuery("PS_insert_PackageDetails", CommandType.StoredProcedure, Pentity);
                //item.PackageId = Convert.ToInt32(VPackageId);

            }
        }
        public virtual BillingServiceNewListDto GetServiceListNew(int TariffId, string? ServiceName, int PageIndex, int PageSize)
        {
            BillingServiceNewListDto objMain = new() { Data = new List<BillingServiceList>(), Columns = new() };
            DatabaseHelper sql = new();
            SqlParameter[] para = new SqlParameter[4];
            para[0] = new SqlParameter("@TariffId", TariffId);
            para[1] = new SqlParameter("@ServiceName", ServiceName);
            para[2] = new SqlParameter("@PageIndex", PageIndex);
            para[3] = new SqlParameter("@PageSize", PageSize);
            DataTable dt = sql.FetchDataTableBySP("GET_SERVICES_NEW", para);
            foreach (DataColumn dc in dt.Columns)
            {
                if (dc.ColumnName != "TotalCount" && dc.ColumnName != "ServiceId" && dc.ColumnName != "ServiceName")
                {
                    objMain.Columns.Add(new BillingServiceColumns()
                    {
                        ClassId = dc.ColumnName.Split('|')[1].ToInt(),
                        ClassName = dc.ColumnName.Split('|')[0]
                    });
                }
            }
            foreach (DataRow dr in dt.Rows)
            {
                BillingServiceList obj = new()
                {
                    TotalCount = dr["TotalCount"].ToInt(),
                    ServiceId = dr["ServiceId"].ToInt(),
                    ServiceName = HIMS.Data.Extensions.DynamicLinqExpressionBuilder.ConvertToString(dr["ServiceName"]), // Explicitly specify the namespace
                    ColumnValues = new List<BillingServiceColumnValue>()
                };
                foreach (DataColumn dc in dt.Columns)
                {
                    if (dc.ColumnName != "TotalCount" && dc.ColumnName != "ServiceId" && dc.ColumnName != "ServiceName" )
                    {
                        obj.ColumnValues.Add(new BillingServiceColumnValue()
                        {
                            ClassId = dc.ColumnName.Split('|')[1].ToInt(),
                            ClassValue = dr[dc].ToInt()
                        });
                    }
                }
                objMain.Data.Add(obj);
            }
            return objMain;
        }
        public virtual async Task SaveServicesNew(int TariffId, List<BillingServiceNew> Data)
        {
            List<ServiceDetail> lst = new();
            foreach (var item in Data)
            {
                int serviceId = item.ServiceId;
                foreach (var cls in item.ColumnValues)
                {
                    lst.Add(new ServiceDetail() { ServiceId = serviceId, TariffId = TariffId, ClassId = cls.ClassId, ClassRate = cls.ClassValue });
                }
            }
            if (lst.Count > 0)
            {
                _context.ServiceDetails.RemoveRange(_context.ServiceDetails.Where(x => x.TariffId == TariffId));
                await _context.ServiceDetails.AddRangeAsync(lst);
                await _context.SaveChangesAsync();
            }
        }
        public List<PathologyServiceComboDto> PathologyServicesearch(string Keyword)
        {
            DatabaseHelper sql = new();
            SqlParameter[] para = new SqlParameter[1];
            para[0] = new SqlParameter("@Keyword", Keyword);
            return sql.FetchListBySP<PathologyServiceComboDto>("Rtrv_PathologyServiceCombo", para);
        }
        public List<RadiologyServiceComboDto> RadiologyServicesearch(string Keyword)
        {
            DatabaseHelper sql = new();
            SqlParameter[] para = new SqlParameter[1];
            para[0] = new SqlParameter("@Keyword", Keyword);
            return sql.FetchListBySP<RadiologyServiceComboDto>("Rtrv_RadiologyServiceCombo", para);
        }

        public async Task Import(List<ServiceDetail> lst)
        {
            foreach (var item in lst)
            {
                var exist = await _context.ServiceDetails.FirstOrDefaultAsync(x => x.ServiceId == item.ServiceId && x.ClassId == item.ClassId && x.TariffId == item.TariffId);
                if ((exist?.ServiceDetailId ?? 0) > 0)
                {
                    exist.ClassRate = item.ClassRate;
                    exist.Cprate = item.Cprate;
                    exist.DiscountPercentage = item.DiscountPercentage;
                    exist.DiscountAmount = item.DiscountAmount;
                    exist.PatientRate = item.PatientRate;
                    exist.Service = item.Service;
                    _context.Entry(exist).State = EntityState.Modified;
                }
                else
                {
                    _context.ServiceDetails.Add(item);
                }
            }
            await _context.SaveChangesAsync();
        }

    }
}




