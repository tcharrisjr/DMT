using System.ComponentModel.DataAnnotations;

namespace DMT.Web.Components.Campaigns.Models;

public sealed class TemplateFormModel
{
    public Guid Id { get; init; }

    [Required]
    [StringLength(256)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [StringLength(256)]
    public string Description { get; set; } = string.Empty;

    [Required]
    [StringLength(256)]
    public string Subject { get; set; } = string.Empty;

    [Required]
    [StringLength(4000)]
    public string Body { get; set; } = "Hi {{{Name}}},";

    public Guid CampaignId { get; set; }

    public List<RecipientFormModel> Recipients { get; set; } = [];
}
