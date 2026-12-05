
/* Copyright (c) 2026
   This code is licensed under the MIT License (see LICENSE file for details) */

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pinta.API.DTOs;
using Pinta.API.DTOs.Security;
using Pinta.DAL.interfaces;
using Pinta.Domain.Auth;
using Pinta.Domain.Exceptions;
using Pinta.Domain.Security;
using System.Net;

namespace Pinta.API.Controllers;

[ApiController]
[Route("api/ban")]
public class BanController(IUnitOfWork unitOfWork) : ControllerBase
{
    private readonly IUnitOfWork dataBase = unitOfWork;

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateBanRequest request, CancellationToken cancellationToken)
    {
        
        User bannedUser = await getUser(request.userId, cancellationToken);

        Ban? existedBan = await this.dataBase.BanRepository.GetByUserId(bannedUser.Id, cancellationToken);

        if (existedBan != null)
        {
            throw new BusinessConflictException("El usuario ya está baneado");
        }

        DateTime startDate = DateTime.UtcNow;

        Ban ban = new Ban
        {
            User = bannedUser,
            UserId = bannedUser.Id,
            Reason = request.reason.Trim(),
            StartDate = startDate,
            EndDate = startDate.AddMonths(6)
        };

        bannedUser.IsBanned = true;

        await this.dataBase.BanRepository.Create(ban, cancellationToken);
        await this.dataBase.SaveChangesAsync(cancellationToken);

        return Ok(new ResponseDTO<CreateBanResponse>
        {
            code = (int)HttpStatusCode.OK,
            message = "Usuario baneado correctamente",
            success = true,
            payload = buildCreateDTO(ban)
        });
    }

    [HttpGet]
    public async Task<IActionResult> GetBans(CancellationToken cancellationToken)
    {
        List<Ban> bans = await this.dataBase.BanRepository.GetAll(cancellationToken);

        List<BanDTO> banDTOs = new List<BanDTO>();

        foreach (Ban ban in bans)
        {
            banDTOs.Add(buildDTO(ban));
        }

        return Ok(new ResponseDTO<List<BanDTO>>
        {
            code = (int)HttpStatusCode.OK,
            message = "Baneos obtenidos correctamente",
            success = true,
            payload = banDTOs
        });
    }


    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateBanRequest request, CancellationToken cancellationToken)
    {
        Ban? ban = await this.dataBase.BanRepository.GetById(id, cancellationToken);

        if (ban is null)
        {
            throw new BusinessNotFoundException("El baneo no existe");
        }

        validationReason(request.reason);
        validationEndDate(request.endDate);

        ban.Reason = request.reason.Trim();
        ban.EndDate = request.endDate;

        await this.dataBase.BanRepository.Update(ban, cancellationToken);
        await this.dataBase.SaveChangesAsync(cancellationToken);

        return Ok(new ResponseDTO<BanDTO>
        {
            code = (int)HttpStatusCode.OK,
            message = "Baneo actualizado correctamente",
            success = true,
            payload = buildDTO(ban)
        });
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        Ban? ban = await this.dataBase.BanRepository.GetById(id, cancellationToken);

        if (ban is null)
        {
            throw new BusinessNotFoundException("El baneo no existe");
        }

        ban.User.IsBanned = false;

        await this.dataBase.BanRepository.Delete(id, cancellationToken);
        await this.dataBase.SaveChangesAsync(cancellationToken);

        return Ok(new ResponseDTO<BanDTO>
        {
            code = (int)HttpStatusCode.OK,
            message = "Baneo eliminado correctamente",
            success = true,
            payload = null
        });
    }

    private static void validationReason(string reason)
    {
        if (String.IsNullOrWhiteSpace(reason))
        {
            throw new ValidationException("El motivo del baneo es un dato obligatorio");
        }
    }

    private static void validationEndDate(DateTime? endDate)
    {
        if (endDate.HasValue && endDate.Value <= DateTime.UtcNow)
        {
            throw new ValidationException("La fecha de finalización debe ser posterior a la fecha actual");
        }
    }

    private static void validationSelfBan(User currentUser, User bannedUser)
    {
        if (currentUser.Id == bannedUser.Id)
        {
            throw new ValidationException("No podes banear tu propia cuenta");
        }
    }

    private async Task<User> getAuthenticatedUser(CancellationToken cancellationToken)
    {
        long userId = User.GetUserId();
        return await getUser(userId, cancellationToken);
    }

    private async Task<User> getUser(long userId, CancellationToken cancellationToken)
    {
        User? user = await this.dataBase.UserRepository.GetUserById(userId, cancellationToken);

        if (user is null)
        {
            throw new BusinessNotFoundException("El usuario no existe");
        }

        return user;
    }

    private static CreateBanResponse buildCreateDTO(Ban ban)
    {
        return new CreateBanResponse
        {
            id = ban.Id,
            userId = ban.UserId,
            reason = ban.Reason,
            startDate = ban.StartDate,
            endDate = ban.EndDate
        };
    }

    private static BanDTO buildDTO(Ban ban)
    {
        return new BanDTO
        {
            id = ban.Id,
            userId = ban.UserId,
            userName = ban.User?.Username ?? "",
            reason = ban.Reason,
            startDate = ban.StartDate,
            endDate = ban.EndDate
        };
    }
}
