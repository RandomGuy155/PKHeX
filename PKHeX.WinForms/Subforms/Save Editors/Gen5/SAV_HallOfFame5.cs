using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using PKHeX.Core;
using PKHeX.Drawing.PokeSprite;

namespace PKHeX.WinForms;

public partial class SAV_HallOfFame5 : Form
{
    private readonly SAV5 Origin;
    private readonly SAV5 SAV;
    private readonly HallFame5First First;
    private readonly HallOfFame5 Fame;
    private readonly IReadOnlyList<string> GenderSymbols = Main.GenderSymbols;

    private int EntryIndex = -1; // 0 = First, 1..15 = Fame recent display index (EntryIndex - 1)
    private int Slot = -1;
    private bool LoadingFields;

    public SAV_HallOfFame5(SAV5 sav)
    {
        InitializeComponent();
        WinFormsUtil.TranslateInterface(this, Main.CurrentLanguage);
        SAV = (SAV5)(Origin = sav).Clone();
        First = SAV.HallOfFameFirst;
        Fame = SAV.GetHallOfFame();

        if (!Main.Unicode)
            TB_Nickname.DisableInGameFont = TB_OT.DisableInGameFont = true;

        Setup();
        NUD_TotalClears.Value = Math.Clamp(Fame.RecordCount, 0u, (uint)HallOfFame5.MaxTotalEntries);
        LB_DataEntry.SelectedIndex = 0;
    }

    private void Setup()
    {
        var filtered = GameInfo.FilteredSources;
        CB_Species.InitializeBinding();
        CB_Species.DataSource = new BindingSource(filtered.Species, string.Empty);

        var moves = filtered.Moves;
        CB_Move1.InitializeBinding();
        CB_Move2.InitializeBinding();
        CB_Move3.InitializeBinding();
        CB_Move4.InitializeBinding();
        CB_Move1.DataSource = new BindingSource(moves, string.Empty);
        CB_Move2.DataSource = new BindingSource(moves, string.Empty);
        CB_Move3.DataSource = new BindingSource(moves, string.Empty);
        CB_Move4.DataSource = new BindingSource(moves, string.Empty);

        LB_DataEntry.Items.Add(GetEntryLabel(0));
        for (int i = 0; i < HallOfFame5.EntryCount; i++)
            LB_DataEntry.Items.Add(GetEntryLabel(i + 1));
    }

    private void ResetListBox()
    {
        bool prev = LoadingFields;
        LoadingFields = true;
        for (int i = 0; i <= HallOfFame5.EntryCount; i++)
            LB_DataEntry.Items[i] = GetEntryLabel(i);
        LoadingFields = prev;
    }

    private void ResetListBox(int index)
    {
        bool prev = LoadingFields;
        LoadingFields = true;
        LB_DataEntry.Items[index] = GetEntryLabel(index);
        LoadingFields = prev;
    }

    private string GetEntryLabel(int index)
    {
        if (index == 0)
            return First.HasData ? $"First ({First.Entry.MemberCount}/6)" : "First (✕)";

        int recentIdx = index - 1;
        if (recentIdx >= Fame.StoredCount)
            return $"{index:00} (✕)";
        var clearNum = Fame.GetClearNumber(recentIdx);
        var count = Fame.GetDisplayEntry(recentIdx).MemberCount;
        return $"#{clearNum:0000} ({count}/6)";
    }

    private bool IsEntryEditable(int index)
        => index == 0 || (index > 0 && index - 1 < Fame.StoredCount);

    private HallFame5Entry GetEntry(int index)
        => index == 0 ? First.Entry : Fame.GetDisplayEntry(index - 1);

    private static void SetSafeDate(DateTimePicker picker, int yearOffset, int month, int day)
    {
        int year = 2000 + yearOffset;
        if (year is < 2000 or > 2099 || month is < 1 or > 12 || day < 1 || day > DateTime.DaysInMonth(year, month))
            picker.Value = new DateTime(2000, 1, 1);
        else
            picker.Value = new DateTime(year, month, day);
    }

