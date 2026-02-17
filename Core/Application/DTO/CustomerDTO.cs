namespace Application.DTO
{
    public class CustomerCreateDTO
    {
       
        public string? Name { get; set; }
        public string? Email { get; set; }
    }

    public class CustomerUpdateDTO
    {
        public int Id { get; set; }
        public string? Name { get; set; }
    }

    
}