using Application.DTO;
using Application.Interfaces;
using Domain.Entities;


namespace Application.Interfaces
{
    public interface ISupportTicket
    {
        public List<SupportTicket> GetAllSupportTickets();

        public SupportTicket GetSupportTicketById(int id);

        void CreateSupportTicket(SupportTicketCreateDTO supportTicketCreateDTO);
        void UpdateSupportTicket(int id,SupportTicketUpdateDTO supportTicketUpdateDTO);
    }
}