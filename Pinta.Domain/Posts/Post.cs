using Pinta.Domain.Auth;
using Pinta.Domain.Exceptions;

namespace Pinta.Domain.Posts;

public class Post
{
    #region Private
    private int id;
    private string title = string.Empty;
    private string description = string.Empty;
    private DateTime creationDate;
    private string? image;
    private string game = string.Empty;
    private User user = null!;
    private int userId;
    private ICollection<Reaction> reactions = new List<Reaction>();

    private Pinta.Domain.FileSystem.File? file;

    #endregion

    #region Public
    public int Id
    {
        get { return id; }
        set { id = value; }
    }

    public string Title
    {
        get { return title; }
        set { title = value; }
    }

    public string Description
    {
        get { return description; }
        set { description = value; }
    }

    public DateTime CreationDate
    {
        get { return creationDate; }
        set { creationDate = value; }
    }

    public string? Image
    {
        get { return image; }
        set { image = value; }
    }

    public string Game
    {
        get { return game; }
        set { game = value; }
    }
    public int UserId
    {
        get { return userId; }
        set { userId = value; }
    }
    public virtual User User
    {
        get { return user; }
        set { user = value; }
    }
    public virtual ICollection<Reaction> Reactions
    {
        get { return reactions; }
        set { reactions = value; }

    }

    public  virtual Pinta.Domain.FileSystem.File? File
    {
        get { return file; }
        set { file = value; }
    }
    #endregion

    public void Edit(string title, string description)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ValidationException("El título del post no puede estar vacío");
        }

        if (string.IsNullOrWhiteSpace(description))
        {
            throw new ValidationException("La descripción del post no puede estar vacía");
        }

        Title = title;
        Description = description;
    }

    public void Delete()
    {
    }

    public string GetUserName()
    {
        if(this.User != null) return this.User.Username;
        return "Usuario no encontrado";
    }

    public string? ImageUrl()
    {
        return File?.ImageUrl();
    }
}