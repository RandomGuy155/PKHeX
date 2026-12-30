using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using PKHeX.Core;
using PKHeX.Drawing.PokeSprite;

namespace PKHeX.WinForms;

public partial class SAV_HallOfFame4 : Form
{
    private readonly SAV4 Origin;
    private readonly SAV4 SAV;
    private readonly HallOfFame4 Fame;
    private readonly IReadOnlyList<string> GenderSymbols = Main.GenderSymbols;

    private int EntryIndex = -1;
    private int Slot = -1;
    private bool LoadingFields;

    public SAV_HallOfFame4(SAV4 sav)
    {
        InitializeComponent();
        WinFormsUtil.TranslateInterface(this, Main.CurrentLanguage);
        SAV = (SAV4)(Origin = sav).Clone();
        Fame = SAV.GetHallOfFame();

        if (!Main.Unicode)
            TB_Nickname.DisableInGameFont = TB_OT.DisableInGameFont = true;

        Setup();
        NUD_TotalClears.Value = Math.Clamp(Fame.TotalEntriesCount, 0u, (uint)HallOfFame4.MaxTotalEntries);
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

        for (int i = 0; i < HallOfFame4.EntryCount; i++)
            LB_DataEntry.Items.Add(GetEntryLabel(i));
    }

    private void ResetListBox()
    {
        bool prev = LoadingFields;
        LoadingFields = true;
        for (int i = 0; i < HallOfFame4.EntryCount; i++)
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

    private string GetEntryLabel(int displayIndex)
    {
        if (displayIndex >= Fame.StoredCount)
            return $"{displayIndex + 1:00} (✕)";
        var clearNum = Fame.GetClearNumber(displayIndex);
        var count = Fame.GetDisplayEntry(displayIndex).MemberCount;
        return $"#{clearNum:0000} ({count}/6)";
    }

    private bool IsEntryEditable(int displayIndex)
        => displayIndex >= 0 && displayIndex < Fame.StoredCount;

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
        B_Delete.Enabled = editable;

        if (editable)
        {
            var entry = Fame.GetDisplayEntry(index);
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
            LoadEntity(Fame.GetDisplayEntry(EntryIndex).GetEntity(Slot));
        else
            ClearFields();
    }

    private void ClearFields()
    {
        LoadingFields = true;
        CB_Species.SelectedValue = 0;
        SetForms(0);
        NUD_Level.Value = 0;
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

    private void LoadEntity(HallFame4Entity pk)
    {
        LoadingFields = true;
        CB_Species.SelectedValue = (int)pk.Species;
        SetForms(pk.Species);
        CB_Form.SelectedIndex = pk.Form < CB_Form.Items.Count ? pk.Form : 0;
        NUD_Level.Value = Math.Clamp(pk.Level, (byte)0, (byte)100);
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
        PB_Sprite.Image = GetSprite(pk.Species, pk.Form, pk.PID, pk.IsShiny);
        LoadingFields = false;
    }

    private void SaveCurrent()
    {
        if (!IsEntryEditable(EntryIndex) || Slot < 0)
            return;

        var entry = Fame.GetDisplayEntry(EntryIndex);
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
        bool hasForms = FormInfo.HasFormSelection(pi, species, 4);
        CB_Form.Enabled = CB_Form.Visible = L_Form.Visible = hasForms;

        CB_Form.InitializeBinding();
        CB_Form.DataSource = FormConverter.GetFormList(species, GameInfo.Strings.types, GameInfo.Strings.forms, GenderSymbols, SAV.Context);
    }

    private static Bitmap GetSprite(ushort species, byte form, uint pid, bool shiny)
    {
        var gender = EntityGender.GetFromPID(species, pid);
        return SpriteUtil.GetSprite(species, form, gender, 0, 0, false, shiny ? Shiny.Always : Shiny.Never, EntityContext.Gen4);
    }

    private void UpdateSummary(int index)
    {
        if (index < 0)
            return;
        ResetListBox(index);
        RTB_Team.Text = Fame.GetEntrySummary(index, GameInfo.Strings.specieslist, GameInfo.Strings.movelist);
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
            LoadingFields = false;
        }

        SaveCurrent();
        var pk = Fame.GetDisplayEntry(EntryIndex).GetEntity(Slot);
        LoadingFields = true;
        CHK_Shiny.Checked = pk.IsShiny;
        LoadingFields = false;
        PB_Sprite.Image = GetSprite(pk.Species, pk.Form, pk.PID, pk.IsShiny);
        UpdateSummary(EntryIndex);
    }

    private void NUD_TotalClears_ValueChanged(object? sender, EventArgs e)
    {
        if (LoadingFields)
            return;
        Fame.TotalEntriesCount = (uint)NUD_TotalClears.Value;
        ResetListBox();
        DisplayEntry(sender, e);
    }

    private void ClickTrash(object? sender, MouseEventArgs e)
    {
        if (sender is not TextBox tb || !IsEntryEditable(EntryIndex) || Slot < 0)
            return;
        if (ModifierKeys != Keys.Control)
            return;

        var pk = Fame.GetDisplayEntry(EntryIndex).GetEntity(Slot);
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
        Fame.GetDisplayEntry(EntryIndex).GetEntity(Slot).Clear();
        LoadEntity(Fame.GetDisplayEntry(EntryIndex).GetEntity(Slot));
        UpdateSummary(EntryIndex);
    }

    private void B_SetParty_Click(object? sender, EventArgs e)
    {
        var date = CAL_Date.Value;
        Fame.RegisterParty(SAV, date);
        LoadingFields = true;
        NUD_TotalClears.Value = Math.Clamp(Fame.TotalEntriesCount, 0u, (uint)HallOfFame4.MaxTotalEntries);
        EntryIndex = -1;
        ResetListBox();
        LoadingFields = false;

        LB_DataEntry.SelectedIndex = 0;
        DisplayEntry(sender, e);
    }

    private void B_Delete_Click(object? sender, EventArgs e)
    {
        if (!IsEntryEditable(EntryIndex))
            return;

        int index = EntryIndex;
        Fame.DeleteDisplayEntry(index);
        LoadingFields = true;
        NUD_TotalClears.Value = Math.Clamp(Fame.TotalEntriesCount, 0u, (uint)HallOfFame4.MaxTotalEntries);
        EntryIndex = -1;
        ResetListBox();
        LoadingFields = false;

        LB_DataEntry.SelectedIndex = Math.Clamp(index, 0, HallOfFame4.EntryCount - 1);
        DisplayEntry(sender, e);
    }

    private void B_ClearAll_Click(object? sender, EventArgs e)
    {
        Fame.ClearPayload();
        Fame.Revision = 0;
        SAV.SetHallOfFame(Fame);
        Origin.CopyChangesFrom(SAV);
        Close();
    }

    private void B_Cancel_Click(object? sender, EventArgs e) => Close();

    private void B_Close_Click(object? sender, EventArgs e)
    {
        SaveCurrent();
        Fame.TotalEntriesCount = (uint)NUD_TotalClears.Value;
        SAV.SetHallOfFame(Fame);
        Origin.CopyChangesFrom(SAV);
        Close();
    }
}

