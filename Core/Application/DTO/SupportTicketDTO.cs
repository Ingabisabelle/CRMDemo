namespace Application.DTO
{
    public class SupportTicketCreateDTO
    {
       
        public string? CustomerId { get; set; }
        public string? Subject { get; set; }
        public string? Description { get; set; }
        public string? Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? ResolvedAt { get; set; }

    }

    public class SupportTicketUpdateDTO
    {
        public string? Subject { get; set; }
        public string? Description { get; set; }
         public DateTime? ResolvedAt { get; set; }

    }

    
}