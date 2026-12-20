using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace WebApi.Services;

public sealed class HotelSupplierResponseOperationFilter : IOperationFilter
{
    public void Apply(OpenApiOperation operation, OperationFilterContext context)
    {
        if (context.ApiDescription.ActionDescriptor is not ControllerActionDescriptor action ||
            !string.Equals(action.ControllerTypeInfo.Namespace, "WebApi.Controllers.HotelAPi", StringComparison.OrdinalIgnoreCase)) return;
        operation.Description = (operation.Description ?? "") +
            "\nJSON responses include tboResponses: [{ method, httpStatus, contentType, body, rawBody }]. " +
            "body preserves the complete original supplier JSON, including casing, wrappers and unknown fields. " +
            "Non-JSON replies use rawBody. Multiple supplier calls appear separately. " +
            "An empty array means no supplier response was received in this request (e.g. validation, cache, database or transport failure). " +
            "Existing API HTTP status and booking validation still apply; supplier HTTP 200 alone does not mean booking success. " +
            "Original scalar/array API results are wrapped in data. File responses are unchanged.";
    }
}
