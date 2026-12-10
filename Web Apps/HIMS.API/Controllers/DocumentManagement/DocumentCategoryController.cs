using Asp.Versioning;
using DocumentFormat.OpenXml.Office2010.Excel;
using HIMS.Api.Controllers;
using HIMS.Api.Models.Common;
using HIMS.API.Extensions;
using HIMS.Core;
using HIMS.Core.Domain.Grid;
using HIMS.Data.DTO.DocumentManagement;
using HIMS.Data.Models;
using HIMS.Services.DocumentManagement;
using HIMS.API.Models.DocumentManagement;
using HIMS.API.Utility;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HIMS.API.Controllers.DocumentManagement
{
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiController]
    [ApiVersion("1")]
    public class DocumentCategoryController : BaseController
    {
        private readonly IDocumentCategoryService _repository;
        public DocumentCategoryController(IDocumentCategoryService repository)
        {
            _repository = repository;
        }

        //List API
        [HttpGet("children")]
        [Permission(PageCode = "DocumentCategory", Permission = PagePermission.View)]
        public async Task<ApiResponse> Children(long ParentId = 0, long AdmissionId = 0)
        {
            if (ParentId < 0 || AdmissionId < 0)
                return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status400BadRequest, "Invalid category or admission.");
            return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status200OK, "Categories retrieved.", await _repository.GetChildrenAsync(ParentId, AdmissionId));
        }

        [HttpGet]
        [Route("[action]")]
        [Permission(PageCode = "DocumentCategory", Permission = PagePermission.View)]
        public async Task<ApiResponse> List(int Id)
        {
            List<DocumentCategoryDto> DocumentCategoryList = await _repository.GetTreeAsync(Id);
            return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status200OK, "Category tree retrieved successfully.", DocumentCategoryList);
        }
        //List API Get By Id
        [HttpGet("{id?}")]
        [Permission(PageCode = "DocumentCategory", Permission = PagePermission.View)]
        public async Task<ApiResponse> Get(int id)
        {
            if (id == 0)
            {
                return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status400BadRequest, "No data found.");
            }
            var data = await _repository.GetById(x => x.Id == id && !x.IsDeleted);
            return data == null
                ? ApiResponseHelper.GenerateResponse(ApiStatusCode.Status404NotFound, "Category not found.")
                : ApiResponseHelper.GenerateResponse(ApiStatusCode.Status200OK, "Category retrieved.", CategoryResult(data));
        }
        //Add API
        [HttpPost]
        [Permission(PageCode = "DocumentCategory", Permission = PagePermission.Add)]
        public async Task<ActionResult<ApiResponse>> Post(DocumentCategory obj)
        {
            if (obj.Id != 0 || obj.ParentId < 0 || string.IsNullOrWhiteSpace(obj.DocCategory) || obj.DocCategory.Trim().Length > 250 || obj.Icon?.Length > 50)
                return BadRequest(ApiResponseHelper.GenerateResponse(ApiStatusCode.Status400BadRequest, "Invalid category."));
            DocumentCategory model = new()
            {
                ParentId = obj.ParentId, DocCategory = obj.DocCategory.Trim(), Icon = obj.Icon,
                Color = DocumentCategoryColors.Normalize(obj.Color),
                SortOrder = obj.SortOrder, IsActive = true
            };
            try
            {
                await _repository.Add(model, CurrentUserId, CurrentUserName);
            }
            catch (ArgumentException ex) { return BadRequest(ApiResponseHelper.GenerateResponse(ApiStatusCode.Status400BadRequest, ex.Message)); }
            return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status200OK, "Record added successfully.", CategoryResult(model));
        }
        //Edit API
        [HttpPut("{id:int}")]
        [Permission(PageCode = "DocumentCategory", Permission = PagePermission.Edit)]
        public async Task<ActionResult<ApiResponse>> Edit(int id, DocumentCategoryEditModel obj)
        {
            if (id <= 0 || obj == null || obj.Id != id || string.IsNullOrWhiteSpace(obj.DocCategory) || obj.DocCategory.Trim().Length > 250 || obj.Icon?.Length > 50)
                return BadRequest(ApiResponseHelper.GenerateResponse(ApiStatusCode.Status400BadRequest, "Invalid category."));
            var data = await _repository.GetById(x => x.Id == id && !x.IsDeleted);
            if (data == null)
                return NotFound(ApiResponseHelper.GenerateResponse(ApiStatusCode.Status404NotFound, "Category not found."));

            if (obj.IconSpecified) data.Icon = obj.Icon;
            if (obj.ColorSpecified) data.Color = DocumentCategoryColors.Normalize(obj.Color);
            data.DocCategory = obj.DocCategory.Trim();
            if (obj.SortOrderSpecified) data.SortOrder = obj.SortOrder;
            var ignoreColumns = new List<string>();
            if (!obj.IconSpecified) ignoreColumns.Add(nameof(DocumentCategory.Icon));
            if (!obj.ColorSpecified) ignoreColumns.Add(nameof(DocumentCategory.Color));
            if (!obj.SortOrderSpecified) ignoreColumns.Add(nameof(DocumentCategory.SortOrder));
            try
            {
                await _repository.Update(data, CurrentUserId, CurrentUserName, ignoreColumns.ToArray());
            }
            catch (DbUpdateConcurrencyException) { return Conflict(ApiResponseHelper.GenerateResponse(ApiStatusCode.Status409Conflict, "Category was modified or deleted.")); }
            return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status200OK, "Record updated successfully.", CategoryResult(data));
        }
        //Delete API
        [HttpDelete]
        [Permission(PageCode = "DocumentCategory", Permission = PagePermission.Delete)]
        public async Task<ActionResult<ApiResponse>> Delete(int Id)
        {
            if (Id <= 0) return BadRequest(ApiResponseHelper.GenerateResponse(ApiStatusCode.Status400BadRequest, "Invalid category."));
            var result = await _repository.DeleteIfEmpty(Id, CurrentUserId, CurrentUserName);
            if (result == CategoryDeleteResult.NotFound)
                return NotFound(ApiResponseHelper.GenerateResponse(ApiStatusCode.Status404NotFound, "Category not found."));
            if (result == CategoryDeleteResult.NotEmpty)
                return Conflict(ApiResponseHelper.GenerateResponse(ApiStatusCode.Status409Conflict, "Category contains child folders or documents."));
            return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status200OK, "Record deleted successfully.");
        }

        private static DocumentCategoryModel CategoryResult(DocumentCategory model) => new()
        {
            Id = model.Id, ParentId = model.ParentId, DocCategory = model.DocCategory,
            Icon = model.Icon, Color = model.Color, SortOrder = model.SortOrder, IsActive = model.IsActive, IsDeleted = model.IsDeleted
        };
    }
}
