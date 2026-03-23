using System.ComponentModel.DataAnnotations;

namespace DMT.Web.Components.Campaigns.Models;

public sealed class LinkFormModel
{
    public Guid Id { get; init; }

    [Required]
    [StringLength(256)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [StringLength(2048)]
    public string Url { get; set; } = string.Empty;

    public Guid CampaignId { get; set; }
}
