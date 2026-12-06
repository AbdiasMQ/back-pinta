using System.Net;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pinta.DAL.interfaces;
using Pinta.Domain.Auth;
using Pinta.Domain.Exceptions;
using Pinta.Domain.FileSystem;
using Pinta.Domain.Posts;

namespace Pinta.API.Controllers;

[ApiController]
[Route("api/post")]
public class PostsController : ControllerBase
{
    private IUnitOfWork dataBase;
    private readonly IWebHostEnvironment env;

    public PostsController(IUnitOfWork unitOfWork, IWebHostEnvironment env)
    {
        this.dataBase = unitOfWork;
        this.env = env;
    }

    [Authorize]
    [HttpPost]
    public async Task<IActionResult> CreatePost([FromForm] CreatePostRequest request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.title))
        {
            throw new ValidationException("El título del post no puede estar vacío");
        }

        if (string.IsNullOrWhiteSpace(request.body))
        {
            throw new ValidationException("El contenido del post no puede estar vacío");
        }

        long userId = User.GetUserId();
        if (userId <= 0 || userId > int.MaxValue)
        {
            throw new InvalidCredentialsException("El usuario del token no es válido");
        }

        User? user = await this.dataBase.UserRepository.GetUserById((int)userId);
        if (user is null)
        {
            throw new BusinessNotFoundException("El usuario no existe");
        }

        Image? image = await generateImage(request, cancellationToken);

        Post post = new Post
        {
            Title = request.title,
            Description = request.body,
            CreationDate = DateTime.UtcNow,
            Game = request.game,
            File = image,
            User = user
        };

        await this.dataBase.PostRepository.Create(post);
        await this.dataBase.SaveChangesAsync(cancellationToken);

        CreatePostResponse response = new CreatePostResponse
        {
            id = post.Id,
            title = post.Title,
            body = post.Description,
            game = post.Game,
            image = post.ImageUrl()

        };

        return Created($"/api/post/{post.Id}", new ResponseDTO<CreatePostResponse>
        {
            code = (int)HttpStatusCode.Created,
            message = "Post creado correctamente",
            payload = response,
            success = true
        });
    }

    [Authorize]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> EditPost(int id, [FromBody] UpdatePostRequest request, CancellationToken cancellationToken)
    {
        Post? post = await this.dataBase.PostRepository.GetById(id);
        if (post is null)
        {
            throw new BusinessNotFoundException("El post no existe");
        }

        long userId = User.GetUserId();
        if (post.UserId != userId)
        {
            return Forbid();
        }

        post.Edit(request.title, request.body);
        await this.dataBase.SaveChangesAsync(cancellationToken);

        UpdatePostResponse response = new UpdatePostResponse
        {
            id = post.Id,
            title = post.Title,
            body = post.Description
        };

        return Ok(new ResponseDTO<UpdatePostResponse>
        {
            code = (int)HttpStatusCode.OK,
            message = "Post actualizado correctamente",
            payload = response,
            success = true
        });
    }

    [Authorize]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeletePost(int id, CancellationToken cancellationToken)
    {
        Post? post = await this.dataBase.PostRepository.GetById(id);
        if (post is null)
        {
            throw new BusinessNotFoundException("El post no existe");
        }

        long userId = User.GetUserId();
        if (post.UserId != userId)
        {
            return Forbid();
        }

        this.dataBase.PostRepository.Delete(post);
        await this.dataBase.SaveChangesAsync(cancellationToken);

        return NoContent();
    }

    [Authorize]
    [HttpGet]
    public async Task<IActionResult> GetPosts([FromQuery] GetPostRequest request, CancellationToken cancellationToken)
    {
        long userId = User.GetUserId();

        User? user = await this.dataBase.UserRepository.GetUserById((int)userId);

        if (user is null)
        {
            throw new BusinessNotFoundException("El usuario no existe");
        }
        (List<Domain.Posts.Post> posts, long count) = await this.dataBase.PostRepository.GetPosts(
            user,
            request.currentPage,
            request.pageSize,
            request.orderBy,
            request.orderDirection,
            request.search
        );

        List<PostDTO> postDTOs = new List<PostDTO>();
        foreach (Post post in posts)
        {
            postDTOs.Add(new PostDTO
            {
                Id = post.Id,
                UserId = post.UserId,
                UserName = post.GetUserName(),
                Content = post.Description,
                UrlImage = post.ImageUrl(),
                Title = post.Title,
                CreationDate = post.CreationDate,
                Game = post.Game

            });
        }

        return Ok(new ResponseDTO<ListResponse<List<PostDTO>>>()
        {
            code = (int)HttpStatusCode.OK,
            message = "Post obtenidos correctamente",
            payload = new ListResponse<List<PostDTO>>
            {
                //si tengo o no tengo 
                totalcounts = count,
                hasNextPage = request.currentPage * request.pageSize < count,
                hasPreviousPage = request.currentPage > 1,
                list = postDTOs
            },
            success = true
        });
    }
    private async Task<Image?> generateImage(CreatePostRequest request, CancellationToken cancellationToken)
    {
        if (request.file is null) return null;

        FileStorageService fileStorageService = new FileStorageService(this.env);

        using var memoryStream = new MemoryStream();
        await request.file.CopyToAsync(memoryStream, cancellationToken);

        Image image = await fileStorageService.SaveImageAsync(
            memoryStream.ToArray(),
            request.file.FileName,
            cancellationToken
        );

        await this.dataBase.FileRepository.Create(image);

        return image;
    }

}