namespace AAePizzaHub.UI.Models.ApiResponseModel
{
    public class ValidateUserResponse
    {
        public string UserName { get; set; }
        public string Email { get; set; }

        public int UserId { get; set; }
        public List<string> Roles { get; set; }
    }
}
