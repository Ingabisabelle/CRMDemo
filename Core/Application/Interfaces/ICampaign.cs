using Application.DTO;
using Application.Interfaces;
using Domain.Entities;


namespace Application.Interfaces
{
    public interface ICampaign
    {
        public List<Campaign> GetAllCampaigns();

        public Campaign GetCampaignById(int id);

        void CreateCampaign(CampaignCreateDTO campaignCreateDTO);
        void UpdateCampaign(int id,CampaignUpdateDTO campaignUpdateDTO);
    }
}