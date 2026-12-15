using System;
using System.Linq;
using FluentAssertions;
using Xunit;

namespace PKHeX.Core.Tests.Legality;

public class PGFTests
{
    static PGFTests() => TestUtil.InitializeLegality();

    [Fact]
    public void AllMGDBGiftsConvertToLegalPKM()
    {
        var tr = new SimpleTrainerInfo(GameVersion.W);
        foreach (var pgf in EncounterEvent.MGDB_G5)
        {
            if (!pgf.IsEntity || pgf.Species == 0)
                continue;

            var pk = pgf.ConvertToPKM(tr, EncounterCriteria.Unrestricted);
            var la = new LegalityAnalysis(pk);
            la.Valid.Should().BeTrue($"CardID {pgf.CardID:D4} (Species {pgf.Species}, Lang {pgf.Language}, RestrictLang {pgf.RestrictLanguage}, RestrictVer {pgf.RestrictVersion}) should convert to a legal PK5: {la.Report()}");
        }
    }

    [Fact]
    public void ForcedLanguageCardsSelfMatchExactWithoutPartialPenalty()
    {
        var tr = new SimpleTrainerInfo(GameVersion.W);
        var mismatched = EncounterEvent.MGDB_G5.Where(p => p.IsEntity && p.Language != 0 && p.RestrictLanguage != 0 && p.Language != p.RestrictLanguage);
        foreach (var pgf in mismatched)
        {
            var pk = pgf.ConvertToPKM(tr, EncounterCriteria.Unrestricted);
            pgf.GetMatchRating(pk).Should().Be(EncounterMatchRating.Match, $"CardID {pgf.CardID:D4} should self-match when Language ({pgf.Language}) is fixed");
        }
    }

    [Fact]
    public void WrongVersionReportsVersionNotDistributed()
    {
        // FRE VGC12 Larvitar (CardID 0061, BW-only, RestrictLanguage=3)
        var pgf = EncounterEvent.MGDB_G5.First(p => p.CardID == 0061 && p.RestrictLanguage == 3);
        var pk = pgf.ConvertToPKM(new SimpleTrainerInfo(GameVersion.W), EncounterCriteria.Unrestricted);
        pk.Version = GameVersion.W2;

        var la = new LegalityAnalysis(pk);
        la.Valid.Should().BeFalse();
        la.Results.Should().Contain(r => r.Identifier == CheckIdentifier.GameOrigin && r.Result == LegalityCheckResultCode.EncGiftVersionNotDistributed);
    }

    [Fact]
    public void HatchedTradedEggAllowsCrossVersionHatch()
    {
        // Year of the Dragon Bagon (CardID 0054, BW-only, JPN)
        var pgf = EncounterEvent.MGDB_G5.First(p => p.CardID == 0054 && p.Species == (ushort)Species.Bagon);
        var pk = pgf.ConvertToPKM(new SimpleTrainerInfo(GameVersion.W), EncounterCriteria.Unrestricted);

        pk.IsEgg = false;
        pk.IsNicknamed = false;
        pk.Nickname = SpeciesName.GetSpeciesNameGeneration(pk.Species, pk.Language, 5);
        pk.CurrentLevel = 1;
        pk.EXP = 0;
        pk.Version = GameVersion.B2;
        pk.MetLocation = 4; // Route 1
        pk.MetDate = new DateOnly(2012, 1, 10);
        pk.CurrentFriendship = 120;

        // Untraded egg hatched on B2 is invalid
        var laUntraded = new LegalityAnalysis(pk);
        laUntraded.Valid.Should().BeFalse();
        laUntraded.Results.Should().Contain(r => r.Result == LegalityCheckResultCode.EncGiftVersionNotDistributed);

        // Traded egg hatched on B2 is valid
        pk.EggLocation = Locations.LinkTrade5;
        var laTraded = new LegalityAnalysis(pk);
        laTraded.Valid.Should().BeTrue(laTraded.Report());
    }

    [Fact]
    public void ClonePreservesRestrictionsAndUnrestrictedUsesTrainerVersion()
    {
        var orig = EncounterEvent.MGDB_G5.First(p => p.RestrictVersion == 3 && p.RestrictLanguage == 2);
        var clone = orig.Clone();
        clone.RestrictVersion.Should().Be(orig.RestrictVersion);
        clone.RestrictLanguage.Should().Be(orig.RestrictLanguage);

        clone.RestrictVersion = 0;
        var pk = clone.ConvertToPKM(new SimpleTrainerInfo(GameVersion.B2), EncounterCriteria.Unrestricted);
        pk.Version.Should().Be(GameVersion.B2);
    }
}

