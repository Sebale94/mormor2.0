using System.ComponentModel.DataAnnotations;

namespace Core.Entites;

public class BaseEntity
{
    [Key]

    public string Id { get; set; } =
        Guid.NewGuid().ToString().Replace("-","");

}
