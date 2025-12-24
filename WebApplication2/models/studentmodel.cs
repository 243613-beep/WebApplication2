using System.ComponentModel.DataAnnotations;

namespace WebApplication2.models
{
    public class studentmodel
    {
        [Key]
        [Required]
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        public string Address { get; set; }
    }

}

