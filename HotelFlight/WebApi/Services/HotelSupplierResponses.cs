using System.Collections.Concurrent;
using System.Text.Json;
using System.Text.Json.Nodes;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Options;

namespace WebApi.Services;

// Created for an inbound hotel request only. Never store supplier bodies in a singleton/cache/log.
public sealed class HotelSupplierResponses
{
    internal static readonly object ItemKey = new();
    public ConcurrentQueue<HotelSupplierResponse> Responses { get; } = new();
}

public sealed record HotelSupplierResponse(string Method, int HttpStatus, string? ContentType, JsonElement? Body, string? RawBody);

public sealed class HotelSupplierResponseHandler(IHttpContextAccessor accessor) : DelegatingHandler
{
    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        // HttpClientFactory handlers have their own DI scope; use the current inbound request's collector.
        var collector = accessor.HttpContext?.Items[HotelSupplierResponses.ItemKey] as HotelSupplierResponses;
        var response = await base.SendAsync(request, cancellationToken);
        if (collector == null) return response;
        try
        {
            var raw = await response.Content.ReadAsStringAsync(cancellationToken);
            JsonElement? body = null;
            try
            {
                using var document = JsonDocument.Parse(raw);
                body = document.RootElement.Clone();
            }
            catch (JsonException) { /* Preserve non-JSON upstream failures as text, never execute HTML. */ }
            var method = request.RequestUri?.AbsolutePath.TrimEnd('/').Split('/').LastOrDefault() ?? "Unknown";
            collector.Responses.Enqueue(new(method, (int)response.StatusCode,
                response.Content.Headers.ContentType?.ToString(), body, body.HasValue ? null : raw));
            return response;
        }
        catch
        {
            response.Dispose();
            throw;
        }
    }
}

public sealed class HotelSupplierResponseFilter(IOptions<JsonOptions> jsonOptions, ILogger<HotelSupplierResponseFilter> logger) :
    IAsyncResourceFilter, IAsyncAlwaysRunResultFilter, IAsyncExceptionFilter
{
    private static bool IsHotel(FilterContext context) => !context.HttpContext.Request.Path.StartsWithSegments("/api/admin") && context.ActionDescriptor is ControllerActionDescriptor action &&
        string.Equals(action.ControllerTypeInfo.Namespace, "WebApi.Controllers.HotelAPi", StringComparison.OrdinalIgnoreCase);

    public async Task OnResourceExecutionAsync(ResourceExecutingContext context, ResourceExecutionDelegate next)
    {
        if (IsHotel(context)) context.HttpContext.Items[HotelSupplierResponses.ItemKey] = new HotelSupplierResponses();
        await next();
    }

    public Task OnExceptionAsync(ExceptionContext context)
    {
        // If parsing/persistence fails after receiving TBO's reply, retain the reply for diagnosis.
        // In particular, never imply that a confirmed supplier booking can safely be retried.
        if (IsHotel(context) && context.Exception is not OperationCanceledException &&
            context.HttpContext.Items[HotelSupplierResponses.ItemKey] is HotelSupplierResponses collector && !collector.Responses.IsEmpty)
        {
            logger.LogError(context.Exception, "Hotel response processing failed after {SupplierResponseCount} supplier response(s). Trace {TraceId}",
                collector.Responses.Count, context.HttpContext.TraceIdentifier);
            var problem = new ProblemDetails { Status = 500, Title = "Hotel response processing failed",
                Detail = "Review the TBO response. For booking, cancellation or voucher requests, check status before retrying." };
            problem.Extensions["traceId"] = System.Diagnostics.Activity.Current?.Id ?? context.HttpContext.TraceIdentifier;
            context.Result = new ObjectResult(problem) { StatusCode = 500 };
            context.ExceptionHandled = true;
        }
        return Task.CompletedTask;
    }

    public async Task OnResultExecutionAsync(ResultExecutingContext context, ResultExecutionDelegate next)
    {
        if (IsHotel(context))
        {
            var captures = (context.HttpContext.Items[HotelSupplierResponses.ItemKey] as HotelSupplierResponses)?.Responses.ToArray()
                ?? Array.Empty<HotelSupplierResponse>();
            if (context.Result is ObjectResult result)
            {
                result.Value = AddResponses(result.Value, captures);
                result.DeclaredType = null;
            }
            else if (context.Result is JsonResult json)
                json.Value = AddResponses(json.Value, captures);
            else if (context.Result is ContentResult content)
                context.Result = new ObjectResult(AddResponses(content.Content, captures)) { StatusCode = content.StatusCode ?? 200 };
            // File/binary results are not JSON APIs and must remain downloadable.
        }
        await next();
    }

    private JsonObject AddResponses(object? value, HotelSupplierResponse[] captures)
    {
        var node = JsonSerializer.SerializeToNode(value, value?.GetType() ?? typeof(object), jsonOptions.Value.JsonSerializerOptions);
        var root = node as JsonObject ?? new JsonObject { ["data"] = node };
        root["tboResponses"] = JsonSerializer.SerializeToNode(captures, jsonOptions.Value.JsonSerializerOptions);
        return root;
    }
}

public sealed class JsonNodeNewtonsoftConverter : Newtonsoft.Json.JsonConverter
{
    public override bool CanConvert(Type objectType) => typeof(System.Text.Json.Nodes.JsonNode).IsAssignableFrom(objectType);

    public override void WriteJson(Newtonsoft.Json.JsonWriter writer, object? value, Newtonsoft.Json.JsonSerializer serializer)
    {
        if (value is System.Text.Json.Nodes.JsonNode node)
            writer.WriteRawValue(node.ToJsonString());
        else
            writer.WriteNull();
    }

    public override object? ReadJson(Newtonsoft.Json.JsonReader reader, Type objectType, object? existingValue, Newtonsoft.Json.JsonSerializer serializer) =>
        throw new NotImplementedException();
}

public sealed class JsonElementNewtonsoftConverter : Newtonsoft.Json.JsonConverter
{
    public override bool CanConvert(Type objectType) => objectType == typeof(System.Text.Json.JsonElement) || objectType == typeof(System.Text.Json.JsonElement?);

    public override void WriteJson(Newtonsoft.Json.JsonWriter writer, object? value, Newtonsoft.Json.JsonSerializer serializer)
    {
        if (value is System.Text.Json.JsonElement element)
            writer.WriteRawValue(element.GetRawText());
        else
            writer.WriteNull();
    }

    public override object? ReadJson(Newtonsoft.Json.JsonReader reader, Type objectType, object? existingValue, Newtonsoft.Json.JsonSerializer serializer) =>
        throw new NotImplementedException();
}


