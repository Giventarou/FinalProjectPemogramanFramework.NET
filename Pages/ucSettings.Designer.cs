namespace DailyFinanceApp.Pages
{
    partial class ucSettings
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.lblTitle = new System.Windows.Forms.Label();
            this.tabMain = new System.Windows.Forms.TabControl();
            this.tabProfile = new System.Windows.Forms.TabPage();
            this.btnChangePass = new System.Windows.Forms.Button();
            this.txtConfirmPass = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.txtNewPass = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.txtOldPass = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.btnSaveProfile = new System.Windows.Forms.Button();
            this.txtUsername = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.tabMyActivity = new System.Windows.Forms.TabPage();
            this.dgvMyActivity = new System.Windows.Forms.DataGridView();
            this.tabUsers = new System.Windows.Forms.TabPage();
            this.cmbRole = new System.Windows.Forms.ComboBox();
            this.txtUserPass = new System.Windows.Forms.TextBox();
            this.txtUserUsername = new System.Windows.Forms.TextBox();
            this.txtUserFullName = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.tabAllActivity = new System.Windows.Forms.TabPage();
            this.dgvAllActivity = new System.Windows.Forms.DataGridView();
            this.btnUserAdd = new System.Windows.Forms.Button();
            this.btnUserUpdate = new System.Windows.Forms.Button();
            this.btnUserDelete = new System.Windows.Forms.Button();
            this.btnUserClear = new System.Windows.Forms.Button();
            this.btnUserReset = new System.Windows.Forms.Button();
            this.dgvUsers = new System.Windows.Forms.DataGridView();
            this.tabMain.SuspendLayout();
            this.tabProfile.SuspendLayout();
            this.tabMyActivity.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMyActivity)).BeginInit();
            this.tabUsers.SuspendLayout();
            this.tabAllActivity.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAllActivity)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUsers)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.Location = new System.Drawing.Point(20, 15);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(146, 32);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Pengaturan";
            // 
            // tabMain
            // 
            this.tabMain.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tabMain.Controls.Add(this.tabProfile);
            this.tabMain.Controls.Add(this.tabMyActivity);
            this.tabMain.Controls.Add(this.tabUsers);
            this.tabMain.Controls.Add(this.tabAllActivity);
            this.tabMain.Location = new System.Drawing.Point(20, 65);
            this.tabMain.Name = "tabMain";
            this.tabMain.SelectedIndex = 0;
            this.tabMain.Size = new System.Drawing.Size(860, 560);
            this.tabMain.TabIndex = 1;
            // 
            // tabProfile
            // 
            this.tabProfile.Controls.Add(this.btnChangePass);
            this.tabProfile.Controls.Add(this.txtConfirmPass);
            this.tabProfile.Controls.Add(this.label6);
            this.tabProfile.Controls.Add(this.txtNewPass);
            this.tabProfile.Controls.Add(this.label5);
            this.tabProfile.Controls.Add(this.txtOldPass);
            this.tabProfile.Controls.Add(this.label4);
            this.tabProfile.Controls.Add(this.label3);
            this.tabProfile.Controls.Add(this.btnSaveProfile);
            this.tabProfile.Controls.Add(this.txtUsername);
            this.tabProfile.Controls.Add(this.label2);
            this.tabProfile.Controls.Add(this.txtName);
            this.tabProfile.Controls.Add(this.label1);
            this.tabProfile.Location = new System.Drawing.Point(4, 26);
            this.tabProfile.Name = "tabProfile";
            this.tabProfile.Padding = new System.Windows.Forms.Padding(3);
            this.tabProfile.Size = new System.Drawing.Size(852, 530);
            this.tabProfile.TabIndex = 0;
            this.tabProfile.Text = "Profil";
            this.tabProfile.UseVisualStyleBackColor = true;
            // 
            // btnChangePass
            // 
            this.btnChangePass.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(174)))), ((int)(((byte)(96)))));
            this.btnChangePass.FlatAppearance.BorderSize = 0;
            this.btnChangePass.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnChangePass.ForeColor = System.Drawing.Color.White;
            this.btnChangePass.Location = new System.Drawing.Point(20, 445);
            this.btnChangePass.Name = "btnChangePass";
            this.btnChangePass.Size = new System.Drawing.Size(140, 35);
            this.btnChangePass.TabIndex = 12;
            this.btnChangePass.Text = "Ganti Password";
            this.btnChangePass.UseVisualStyleBackColor = false;
            // 
            // txtConfirmPass
            // 
            this.txtConfirmPass.Location = new System.Drawing.Point(20, 398);
            this.txtConfirmPass.Name = "txtConfirmPass";
            this.txtConfirmPass.Size = new System.Drawing.Size(300, 25);
            this.txtConfirmPass.TabIndex = 11;
            this.txtConfirmPass.UseSystemPasswordChar = true;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(20, 375);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(167, 19);
            this.label6.TabIndex = 10;
            this.label6.Text = "Konfirmasi Password Baru";
            // 
            // txtNewPass
            // 
            this.txtNewPass.Location = new System.Drawing.Point(20, 333);
            this.txtNewPass.Name = "txtNewPass";
            this.txtNewPass.Size = new System.Drawing.Size(300, 25);
            this.txtNewPass.TabIndex = 9;
            this.txtNewPass.UseSystemPasswordChar = true;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(20, 310);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(99, 19);
            this.label5.TabIndex = 8;
            this.label5.Text = "Password Baru";
            // 
            // txtOldPass
            // 
            this.txtOldPass.Location = new System.Drawing.Point(20, 268);
            this.txtOldPass.Name = "txtOldPass";
            this.txtOldPass.Size = new System.Drawing.Size(300, 25);
            this.txtOldPass.TabIndex = 7;
            this.txtOldPass.UseSystemPasswordChar = true;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(20, 245);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(104, 19);
            this.label4.TabIndex = 6;
            this.label4.Text = "Password Lama";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(20, 215);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(103, 17);
            this.label3.TabIndex = 5;
            this.label3.Text = "Ganti Password";
            // 
            // btnSaveProfile
            // 
            this.btnSaveProfile.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(102)))), ((int)(((byte)(204)))));
            this.btnSaveProfile.FlatAppearance.BorderSize = 0;
            this.btnSaveProfile.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSaveProfile.ForeColor = System.Drawing.Color.White;
            this.btnSaveProfile.Location = new System.Drawing.Point(20, 155);
            this.btnSaveProfile.Name = "btnSaveProfile";
            this.btnSaveProfile.Size = new System.Drawing.Size(140, 35);
            this.btnSaveProfile.TabIndex = 4;
            this.btnSaveProfile.Text = "Simpan Profil";
            this.btnSaveProfile.UseVisualStyleBackColor = false;
            // 
            // txtUsername
            // 
            this.txtUsername.Location = new System.Drawing.Point(20, 108);
            this.txtUsername.Name = "txtUsername";
            this.txtUsername.ReadOnly = true;
            this.txtUsername.Size = new System.Drawing.Size(300, 25);
            this.txtUsername.TabIndex = 3;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(20, 85);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(71, 19);
            this.label2.TabIndex = 2;
            this.label2.Text = "Username";
            // 
            // txtName
            // 
            this.txtName.Location = new System.Drawing.Point(20, 43);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(300, 25);
            this.txtName.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(20, 20);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(101, 19);
            this.label1.TabIndex = 0;
            this.label1.Text = "Nama Lengkap";
            // 
            // tabMyActivity
            // 
            this.tabMyActivity.Controls.Add(this.dgvMyActivity);
            this.tabMyActivity.Location = new System.Drawing.Point(4, 26);
            this.tabMyActivity.Name = "tabMyActivity";
            this.tabMyActivity.Padding = new System.Windows.Forms.Padding(3);
            this.tabMyActivity.Size = new System.Drawing.Size(852, 530);
            this.tabMyActivity.TabIndex = 1;
            this.tabMyActivity.Text = "Aktivitas Saya";
            this.tabMyActivity.UseVisualStyleBackColor = true;
            // 
            // dgvMyActivity
            // 
            this.dgvMyActivity.AllowUserToAddRows = false;
            this.dgvMyActivity.AllowUserToDeleteRows = false;
            this.dgvMyActivity.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvMyActivity.BackgroundColor = System.Drawing.Color.White;
            this.dgvMyActivity.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(58)))), ((int)(((byte)(95)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 10F);
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvMyActivity.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvMyActivity.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMyActivity.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvMyActivity.EnableHeadersVisualStyles = false;
            this.dgvMyActivity.Location = new System.Drawing.Point(3, 3);
            this.dgvMyActivity.Name = "dgvMyActivity";
            this.dgvMyActivity.ReadOnly = true;
            this.dgvMyActivity.RowHeadersVisible = false;
            this.dgvMyActivity.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvMyActivity.Size = new System.Drawing.Size(846, 524);
            this.dgvMyActivity.TabIndex = 0;
            // 
            // tabUsers
            // 
            this.tabUsers.Controls.Add(this.dgvUsers);
            this.tabUsers.Controls.Add(this.btnUserReset);
            this.tabUsers.Controls.Add(this.btnUserClear);
            this.tabUsers.Controls.Add(this.btnUserDelete);
            this.tabUsers.Controls.Add(this.btnUserUpdate);
            this.tabUsers.Controls.Add(this.btnUserAdd);
            this.tabUsers.Controls.Add(this.cmbRole);
            this.tabUsers.Controls.Add(this.txtUserPass);
            this.tabUsers.Controls.Add(this.txtUserUsername);
            this.tabUsers.Controls.Add(this.txtUserFullName);
            this.tabUsers.Controls.Add(this.label10);
            this.tabUsers.Controls.Add(this.label9);
            this.tabUsers.Controls.Add(this.label8);
            this.tabUsers.Controls.Add(this.label7);
            this.tabUsers.Location = new System.Drawing.Point(4, 26);
            this.tabUsers.Name = "tabUsers";
            this.tabUsers.Size = new System.Drawing.Size(852, 530);
            this.tabUsers.TabIndex = 2;
            this.tabUsers.Text = "Pengguna";
            this.tabUsers.UseVisualStyleBackColor = true;
            // 
            // cmbRole
            // 
            this.cmbRole.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRole.FormattingEnabled = true;
            this.cmbRole.Items.AddRange(new object[] {
            "User",
            "Admin"});
            this.cmbRole.Location = new System.Drawing.Point(595, 33);
            this.cmbRole.Name = "cmbRole";
            this.cmbRole.Size = new System.Drawing.Size(120, 25);
            this.cmbRole.TabIndex = 7;
            // 
            // txtUserPass
            // 
            this.txtUserPass.Location = new System.Drawing.Point(415, 33);
            this.txtUserPass.Name = "txtUserPass";
            this.txtUserPass.Size = new System.Drawing.Size(160, 25);
            this.txtUserPass.TabIndex = 6;
            this.txtUserPass.UseSystemPasswordChar = true;
            // 
            // txtUserUsername
            // 
            this.txtUserUsername.Location = new System.Drawing.Point(235, 33);
            this.txtUserUsername.Name = "txtUserUsername";
            this.txtUserUsername.Size = new System.Drawing.Size(160, 25);
            this.txtUserUsername.TabIndex = 5;
            // 
            // txtUserFullName
            // 
            this.txtUserFullName.Location = new System.Drawing.Point(15, 33);
            this.txtUserFullName.Name = "txtUserFullName";
            this.txtUserFullName.Size = new System.Drawing.Size(200, 25);
            this.txtUserFullName.TabIndex = 4;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(595, 10);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(35, 19);
            this.label10.TabIndex = 3;
            this.label10.Text = "Role";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(415, 10);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(67, 19);
            this.label9.TabIndex = 2;
            this.label9.Text = "Password";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(235, 10);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(71, 19);
            this.label8.TabIndex = 1;
            this.label8.Text = "Username";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(15, 10);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(101, 19);
            this.label7.TabIndex = 0;
            this.label7.Text = "Nama Lengkap";
            // 
            // tabAllActivity
            // 
            this.tabAllActivity.Controls.Add(this.dgvAllActivity);
            this.tabAllActivity.Location = new System.Drawing.Point(4, 26);
            this.tabAllActivity.Name = "tabAllActivity";
            this.tabAllActivity.Size = new System.Drawing.Size(852, 530);
            this.tabAllActivity.TabIndex = 3;
            this.tabAllActivity.Text = "Aktivitas Semua User";
            this.tabAllActivity.UseVisualStyleBackColor = true;
            // 
            // dgvAllActivity
            // 
            this.dgvAllActivity.AllowUserToAddRows = false;
            this.dgvAllActivity.AllowUserToDeleteRows = false;
            this.dgvAllActivity.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvAllActivity.BackgroundColor = System.Drawing.Color.White;
            this.dgvAllActivity.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvAllActivity.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAllActivity.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvAllActivity.EnableHeadersVisualStyles = false;
            this.dgvAllActivity.Location = new System.Drawing.Point(0, 0);
            this.dgvAllActivity.Name = "dgvAllActivity";
            this.dgvAllActivity.ReadOnly = true;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(58)))), ((int)(((byte)(95)))));
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 10F);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvAllActivity.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.dgvAllActivity.RowHeadersVisible = false;
            this.dgvAllActivity.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvAllActivity.Size = new System.Drawing.Size(852, 530);
            this.dgvAllActivity.TabIndex = 0;
            // 
            // btnUserAdd
            // 
            this.btnUserAdd.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(39)))), ((int)(((byte)(174)))), ((int)(((byte)(96)))));
            this.btnUserAdd.FlatAppearance.BorderSize = 0;
            this.btnUserAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUserAdd.ForeColor = System.Drawing.Color.White;
            this.btnUserAdd.Location = new System.Drawing.Point(15, 80);
            this.btnUserAdd.Name = "btnUserAdd";
            this.btnUserAdd.Size = new System.Drawing.Size(100, 35);
            this.btnUserAdd.TabIndex = 8;
            this.btnUserAdd.Text = "Tambah";
            this.btnUserAdd.UseVisualStyleBackColor = false;
            // 
            // btnUserUpdate
            // 
            this.btnUserUpdate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(102)))), ((int)(((byte)(204)))));
            this.btnUserUpdate.FlatAppearance.BorderSize = 0;
            this.btnUserUpdate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUserUpdate.ForeColor = System.Drawing.Color.White;
            this.btnUserUpdate.Location = new System.Drawing.Point(125, 80);
            this.btnUserUpdate.Name = "btnUserUpdate";
            this.btnUserUpdate.Size = new System.Drawing.Size(100, 35);
            this.btnUserUpdate.TabIndex = 9;
            this.btnUserUpdate.Text = "Ubah";
            this.btnUserUpdate.UseVisualStyleBackColor = false;
            // 
            // btnUserDelete
            // 
            this.btnUserDelete.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(57)))), ((int)(((byte)(43)))));
            this.btnUserDelete.FlatAppearance.BorderSize = 0;
            this.btnUserDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUserDelete.ForeColor = System.Drawing.Color.White;
            this.btnUserDelete.Location = new System.Drawing.Point(235, 80);
            this.btnUserDelete.Name = "btnUserDelete";
            this.btnUserDelete.Size = new System.Drawing.Size(100, 35);
            this.btnUserDelete.TabIndex = 10;
            this.btnUserDelete.Text = "Hapus";
            this.btnUserDelete.UseVisualStyleBackColor = false;
            // 
            // btnUserClear
            // 
            this.btnUserClear.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(149)))), ((int)(((byte)(165)))), ((int)(((byte)(166)))));
            this.btnUserClear.FlatAppearance.BorderSize = 0;
            this.btnUserClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUserClear.ForeColor = System.Drawing.Color.White;
            this.btnUserClear.Location = new System.Drawing.Point(345, 80);
            this.btnUserClear.Name = "btnUserClear";
            this.btnUserClear.Size = new System.Drawing.Size(100, 35);
            this.btnUserClear.TabIndex = 11;
            this.btnUserClear.Text = "Bersihkan";
            this.btnUserClear.UseVisualStyleBackColor = false;
            // 
            // btnUserReset
            // 
            this.btnUserReset.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(156)))), ((int)(((byte)(18)))));
            this.btnUserReset.FlatAppearance.BorderSize = 0;
            this.btnUserReset.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUserReset.ForeColor = System.Drawing.Color.White;
            this.btnUserReset.Location = new System.Drawing.Point(455, 80);
            this.btnUserReset.Name = "btnUserReset";
            this.btnUserReset.Size = new System.Drawing.Size(100, 35);
            this.btnUserReset.TabIndex = 12;
            this.btnUserReset.Text = "Reset Pass";
            this.btnUserReset.UseVisualStyleBackColor = false;
            // 
            // dgvUsers
            // 
            this.dgvUsers.AllowUserToAddRows = false;
            this.dgvUsers.AllowUserToDeleteRows = false;
            this.dgvUsers.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvUsers.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvUsers.BackgroundColor = System.Drawing.Color.White;
            this.dgvUsers.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvUsers.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvUsers.EnableHeadersVisualStyles = false;
            this.dgvUsers.Location = new System.Drawing.Point(15, 130);
            this.dgvUsers.Name = "dgvUsers";
            this.dgvUsers.ReadOnly = true;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(58)))), ((int)(((byte)(95)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvUsers.RowHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvUsers.RowHeadersVisible = false;
            this.dgvUsers.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvUsers.Size = new System.Drawing.Size(820, 370);
            this.dgvUsers.TabIndex = 13;
            // 
            // ucSettings
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.tabMain);
            this.Controls.Add(this.lblTitle);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "ucSettings";
            this.Size = new System.Drawing.Size(900, 640);
            this.tabMain.ResumeLayout(false);
            this.tabProfile.ResumeLayout(false);
            this.tabProfile.PerformLayout();
            this.tabMyActivity.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvMyActivity)).EndInit();
            this.tabUsers.ResumeLayout(false);
            this.tabUsers.PerformLayout();
            this.tabAllActivity.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvAllActivity)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUsers)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.TabControl tabMain;
        private System.Windows.Forms.TabPage tabProfile;
        private System.Windows.Forms.TabPage tabMyActivity;
        private System.Windows.Forms.TabPage tabUsers;
        private System.Windows.Forms.TabPage tabAllActivity;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnSaveProfile;
        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Button btnChangePass;
        private System.Windows.Forms.TextBox txtConfirmPass;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtNewPass;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtOldPass;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DataGridView dgvMyActivity;
        private System.Windows.Forms.DataGridView dgvAllActivity;
        private System.Windows.Forms.ComboBox cmbRole;
        private System.Windows.Forms.TextBox txtUserPass;
        private System.Windows.Forms.TextBox txtUserUsername;
        private System.Windows.Forms.TextBox txtUserFullName;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Button btnUserReset;
        private System.Windows.Forms.Button btnUserClear;
        private System.Windows.Forms.Button btnUserDelete;
        private System.Windows.Forms.Button btnUserUpdate;
        private System.Windows.Forms.Button btnUserAdd;
        private System.Windows.Forms.DataGridView dgvUsers;
    }
}