    private void DisplayEntry(object? sender, EventArgs e)
    {
        if (LoadingFields)
            return;

        int index = LB_DataEntry.SelectedIndex;
        if (index < 0)
            return;

        SaveCurrent();

        EntryIndex = index;
        Slot = (int)NUP_PartyIndex.Value - 1;
        bool editable = IsEntryEditable(index);
        GB_Entry.Enabled = editable;
        B_Delete.Enabled = index == 0 ? First.HasData : editable;

        if (editable)
        {
            var entry = GetEntry(index);
            LoadingFields = true;
            SetSafeDate(CAL_Date, entry.Year, entry.Month, entry.Day);
            LoadingFields = false;
            LoadEntity(entry.GetEntity(Slot));
        }
        else
        {
            ClearFields();
        }

        UpdateSummary(index);
    }

    private void NUP_PartyIndex_ValueChanged(object? sender, EventArgs e)
    {
        if (LoadingFields || EntryIndex < 0)
            return;

        SaveCurrent();
        Slot = (int)NUP_PartyIndex.Value - 1;
        if (IsEntryEditable(EntryIndex))
            LoadEntity(GetEntry(EntryIndex).GetEntity(Slot));
        else
            ClearFields();
    }

    private void ClearFields()
    {
        LoadingFields = true;
        CB_Species.SelectedValue = 0;
        SetForms(0);
        NUD_Level.Value = 0;
        Label_Gender.Text = GenderSymbols[2];
        TB_PID.Text = "00000000";
        TB_TID.Text = "00000";
        TB_SID.Text = "00000";
        CHK_Shiny.Checked = false;
        TB_Nickname.Text = string.Empty;
        TB_OT.Text = string.Empty;
        CB_Move1.SelectedValue = 0;
        CB_Move2.SelectedValue = 0;
        CB_Move3.SelectedValue = 0;
        CB_Move4.SelectedValue = 0;
        PB_Sprite.Image = null;
        LoadingFields = false;
    }

    private void LoadEntity(HallFame5Entity pk)
    {
        LoadingFields = true;
        CB_Species.SelectedValue = (int)pk.Species;
        SetForms(pk.Species);
        CB_Form.SelectedIndex = pk.Form < CB_Form.Items.Count ? pk.Form : 0;
        NUD_Level.Value = Math.Clamp(pk.Level, (byte)0, (byte)100);
        Label_Gender.Text = GenderSymbols[Math.Min(pk.Gender, (byte)2)];
        TB_PID.Text = pk.PID.ToString("X8");
        TB_TID.Text = pk.TID16.ToString("00000");
        TB_SID.Text = pk.SID16.ToString("00000");
        CHK_Shiny.Checked = pk.IsShiny;
        TB_Nickname.Text = pk.IsEmpty ? string.Empty : pk.Nickname;
        TB_OT.Text = pk.IsEmpty ? string.Empty : pk.OriginalTrainerName;
        CB_Move1.SelectedValue = (int)pk.Move1;
        CB_Move2.SelectedValue = (int)pk.Move2;
        CB_Move3.SelectedValue = (int)pk.Move3;
        CB_Move4.SelectedValue = (int)pk.Move4;
        PB_Sprite.Image = GetSprite(pk.Species, pk.Form, pk.Gender, pk.IsShiny);
        LoadingFields = false;
    }

