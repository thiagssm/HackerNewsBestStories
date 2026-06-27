namespace HackerNewsBestStories.Core.Model;

public abstract class BaseModel
{
    protected BaseModel() { }

    public int Id { get; private set; }
    public bool Ativo { get; set; }
    public DateTime CreationDate { get; set; }

    public void Desativar()
    {
        Ativo = false;
    }
}
