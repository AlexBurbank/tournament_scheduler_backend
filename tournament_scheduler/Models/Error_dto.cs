namespace tournament_scheduler.Models
{
    public class error_dto
    {
        public error_dto()
        {
            ErrorMessage = string.Empty;
            Valid = true;
        }

        public string ErrorMessage { get; set; }
        public bool Valid { get; set; }
    }
}