    private void SaveCurrent()
    {
        if (!IsEntryEditable(EntryIndex) || Slot < 0)
            return;

        var entry = GetEntry(EntryIndex);
        entry.Year = (ushort)Math.Clamp(CAL_Date.Value.Year - 2000, 0, 99);
        entry.Month = (byte)CAL_Date.Value.Month;
        entry.Day = (byte)CAL_Date.Value.Day;

        var pk = entry.GetEntity(Slot);
        var species = (ushort)WinFormsUtil.GetIndex(CB_Species);
        if (species == 0 || species > SAV.MaxSpeciesID)
        {
            pk.Clear();
            return;
        }

        pk.Species = species;
        pk.Form = (byte)Math.Max(0, CB_Form.SelectedIndex);
        pk.Gender = (byte)(EntityGender.GetFromString(Label_Gender.Text) & 0x3);
        pk.Level = (byte)NUD_Level.Value;
        pk.PID = Util.GetHexValue(TB_PID.Text);
        pk.TID16 = (ushort)Math.Clamp(Util.ToUInt32(TB_TID.Text), 0, ushort.MaxValue);
        pk.SID16 = (ushort)Math.Clamp(Util.ToUInt32(TB_SID.Text), 0, ushort.MaxValue);
        if (pk.Nickname != TB_Nickname.Text)
            pk.Nickname = TB_Nickname.Text;
        if (pk.OriginalTrainerName != TB_OT.Text)
            pk.OriginalTrainerName = TB_OT.Text;
        pk.Move1 = (ushort)WinFormsUtil.GetIndex(CB_Move1);
        pk.Move2 = (ushort)WinFormsUtil.GetIndex(CB_Move2);
        pk.Move3 = (ushort)WinFormsUtil.GetIndex(CB_Move3);
        pk.Move4 = (ushort)WinFormsUtil.GetIndex(CB_Move4);
    }

    private void SetForms(ushort species)
    {
        var pi = SAV.Personal[species];
        bool hasForms = FormInfo.HasFormSelection(pi, species, 5);
        CB_Form.Enabled = CB_Form.Visible = L_Form.Visible = hasForms;

        CB_Form.InitializeBinding();
        CB_Form.DataSource = FormConverter.GetFormList(species, GameInfo.Strings.types, GameInfo.Strings.forms, GenderSymbols, SAV.Context);
    }

    private static Bitmap GetSprite(ushort species, byte form, byte gender, bool shiny)
        => SpriteUtil.GetSprite(species, form, gender, 0, 0, false, shiny ? Shiny.Always : Shiny.Never, EntityContext.Gen5);

    private void UpdateSummary(int index)
    {
        if (index < 0)
            return;
        ResetListBox(index);
        RTB_Team.Text = index == 0
            ? First.Entry.GetSummary("First Clear", GameInfo.Strings.specieslist, GameInfo.Strings.movelist)
            : Fame.GetEntrySummary(index - 1, GameInfo.Strings.specieslist, GameInfo.Strings.movelist);
    }

    private void FieldChanged(object? sender, EventArgs e)
    {
        if (LoadingFields || !IsEntryEditable(EntryIndex))
            return;

        if (sender == CB_Species)
        {
            var species = (ushort)WinFormsUtil.GetIndex(CB_Species);
            LoadingFields = true;
            SetForms(species);
            var pi = SAV.Personal[species];
            if (!pi.IsDualGender)
                Label_Gender.Text = GenderSymbols[pi.FixedGender()];
            LoadingFields = false;
        }

        SaveCurrent();
        var pk = GetEntry(EntryIndex).GetEntity(Slot);
        LoadingFields = true;
        CHK_Shiny.Checked = pk.IsShiny;
        LoadingFields = false;
        PB_Sprite.Image = GetSprite(pk.Species, pk.Form, pk.Gender, pk.IsShiny);
        UpdateSummary(EntryIndex);
    }

    private void UpdateGender(object? sender, EventArgs e)
    {
        if (LoadingFields || !IsEntryEditable(EntryIndex))
            return;

        var species = (ushort)WinFormsUtil.GetIndex(CB_Species);
        var pi = SAV.Personal[species];
        if (pi.IsDualGender)
        {
            var fg = EntityGender.GetFromString(Label_Gender.Text);
            fg = (byte)((fg ^ 1) & 1);
            Label_Gender.Text = GenderSymbols[fg];
        }
        else
        {
            Label_Gender.Text = GenderSymbols[pi.FixedGender()];
        }

        FieldChanged(sender, e);
    }

