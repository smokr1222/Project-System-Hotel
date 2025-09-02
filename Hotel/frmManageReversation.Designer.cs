namespace Hotel
{
    partial class FrmReservationMang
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
            this.btnBackReserva = new Guna.UI2.WinForms.Guna2Button();
            this.lblReservationMang = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.btnAddReserva = new Guna.UI2.WinForms.Guna2Button();
            this.btnModifySelectedItemReserva = new Guna.UI2.WinForms.Guna2Button();
            this.btnDeleteSelectedItemReserva = new Guna.UI2.WinForms.Guna2Button();
            this.lblSearchReserav = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.txtSearchReserva = new Guna.UI2.WinForms.Guna2TextBox();
            this.picReservationMang = new Guna.UI2.WinForms.Guna2PictureBox();
            this.dgvResrvationMang = new Guna.UI2.WinForms.Guna2DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.picReservationMang)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvResrvationMang)).BeginInit();
            this.SuspendLayout();
            // 
            // btnBackReserva
            // 
            this.btnBackReserva.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBackReserva.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnBackReserva.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnBackReserva.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnBackReserva.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnBackReserva.FillColor = System.Drawing.Color.White;
            this.btnBackReserva.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBackReserva.ForeColor = System.Drawing.Color.Black;
            this.btnBackReserva.Location = new System.Drawing.Point(938, 12);
            this.btnBackReserva.Name = "btnBackReserva";
            this.btnBackReserva.Size = new System.Drawing.Size(116, 40);
            this.btnBackReserva.TabIndex = 5;
            this.btnBackReserva.Text = "رجوع";
            this.btnBackReserva.Click += new System.EventHandler(this.btnBackReserva_Click);
            // 
            // lblReservationMang
            // 
            this.lblReservationMang.BackColor = System.Drawing.Color.Transparent;
            this.lblReservationMang.Font = new System.Drawing.Font("Tahoma", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblReservationMang.ForeColor = System.Drawing.Color.White;
            this.lblReservationMang.Location = new System.Drawing.Point(436, 211);
            this.lblReservationMang.Name = "lblReservationMang";
            this.lblReservationMang.Size = new System.Drawing.Size(223, 41);
            this.lblReservationMang.TabIndex = 4;
            this.lblReservationMang.Text = "الحجوزات إدارة";
            // 
            // btnAddReserva
            // 
            this.btnAddReserva.BorderRadius = 20;
            this.btnAddReserva.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAddReserva.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnAddReserva.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnAddReserva.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnAddReserva.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnAddReserva.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(176)))), ((int)(((byte)(53)))), ((int)(((byte)(81)))));
            this.btnAddReserva.Font = new System.Drawing.Font("Simplified Arabic", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddReserva.ForeColor = System.Drawing.Color.White;
            this.btnAddReserva.Location = new System.Drawing.Point(26, 272);
            this.btnAddReserva.Name = "btnAddReserva";
            this.btnAddReserva.Size = new System.Drawing.Size(192, 51);
            this.btnAddReserva.TabIndex = 6;
            this.btnAddReserva.Text = "إضافة حجز جديد";
            this.btnAddReserva.Click += new System.EventHandler(this.btnAddReserva_Click);
            // 
            // btnModifySelectedItemReserva
            // 
            this.btnModifySelectedItemReserva.BorderRadius = 20;
            this.btnModifySelectedItemReserva.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnModifySelectedItemReserva.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnModifySelectedItemReserva.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnModifySelectedItemReserva.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnModifySelectedItemReserva.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnModifySelectedItemReserva.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(176)))), ((int)(((byte)(53)))), ((int)(((byte)(81)))));
            this.btnModifySelectedItemReserva.Font = new System.Drawing.Font("Simplified Arabic", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnModifySelectedItemReserva.ForeColor = System.Drawing.Color.White;
            this.btnModifySelectedItemReserva.Location = new System.Drawing.Point(244, 272);
            this.btnModifySelectedItemReserva.Name = "btnModifySelectedItemReserva";
            this.btnModifySelectedItemReserva.Size = new System.Drawing.Size(192, 51);
            this.btnModifySelectedItemReserva.TabIndex = 7;
            this.btnModifySelectedItemReserva.Text = "تعديل العنصر المحدد";
            this.btnModifySelectedItemReserva.Click += new System.EventHandler(this.btnModifySelectedItemReserva_Click);
            // 
            // btnDeleteSelectedItemReserva
            // 
            this.btnDeleteSelectedItemReserva.BorderRadius = 20;
            this.btnDeleteSelectedItemReserva.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDeleteSelectedItemReserva.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnDeleteSelectedItemReserva.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnDeleteSelectedItemReserva.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnDeleteSelectedItemReserva.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnDeleteSelectedItemReserva.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(176)))), ((int)(((byte)(53)))), ((int)(((byte)(81)))));
            this.btnDeleteSelectedItemReserva.Font = new System.Drawing.Font("Simplified Arabic", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDeleteSelectedItemReserva.ForeColor = System.Drawing.Color.White;
            this.btnDeleteSelectedItemReserva.Location = new System.Drawing.Point(458, 272);
            this.btnDeleteSelectedItemReserva.Name = "btnDeleteSelectedItemReserva";
            this.btnDeleteSelectedItemReserva.Size = new System.Drawing.Size(192, 51);
            this.btnDeleteSelectedItemReserva.TabIndex = 8;
            this.btnDeleteSelectedItemReserva.Text = "حذف العنصر المحدد";
            this.btnDeleteSelectedItemReserva.Click += new System.EventHandler(this.btnDeleteSelectedItemReserva_Click);
            // 
            // lblSearchReserav
            // 
            this.lblSearchReserav.BackColor = System.Drawing.Color.Transparent;
            this.lblSearchReserav.Font = new System.Drawing.Font("Simplified Arabic", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSearchReserav.ForeColor = System.Drawing.Color.White;
            this.lblSearchReserav.Location = new System.Drawing.Point(719, 229);
            this.lblSearchReserav.Name = "lblSearchReserav";
            this.lblSearchReserav.Size = new System.Drawing.Size(44, 49);
            this.lblSearchReserav.TabIndex = 9;
            this.lblSearchReserav.Text = "بحث";
            // 
            // txtSearchReserva
            // 
            this.txtSearchReserva.BorderRadius = 20;
            this.txtSearchReserva.Cursor = System.Windows.Forms.Cursors.Hand;
            this.txtSearchReserva.DefaultText = "";
            this.txtSearchReserva.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtSearchReserva.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtSearchReserva.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtSearchReserva.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtSearchReserva.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtSearchReserva.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtSearchReserva.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtSearchReserva.IconLeft = global::Hotel.Properties.Resources.qqqq;
            this.txtSearchReserva.IconLeftOffset = new System.Drawing.Point(3, 0);
            this.txtSearchReserva.IconLeftSize = new System.Drawing.Size(30, 30);
            this.txtSearchReserva.Location = new System.Drawing.Point(707, 275);
            this.txtSearchReserva.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtSearchReserva.Name = "txtSearchReserva";
            this.txtSearchReserva.PasswordChar = '\0';
            this.txtSearchReserva.PlaceholderText = "";
            this.txtSearchReserva.SelectedText = "";
            this.txtSearchReserva.Size = new System.Drawing.Size(329, 48);
            this.txtSearchReserva.TabIndex = 10;
            this.txtSearchReserva.TextChanged += new System.EventHandler(this.txtSearchReserva_TextChanged);
            // 
            // picReservationMang
            // 
            this.picReservationMang.Image = global::Hotel.Properties.Resources.Office_management_cuate;
            this.picReservationMang.ImageRotate = 0F;
            this.picReservationMang.Location = new System.Drawing.Point(420, 15);
            this.picReservationMang.Name = "picReservationMang";
            this.picReservationMang.Size = new System.Drawing.Size(259, 190);
            this.picReservationMang.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picReservationMang.TabIndex = 3;
            this.picReservationMang.TabStop = false;
            // 
            // dgvResrvationMang
            // 
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.White;
            this.dgvResrvationMang.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvResrvationMang.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.Single;
            this.dgvResrvationMang.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(176)))), ((int)(((byte)(53)))), ((int)(((byte)(81)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Tahoma", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(176)))), ((int)(((byte)(53)))), ((int)(((byte)(81)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvResrvationMang.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvResrvationMang.ColumnHeadersHeight = 70;
            this.dgvResrvationMang.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Tahoma", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.Cornsilk;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvResrvationMang.DefaultCellStyle = dataGridViewCellStyle3;
            this.dgvResrvationMang.GridColor = System.Drawing.Color.Black;
            this.dgvResrvationMang.Location = new System.Drawing.Point(3, 331);
            this.dgvResrvationMang.Name = "dgvResrvationMang";
            this.dgvResrvationMang.RowHeadersVisible = false;
            this.dgvResrvationMang.RowHeadersWidth = 51;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle4.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.White;
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.Color.Black;
            this.dgvResrvationMang.RowsDefaultCellStyle = dataGridViewCellStyle4;
            this.dgvResrvationMang.RowTemplate.Height = 26;
            this.dgvResrvationMang.Size = new System.Drawing.Size(1061, 300);
            this.dgvResrvationMang.TabIndex = 28;
            this.dgvResrvationMang.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.White;
            this.dgvResrvationMang.ThemeStyle.AlternatingRowsStyle.Font = null;
            this.dgvResrvationMang.ThemeStyle.AlternatingRowsStyle.ForeColor = System.Drawing.Color.Black;
            this.dgvResrvationMang.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = System.Drawing.Color.Transparent;
            this.dgvResrvationMang.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = System.Drawing.Color.Transparent;
            this.dgvResrvationMang.ThemeStyle.BackColor = System.Drawing.Color.White;
            this.dgvResrvationMang.ThemeStyle.GridColor = System.Drawing.Color.Black;
            this.dgvResrvationMang.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(176)))), ((int)(((byte)(53)))), ((int)(((byte)(81)))));
            this.dgvResrvationMang.ThemeStyle.HeaderStyle.BorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            this.dgvResrvationMang.ThemeStyle.HeaderStyle.Font = new System.Drawing.Font("Simplified Arabic", 11F, System.Drawing.FontStyle.Italic);
            this.dgvResrvationMang.ThemeStyle.HeaderStyle.ForeColor = System.Drawing.Color.White;
            this.dgvResrvationMang.ThemeStyle.HeaderStyle.HeaightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            this.dgvResrvationMang.ThemeStyle.HeaderStyle.Height = 70;
            this.dgvResrvationMang.ThemeStyle.ReadOnly = false;
            this.dgvResrvationMang.ThemeStyle.RowsStyle.BackColor = System.Drawing.Color.White;
            this.dgvResrvationMang.ThemeStyle.RowsStyle.BorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.Single;
            this.dgvResrvationMang.ThemeStyle.RowsStyle.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Bold);
            this.dgvResrvationMang.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.White;
            this.dgvResrvationMang.ThemeStyle.RowsStyle.Height = 26;
            this.dgvResrvationMang.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.Black;
            this.dgvResrvationMang.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.Black;
            this.dgvResrvationMang.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvResrvationMang_CellContentClick);
            // 
            // FrmReservationMang
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(20F, 39F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.ClientSize = new System.Drawing.Size(1066, 638);
            this.Controls.Add(this.dgvResrvationMang);
            this.Controls.Add(this.txtSearchReserva);
            this.Controls.Add(this.lblSearchReserav);
            this.Controls.Add(this.btnDeleteSelectedItemReserva);
            this.Controls.Add(this.btnModifySelectedItemReserva);
            this.Controls.Add(this.btnAddReserva);
            this.Controls.Add(this.btnBackReserva);
            this.Controls.Add(this.lblReservationMang);
            this.Controls.Add(this.picReservationMang);
            this.Font = new System.Drawing.Font("Tahoma", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ForeColor = System.Drawing.Color.Cornsilk;
            this.Margin = new System.Windows.Forms.Padding(7, 6, 7, 6);
            this.Name = "FrmReservationMang";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "إدارة الحجوزات";
            this.Load += new System.EventHandler(this.FrmReservationMang_Load);
            ((System.ComponentModel.ISupportInitialize)(this.picReservationMang)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvResrvationMang)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Guna.UI2.WinForms.Guna2Button btnBackReserva;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblReservationMang;
        private Guna.UI2.WinForms.Guna2PictureBox picReservationMang;
        private Guna.UI2.WinForms.Guna2Button btnAddReserva;
        private Guna.UI2.WinForms.Guna2Button btnModifySelectedItemReserva;
        private Guna.UI2.WinForms.Guna2Button btnDeleteSelectedItemReserva;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblSearchReserav;
        private Guna.UI2.WinForms.Guna2TextBox txtSearchReserva;
        private Guna.UI2.WinForms.Guna2DataGridView dgvResrvationMang;
    }
}