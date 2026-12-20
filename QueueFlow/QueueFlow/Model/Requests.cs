namespace QueueFlow.Model
{
    public class RegisterRequest
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
    }

    public class LoginRequest
    {
        public string Email { get; set; }
        public string Password { get; set; }
    }

    public class UpdateProfileRequest
    {
        public string Name { get; set; }
    }

    public class ServiceRequest
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public int AvgMinutes { get; set; }
        public bool IsActive { get; set; } = true;
    }

    public class CreateTicketRequest
    {
        public string ServiceId { get; set; }
    }

    public class PriorityRequest
    {
        public int Priority { get; set; }   // 0 ili 1
    }
}