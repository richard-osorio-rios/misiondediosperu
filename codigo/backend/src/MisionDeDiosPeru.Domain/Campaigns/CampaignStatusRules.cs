namespace MisionDeDiosPeru.Domain.Campaigns;

/// <summary>Transiciones de estado permitidas: la regla vive en el dominio, no en el endpoint.</summary>
public static class CampaignStatusRules
{
    public static bool CanTransition(CampaignStatus from, CampaignStatus to) => (from, to) switch
    {
        (CampaignStatus.Draft, CampaignStatus.Published) => true,    // publicar
        (CampaignStatus.Published, CampaignStatus.Draft) => true,    // despublicar
        (CampaignStatus.Published, CampaignStatus.Finished) => true, // finalizar
        _ => false,
    };

    public static bool IsPublic(CampaignStatus status) =>
        status is CampaignStatus.Published or CampaignStatus.Finished;
}
