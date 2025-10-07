namespace LoginExercise.DTOs
{
    public class UserUpdateDTO
    {
        public string Id { get; set; }
        public string Email { get; set; }
        public string UserTypeId { get; set; }
        public DateOnly CreatedDate { get; set; }
        public DateOnly UpdatedDate { get; set; }
    }
}
