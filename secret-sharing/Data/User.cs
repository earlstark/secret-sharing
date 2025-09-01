using System.ComponentModel.DataAnnotations;

namespace secret_sharing.Data
{
    public class User
    {

        [Key]
        public int Id { get; set; }

        public required string Email { get; set; }

        public required string Name { get; set; }

        public string Password { get; set; }

    }
}
