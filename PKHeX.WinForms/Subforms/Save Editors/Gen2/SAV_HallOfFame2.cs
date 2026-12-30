using System;
using System.Drawing;
using System.Windows.Forms;
using PKHeX.Core;
using PKHeX.Drawing.PokeSprite;

namespace PKHeX.WinForms;

public partial class SAV_HallOfFame2 : Form
{
    private readonly SAV2 Origin;
    private readonly SAV2 SAV;
    private readonly HallOfFameReader2 Fame;

    private int Team = -1;
    private int Slot = -1;
    private bool LoadingFields;

    public SAV_HallOfFame2(SAV2 sav)
    {
        InitializeComponent();
        WinFormsUtil.TranslateInterface(this, Main.CurrentLanguage);
        SAV = (SAV2)(Origin = sav).Clone();
        Fame = SAV.HallOfFame;

        Setup();
        NUD_Clears.Value = SAV.HallOfFameCount;
        LB_DataEntry.SelectedIndex = 0;
        UpdateTeamPreview(0);
    }

    private void Setup()
    {
        TB_Nickname.MaxLength = SAV.MaxStringLengthNickname;

        var filtered = GameInfo.FilteredSources;
        CB_Species.InitializeBinding();
        CB_Species.DataSource = new BindingSource(filtered.Species, string.Empty);

        for (int i = 0; i < HallOfFameReader2.TeamCount; i++)
            LB_DataEntry.Items.Add(GetTeamIndication(i));
    }

    private void ResetListBox()
    {
        for (int i = 0; i < HallOfFameReader2.TeamCount; i++)
            ResetListBox(i);
    }

    private void ResetListBox(int team) => LB_DataEntry.Items[team] = GetTeamIndication(team);

    private string GetTeamIndication(int team)
    {
        var count = Fame.GetTeamMemberCount(team);
        var state = count switch
        {
            0 => "✕",
            6 => "✓",
            _ => $"{count}/6",
        };
        return $"{team + 1:00} ({state})";
    }

    private void B_Cancel_Click(object sender, EventArgs e) => Close();

    private void B_Close_Click(object sender, EventArgs e) => SaveAndClose();

    private void SaveAndClose(bool entity = true)
    {
        if (entity)
            SaveEntity();
        SAV.HallOfFameCount = (byte)NUD_Clears.Value;
        Origin.CopyChangesFrom(SAV);
        Close();
    }

    private void UpdateTeamPreview() => UpdateTeamPreview(Team);

    private void UpdateTeamPreview(int team)
    {
        if (team < 0)
            return;

        bool loading = LoadingFields;
        LoadingFields = true;
        ResetListBox(team);
        RTB_Team.Text = Fame.GetTeamSummary(team, GameInfo.Strings.specieslist);
        LoadingFields = loading;
    }

    private void NUP_PartyIndex_ValueChanged(object sender, EventArgs e) => DisplayEntry(sender, e);

    private void DisplayEntry(object sender, EventArgs e)
    {
        if (LoadingFields)
            return;

        int team = LB_DataEntry.SelectedIndex;
        if (team < 0)
            return;

        var slot = (int)NUP_PartyIndex.Value - 1;

        SaveEntity();
        LoadTeamAndEntity(team, slot);

        Team = team;
        Slot = slot;
        UpdateTeamPreview(team);
    }

    private void LoadTeamAndEntity(int team, int slot)
    {
        LoadingFields = true;
        NUD_WinCount.Value = Fame.GetWinCount(team);
        LoadingFields = false;
        LoadEntity(Fame.GetEntity(team, slot));
    }

