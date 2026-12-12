using Asp.Versioning;
using HIMS.Api.Controllers;
using HIMS.Api.Models.Common;
using HIMS.API.Extensions;
using HIMS.API.Models.IPPatient;
using HIMS.API.Models.Masters;
using HIMS.API.Models.OTManagement;
using HIMS.Core;
using HIMS.Core.Domain.Grid;
using HIMS.Core.Infrastructure;
using HIMS.Data;
using HIMS.Data.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Transactions;

namespace HIMS.API.Controllers.OTManagement
{
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiController]
    [ApiVersion("1")]
    public class OTAnaesthesiaClearanceController : BaseController
    {
        private readonly IGenericService<TOtAnaesthesiaClearance> _repository;
        private readonly Data.Models.HIMSDbContext _context;

        public OTAnaesthesiaClearanceController(IGenericService<TOtAnaesthesiaClearance> repository, Data.Models.HIMSDbContext context)
        {
            _repository = repository;
            _context = context;
        }
        //List API
        [HttpPost]
        [Route("[action]")]

        [Permission(PageCode = "OTReservation|OTManagement", Permission = PagePermission.View)]
        
        public async Task<IActionResult> List(GridRequestModel objGrid)
        {
            IPagedList<TOtAnaesthesiaClearance> OTAnaesthesiaClearanceList = await _repository.GetAllPagedAsync(objGrid);
            return Ok(OTAnaesthesiaClearanceList.ToGridResponse(objGrid, "OTAnaesthesiaClearanceList "));
        }

        [HttpGet("{id?}")]
       [Permission(PageCode = "OTReservation|OTManagement", Permission = PagePermission.View)]
       
        public async Task<ApiResponse> Get(int id)
        {

            var data1 = await _repository.GetById(x => x.AnaesthesiaClearanceId == id);
            return data1.ToSingleResponse<TOtAnaesthesiaClearance, OTAnaesthesiaClearanceModel>("TOtAnaesthesiaClearance");
        }


        //Add API
        [HttpPost]
        [Permission(PageCode = "OTReservation|OTManagement", Permission = PagePermission.Add)]
       
        public async Task<ApiResponse> Post(OTAnaesthesiaClearanceModel obj)
        {
            TOtAnaesthesiaClearance model = obj.MapTo<TOtAnaesthesiaClearance>();
            
            if (obj.AnaesthesiaClearanceId == 0)
            {
               
                model.CreatedBy = CurrentUserId;
                model.CreatedDate = AppTime.Now;
                using var scope = new TransactionScope(TransactionScopeOption.Required, new TransactionOptions { IsolationLevel = System.Transactions.IsolationLevel.ReadCommitted }, TransactionScopeAsyncFlowOption.Enabled);
                await _repository.Add(model, CurrentUserId, CurrentUserName);
                var workflowAction = await _context.TPatientWorkflowActions.FirstOrDefaultAsync(x => x.Opipid == obj.Opipid && x.Opiptype == obj.Opiptype && x.WorkflowId == 3);
                if (workflowAction != null)
                {
                    workflowAction.ActionStatus = "Completed";
                    workflowAction.ModifiedBy = CurrentUserId;
                    workflowAction.ModifiedDate = AppTime.Now;

                    await _context.SaveChangesAsync();
                }
                scope.Complete();
            }
            else
                return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status500InternalServerError, "Invalid params");
            return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status200OK, "Record  added successfully.",model.AnaesthesiaClearanceId);
        }
        //Edit API
        [HttpPut("{id:int}")]

        [Permission(PageCode = "OTReservation|OTManagement", Permission = PagePermission.Edit)]
      
        public async Task<ApiResponse> Edit(OTAnaesthesiaClearanceModel obj)
        {
            TOtAnaesthesiaClearance model = obj.MapTo<TOtAnaesthesiaClearance>();
            if (obj.AnaesthesiaClearanceId == 0)
                return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status500InternalServerError, "Invalid params");
            else
            {
                model.ModifiedBy = CurrentUserId;
              
                model.ModifiedDate = AppTime.Now;
                using var scope = new TransactionScope(TransactionScopeOption.Required, new TransactionOptions { IsolationLevel = System.Transactions.IsolationLevel.ReadCommitted }, TransactionScopeAsyncFlowOption.Enabled);
                await _repository.Update(model, CurrentUserId, CurrentUserName, new string[2] { "CreatedBy", "CreatedDate" });
                var workflowAction = await _context.TPatientWorkflowActions.FirstOrDefaultAsync(x => x.Opipid == obj.Opipid && x.Opiptype == obj.Opiptype && x.WorkflowId == 3);
                if (workflowAction != null)
                {
                    workflowAction.ActionStatus = "Completed";
                    workflowAction.ModifiedBy = CurrentUserId;
                    workflowAction.ModifiedDate = AppTime.Now;

                    await _context.SaveChangesAsync();
                }
                scope.Complete();
            }
            return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status200OK, "Record  updated successfully.",model.AnaesthesiaClearanceId);
        }
    }
}