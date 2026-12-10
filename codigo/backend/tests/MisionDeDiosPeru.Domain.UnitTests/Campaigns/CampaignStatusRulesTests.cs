using MisionDeDiosPeru.Domain.Campaigns;

namespace MisionDeDiosPeru.Domain.UnitTests.Campaigns;

public class CampaignStatusRulesTests
{
    [Theory]
    [InlineData(CampaignStatus.Draft, CampaignStatus.Published)]
    [InlineData(CampaignStatus.Published, CampaignStatus.Draft)]
    [InlineData(CampaignStatus.Published, CampaignStatus.Finished)]
    public void Transiciones_permitidas(CampaignStatus desde, CampaignStatus hacia)
    {
        Assert.True(CampaignStatusRules.CanTransition(desde, hacia));
    }

    [Theory]
    [InlineData(CampaignStatus.Draft, CampaignStatus.Finished)]
    [InlineData(CampaignStatus.Finished, CampaignStatus.Published)]
    [InlineData(CampaignStatus.Finished, CampaignStatus.Draft)]
    [InlineData(CampaignStatus.Draft, CampaignStatus.Draft)]
    public void Transiciones_prohibidas(CampaignStatus desde, CampaignStatus hacia)
    {
        Assert.False(CampaignStatusRules.CanTransition(desde, hacia));
    }

    [Fact]
    public void Un_borrador_nunca_es_publico()
    {
        Assert.False(CampaignStatusRules.IsPublic(CampaignStatus.Draft));
        Assert.True(CampaignStatusRules.IsPublic(CampaignStatus.Published));
        Assert.True(CampaignStatusRules.IsPublic(CampaignStatus.Finished));
    }
}
