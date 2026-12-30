using PKHeX.Core;

namespace PKHeX.WinForms
{
    partial class SAV_HallOfFame5
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            LB_DataEntry = new System.Windows.Forms.ListBox();
            RTB_Team = new System.Windows.Forms.RichTextBox();
            L_TotalClears = new System.Windows.Forms.Label();
            NUD_TotalClears = new System.Windows.Forms.NumericUpDown();
            L_Date = new System.Windows.Forms.Label();
            CAL_Date = new System.Windows.Forms.DateTimePicker();
            B_SetParty = new System.Windows.Forms.Button();
            B_Delete = new System.Windows.Forms.Button();
            B_ClearAll = new System.Windows.Forms.Button();
            B_Cancel = new System.Windows.Forms.Button();
            B_Close = new System.Windows.Forms.Button();
            GB_Entry = new System.Windows.Forms.GroupBox();
            L_PartyNum = new System.Windows.Forms.Label();
            NUP_PartyIndex = new System.Windows.Forms.NumericUpDown();
            L_Level = new System.Windows.Forms.Label();
            NUD_Level = new System.Windows.Forms.NumericUpDown();
            Label_Species = new System.Windows.Forms.Label();
            CB_Species = new System.Windows.Forms.ComboBox();
            Label_Gender = new System.Windows.Forms.Label();
            L_Form = new System.Windows.Forms.Label();
            CB_Form = new System.Windows.Forms.ComboBox();
            L_Nickname = new System.Windows.Forms.Label();
            TB_Nickname = new PKHeX.WinForms.Controls.RenderedString();
            L_OT = new System.Windows.Forms.Label();
            TB_OT = new PKHeX.WinForms.Controls.RenderedString();
            L_PID = new System.Windows.Forms.Label();
            TB_PID = new System.Windows.Forms.TextBox();
            L_TID = new System.Windows.Forms.Label();
            TB_TID = new System.Windows.Forms.MaskedTextBox();
            L_SID = new System.Windows.Forms.Label();
            TB_SID = new System.Windows.Forms.MaskedTextBox();
            CHK_Shiny = new System.Windows.Forms.CheckBox();
            PB_Sprite = new System.Windows.Forms.PictureBox();
            GB_Moves = new System.Windows.Forms.GroupBox();
            CB_Move1 = new System.Windows.Forms.ComboBox();
            CB_Move2 = new System.Windows.Forms.ComboBox();
            CB_Move3 = new System.Windows.Forms.ComboBox();
            CB_Move4 = new System.Windows.Forms.ComboBox();
            B_ClearSlot = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)NUD_TotalClears).BeginInit();
            GB_Entry.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)NUP_PartyIndex).BeginInit();
            ((System.ComponentModel.ISupportInitialize)NUD_Level).BeginInit();
            ((System.ComponentModel.ISupportInitialize)PB_Sprite).BeginInit();
            GB_Moves.SuspendLayout();
            SuspendLayout();
            //
            // LB_DataEntry
            //
            LB_DataEntry.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            LB_DataEntry.FormattingEnabled = true;
            LB_DataEntry.Location = new System.Drawing.Point(8, 12);
            LB_DataEntry.Name = "LB_DataEntry";
            LB_DataEntry.Size = new System.Drawing.Size(118, 379);
            LB_DataEntry.TabIndex = 0;
            LB_DataEntry.SelectedIndexChanged += DisplayEntry;
            //
            // RTB_Team
            //
            RTB_Team.Font = new System.Drawing.Font("Courier New", 8.25F);
            RTB_Team.Location = new System.Drawing.Point(132, 12);
            RTB_Team.Name = "RTB_Team";
            RTB_Team.ReadOnly = true;
            RTB_Team.Size = new System.Drawing.Size(242, 260);
            RTB_Team.TabIndex = 1;
            RTB_Team.Text = "";
            RTB_Team.WordWrap = false;
            //
            // L_TotalClears
            //
            L_TotalClears.Location = new System.Drawing.Point(132, 280);
            L_TotalClears.Name = "L_TotalClears";
            L_TotalClears.Size = new System.Drawing.Size(76, 23);
            L_TotalClears.TabIndex = 2;
            L_TotalClears.Text = "Total Clears:";
            L_TotalClears.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // NUD_TotalClears
            //
            NUD_TotalClears.Location = new System.Drawing.Point(214, 280);
            NUD_TotalClears.Maximum = new decimal(new int[] { 9999, 0, 0, 0 });
            NUD_TotalClears.Name = "NUD_TotalClears";
            NUD_TotalClears.Size = new System.Drawing.Size(66, 23);
            NUD_TotalClears.TabIndex = 3;
            NUD_TotalClears.ValueChanged += NUD_TotalClears_ValueChanged;
            //
            // L_Date
            //
            L_Date.Location = new System.Drawing.Point(132, 310);
            L_Date.Name = "L_Date";
            L_Date.Size = new System.Drawing.Size(76, 23);
            L_Date.TabIndex = 4;
            L_Date.Text = "Date:";
            L_Date.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // CAL_Date
            //
            CAL_Date.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            CAL_Date.Location = new System.Drawing.Point(214, 310);
            CAL_Date.MaxDate = new System.DateTime(2099, 12, 31, 0, 0, 0, 0);
            CAL_Date.MinDate = new System.DateTime(2000, 1, 1, 0, 0, 0, 0);
            CAL_Date.Name = "CAL_Date";
            CAL_Date.Size = new System.Drawing.Size(110, 23);
            CAL_Date.TabIndex = 5;
            CAL_Date.ValueChanged += FieldChanged;
            //
            // B_SetParty
            //
            B_SetParty.Location = new System.Drawing.Point(132, 344);
            B_SetParty.Name = "B_SetParty";
            B_SetParty.Size = new System.Drawing.Size(118, 28);
            B_SetParty.TabIndex = 6;
            B_SetParty.Text = "Register Party";
            B_SetParty.UseVisualStyleBackColor = true;
            B_SetParty.Click += B_SetParty_Click;
            //
            // B_Delete
            //
            B_Delete.Location = new System.Drawing.Point(256, 344);
            B_Delete.Name = "B_Delete";
            B_Delete.Size = new System.Drawing.Size(118, 28);
            B_Delete.TabIndex = 7;
            B_Delete.Text = "Delete Entry";
            B_Delete.UseVisualStyleBackColor = true;
            B_Delete.Click += B_Delete_Click;
            //
            // B_ClearAll
            //
            B_ClearAll.Location = new System.Drawing.Point(132, 376);
            B_ClearAll.Name = "B_ClearAll";
            B_ClearAll.Size = new System.Drawing.Size(118, 28);
            B_ClearAll.TabIndex = 8;
            B_ClearAll.Text = "Clear All";
            B_ClearAll.UseVisualStyleBackColor = true;
            B_ClearAll.Click += B_ClearAll_Click;
            //
            // GB_Entry
            //
            GB_Entry.Controls.Add(B_ClearSlot);
            GB_Entry.Controls.Add(GB_Moves);
            GB_Entry.Controls.Add(PB_Sprite);
            GB_Entry.Controls.Add(CHK_Shiny);
            GB_Entry.Controls.Add(TB_SID);
            GB_Entry.Controls.Add(L_SID);
            GB_Entry.Controls.Add(TB_TID);
            GB_Entry.Controls.Add(L_TID);
            GB_Entry.Controls.Add(TB_PID);
            GB_Entry.Controls.Add(L_PID);
            GB_Entry.Controls.Add(TB_OT);
            GB_Entry.Controls.Add(L_OT);
            GB_Entry.Controls.Add(TB_Nickname);
            GB_Entry.Controls.Add(L_Nickname);
            GB_Entry.Controls.Add(CB_Form);
            GB_Entry.Controls.Add(L_Form);
            GB_Entry.Controls.Add(Label_Gender);
            GB_Entry.Controls.Add(CB_Species);
            GB_Entry.Controls.Add(Label_Species);
            GB_Entry.Controls.Add(NUD_Level);
            GB_Entry.Controls.Add(L_Level);
            GB_Entry.Controls.Add(NUP_PartyIndex);
            GB_Entry.Controls.Add(L_PartyNum);
            GB_Entry.Location = new System.Drawing.Point(382, 10);
            GB_Entry.Name = "GB_Entry";
            GB_Entry.Size = new System.Drawing.Size(344, 362);
            GB_Entry.TabIndex = 9;
            GB_Entry.TabStop = false;
            GB_Entry.Text = "Entry";
            //
            // L_PartyNum
            //
            L_PartyNum.Location = new System.Drawing.Point(10, 22);
            L_PartyNum.Name = "L_PartyNum";
            L_PartyNum.Size = new System.Drawing.Size(76, 23);
            L_PartyNum.TabIndex = 0;
            L_PartyNum.Text = "Slot:";
            L_PartyNum.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // NUP_PartyIndex
            //
            NUP_PartyIndex.Location = new System.Drawing.Point(92, 22);
            NUP_PartyIndex.Maximum = new decimal(new int[] { 6, 0, 0, 0 });
            NUP_PartyIndex.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            NUP_PartyIndex.Name = "NUP_PartyIndex";
            NUP_PartyIndex.Size = new System.Drawing.Size(44, 23);
            NUP_PartyIndex.TabIndex = 1;
            NUP_PartyIndex.Value = new decimal(new int[] { 1, 0, 0, 0 });
            NUP_PartyIndex.ValueChanged += NUP_PartyIndex_ValueChanged;
            //
            // L_Level
            //
            L_Level.Location = new System.Drawing.Point(148, 22);
            L_Level.Name = "L_Level";
            L_Level.Size = new System.Drawing.Size(44, 23);
            L_Level.TabIndex = 2;
            L_Level.Text = "Level:";
            L_Level.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // NUD_Level
            //
            NUD_Level.Location = new System.Drawing.Point(198, 22);
            NUD_Level.Maximum = new decimal(new int[] { 100, 0, 0, 0 });
            NUD_Level.Name = "NUD_Level";
            NUD_Level.Size = new System.Drawing.Size(50, 23);
            NUD_Level.TabIndex = 3;
            NUD_Level.ValueChanged += FieldChanged;
            //
            // Label_Gender
            //
            Label_Gender.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            Label_Gender.Cursor = System.Windows.Forms.Cursors.Hand;
            Label_Gender.Location = new System.Drawing.Point(254, 22);
            Label_Gender.Name = "Label_Gender";
            Label_Gender.Size = new System.Drawing.Size(26, 23);
            Label_Gender.TabIndex = 22;
            Label_Gender.Text = "-";
            Label_Gender.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            Label_Gender.Click += UpdateGender;
            //
            // Label_Species
            //
            Label_Species.Location = new System.Drawing.Point(10, 52);
            Label_Species.Name = "Label_Species";
            Label_Species.Size = new System.Drawing.Size(76, 23);
            Label_Species.TabIndex = 4;
            Label_Species.Text = "Species:";
            Label_Species.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // CB_Species
            //
            CB_Species.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            CB_Species.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            CB_Species.FormattingEnabled = true;
            CB_Species.Location = new System.Drawing.Point(92, 52);
            CB_Species.Name = "CB_Species";
            CB_Species.Size = new System.Drawing.Size(156, 23);
            CB_Species.TabIndex = 5;
            CB_Species.SelectedIndexChanged += FieldChanged;
            //
            // L_Form
            //
            L_Form.Location = new System.Drawing.Point(10, 81);
            L_Form.Name = "L_Form";
            L_Form.Size = new System.Drawing.Size(76, 23);
            L_Form.TabIndex = 6;
            L_Form.Text = "Form:";
            L_Form.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // CB_Form
            //
            CB_Form.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            CB_Form.FormattingEnabled = true;
            CB_Form.Location = new System.Drawing.Point(92, 81);
            CB_Form.Name = "CB_Form";
            CB_Form.Size = new System.Drawing.Size(156, 23);
            CB_Form.TabIndex = 7;
            CB_Form.SelectedIndexChanged += FieldChanged;
            //
            // L_Nickname
            //
            L_Nickname.Location = new System.Drawing.Point(10, 110);
            L_Nickname.Name = "L_Nickname";
            L_Nickname.Size = new System.Drawing.Size(76, 20);
            L_Nickname.TabIndex = 8;
            L_Nickname.Text = "Nickname:";
            L_Nickname.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // TB_Nickname
            //
            TB_Nickname.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            TB_Nickname.DisplayContext = EntityContext.Gen5;
            TB_Nickname.Location = new System.Drawing.Point(92, 110);
            TB_Nickname.MaxLength = 10;
            TB_Nickname.Name = "TB_Nickname";
            TB_Nickname.Size = new System.Drawing.Size(156, 20);
            TB_Nickname.TabIndex = 9;
            TB_Nickname.TextChanged += FieldChanged;
            TB_Nickname.MouseDown += ClickTrash;
            //
            // L_OT
            //
            L_OT.Location = new System.Drawing.Point(10, 136);
            L_OT.Name = "L_OT";
            L_OT.Size = new System.Drawing.Size(76, 20);
            L_OT.TabIndex = 10;
            L_OT.Text = "OT:";
            L_OT.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // TB_OT
            //
            TB_OT.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            TB_OT.DisplayContext = EntityContext.Gen5;
            TB_OT.Location = new System.Drawing.Point(92, 136);
            TB_OT.MaxLength = 7;
            TB_OT.Name = "TB_OT";
            TB_OT.Size = new System.Drawing.Size(156, 20);
            TB_OT.TabIndex = 11;
            TB_OT.TextChanged += FieldChanged;
            TB_OT.MouseDown += ClickTrash;
            //
            // L_PID
            //
            L_PID.Location = new System.Drawing.Point(10, 162);
            L_PID.Name = "L_PID";
            L_PID.Size = new System.Drawing.Size(76, 23);
            L_PID.TabIndex = 12;
            L_PID.Text = "PID:";
            L_PID.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // TB_PID
            //
            TB_PID.Location = new System.Drawing.Point(92, 162);
            TB_PID.MaxLength = 8;
            TB_PID.Name = "TB_PID";
            TB_PID.Size = new System.Drawing.Size(80, 23);
            TB_PID.TabIndex = 13;
            TB_PID.TextChanged += FieldChanged;
            //
            // CHK_Shiny
            //
            CHK_Shiny.AutoCheck = false;
            CHK_Shiny.AutoSize = true;
            CHK_Shiny.Location = new System.Drawing.Point(180, 164);
            CHK_Shiny.Name = "CHK_Shiny";
            CHK_Shiny.Size = new System.Drawing.Size(55, 19);
            CHK_Shiny.TabIndex = 14;
            CHK_Shiny.Text = "Shiny";
            CHK_Shiny.UseVisualStyleBackColor = true;
            //
            // L_TID
            //
            L_TID.Location = new System.Drawing.Point(10, 191);
            L_TID.Name = "L_TID";
            L_TID.Size = new System.Drawing.Size(76, 23);
            L_TID.TabIndex = 15;
            L_TID.Text = "TID / SID:";
            L_TID.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // TB_TID
            //
            TB_TID.Location = new System.Drawing.Point(92, 191);
            TB_TID.Mask = "00000";
            TB_TID.Name = "TB_TID";
            TB_TID.Size = new System.Drawing.Size(56, 23);
            TB_TID.TabIndex = 16;
            TB_TID.TextChanged += FieldChanged;
            //
            // L_SID
            //
            L_SID.Location = new System.Drawing.Point(150, 191);
            L_SID.Name = "L_SID";
            L_SID.Size = new System.Drawing.Size(14, 23);
            L_SID.TabIndex = 17;
            L_SID.Text = "/";
            L_SID.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // TB_SID
            //
            TB_SID.Location = new System.Drawing.Point(166, 191);
            TB_SID.Mask = "00000";
            TB_SID.Name = "TB_SID";
            TB_SID.Size = new System.Drawing.Size(56, 23);
            TB_SID.TabIndex = 18;
            TB_SID.TextChanged += FieldChanged;
            //
            // PB_Sprite
            //
            PB_Sprite.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            PB_Sprite.Location = new System.Drawing.Point(254, 52);
            PB_Sprite.Name = "PB_Sprite";
            PB_Sprite.Size = new System.Drawing.Size(80, 68);
            PB_Sprite.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            PB_Sprite.TabIndex = 19;
            PB_Sprite.TabStop = false;
            //
            // GB_Moves
            //
            GB_Moves.Controls.Add(CB_Move4);
            GB_Moves.Controls.Add(CB_Move3);
            GB_Moves.Controls.Add(CB_Move2);
            GB_Moves.Controls.Add(CB_Move1);
            GB_Moves.Location = new System.Drawing.Point(12, 222);
            GB_Moves.Name = "GB_Moves";
            GB_Moves.Size = new System.Drawing.Size(320, 96);
            GB_Moves.TabIndex = 20;
            GB_Moves.TabStop = false;
            GB_Moves.Text = "Moves";
            //
            // CB_Move1
            //
            CB_Move1.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            CB_Move1.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            CB_Move1.FormattingEnabled = true;
            CB_Move1.Location = new System.Drawing.Point(10, 22);
            CB_Move1.Name = "CB_Move1";
            CB_Move1.Size = new System.Drawing.Size(145, 23);
            CB_Move1.TabIndex = 0;
            CB_Move1.SelectedIndexChanged += FieldChanged;
            //
            // CB_Move2
            //
            CB_Move2.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            CB_Move2.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            CB_Move2.FormattingEnabled = true;
            CB_Move2.Location = new System.Drawing.Point(165, 22);
            CB_Move2.Name = "CB_Move2";
            CB_Move2.Size = new System.Drawing.Size(145, 23);
            CB_Move2.TabIndex = 1;
            CB_Move2.SelectedIndexChanged += FieldChanged;
            //
            // CB_Move3
            //
            CB_Move3.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            CB_Move3.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            CB_Move3.FormattingEnabled = true;
            CB_Move3.Location = new System.Drawing.Point(10, 56);
            CB_Move3.Name = "CB_Move3";
            CB_Move3.Size = new System.Drawing.Size(145, 23);
            CB_Move3.TabIndex = 2;
            CB_Move3.SelectedIndexChanged += FieldChanged;
            //
            // CB_Move4
            //
            CB_Move4.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            CB_Move4.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            CB_Move4.FormattingEnabled = true;
            CB_Move4.Location = new System.Drawing.Point(165, 56);
            CB_Move4.Name = "CB_Move4";
            CB_Move4.Size = new System.Drawing.Size(145, 23);
            CB_Move4.TabIndex = 3;
            CB_Move4.SelectedIndexChanged += FieldChanged;
            //
            // B_ClearSlot
            //
            B_ClearSlot.Location = new System.Drawing.Point(12, 326);
            B_ClearSlot.Name = "B_ClearSlot";
            B_ClearSlot.Size = new System.Drawing.Size(120, 28);
            B_ClearSlot.TabIndex = 21;
            B_ClearSlot.Text = "Clear Slot";
            B_ClearSlot.UseVisualStyleBackColor = true;
            B_ClearSlot.Click += B_ClearSlot_Click;
            //
            // B_Cancel
            //
            B_Cancel.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
            B_Cancel.Location = new System.Drawing.Point(544, 376);
            B_Cancel.Name = "B_Cancel";
            B_Cancel.Size = new System.Drawing.Size(88, 28);
            B_Cancel.TabIndex = 10;
            B_Cancel.Text = "Cancel";
            B_Cancel.UseVisualStyleBackColor = true;
            B_Cancel.Click += B_Cancel_Click;
            //
            // B_Close
            //
            B_Close.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
            B_Close.Location = new System.Drawing.Point(638, 376);
            B_Close.Name = "B_Close";
            B_Close.Size = new System.Drawing.Size(88, 28);
            B_Close.TabIndex = 11;
            B_Close.Text = "Save";
            B_Close.UseVisualStyleBackColor = true;
            B_Close.Click += B_Close_Click;
            //
            // SAV_HallOfFame5
            //
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Inherit;
            ClientSize = new System.Drawing.Size(736, 412);
            Controls.Add(B_Close);
            Controls.Add(B_Cancel);
            Controls.Add(GB_Entry);
            Controls.Add(B_ClearAll);
            Controls.Add(B_Delete);
            Controls.Add(B_SetParty);
            Controls.Add(CAL_Date);
            Controls.Add(L_Date);
            Controls.Add(NUD_TotalClears);
            Controls.Add(L_TotalClears);
            Controls.Add(RTB_Team);
            Controls.Add(LB_DataEntry);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            Icon = Properties.Resources.Icon;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "SAV_HallOfFame5";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "Hall of Fame Viewer";
            ((System.ComponentModel.ISupportInitialize)NUD_TotalClears).EndInit();
            GB_Entry.ResumeLayout(false);
            GB_Entry.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)NUP_PartyIndex).EndInit();
            ((System.ComponentModel.ISupportInitialize)NUD_Level).EndInit();
            ((System.ComponentModel.ISupportInitialize)PB_Sprite).EndInit();
            GB_Moves.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.ListBox LB_DataEntry;
        private System.Windows.Forms.RichTextBox RTB_Team;
        private System.Windows.Forms.Label L_TotalClears;
        private System.Windows.Forms.NumericUpDown NUD_TotalClears;
        private System.Windows.Forms.Label L_Date;
        private System.Windows.Forms.DateTimePicker CAL_Date;
        private System.Windows.Forms.Button B_SetParty;
        private System.Windows.Forms.Button B_Delete;
        private System.Windows.Forms.Button B_ClearAll;
        private System.Windows.Forms.Button B_Cancel;
        private System.Windows.Forms.Button B_Close;
        private System.Windows.Forms.GroupBox GB_Entry;
        private System.Windows.Forms.Label L_PartyNum;
        private System.Windows.Forms.NumericUpDown NUP_PartyIndex;
        private System.Windows.Forms.Label L_Level;
        private System.Windows.Forms.NumericUpDown NUD_Level;
        private System.Windows.Forms.Label Label_Gender;
        private System.Windows.Forms.Label Label_Species;
        public System.Windows.Forms.ComboBox CB_Species;
        private System.Windows.Forms.Label L_Form;
        private System.Windows.Forms.ComboBox CB_Form;
        private System.Windows.Forms.Label L_Nickname;
        public PKHeX.WinForms.Controls.RenderedString TB_Nickname;
        private System.Windows.Forms.Label L_OT;
        public PKHeX.WinForms.Controls.RenderedString TB_OT;
        private System.Windows.Forms.Label L_PID;
        private System.Windows.Forms.TextBox TB_PID;
        private System.Windows.Forms.Label L_TID;
        private System.Windows.Forms.MaskedTextBox TB_TID;
        private System.Windows.Forms.Label L_SID;
        private System.Windows.Forms.MaskedTextBox TB_SID;
        private System.Windows.Forms.CheckBox CHK_Shiny;
        private System.Windows.Forms.PictureBox PB_Sprite;
        private System.Windows.Forms.GroupBox GB_Moves;
        private System.Windows.Forms.ComboBox CB_Move1;
        private System.Windows.Forms.ComboBox CB_Move2;
        private System.Windows.Forms.ComboBox CB_Move3;
        private System.Windows.Forms.ComboBox CB_Move4;
        private System.Windows.Forms.Button B_ClearSlot;
    }
}

