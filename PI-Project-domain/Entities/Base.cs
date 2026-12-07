namespace PI_Project_domain.Entities;

public class Base
{
    public int Id { get; set; }

    public override string ToString()
    {
        return $"{Id};";
    }
}