using Application.Interfaces;
using Domain.Entities;
using Infrastructure.Data;
using Application.DTO;

namespace Infrastructure.Repositories 
{
    public class CampaignRepository : ICampaign
    {
      private readonly ApplicationDbContext _dbContext;

      public CampaignRepository(ApplicationDbContext context)
        {
            _dbContext = context;
        }

      //Retrieving campaigns
      public List<Campaign> GetAllCampaigns()
        {
           List<Campaign> campaigns = _dbContext.Campaigns.ToList();
              return campaigns;
             
        }

        public Campaign GetCampaignById(int id)
        {
            return _dbContext.Campaigns.FirstOrDefault(c => c.Id == id);
        }

         public void CreateCampaign(CampaignCreateDTO campaignDTO)
        {
            Campaign campaign = new()
            {
                Name = campaignDTO.Name,
                Type = campaignDTO.Type,
                Description = campaignDTO.Description,
                Goal = campaignDTO.Goal,
                Status = "Active",
                CreatedAt = DateTime.Now,
                CreatedById = 1
            
            };
            _dbContext.Campaigns.Add(campaign);
            _dbContext.SaveChanges();
        }
    

    public void UpdateCampaign(int id, CampaignUpdateDTO campaignDTO)
        {
            var campaign = _dbContext.Campaigns.Find(id);
            if (campaign == null) return;
            {
                campaign.Name = campaignDTO.Name;
                campaign.Type = campaignDTO.Type;
                campaign.Description = campaignDTO.Description;
                campaign.Status = campaignDTO.Status;
                _dbContext.SaveChanges();
            }
        }

    }
}