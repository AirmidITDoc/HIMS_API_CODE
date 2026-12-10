using HIMS.API.Models.Common;
using HIMS.API.Models.Inventory;
using HIMS.API.Models.Masters;
using HIMS.API.Models.Nursing;
using HIMS.Data.DTO.Inventory;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Collections;
using System.Reflection;

namespace HIMS.API.Extensions
{
    public sealed class RequestScopeActionFilter : IAsyncActionFilter
    {
        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            if (context.HttpContext.Items["RequestContext"] is not RequestContext approved)
            {
                await next();
                return;
            }

            if (ScopeInputValidator.TryValidate(context.ActionArguments, approved, out string reason))
            {
                await next();
                return;
            }

            context.Result = new ObjectResult(new { message = reason })
            {
                StatusCode = StatusCodes.Status403Forbidden
            };
        }
    }

    public static class ScopeInputValidator
    {
        private static readonly HashSet<Type> TerminalTypes = new()
        {
            typeof(string), typeof(DateTime), typeof(DateTimeOffset), typeof(Guid), typeof(decimal)
        };

        public static bool TryValidate(object? value, RequestContext approved, out string reason)
        {
            return TryValidate(value, approved, out reason, 0, new HashSet<object>(ReferenceEqualityComparer.Instance));
        }

        private static bool TryValidate(object? value, RequestContext approved, out string reason, int depth,
            HashSet<object> visited)
        {
            reason = string.Empty;
            if (value == null || depth > 5 || value is Type)
                return true;

            Type type = value.GetType();
            if (type.IsPrimitive || type.IsEnum || type.IsValueType || TerminalTypes.Contains(type))
                return true;
            if (!visited.Add(value))
                return true;

            // Administrative assignments and business target IDs are protected by their
            // endpoint permissions, not by the administrator's active operational scope.
            if (value is LoginManagerModel or ItemMasterModel or SupplierModel or MedicalPrescriptionModel or PriscriptionReturnModel)
                return true;

            if ((value is AssignItemToStoreModel itemStore && !approved.CanAccessStore(itemStore.StoreId ?? 0)) ||
                (value is AssignSupplierToStoreModel supplierStore && !approved.CanAccessStore(supplierStore.StoreId ?? 0)))
            {
                reason = "One or more selected stores are not assigned to your account.";
                return false;
            }

            if (value is IDictionary dictionary)
            {
                foreach (DictionaryEntry entry in dictionary)
                {
                    if (entry.Key is string argumentName &&
                        string.Equals(argumentName, "StoreId", StringComparison.OrdinalIgnoreCase) &&
                        TryReadPositiveId(entry.Value, out int storeId) && storeId != approved.StoreId)
                    {
                        reason = "Store scope conflicts with the approved request context.";
                        return false;
                    }
                    if (entry.Key is string unitArgumentName &&
                        string.Equals(unitArgumentName, "UnitId", StringComparison.OrdinalIgnoreCase) &&
                        TryReadPositiveId(entry.Value, out int unitId) && unitId != approved.UnitId)
                    {
                        reason = "Unit scope conflicts with the approved request context.";
                        return false;
                    }
                    if (!TryValidate(entry.Value, approved, out reason, depth + 1, visited))
                        return false;
                }
                return true;
            }

            if (value is IEnumerable enumerable && value is not string)
            {
                foreach (object? item in enumerable)
                {
                    if (!TryValidate(item, approved, out reason, depth + 1, visited))
                        return false;
                }
                return true;
            }

            foreach (PropertyInfo property in type.GetProperties(BindingFlags.Instance | BindingFlags.Public)
                         .Where(property => property.CanRead && property.GetIndexParameters().Length == 0))
            {
                object? propertyValue;
                try { propertyValue = property.GetValue(value); }
                catch { continue; }

                if (string.Equals(property.Name, "StoreId", StringComparison.OrdinalIgnoreCase) &&
                    type != typeof(StoreMasterModel) &&
                    TryReadPositiveId(propertyValue, out int storeId) &&
                    storeId != approved.StoreId &&
                    !((type == typeof(AssignItemToStoreModel) || type == typeof(AssignSupplierToStoreModel)) &&
                      approved.CanAccessStore(storeId)))
                {
                    reason = "Store scope conflicts with the approved request context.";
                    return false;
                }
                if (string.Equals(property.Name, "UnitId", StringComparison.OrdinalIgnoreCase) &&
                    type != typeof(ParameterMasterModel) &&
                    TryReadPositiveId(propertyValue, out int unitId) && unitId != approved.UnitId)
                {
                    reason = "Unit scope conflicts with the approved request context.";
                    return false;
                }
                if (!TryValidate(propertyValue, approved, out reason, depth + 1, visited))
                    return false;
            }
            return true;
        }

        private static bool TryReadPositiveId(object? value, out int id)
        {
            id = 0;
            return value != null && int.TryParse(Convert.ToString(value), out id) && id > 0;
        }
    }
}