    private void LoadEntity(HallOfFameEntity2 pk)
    {
        LoadingFields = true;

        CB_Species.SelectedValue = (int)pk.Species;
        NUD_Level.Value = Math.Clamp(pk.Level, (byte)0, (byte)100);
        TB_TID.Text = pk.TID16.ToString("00000");
        TB_DV16.Text = pk.DV16.ToString("X4");
        CHK_Shiny.Checked = pk.IsShiny;

        var nick = pk.IsEmpty ? string.Empty : pk.Nickname;
        TB_Nickname.Text = nick;
        CHK_Nicknamed.Checked = !pk.IsEmpty && IsNicknamed(pk.Species, nick);
        TB_Nickname.ReadOnly = !CHK_Nicknamed.Checked;
        PB_Sprite.Image = GetSprite(pk.Species, pk.DisplayForm, pk.IsShiny);

        LoadingFields = false;
    }

    private void SaveEntity()
    {
        if (Team < 0 || Slot < 0)
            return;

        var pk = Fame.GetEntity(Team, Slot);
        var species = (ushort)WinFormsUtil.GetIndex(CB_Species);
        if (species == 0 || species > SAV.MaxSpeciesID)
        {
            pk.Clear();
            Fame.SetWinCount(Team, (byte)NUD_WinCount.Value);
            Fame.EnsureTeamTerminator(Team);
            UpdateTeamPreview(Team);
            return;
        }

        byte winCount = (byte)NUD_WinCount.Value;
        if (winCount == 0)
        {
            winCount = (byte)Math.Max(1, (int)NUD_Clears.Value);
            bool prev = LoadingFields;
            LoadingFields = true;
            NUD_WinCount.Value = winCount;
            LoadingFields = prev;
        }
        Fame.SetWinCount(Team, winCount);

        pk.Species = species;
        pk.Level = (byte)NUD_Level.Value;
        pk.TID16 = (ushort)Math.Clamp(Util.ToUInt32(TB_TID.Text), 0, ushort.MaxValue);
        pk.DV16 = (ushort)(Util.GetHexValue(TB_DV16.Text) & 0xFFFF);

        if (pk.Nickname != TB_Nickname.Text)
            pk.Nickname = TB_Nickname.Text;

        Fame.EnsureTeamTerminator(Team);
        UpdateTeamPreview(Team);
    }

    private static Bitmap GetSprite(ushort species, byte form, bool shiny)
        => SpriteUtil.GetSprite(species, form, 0, 0, 0, false, shiny ? Shiny.Always : Shiny.Never, EntityContext.Gen2);

    private bool IsNicknamed(ushort species, string nickname)
    {
        var expect = SpeciesName.GetSpeciesNameGeneration(species, SAV.Language, 2);
        return nickname != expect;
    }

    private void UpdateNickname(object sender, EventArgs e)
    {
        if (LoadingFields || Team < 0 || Slot < 0)
            return;

        if (!CHK_Nicknamed.Checked)
        {
            var species = (ushort)WinFormsUtil.GetIndex(CB_Species);
            bool isNone = species == 0 || species > SAV.MaxSpeciesID;
            var pk = Fame.GetEntity(Team, Slot);
            var name = isNone ? string.Empty : SpeciesName.GetSpeciesNameGeneration(species, SAV.Language, 2);
            LoadingFields = true;
            TB_Nickname.Text = name;
            LoadingFields = false;
            if (!isNone && pk.Nickname != name)
                pk.Nickname = name;
        }
        TB_Nickname.ReadOnly = !CHK_Nicknamed.Checked;
        UpdateTeamPreview(Team);
    }

    private void ClickNickname(object sender, MouseEventArgs e)
    {
        if (sender is not TextBox tb || Team < 0 || Slot < 0)
            return;
        if (ModifierKeys != Keys.Control)
            return;

        var pk = Fame.GetEntity(Team, Slot);
        if (tb.Text != pk.Nickname)
            pk.Nickname = tb.Text;

        TrashEditor.Show(tb, SAV, pk.NicknameTrash);
    }

    private void B_Delete_Click(object sender, EventArgs e)
    {
        if (Team < 0)
            return;

        int index = Team;
        LoadingFields = true;
        Fame.Delete(index);
        LoadingFields = false;

        LoadTeamAndEntity(index, Slot);
        ResetListBox();
        UpdateTeamPreview(index);
    }

