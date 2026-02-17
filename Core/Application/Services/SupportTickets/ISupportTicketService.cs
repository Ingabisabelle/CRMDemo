using Application.DTO;
using Domain.Entities;

namespace Application.Services.SupportTickets
{    
    public interface ISupportTicketService
    {
         SupportTicket GetSupportTicketById(int Id);
          List<SupportTicket> GetAllSupportTickets();

        void CreateSupportTicket(SupportTicketCreateDTO supportTicketCreateDTO);
        void UpdateSupportTicket(int id,SupportTicketUpdateDTO supportTicketUpdateDTO);

    }
}