namespace Hotel
{
    partial class FrmAddNewRoom
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.btnCancelRoom = new Guna.UI2.WinForms.Guna2Button();
            this.btnAddRoom = new Guna.UI2.WinForms.Guna2Button();
            this.comboRoomType = new Guna.UI2.WinForms.Guna2ComboBox();
            this.txtPriceRoom = new Guna.UI2.WinForms.Guna2TextBox();
            this.guna2HtmlLabel5 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.guna2HtmlLabel4 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.guna2HtmlLabel3 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.guna2HtmlLabel2 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.txtRommNum = new Guna.UI2.WinForms.Guna2TextBox();
            this.guna2HtmlLabel1 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.nudFloorNum = new Guna.UI2.WinForms.Guna2NumericUpDown();
            this.nudRoomCapacity = new Guna.UI2.WinForms.Guna2NumericUpDown();
            ((System.ComponentModel.ISupportInitialize)(this.nudFloorNum)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudRoomCapacity)).BeginInit();
            this.SuspendLayout();
            // 
            // btnCancelRoom
            // 
            this.btnCancelRoom.BorderRadius = 25;
            this.btnCancelRoom.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCancelRoom.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnCancelRoom.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnCancelRoom.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnCancelRoom.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnCancelRoom.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(176)))), ((int)(((byte)(53)))), ((int)(((byte)(81)))));
            this.btnCancelRoom.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.5F, System.Drawing.FontStyle.Bold);
            this.btnCancelRoom.ForeColor = System.Drawing.Color.White;
            this.btnCancelRoom.Location = new System.Drawing.Point(393, 507);
            this.btnCancelRoom.Name = "btnCancelRoom";
            this.btnCancelRoom.Size = new System.Drawing.Size(150, 57);
            this.btnCancelRoom.TabIndex = 31;
            this.btnCancelRoom.Text = "الغاء";
            this.btnCancelRoom.Click += new System.EventHandler(this.btnCancelReserve_Click);
            // 
            // btnAddRoom
            // 
            this.btnAddRoom.BorderRadius = 25;
            this.btnAddRoom.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAddRoom.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnAddRoom.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnAddRoom.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnAddRoom.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnAddRoom.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(176)))), ((int)(((byte)(53)))), ((int)(((byte)(81)))));
            this.btnAddRoom.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.5F, System.Drawing.FontStyle.Bold);
            this.btnAddRoom.ForeColor = System.Drawing.Color.White;
            this.btnAddRoom.Location = new System.Drawing.Point(206, 507);
            this.btnAddRoom.Name = "btnAddRoom";
            this.btnAddRoom.Size = new System.Drawing.Size(150, 57);
            this.btnAddRoom.TabIndex = 30;
            this.btnAddRoom.Text = "إضافة";
            this.btnAddRoom.Click += new System.EventHandler(this.btnAddRoom_Click);
            // 
            // comboRoomType
            // 
            this.comboRoomType.BackColor = System.Drawing.Color.Transparent;
            this.comboRoomType.BorderRadius = 20;
            this.comboRoomType.Cursor = System.Windows.Forms.Cursors.Hand;
            this.comboRoomType.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.comboRoomType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboRoomType.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.comboRoomType.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.comboRoomType.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.comboRoomType.ForeColor = System.Drawing.Color.Black;
            this.comboRoomType.ItemHeight = 30;
            this.comboRoomType.Items.AddRange(new object[] {
            "أعزب",
            "متزوج",
            "جناح رجالي",
            "جناح تنفيذي",
            "ملكي"});
            this.comboRoomType.Location = new System.Drawing.Point(40, 261);
            this.comboRoomType.Name = "comboRoomType";
            this.comboRoomType.Size = new System.Drawing.Size(286, 36);
            this.comboRoomType.StartIndex = 0;
            this.comboRoomType.TabIndex = 28;
            this.comboRoomType.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.comboRoomType.SelectedIndexChanged += new System.EventHandler(this.comboRoomType_SelectedIndexChanged);
            // 
            // txtPriceRoom
            // 
            this.txtPriceRoom.BorderRadius = 20;
            this.txtPriceRoom.Cursor = System.Windows.Forms.Cursors.Hand;
            this.txtPriceRoom.DefaultText = "";
            this.txtPriceRoom.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtPriceRoom.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtPriceRoom.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtPriceRoom.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtPriceRoom.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtPriceRoom.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtPriceRoom.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtPriceRoom.Location = new System.Drawing.Point(40, 398);
            this.txtPriceRoom.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtPriceRoom.Name = "txtPriceRoom";
            this.txtPriceRoom.PasswordChar = '\0';
            this.txtPriceRoom.PlaceholderText = "";
            this.txtPriceRoom.SelectedText = "";
            this.txtPriceRoom.Size = new System.Drawing.Size(286, 48);
            this.txtPriceRoom.TabIndex = 25;
            this.txtPriceRoom.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // guna2HtmlLabel5
            // 
            this.guna2HtmlLabel5.BackColor = System.Drawing.Color.Transparent;
            this.guna2HtmlLabel5.Font = new System.Drawing.Font("Calibri Light", 18F, System.Drawing.FontStyle.Bold);
            this.guna2HtmlLabel5.ForeColor = System.Drawing.Color.White;
            this.guna2HtmlLabel5.Location = new System.Drawing.Point(421, 216);
            this.guna2HtmlLabel5.Name = "guna2HtmlLabel5";
            this.guna2HtmlLabel5.Size = new System.Drawing.Size(121, 46);
            this.guna2HtmlLabel5.TabIndex = 23;
            this.guna2HtmlLabel5.Text = "الدور رقم";
            // 
            // guna2HtmlLabel4
            // 
            this.guna2HtmlLabel4.BackColor = System.Drawing.Color.Transparent;
            this.guna2HtmlLabel4.Font = new System.Drawing.Font("Calibri Light", 18F, System.Drawing.FontStyle.Bold);
            this.guna2HtmlLabel4.ForeColor = System.Drawing.Color.White;
            this.guna2HtmlLabel4.Location = new System.Drawing.Point(48, 352);
            this.guna2HtmlLabel4.Name = "guna2HtmlLabel4";
            this.guna2HtmlLabel4.Size = new System.Drawing.Size(145, 46);
            this.guna2HtmlLabel4.TabIndex = 22;
            this.guna2HtmlLabel4.Text = "الغرفة سعر";
            // 
            // guna2HtmlLabel3
            // 
            this.guna2HtmlLabel3.BackColor = System.Drawing.Color.Transparent;
            this.guna2HtmlLabel3.Font = new System.Drawing.Font("Calibri Light", 18F, System.Drawing.FontStyle.Bold);
            this.guna2HtmlLabel3.ForeColor = System.Drawing.Color.White;
            this.guna2HtmlLabel3.Location = new System.Drawing.Point(44, 216);
            this.guna2HtmlLabel3.Name = "guna2HtmlLabel3";
            this.guna2HtmlLabel3.Size = new System.Drawing.Size(129, 46);
            this.guna2HtmlLabel3.TabIndex = 21;
            this.guna2HtmlLabel3.Text = "الغرفة نوع";
            // 
            // guna2HtmlLabel2
            // 
            this.guna2HtmlLabel2.BackColor = System.Drawing.Color.Transparent;
            this.guna2HtmlLabel2.Font = new System.Drawing.Font("Calibri Light", 18F, System.Drawing.FontStyle.Bold);
            this.guna2HtmlLabel2.ForeColor = System.Drawing.Color.White;
            this.guna2HtmlLabel2.Location = new System.Drawing.Point(417, 70);
            this.guna2HtmlLabel2.Name = "guna2HtmlLabel2";
            this.guna2HtmlLabel2.Size = new System.Drawing.Size(144, 46);
            this.guna2HtmlLabel2.TabIndex = 20;
            this.guna2HtmlLabel2.Text = "الغرفة سعة";
            // 
            // txtRommNum
            // 
            this.txtRommNum.BorderRadius = 20;
            this.txtRommNum.Cursor = System.Windows.Forms.Cursors.Hand;
            this.txtRommNum.DefaultText = "";
            this.txtRommNum.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtRommNum.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtRommNum.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtRommNum.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtRommNum.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtRommNum.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtRommNum.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtRommNum.Location = new System.Drawing.Point(36, 110);
            this.txtRommNum.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtRommNum.Name = "txtRommNum";
            this.txtRommNum.PasswordChar = '\0';
            this.txtRommNum.PlaceholderText = "";
            this.txtRommNum.SelectedText = "";
            this.txtRommNum.Size = new System.Drawing.Size(286, 48);
            this.txtRommNum.TabIndex = 19;
            this.txtRommNum.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // guna2HtmlLabel1
            // 
            this.guna2HtmlLabel1.BackColor = System.Drawing.Color.Transparent;
            this.guna2HtmlLabel1.Font = new System.Drawing.Font("Calibri Light", 18F, System.Drawing.FontStyle.Bold);
            this.guna2HtmlLabel1.ForeColor = System.Drawing.Color.White;
            this.guna2HtmlLabel1.Location = new System.Drawing.Point(40, 70);
            this.guna2HtmlLabel1.Name = "guna2HtmlLabel1";
            this.guna2HtmlLabel1.Size = new System.Drawing.Size(132, 46);
            this.guna2HtmlLabel1.TabIndex = 18;
            this.guna2HtmlLabel1.Text = "الغرفة رقم";
            // 
            // nudFloorNum
            // 
            this.nudFloorNum.BackColor = System.Drawing.Color.Transparent;
            this.nudFloorNum.BorderRadius = 20;
            this.nudFloorNum.Cursor = System.Windows.Forms.Cursors.Hand;
            this.nudFloorNum.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.nudFloorNum.Location = new System.Drawing.Point(417, 262);
            this.nudFloorNum.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.nudFloorNum.Maximum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.nudFloorNum.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudFloorNum.Name = "nudFloorNum";
            this.nudFloorNum.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.nudFloorNum.Size = new System.Drawing.Size(286, 48);
            this.nudFloorNum.TabIndex = 32;
            this.nudFloorNum.TextOffset = new System.Drawing.Point(100, 0);
            this.nudFloorNum.UpDownButtonFillColor = System.Drawing.Color.Black;
            this.nudFloorNum.UpDownButtonForeColor = System.Drawing.Color.White;
            this.nudFloorNum.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // nudRoomCapacity
            // 
            this.nudRoomCapacity.BackColor = System.Drawing.Color.Transparent;
            this.nudRoomCapacity.BorderRadius = 20;
            this.nudRoomCapacity.Cursor = System.Windows.Forms.Cursors.Hand;
            this.nudRoomCapacity.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.nudRoomCapacity.Location = new System.Drawing.Point(417, 110);
            this.nudRoomCapacity.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.nudRoomCapacity.Maximum = new decimal(new int[] {
            15,
            0,
            0,
            0});
            this.nudRoomCapacity.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudRoomCapacity.Name = "nudRoomCapacity";
            this.nudRoomCapacity.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.nudRoomCapacity.Size = new System.Drawing.Size(286, 48);
            this.nudRoomCapacity.TabIndex = 33;
            this.nudRoomCapacity.TextOffset = new System.Drawing.Point(100, 0);
            this.nudRoomCapacity.UpDownButtonFillColor = System.Drawing.Color.Black;
            this.nudRoomCapacity.UpDownButtonForeColor = System.Drawing.Color.White;
            this.nudRoomCapacity.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // FrmAddNewRoom
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(21F, 40F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.ClientSize = new System.Drawing.Size(739, 634);
            this.Controls.Add(this.nudRoomCapacity);
            this.Controls.Add(this.nudFloorNum);
            this.Controls.Add(this.btnCancelRoom);
            this.Controls.Add(this.btnAddRoom);
            this.Controls.Add(this.comboRoomType);
            this.Controls.Add(this.txtPriceRoom);
            this.Controls.Add(this.guna2HtmlLabel5);
            this.Controls.Add(this.guna2HtmlLabel4);
            this.Controls.Add(this.guna2HtmlLabel3);
            this.Controls.Add(this.guna2HtmlLabel2);
            this.Controls.Add(this.txtRommNum);
            this.Controls.Add(this.guna2HtmlLabel1);
            this.Font = new System.Drawing.Font("Tahoma", 16.5F, System.Drawing.FontStyle.Bold);
            this.Margin = new System.Windows.Forms.Padding(7, 6, 7, 6);
            this.Name = "FrmAddNewRoom";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "إضافة غرفة جديدة";
            this.Load += new System.EventHandler(this.FrmAddNewRoom_Load);
            ((System.ComponentModel.ISupportInitialize)(this.nudFloorNum)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudRoomCapacity)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Guna.UI2.WinForms.Guna2Button btnCancelRoom;
        private Guna.UI2.WinForms.Guna2Button btnAddRoom;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel5;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel4;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel3;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel2;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel1;
        private Guna.UI2.WinForms.Guna2NumericUpDown nudFloorNum;
        private Guna.UI2.WinForms.Guna2NumericUpDown nudRoomCapacity;
        public Guna.UI2.WinForms.Guna2ComboBox comboRoomType;
        public Guna.UI2.WinForms.Guna2TextBox txtPriceRoom;
        public Guna.UI2.WinForms.Guna2TextBox txtRommNum;
    }
}