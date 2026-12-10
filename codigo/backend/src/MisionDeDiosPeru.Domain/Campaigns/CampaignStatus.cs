namespace MisionDeDiosPeru.Domain.Campaigns;

/// <summary>Ciclo de vida de una campaña. Solo Published y Finished son públicas.</summary>
public enum CampaignStatus
{
    Draft,
    Published,
    Finished,
}
