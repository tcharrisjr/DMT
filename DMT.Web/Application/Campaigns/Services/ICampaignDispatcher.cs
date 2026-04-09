namespace DMT.Web.Application.Campaigns.Services;

public interface ICampaignDispatcher
{
    void Dispatch(Guid campaignId);
}