    private void B_ClearSlot_Click(object sender, EventArgs e)
    {
        if (Team < 0 || Slot < 0)
            return;

        Fame.GetEntity(Team, Slot).Clear();
        Fame.EnsureTeamTerminator(Team);
        LoadEntity(Fame.GetEntity(Team, Slot));
        UpdateTeamPreview(Team);
    }

    private void B_SetParty_Click(object sender, EventArgs e)
    {
        LoadingFields = true;
        var count = Fame.RegisterParty(SAV, (byte)NUD_Clears.Value);
        SAV.HallOfFameCount = count;
        NUD_Clears.Value = count;
        Team = -1;
        ResetListBox();
        LoadingFields = false;

        LB_DataEntry.SelectedIndex = 0;
    }

    private void B_ClearAll_Click(object sender, EventArgs e)
    {
        Fame.Clear();
        NUD_Clears.Value = 0;
        SaveAndClose(entity: false);
    }

    private void NUD_WinCount_ValueChanged(object sender, EventArgs e)
    {
        if (LoadingFields || Team < 0)
            return;
        Fame.SetWinCount(Team, (byte)NUD_WinCount.Value);
        Fame.EnsureTeamTerminator(Team);
        UpdateTeamPreview(Team);
    }

    private void NUD_Level_ValueChanged(object sender, EventArgs e)
    {
        if (LoadingFields || Team < 0)
            return;
        SaveEntity();
    }

    private void CB_Species_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (LoadingFields || Team < 0)
            return;

        var species = (ushort)WinFormsUtil.GetIndex(CB_Species);
        if (!CHK_Nicknamed.Checked)
        {
            LoadingFields = true;
            TB_Nickname.Text = species == 0 || species > SAV.MaxSpeciesID
                ? string.Empty
                : SpeciesName.GetSpeciesNameGeneration(species, SAV.Language, 2);
            LoadingFields = false;
        }
        SaveEntity();
        var pk = Fame.GetEntity(Team, Slot);
        PB_Sprite.Image = GetSprite(pk.Species, pk.DisplayForm, pk.IsShiny);
    }

    private void TB_Nickname_TextChanged(object sender, EventArgs e)
    {
        if (LoadingFields || Team < 0)
            return;
        SaveEntity();
        var pk = Fame.GetEntity(Team, Slot);
        LoadingFields = true;
        CHK_Nicknamed.Checked = !pk.IsEmpty && IsNicknamed(pk.Species, TB_Nickname.Text);
        TB_Nickname.ReadOnly = !CHK_Nicknamed.Checked;
        LoadingFields = false;
    }

    private void TB_TID_TextChanged(object sender, EventArgs e)
    {
        if (LoadingFields || Team < 0)
            return;
        SaveEntity();
    }

    private void TB_DV16_TextChanged(object sender, EventArgs e)
    {
        if (LoadingFields || Team < 0)
            return;
        SaveEntity();
        var pk = Fame.GetEntity(Team, Slot);
        LoadingFields = true;
        CHK_Shiny.Checked = pk.IsShiny;
        LoadingFields = false;
        PB_Sprite.Image = GetSprite(pk.Species, pk.DisplayForm, pk.IsShiny);
    }

    private void CHK_Shiny_CheckedChanged(object sender, EventArgs e)
    {
        if (LoadingFields || Team < 0 || Slot < 0)
            return;

        var pk = Fame.GetEntity(Team, Slot);
        pk.DV16 = CHK_Shiny.Checked ? (ushort)0x2AAA : (pk.IsShiny ? (ushort)0x0000 : pk.DV16);
        LoadingFields = true;
        TB_DV16.Text = pk.DV16.ToString("X4");
        LoadingFields = false;
        PB_Sprite.Image = GetSprite(pk.Species, pk.DisplayForm, pk.IsShiny);
        UpdateTeamPreview(Team);
    }
}

