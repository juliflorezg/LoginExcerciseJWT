namespace LoginExercise.DTOs
{
    public class UserCreateDTO
    {

        public string Email { get; set; }
        public int UserTypeId { get; set; }
        public string Password { get; set; }
        //public DateOnly CreatedDate { get; set; }
    }
}
