
using System.Net;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pinta.DAL.interfaces;
using Pinta.Domain.Auth;
using Pinta.Domain.Exceptions;
using Pinta.Domain.Posts;
using Pinta.API.DTOs;

namespace Pinta.API.Controllers;

[ApiController]
[Route("api/reaction")]
public class ReactionController : ControllerBase
{
    private readonly IUnitOfWork dataBase;

    public ReactionController(IUnitOfWork unitOfWork)
    {
        dataBase = unitOfWork;
    }

    [Authorize]
    [HttpGet("{postId:int}")]
    public async Task<IActionResult> GetReaction(int postId)
    {
        if (postId <= 0)
            throw new ValidationException("El ID del post no es válido");

        int userId = GetAuthenticatedUserId();
        await ValidatePost(postId);

        Reaction? reaction = await GetReaction(userId, postId);

        var counts = await dataBase.ReactionRepository
            .GetCountsByPost(postId);

        return Ok(BuildResponse(
            postId,
            reaction?.ReactionType,
            counts));
    }

    [Authorize]
    [HttpPost]
    public async Task<IActionResult> CreateReaction(
        [FromBody] CreateReactionRequest request,
        CancellationToken cancellationToken)
    {
        ValidateRequest(request);
        int userId = GetAuthenticatedUserId();
        await ValidatePost(request.PostId);

        Reaction? existing = await GetReaction(userId, request.PostId);

        if (existing != null)
            throw new ValidationException("Ya existe una reacción para este post");

        await CreateNewReaction(userId, request);

        return await CreateResponse(
            request.PostId, request.ReactionType, cancellationToken);
    }

    [Authorize]
    [HttpPut]
    public async Task<IActionResult> UpdateReaction(
        [FromBody] CreateReactionRequest request,
        CancellationToken cancellationToken)
    {
        ValidateRequest(request);
        int userId = GetAuthenticatedUserId();
        await ValidatePost(request.PostId);

        Reaction reaction = await GetExistingReaction(userId, request.PostId);
        UpdateExistingReaction(reaction, request.ReactionType);

        return await CreateResponse(
            request.PostId, request.ReactionType, cancellationToken);
    }

    [Authorize]
    [HttpDelete]
    public async Task<IActionResult> DeleteReaction(
        [FromBody] DeleteReactionRequest request,
        CancellationToken cancellationToken)
    {
        if (request.PostId <= 0)
            throw new ValidationException("El ID del post no es válido");

        int userId = GetAuthenticatedUserId();
        await ValidatePost(request.PostId);

        Reaction reaction = await GetExistingReaction(userId, request.PostId);
        dataBase.ReactionRepository.Delete(reaction);

        await dataBase.SaveChangesAsync(cancellationToken);

        var counts = await dataBase.ReactionRepository.GetCountsByPost(
            request.PostId);

        return Ok(BuildResponse(request.PostId, null, counts));
    }

    private static void ValidateRequest(CreateReactionRequest request)
    {
        if (request.PostId <= 0)
            throw new ValidationException("El ID del post no es válido");

        if (!Enum.IsDefined(typeof(ReactionType), request.ReactionType))
            throw new ValidationException("El tipo de reacción no es válido");
    }

    private int GetAuthenticatedUserId()
    {
        long userId = User.GetUserId();

        if (userId <= 0 || userId > int.MaxValue)
            throw new InvalidCredentialsException("El usuario del token no es válido");

        return (int)userId;
    }

    private async Task ValidatePost(int postId)
    {
        Post? post = await dataBase.PostRepository.GetById(postId);

        if (post is null)
            throw new BusinessNotFoundException("El post no existe");
    }

    private async Task<Reaction?> GetReaction(int userId, int postId)
    {
        return await dataBase.ReactionRepository
            .GetByUserAndPost(userId, postId);
    }

    private async Task<Reaction> GetExistingReaction(int userId, int postId)
    {
        Reaction? reaction = await GetReaction(userId, postId);

        if (reaction is null)
            throw new BusinessNotFoundException(
                "No existe una reacción para este post");

        return reaction;
    }

    private async Task CreateNewReaction(
        int userId, CreateReactionRequest request)
    {
        Reaction reaction = new Reaction
        {
            UserId = userId,
            PostId = request.PostId,
            ReactionType = request.ReactionType
        };

        await dataBase.ReactionRepository.Create(reaction);
    }

    private void UpdateExistingReaction(
        Reaction reaction, ReactionType type)
    {
        if (reaction.ReactionType == type)
            return;

        reaction.ReactionType = type;
        dataBase.ReactionRepository.Update(reaction);
    }

    private async Task<IActionResult> CreateResponse(
        int postId,
        ReactionType type,
        CancellationToken cancellationToken)
    {
        await dataBase.SaveChangesAsync(cancellationToken);

        var counts = await dataBase.ReactionRepository.GetCountsByPost(postId);

        return Ok(BuildResponse(postId, type, counts));
    }

    private static ResponseDTO<object> BuildResponse(
        int postId,
        ReactionType? type,
        (int likes, int dislikes) counts)
    {
        return new ResponseDTO<object>
        {
            code = (int)HttpStatusCode.OK,
            message = "Operación realizada correctamente",
            payload = new
            {
                postId,
                reactionType = type,
                likes = counts.likes,
                dislikes = counts.dislikes
            },
            success = true
        };
    }
}
