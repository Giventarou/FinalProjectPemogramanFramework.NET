using MySql.Data.MySqlClient;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace DailyFinanceApp.Pages
{
    public partial class ucSettings : UserControl
    {
        private int _selectedUserId = 0;

        public ucSettings()
        {
            InitializeComponent();

            SetupActivityGrid(dgvMyActivity, false);
            SetupActivityGrid(dgvAllActivity, true);
            SetupUserGrid();

            txtName.Text = Session.Name;
            txtUsername.Text = Session.Username;
            cmbRole.SelectedIndex = 0;

            btnSaveProfile.Click += btnSaveProfile_Click;
            btnChangePass.Click += btnChangePass_Click;
            btnUserAdd.Click += btnUserAdd_Click;
            btnUserUpdate.Click += btnUserUpdate_Click;
            btnUserDelete.Click += btnUserDelete_Click;
            btnUserClear.Click += (s, e) => ClearUserForm();
            btnUserReset.Click += btnUserReset_Click;
            dgvUsers.SelectionChanged += dgvUsers_SelectionChanged;

            LoadMyActivity();

            // Tab Admin hanya untuk Admin
            if (Session.IsAdmin)
            {
                LoadUsers();
                LoadAllActivity();
            }
            else
            {
                tabMain.TabPages.Remove(tabUsers);
                tabMain.TabPages.Remove(tabAllActivity);
            }
        }

        // ---------- Util ----------

        private void Warn(string m)
        {
            MessageBox.Show(m, "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void Err(string m, Exception ex)
        {
            MessageBox.Show(m + ": " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void Info(string m)
        {
            MessageBox.Show(m, "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void LogActivity(MySqlConnection conn, int userId, string activity)
        {
            using (var cmd = new MySqlCommand(
                "INSERT INTO activity_logs (user_id, activity) VALUES (@u, @a)", conn))
            {
                cmd.Parameters.AddWithValue("@u", userId);
                cmd.Parameters.AddWithValue("@a", activity);
                cmd.ExecuteNonQuery();
            }
        }

        // ---------- Profil ----------

        private void btnSaveProfile_Click(object sender, EventArgs e)
        {
            string name = txtName.Text.Trim();
            if (name == "")
            {
                Warn("Nama tidak boleh kosong.");
                return;
            }

            try
            {
                using (var conn = Db.GetConnection())
                {
                    conn.Open();
                    using (var cmd = new MySqlCommand(
                        "UPDATE users SET name=@n WHERE id=@id", conn))
                    {
                        cmd.Parameters.AddWithValue("@n", name);
                        cmd.Parameters.AddWithValue("@id", Session.UserId);
                        cmd.ExecuteNonQuery();
                    }
                    LogActivity(conn, Session.UserId, "Ubah profil");
                }
            }
            catch (Exception ex) { Err("Gagal menyimpan profil", ex); return; }

            Session.Name = name;
            LoadMyActivity();
            if (Session.IsAdmin) { LoadUsers(); LoadAllActivity(); }
            Info("Profil berhasil disimpan. Nama di sidebar akan berubah setelah login ulang.");
        }

        private void btnChangePass_Click(object sender, EventArgs e)
        {
            if (txtOldPass.Text == "" || txtNewPass.Text == "" || txtConfirmPass.Text == "")
            {
                Warn("Semua kolom password wajib diisi.");
                return;
            }
            if (txtNewPass.Text.Length < 6)
            {
                Warn("Password baru minimal 6 karakter.");
                return;
            }
            if (txtNewPass.Text != txtConfirmPass.Text)
            {
                Warn("Konfirmasi password tidak sama.");
                return;
            }

            try
            {
                using (var conn = Db.GetConnection())
                {
                    conn.Open();

                    string stored;
                    using (var cmd = new MySqlCommand(
                        "SELECT password_hash FROM users WHERE id=@id", conn))
                    {
                        cmd.Parameters.AddWithValue("@id", Session.UserId);
                        stored = Convert.ToString(cmd.ExecuteScalar());
                    }

                    if (!PasswordHelper.Verify(txtOldPass.Text, stored))
                    {
                        Warn("Password lama salah.");
                        return;
                    }

                    using (var cmd = new MySqlCommand(
                        "UPDATE users SET password_hash=@p WHERE id=@id", conn))
                    {
                        cmd.Parameters.AddWithValue("@p", PasswordHelper.Hash(txtNewPass.Text));
                        cmd.Parameters.AddWithValue("@id", Session.UserId);
                        cmd.ExecuteNonQuery();
                    }
                    LogActivity(conn, Session.UserId, "Ubah password");
                }
            }
            catch (Exception ex) { Err("Gagal mengganti password", ex); return; }

            txtOldPass.Clear();
            txtNewPass.Clear();
            txtConfirmPass.Clear();
            LoadMyActivity();
            if (Session.IsAdmin) LoadAllActivity();
            Info("Password berhasil diganti.");
        }

        // ---------- Aktivitas ----------

        private void SetupActivityGrid(DataGridView g, bool withUser)
        {
            g.Columns.Clear();
            g.Columns.Add("Time", "Waktu");
            if (withUser) g.Columns.Add("User", "Pengguna");
            g.Columns.Add("Activity", "Aktivitas");
        }

        private void LoadMyActivity()
        {
            dgvMyActivity.Rows.Clear();
            try
            {
                using (var conn = Db.GetConnection())
                {
                    conn.Open();
                    using (var cmd = new MySqlCommand(
                        "SELECT logged_at, activity FROM activity_logs " +
                        "WHERE user_id=@u ORDER BY logged_at DESC, id DESC LIMIT 200", conn))
                    {
                        cmd.Parameters.AddWithValue("@u", Session.UserId);
                        using (var r = cmd.ExecuteReader())
                            while (r.Read())
                                dgvMyActivity.Rows.Add(
                                    Convert.ToDateTime(r["logged_at"]).ToString("dd/MM/yyyy HH:mm:ss"),
                                    r["activity"].ToString());
                    }
                }
            }
            catch (Exception ex) { Err("Gagal memuat aktivitas", ex); }
            dgvMyActivity.ClearSelection();
        }

        private void LoadAllActivity()
        {
            dgvAllActivity.Rows.Clear();
            try
            {
                using (var conn = Db.GetConnection())
                {
                    conn.Open();
                    using (var cmd = new MySqlCommand(
                        "SELECT a.logged_at, u.username, a.activity FROM activity_logs a " +
                        "JOIN users u ON u.id=a.user_id " +
                        "ORDER BY a.logged_at DESC, a.id DESC LIMIT 500", conn))
                    using (var r = cmd.ExecuteReader())
                        while (r.Read())
                            dgvAllActivity.Rows.Add(
                                Convert.ToDateTime(r["logged_at"]).ToString("dd/MM/yyyy HH:mm:ss"),
                                r["username"].ToString(),
                                r["activity"].ToString());
                }
            }
            catch (Exception ex) { Err("Gagal memuat aktivitas semua user", ex); }
            dgvAllActivity.ClearSelection();
        }

        // ---------- Kelola pengguna (Admin) ----------

        private void SetupUserGrid()
        {
            dgvUsers.Columns.Clear();
            dgvUsers.Columns.Add("Id", "Id");
            dgvUsers.Columns["Id"].Visible = false;
            dgvUsers.Columns.Add("Name", "Nama");
            dgvUsers.Columns.Add("Username", "Username");
            dgvUsers.Columns.Add("Role", "Role");
            dgvUsers.Columns.Add("Created", "Dibuat");
        }

        private void LoadUsers()
        {
            dgvUsers.Rows.Clear();
            try
            {
                using (var conn = Db.GetConnection())
                {
                    conn.Open();
                    using (var cmd = new MySqlCommand(
                        "SELECT id, name, username, role, created_at FROM users ORDER BY name", conn))
                    using (var r = cmd.ExecuteReader())
                        while (r.Read())
                            dgvUsers.Rows.Add(
                                r["id"], r["name"].ToString(), r["username"].ToString(),
                                r["role"].ToString(),
                                Convert.ToDateTime(r["created_at"]).ToString("dd/MM/yyyy"));
                }
            }
            catch (Exception ex) { Err("Gagal memuat pengguna", ex); }
            _selectedUserId = 0;
            dgvUsers.ClearSelection();
        }

        private void ClearUserForm()
        {
            _selectedUserId = 0;
            txtUserFullName.Clear();
            txtUserUsername.Clear();
            txtUserPass.Clear();
            cmbRole.SelectedIndex = 0;
            dgvUsers.ClearSelection();
            txtUserFullName.Focus();
        }

        private void dgvUsers_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvUsers.SelectedRows.Count == 0) return;
            var row = dgvUsers.SelectedRows[0];
            _selectedUserId = Convert.ToInt32(row.Cells["Id"].Value);
            txtUserFullName.Text = row.Cells["Name"].Value.ToString();
            txtUserUsername.Text = row.Cells["Username"].Value.ToString();
            cmbRole.SelectedItem = row.Cells["Role"].Value.ToString();
            txtUserPass.Clear();
        }

        private void btnUserAdd_Click(object sender, EventArgs e)
        {
            string name = txtUserFullName.Text.Trim();
            string username = txtUserUsername.Text.Trim();

            if (name == "" || username == "")
            {
                Warn("Nama dan username wajib diisi.");
                return;
            }
            if (txtUserPass.Text.Length < 6)
            {
                Warn("Password minimal 6 karakter.");
                return;
            }

            try
            {
                using (var conn = Db.GetConnection())
                {
                    conn.Open();
                    using (var cmd = new MySqlCommand(
                        "INSERT INTO users (name, username, password_hash, role) " +
                        "VALUES (@n, @u, @p, @r)", conn))
                    {
                        cmd.Parameters.AddWithValue("@n", name);
                        cmd.Parameters.AddWithValue("@u", username);
                        cmd.Parameters.AddWithValue("@p", PasswordHelper.Hash(txtUserPass.Text));
                        cmd.Parameters.AddWithValue("@r", cmbRole.Text);
                        cmd.ExecuteNonQuery();
                    }
                    LogActivity(conn, Session.UserId, "Admin menambah user " + username);
                }
            }
            catch (MySqlException ex)
            {
                if (ex.Number == 1062) Warn("Username sudah dipakai.");
                else Err("Gagal menambah user", ex);
                return;
            }

            LoadUsers(); LoadAllActivity(); LoadMyActivity(); ClearUserForm();
            Info("User berhasil ditambahkan.");
        }

        private void btnUserUpdate_Click(object sender, EventArgs e)
        {
            if (_selectedUserId == 0) { Warn("Pilih user di tabel yang ingin diubah."); return; }

            string name = txtUserFullName.Text.Trim();
            string username = txtUserUsername.Text.Trim();
            if (name == "" || username == "")
            {
                Warn("Nama dan username wajib diisi.");
                return;
            }

            // Admin tidak boleh menurunkan perannya sendiri
            if (_selectedUserId == Session.UserId && cmbRole.Text != "Admin")
            {
                Warn("Kamu tidak bisa menurunkan role akunmu sendiri.");
                return;
            }

            try
            {
                using (var conn = Db.GetConnection())
                {
                    conn.Open();
                    using (var cmd = new MySqlCommand(
                        "UPDATE users SET name=@n, username=@u, role=@r WHERE id=@id", conn))
                    {
                        cmd.Parameters.AddWithValue("@n", name);
                        cmd.Parameters.AddWithValue("@u", username);
                        cmd.Parameters.AddWithValue("@r", cmbRole.Text);
                        cmd.Parameters.AddWithValue("@id", _selectedUserId);
                        cmd.ExecuteNonQuery();
                    }
                    LogActivity(conn, Session.UserId, "Admin mengubah user " + username);
                }
            }
            catch (MySqlException ex)
            {
                if (ex.Number == 1062) Warn("Username sudah dipakai.");
                else Err("Gagal mengubah user", ex);
                return;
            }

            LoadUsers(); LoadAllActivity(); LoadMyActivity(); ClearUserForm();
            Info("User berhasil diubah.");
        }

        private void btnUserDelete_Click(object sender, EventArgs e)
        {
            if (_selectedUserId == 0) { Warn("Pilih user di tabel yang ingin dihapus."); return; }

            if (_selectedUserId == Session.UserId)
            {
                Warn("Kamu tidak bisa menghapus akunmu sendiri.");
                return;
            }

            var hasil = MessageBox.Show(
                "Menghapus user juga menghapus SEMUA datanya (dompet, transaksi, anggaran, tabungan). " +
                "Tindakan ini tidak bisa dibatalkan. Lanjutkan?",
                "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (hasil != DialogResult.Yes) return;

            try
            {
                using (var conn = Db.GetConnection())
                {
                    conn.Open();
                    using (var cmd = new MySqlCommand("DELETE FROM users WHERE id=@id", conn))
                    {
                        cmd.Parameters.AddWithValue("@id", _selectedUserId);
                        cmd.ExecuteNonQuery();
                    }
                    LogActivity(conn, Session.UserId, "Admin menghapus user " + txtUserUsername.Text);
                }
            }
            catch (Exception ex) { Err("Gagal menghapus user", ex); return; }

            LoadUsers(); LoadAllActivity(); LoadMyActivity(); ClearUserForm();
        }

        private void btnUserReset_Click(object sender, EventArgs e)
        {
            if (_selectedUserId == 0) { Warn("Pilih user di tabel yang ingin direset passwordnya."); return; }
            if (txtUserPass.Text.Length < 6)
            {
                Warn("Isi kolom Password dengan password baru (minimal 6 karakter).");
                return;
            }

            try
            {
                using (var conn = Db.GetConnection())
                {
                    conn.Open();
                    using (var cmd = new MySqlCommand(
                        "UPDATE users SET password_hash=@p WHERE id=@id", conn))
                    {
                        cmd.Parameters.AddWithValue("@p", PasswordHelper.Hash(txtUserPass.Text));
                        cmd.Parameters.AddWithValue("@id", _selectedUserId);
                        cmd.ExecuteNonQuery();
                    }
                    LogActivity(conn, Session.UserId, "Admin reset password user " + txtUserUsername.Text);
                }
            }
            catch (Exception ex) { Err("Gagal reset password", ex); return; }

            LoadAllActivity(); LoadMyActivity(); ClearUserForm();
            Info("Password user berhasil direset.");
        }
    }
}