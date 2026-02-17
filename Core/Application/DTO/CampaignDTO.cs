namespace Application.DTO
{
    public class CampaignCreateDTO
    {
       
        public string? Name { get; set; }
        public string? Type { get; set; }
        public string? Description { get; set; }
        public string? Goal { get; set; }
        public string? Status { get; set; }
    }

    public class CampaignUpdateDTO
    {
        public string? Name { get; set; }
        public string? Type { get; set; }
        public string? Description { get; set; }
        public string? Status { get; set; }
    }

    
}