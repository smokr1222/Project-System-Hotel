namespace Hotel
{
    partial class FrmRoomMang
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            this.lblSearchRoom = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.btnDeleteSelectedItemInRoom = new Guna.UI2.WinForms.Guna2Button();
            this.btnModifySelectedItemInRoom = new Guna.UI2.WinForms.Guna2Button();
            this.btnAddRoom = new Guna.UI2.WinForms.Guna2Button();
            this.btnBackRoom = new Guna.UI2.WinForms.Guna2Button();
            this.lblRoomMang = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.dgvRoomMang = new Guna.UI2.WinForms.Guna2DataGridView();
            this.txtSearchRoom = new Guna.UI2.WinForms.Guna2TextBox();
            this.picRoomMang = new Guna.UI2.WinForms.Guna2PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRoomMang)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picRoomMang)).BeginInit();
            this.SuspendLayout();
            // 
            // lblSearchRoom
            // 
            this.lblSearchRoom.BackColor = System.Drawing.Color.Transparent;
            this.lblSearchRoom.Font = new System.Drawing.Font("Simplified Arabic", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSearchRoom.ForeColor = System.Drawing.Color.White;
            this.lblSearchRoom.Location = new System.Drawing.Point(721, 239);
            this.lblSearchRoom.Name = "lblSearchRoom";
            this.lblSearchRoom.Size = new System.Drawing.Size(44, 49);
            this.lblSearchRoom.TabIndex = 17;
            this.lblSearchRoom.Text = "بحث";
            // 
            // btnDeleteSelectedItemInRoom
            // 
            this.btnDeleteSelectedItemInRoom.BorderRadius = 20;
            this.btnDeleteSelectedItemInRoom.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDeleteSelectedItemInRoom.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnDeleteSelectedItemInRoom.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnDeleteSelectedItemInRoom.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnDeleteSelectedItemInRoom.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnDeleteSelectedItemInRoom.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(176)))), ((int)(((byte)(53)))), ((int)(((byte)(81)))));
            this.btnDeleteSelectedItemInRoom.Font = new System.Drawing.Font("Simplified Arabic", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDeleteSelectedItemInRoom.ForeColor = System.Drawing.Color.White;
            this.btnDeleteSelectedItemInRoom.Location = new System.Drawing.Point(460, 282);
            this.btnDeleteSelectedItemInRoom.Name = "btnDeleteSelectedItemInRoom";
            this.btnDeleteSelectedItemInRoom.Size = new System.Drawing.Size(192, 51);
            this.btnDeleteSelectedItemInRoom.TabIndex = 16;
            this.btnDeleteSelectedItemInRoom.Text = "حذف العنصر المحدد";
            this.btnDeleteSelectedItemInRoom.Click += new System.EventHandler(this.btnDeleteSelectedItemInRoom_Click);
            // 
            // btnModifySelectedItemInRoom
            // 
            this.btnModifySelectedItemInRoom.BorderRadius = 20;
            this.btnModifySelectedItemInRoom.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnModifySelectedItemInRoom.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnModifySelectedItemInRoom.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnModifySelectedItemInRoom.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnModifySelectedItemInRoom.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnModifySelectedItemInRoom.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(176)))), ((int)(((byte)(53)))), ((int)(((byte)(81)))));
            this.btnModifySelectedItemInRoom.Font = new System.Drawing.Font("Simplified Arabic", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnModifySelectedItemInRoom.ForeColor = System.Drawing.Color.White;
            this.btnModifySelectedItemInRoom.Location = new System.Drawing.Point(245, 282);
            this.btnModifySelectedItemInRoom.Name = "btnModifySelectedItemInRoom";
            this.btnModifySelectedItemInRoom.Size = new System.Drawing.Size(192, 51);
            this.btnModifySelectedItemInRoom.TabIndex = 15;
            this.btnModifySelectedItemInRoom.Text = "تعديل العنصر المحدد";
            this.btnModifySelectedItemInRoom.Click += new System.EventHandler(this.btnModifySelectedItemInRoom_Click);
            // 
            // btnAddRoom
            // 
            this.btnAddRoom.BorderRadius = 20;
            this.btnAddRoom.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAddRoom.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnAddRoom.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnAddRoom.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnAddRoom.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnAddRoom.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(176)))), ((int)(((byte)(53)))), ((int)(((byte)(81)))));
            this.btnAddRoom.Font = new System.Drawing.Font("Simplified Arabic", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddRoom.ForeColor = System.Drawing.Color.White;
            this.btnAddRoom.Location = new System.Drawing.Point(28, 282);
            this.btnAddRoom.Name = "btnAddRoom";
            this.btnAddRoom.Size = new System.Drawing.Size(192, 51);
            this.btnAddRoom.TabIndex = 14;
            this.btnAddRoom.Text = "إضافة غرفة ";
            this.btnAddRoom.Click += new System.EventHandler(this.btnAddRoom_Click);
            // 
            // btnBackRoom
            // 
            this.btnBackRoom.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBackRoom.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnBackRoom.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnBackRoom.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnBackRoom.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnBackRoom.FillColor = System.Drawing.Color.White;
            this.btnBackRoom.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBackRoom.ForeColor = System.Drawing.Color.Black;
            this.btnBackRoom.Location = new System.Drawing.Point(940, 22);
            this.btnBackRoom.Name = "btnBackRoom";
            this.btnBackRoom.Size = new System.Drawing.Size(116, 40);
            this.btnBackRoom.TabIndex = 13;
            this.btnBackRoom.Text = "رجوع";
            this.btnBackRoom.Click += new System.EventHandler(this.btnBackRoom_Click);
            // 
            // lblRoomMang
            // 
            this.lblRoomMang.BackColor = System.Drawing.Color.Transparent;
            this.lblRoomMang.Font = new System.Drawing.Font("Tahoma", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRoomMang.ForeColor = System.Drawing.Color.White;
            this.lblRoomMang.Location = new System.Drawing.Point(460, 221);
            this.lblRoomMang.Name = "lblRoomMang";
            this.lblRoomMang.Size = new System.Drawing.Size(170, 41);
            this.lblRoomMang.TabIndex = 12;
            this.lblRoomMang.Text = "الغرف إدارة";
            // 
            // dgvRoomMang
            // 
            this.dgvRoomMang.AllowUserToAddRows = false;
            this.dgvRoomMang.AllowUserToDeleteRows = false;
            this.dgvRoomMang.AllowUserToOrderColumns = true;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.White;
            this.dgvRoomMang.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvRoomMang.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.Single;
            this.dgvRoomMang.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(176)))), ((int)(((byte)(53)))), ((int)(((byte)(81)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Tahoma", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(176)))), ((int)(((byte)(53)))), ((int)(((byte)(81)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvRoomMang.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvRoomMang.ColumnHeadersHeight = 70;
            this.dgvRoomMang.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Tahoma", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.Cornsilk;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvRoomMang.DefaultCellStyle = dataGridViewCellStyle3;
            this.dgvRoomMang.GridColor = System.Drawing.Color.Black;
            this.dgvRoomMang.Location = new System.Drawing.Point(2, 344);
            this.dgvRoomMang.MultiSelect = false;
            this.dgvRoomMang.Name = "dgvRoomMang";
            this.dgvRoomMang.RowHeadersVisible = false;
            this.dgvRoomMang.RowHeadersWidth = 51;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle4.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.White;
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.Color.Black;
            this.dgvRoomMang.RowsDefaultCellStyle = dataGridViewCellStyle4;
            this.dgvRoomMang.RowTemplate.Height = 26;
            this.dgvRoomMang.Size = new System.Drawing.Size(1061, 300);
            this.dgvRoomMang.TabIndex = 29;
            this.dgvRoomMang.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.White;
            this.dgvRoomMang.ThemeStyle.AlternatingRowsStyle.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvRoomMang.ThemeStyle.AlternatingRowsStyle.ForeColor = System.Drawing.Color.Black;
            this.dgvRoomMang.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = System.Drawing.Color.Transparent;
            this.dgvRoomMang.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = System.Drawing.Color.Transparent;
            this.dgvRoomMang.ThemeStyle.BackColor = System.Drawing.Color.White;
            this.dgvRoomMang.ThemeStyle.GridColor = System.Drawing.Color.Black;
            this.dgvRoomMang.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(176)))), ((int)(((byte)(53)))), ((int)(((byte)(81)))));
            this.dgvRoomMang.ThemeStyle.HeaderStyle.BorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            this.dgvRoomMang.ThemeStyle.HeaderStyle.Font = new System.Drawing.Font("Simplified Arabic", 11F, System.Drawing.FontStyle.Italic);
            this.dgvRoomMang.ThemeStyle.HeaderStyle.ForeColor = System.Drawing.Color.White;
            this.dgvRoomMang.ThemeStyle.HeaderStyle.HeaightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            this.dgvRoomMang.ThemeStyle.HeaderStyle.Height = 70;
            this.dgvRoomMang.ThemeStyle.ReadOnly = false;
            this.dgvRoomMang.ThemeStyle.RowsStyle.BackColor = System.Drawing.Color.White;
            this.dgvRoomMang.ThemeStyle.RowsStyle.BorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.Single;
            this.dgvRoomMang.ThemeStyle.RowsStyle.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Bold);
            this.dgvRoomMang.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.White;
            this.dgvRoomMang.ThemeStyle.RowsStyle.Height = 26;
            this.dgvRoomMang.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.Black;
            this.dgvRoomMang.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.Black;
            this.dgvRoomMang.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvRoomMang_CellContentClick);
            // 
            // txtSearchRoom
            // 
            this.txtSearchRoom.BorderRadius = 20;
            this.txtSearchRoom.Cursor = System.Windows.Forms.Cursors.Hand;
            this.txtSearchRoom.DefaultText = "";
            this.txtSearchRoom.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtSearchRoom.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtSearchRoom.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtSearchRoom.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtSearchRoom.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtSearchRoom.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtSearchRoom.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtSearchRoom.IconLeft = global::Hotel.Properties.Resources.qqqq;
            this.txtSearchRoom.IconLeftOffset = new System.Drawing.Point(3, 0);
            this.txtSearchRoom.IconLeftSize = new System.Drawing.Size(30, 30);
            this.txtSearchRoom.Location = new System.Drawing.Point(709, 285);
            this.txtSearchRoom.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtSearchRoom.Name = "txtSearchRoom";
            this.txtSearchRoom.PasswordChar = '\0';
            this.txtSearchRoom.PlaceholderText = "";
            this.txtSearchRoom.SelectedText = "";
            this.txtSearchRoom.Size = new System.Drawing.Size(329, 48);
            this.txtSearchRoom.TabIndex = 18;
            this.txtSearchRoom.TextChanged += new System.EventHandler(this.txtSearchRoom_TextChanged);
            // 
            // picRoomMang
            // 
            this.picRoomMang.Image = global::Hotel.Properties.Resources.Escape_room_amico;
            this.picRoomMang.ImageRotate = 0F;
            this.picRoomMang.Location = new System.Drawing.Point(422, 25);
            this.picRoomMang.Name = "picRoomMang";
            this.picRoomMang.Size = new System.Drawing.Size(259, 190);
            this.picRoomMang.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picRoomMang.TabIndex = 11;
            this.picRoomMang.TabStop = false;
            // 
            // FrmRoomMang
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(20F, 39F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.ClientSize = new System.Drawing.Size(1066, 648);
            this.Controls.Add(this.dgvRoomMang);
            this.Controls.Add(this.txtSearchRoom);
            this.Controls.Add(this.lblSearchRoom);
            this.Controls.Add(this.btnDeleteSelectedItemInRoom);
            this.Controls.Add(this.btnModifySelectedItemInRoom);
            this.Controls.Add(this.btnAddRoom);
            this.Controls.Add(this.btnBackRoom);
            this.Controls.Add(this.lblRoomMang);
            this.Controls.Add(this.picRoomMang);
            this.Cursor = System.Windows.Forms.Cursors.Hand;
            this.Font = new System.Drawing.Font("Tahoma", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(7, 6, 7, 6);
            this.Name = "FrmRoomMang";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "إدارة الغرف";
            this.Load += new System.EventHandler(this.FrmRoomMang_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvRoomMang)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picRoomMang)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Guna.UI2.WinForms.Guna2TextBox txtSearchRoom;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblSearchRoom;
        private Guna.UI2.WinForms.Guna2Button btnDeleteSelectedItemInRoom;
        private Guna.UI2.WinForms.Guna2Button btnModifySelectedItemInRoom;
        private Guna.UI2.WinForms.Guna2Button btnAddRoom;
        private Guna.UI2.WinForms.Guna2Button btnBackRoom;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblRoomMang;
        private Guna.UI2.WinForms.Guna2PictureBox picRoomMang;
        public Guna.UI2.WinForms.Guna2DataGridView dgvRoomMang;
    }
}