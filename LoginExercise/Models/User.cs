namespace LoginExercise.Models
{
    public class User
    {
        public string ID { get; set; }
        public string Email {  get; set; }
        public string HashedPassword { get; set; }
        public DateOnly CreatedDate { get; set; }
    }
}
