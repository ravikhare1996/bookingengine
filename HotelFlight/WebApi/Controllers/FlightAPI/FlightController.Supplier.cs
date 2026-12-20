using Microsoft.AspNetCore.Mvc;
using WebApi.Models.FlightAPI;

namespace WebApi.Controllers.FlightAPI;

public partial class FlightController
{
    [HttpGet("Authenticate")]
    public async Task<IActionResult> Authenticate(CancellationToken cancellationToken)
    {
        try
        {
            var authentication = await _tokens.GetAsync(_runtime, cancellationToken);
            if (authentication?.Error?.ErrorCode == 6)
                return Unauthorized(new { Status = "Failed", ErrorCode = 6, Message = authentication.Error.ErrorMessage ?? "Invalid authentication credentials.", SupplierResponse = GetSupplierResponse(authentication) });

            if (!string.IsNullOrWhiteSpace(authentication?.TokenId))
                return Ok(new { Status = 1, TokenId = "server-managed", Environment = _runtime.Environment, Message = "Supplier session is ready. Tokens are managed by the backend." });

            if (authentication?.TimedOut == true)
                return StatusCode(504, new { Status = "Timeout", Message = authentication.TransportError ?? "TBO authentication request timed out.", SupplierResponse = GetSupplierResponse(authentication) });

            return StatusCode(authentication?.HttpStatusCode is >= 400 and <= 599 ? authentication.HttpStatusCode.Value : 502,
                new
                {
                    Status = "Failed",
                    Message = authentication?.TransportError ?? authentication?.Error?.ErrorMessage ?? "Authentication failed at TBO.",
                    ErrorCode = authentication?.Error?.ErrorCode,
                    SupplierResponse = GetSupplierResponse(authentication)
                });
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Flight authentication failed: {ex.Message}");
            return StatusCode(502, new { Message = "Flight supplier authentication is temporarily unavailable." });
        }
    }

    [HttpPost("Logout")]
    public async Task<IActionResult> Logout([FromBody] FlightSessionRequest request)
    {
        if (!TryReadSession(request, out var tokenId, out var agencyId, out var memberId, out var error))
            return BadRequest(new { Status = "Failed", Message = error });

        var result = await _tbo.LogoutAsync(tokenId, agencyId, memberId, request.EndUserIp);
        await _tokens.InvalidateAsync(_runtime);
        if (result?.Error?.ErrorCode == 6)
            return Unauthorized(new { Status = "Failed", ErrorCode = 6, Message = result.Error.ErrorMessage ?? "Invalid Token. Please re-generate a fresh token.", SupplierResponse = GetSupplierResponse(result) });
        if (result == null)
            return StatusCode(502, new { Status = "Failed", Message = "No response received from TBO logout service." });
        if (result.Status != 1)
            return BadRequest(new { Status = "Failed", ErrorCode = result.Error?.ErrorCode, Message = result.Error?.ErrorMessage ?? "Logout failed.", SupplierResponse = GetSupplierResponse(result) });

        return Ok(new { Status = "Success", Data = result, SupplierResponse = GetSupplierResponse(result) });
    }

    [HttpPost("GetAgencyBalance")]
    public async Task<IActionResult> GetAgencyBalance([FromBody] FlightSessionRequest request)
    {
        if (!TryReadSession(request, out var tokenId, out var agencyId, out var memberId, out var error))
            return BadRequest(new { Status = "Failed", Message = error });

        var result = await _tbo.GetAgencyBalanceAsync(tokenId, agencyId, memberId, request.EndUserIp);
        if (result?.Error?.ErrorCode == 6)
            return Unauthorized(new { Status = "Failed", ErrorCode = 6, Message = result.Error.ErrorMessage ?? "Invalid Token. Please re-generate a fresh token.", SupplierResponse = GetSupplierResponse(result) });
        if (result == null)
            return StatusCode(502, new { Status = "Failed", Message = "No response received from TBO balance service." });
        if (result.Status != 1)
            return BadRequest(new { Status = "Failed", ErrorCode = result.Error?.ErrorCode, Message = result.Error?.ErrorMessage ?? "Unable to fetch agency balance.", SupplierResponse = GetSupplierResponse(result) });

        return Ok(new { Status = "Success", Data = result, SupplierResponse = GetSupplierResponse(result) });
    }

    private static bool TryReadSession(
        FlightSessionRequest? request,
        out string tokenId,
        out int agencyId,
        out int memberId,
        out string error)
    {
        tokenId = request?.TokenId?.Trim() ?? string.Empty;
        agencyId = 0;
        memberId = 0;
        error = string.Empty;

        if (string.IsNullOrWhiteSpace(tokenId))
        {
            error = "TokenId is mandatory.";
            return false;
        }

        if (!int.TryParse(request?.TokenAgencyId, out agencyId) || agencyId <= 0)
        {
            error = "TokenAgencyId must be a positive integer.";
            return false;
        }

        if (!int.TryParse(request?.TokenMemberId, out memberId) || memberId <= 0)
        {
            error = "TokenMemberId must be a positive integer.";
            return false;
        }

        return true;
    }
}