    private void NUD_TotalClears_ValueChanged(object? sender, EventArgs e)
    {
        if (LoadingFields)
            return;
        Fame.RecordCount = (uint)NUD_TotalClears.Value;
        ResetListBox();
        DisplayEntry(sender, e);
    }

    private void ClickTrash(object? sender, MouseEventArgs e)
    {
        if (sender is not TextBox tb || !IsEntryEditable(EntryIndex) || Slot < 0)
            return;
        if (ModifierKeys != Keys.Control)
            return;

        var pk = GetEntry(EntryIndex).GetEntity(Slot);
        if (tb == TB_Nickname)
        {
            if (tb.Text != pk.Nickname)
                pk.Nickname = tb.Text;
            TrashEditor.Show(tb, SAV, pk.NicknameTrash);
        }
        else if (tb == TB_OT)
        {
            if (tb.Text != pk.OriginalTrainerName)
                pk.OriginalTrainerName = tb.Text;
            TrashEditor.Show(tb, SAV, pk.OriginalTrainerTrash);
        }
    }

    private void B_ClearSlot_Click(object? sender, EventArgs e)
    {
        if (!IsEntryEditable(EntryIndex) || Slot < 0)
            return;
        GetEntry(EntryIndex).GetEntity(Slot).Clear();
        LoadEntity(GetEntry(EntryIndex).GetEntity(Slot));
        UpdateSummary(EntryIndex);
    }

    private void B_SetParty_Click(object? sender, EventArgs e)
    {
        var date = CAL_Date.Value;
        int selectIndex;

        if (EntryIndex == 0)
        {
            First.Entry.RegisterParty(SAV, date);
            if (Fame.RecordCount == 0)
                Fame.RegisterParty(SAV, date);
            selectIndex = 0;
        }
        else
        {
            if (!First.HasData)
                First.Entry.RegisterParty(SAV, date);
            Fame.RegisterParty(SAV, date);
            selectIndex = 1;
        }

        LoadingFields = true;
        NUD_TotalClears.Value = Math.Clamp(Fame.RecordCount, 0u, (uint)HallOfFame5.MaxTotalEntries);
        EntryIndex = -1;
        ResetListBox();
        LoadingFields = false;

        LB_DataEntry.SelectedIndex = selectIndex;
        DisplayEntry(sender, e);
    }

    private void B_Delete_Click(object? sender, EventArgs e)
    {
        if (EntryIndex == 0)
        {
            First.Clear();
            ResetListBox(0);
            DisplayEntry(sender, e);
            return;
        }

        if (!IsEntryEditable(EntryIndex))
            return;

        int index = EntryIndex;
        Fame.DeleteDisplayEntry(index - 1);
        LoadingFields = true;
        NUD_TotalClears.Value = Math.Clamp(Fame.RecordCount, 0u, (uint)HallOfFame5.MaxTotalEntries);
        EntryIndex = -1;
        ResetListBox();
        LoadingFields = false;

        LB_DataEntry.SelectedIndex = Math.Clamp(index, 1, HallOfFame5.EntryCount);
        DisplayEntry(sender, e);
    }

    private void B_ClearAll_Click(object? sender, EventArgs e)
    {
        First.Clear();
        Fame.Clear();
        SAV.SetHallOfFame(Fame);
        Origin.CopyChangesFrom(SAV);
        Close();
    }

    private void B_Cancel_Click(object? sender, EventArgs e) => Close();

    private void B_Close_Click(object? sender, EventArgs e)
    {
        SaveCurrent();
        Fame.RecordCount = (uint)NUD_TotalClears.Value;
        SAV.SetHallOfFame(Fame);
        if (First.HasData)
            SAV.EventWork.SetEventFlag(EventWork5.FlagGameClear, true);
        Origin.CopyChangesFrom(SAV);
        Close();
    }
}

