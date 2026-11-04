namespace Pinta.Domain.Posts;

// importamos el auth para traer user coñito de azucar
using Pinta.Domain.Auth;
public class Comment
{
    #region Private
    private int id;
    private Post post = null!;
    private User user = null!;
    private int postId;
    private int userId;
    private string description  = null!;
    #endregion

    #region Public
    public int PostId
    {
        get { return postId; }
        set { postId = value; }
    }

    public int UserId
    {
        get { return userId; }
        set { userId = value; }
    }

    public int Id
    {
        get { return id; }
        set { id = value; }
    }

    public string Description
    {
        get { return description; }
        set { description = value; }
    }
//el virtual es para que se pueda hacer lazy loading, es decir, que no se cargue el usuario hasta que se necesite 
    public virtual Post Post
    {
        get { return post; }
        set { post = value; }
    }

    public virtual User User
    {
        get { return user; }
        set { user = value; }
    }
    #endregion
}