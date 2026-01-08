using Microsoft.AspNetCore.Mvc;
using Watchdog.Application.DTOs.Requests;
using Watchdog.Application.DTOs.Responses;
using Watchdog.Application.Interfaces;
using Watchdog.Application.Responses;

namespace Watchdog.API.Controllers;

[ApiController]
[Route("api/clients")]
public class ClientController(IClientService _clientService) : ControllerBase
{

    // GET: api/clients
    [HttpGet]
    public async Task<ActionResult<ApiResponse<IEnumerable<ClientResponseDto>>>> GetAllAsync(
        [FromQuery] PagedRequestDto pagination,
        [FromQuery] ClientFilterRequestDto filters)
    {
        var result = await _clientService.GetAllAsync(
            pagination.Page,
            pagination.PageSize,
            filters
        );

        // Se não houver clientes, retorna 404
        if (!result.Items.Any())
        {
            return NotFound(new ApiResponse<IEnumerable<ClientResponseDto>>
            {
                Success = false,
                Message = "No clients found matching the filter criteria",
                Data = null,
                Pagination = new PaginationResponse
                {
                    Page = result.Page,
                    PageSize = result.PageSize,
                    TotalItems = result.TotalItems,
                    TotalPages = result.TotalPages
                }
            });
        }

        // Caso haja clientes, retorna 200 OK
        return Ok(new ApiResponse<IEnumerable<ClientResponseDto>>
        {
            Success = true,
            Message = "Clients retrieved successfully",
            Data = result.Items,
            Pagination = new PaginationResponse
            {
                Page = result.Page,
                PageSize = result.PageSize,
                TotalItems = result.TotalItems,
                TotalPages = result.TotalPages
            }
        });
    }


    // GET: api/clients/{id}
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ApiResponse<ClientResponseDto>>> GetById(Guid id)
    {
        var client = await _clientService.GetByIdAsync(id);

        if (client == null)
        {
            return NotFound(new ApiResponse<ClientResponseDto>
            {
                Success = false,
                Message = "Client not found",
                Error = "CLIENT_NOT_FOUND"
            });
        }

        return Ok(new ApiResponse<ClientResponseDto>
        {
            Success = true,
            Message = "Client retrieved successfully",
            Data = client
        });
    }


    // POST: api/clients
    [HttpPost]
    public async Task<ActionResult<ApiResponse<ClientResponseDto>>> Create(
        [FromBody] CreateClientRequestDto dto)
    {
        var client = await _clientService.CreateAsync(dto);

        return CreatedAtAction(
            nameof(GetById),
            new { id = client.ExternalId },
            new ApiResponse<ClientResponseDto>
            {
                Success = true,
                Message = "Client created successfully",
                Data = client
            }
        );
    }


    // PATCH: api/clients/{id}/risk
    [HttpPatch("{id:guid}/risk")]
    public async Task<ActionResult<ApiResponse<object>>> UpdateRisk(
        Guid id,
        [FromBody] UpdateClientRiskRequestDto dto)
    {
        var success = await _clientService.UpdateRiskLevelAsync(id, dto.RiskLevel);

        if (!success)
        {
            return NotFound(new ApiResponse<object>
            {
                Success = false,
                Message = "Client not found",
                Error = "CLIENT_NOT_FOUND"
            });
        }

        return Ok(new ApiResponse<object>
        {
            Success = true,
            Message = "Client risk level updated successfully"
        });
    }


    // PATCH: api/clients/{id}/kyc
    [HttpPatch("{id:guid}/kyc")]
    public async Task<ActionResult<ApiResponse<object>>> UpdateKYC(
        Guid id,
        [FromBody] UpdateClientKycStatusRequestDto dto)
    {
        var success = await _clientService.UpdateKYCStatusAsync(id, dto.KycStatus);

        if (!success)
        {
            return NotFound(new ApiResponse<object>
            {
                Success = false,
                Message = "Client not found",
                Error = "CLIENT_NOT_FOUND"
            });
        }

        return Ok(new ApiResponse<object>
        {
            Success = true,
            Message = "Client KYC status updated successfully"
        });
    }


    // DELETE: api/clients/{id}
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var success = await _clientService.DeleteAsync(id);

        if (!success)
        {
            return NotFound(new ApiResponse<object>
            {
                Success = false,
                Message = "Client not found",
                Error = "CLIENT_NOT_FOUND"
            });
        }

        return NoContent();
    }
}