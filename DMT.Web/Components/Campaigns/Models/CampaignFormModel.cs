using System.ComponentModel.DataAnnotations;

namespace DMT.Web.Components.Campaigns.Models;

public sealed class CampaignFormModel
{
    public Guid Id { get; init; }

    [Required]
    [StringLength(256)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [MaxLength(256)]
    public string Description { get; set; } = string.Empty;

    [Required]
    [StringLength(256)]
    public string Audience { get; set; } = string.Empty;

    [Required]
    [StringLength(256)]
    public string Type { get; set; } = string.Empty;

    public bool IsActive { get; set; }
}
