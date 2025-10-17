using System.ComponentModel.DataAnnotations;
namespace ApiDeTeste2.Domain.Entities
{
    public abstract class BaseModel
    {
        [Key]
        public virtual int Id { get; set; }
    }
}
