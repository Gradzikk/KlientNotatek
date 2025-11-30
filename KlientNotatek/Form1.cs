using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Windows.Forms;
using System.Xml.Linq;
using static System.Net.WebRequestMethods;

namespace KlientNotatek
{
    public partial class Form1 : Form
    {
        private List<Notatka> notatki = new List<Notatka>();
        private List<Notatka> filteredNotes = new List<Notatka>();
        private string username;
        private string notesFile;
        private TcpClient client;
        private Szyfrowanie szyfr = new Szyfrowanie();

        public Form1()
        {
            InitializeComponent();
            ShowLoginForm();
        }

        private void ShowLoginForm()
        {
            Form loginForm = new Form();
            loginForm.Text = "Logowanie";
            loginForm.Size = new System.Drawing.Size(320, 220);
            loginForm.StartPosition = FormStartPosition.CenterScreen;
            loginForm.FormBorderStyle = FormBorderStyle.FixedDialog;
            loginForm.MaximizeBox = false;

            Label lblLogin = new Label { Text = "Login:", Location = new System.Drawing.Point(20, 20), AutoSize = true };
            TextBox txtLogin = new TextBox { Location = new System.Drawing.Point(20, 40), Width = 260 };

            Label lblPassword = new Label { Text = "Hasło:", Location = new System.Drawing.Point(20, 70), AutoSize = true };
            TextBox txtPassword = new TextBox { Location = new System.Drawing.Point(20, 90), Width = 260, UseSystemPasswordChar = true };

            Button btnLogin = new Button { Text = "Zaloguj", Location = new System.Drawing.Point(20, 130), Width = 260, Height = 40 };
            Label lblError = new Label { Location = new System.Drawing.Point(20, 175), Width = 260, ForeColor = System.Drawing.Color.Red, AutoSize = false, Height = 20 };

            btnLogin.Click += (s, e) =>
            {
                string desktopPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);

                if (txtLogin.Text == "user1" && txtPassword.Text == "pass1")
                {
                    username = "user1";
                    notesFile = Path.Combine(desktopPath, "user1_notes.xml");
                    loginForm.DialogResult = DialogResult.OK;
                    loginForm.Close();
                }
                else if (txtLogin.Text == "user2" && txtPassword.Text == "pass2")
                {
                    username = "user2";
                    notesFile = Path.Combine(desktopPath, "user2_notes.xml");
                    loginForm.DialogResult = DialogResult.OK;
                    loginForm.Close();
                }
                else
                {
                    lblError.Text = "Błąd! Użyj: user1/pass1 lub user2/pass2";
                }
            };

            loginForm.Controls.Add(lblLogin);
            loginForm.Controls.Add(txtLogin);
            loginForm.Controls.Add(lblPassword);
            loginForm.Controls.Add(txtPassword);
            loginForm.Controls.Add(btnLogin);
            loginForm.Controls.Add(lblError);

            if (loginForm.ShowDialog() == DialogResult.OK)
            {
                this.Text = $"Notatki - {username}";
                LoadNotes();
                ConnectToServer();
            }
            else
            {
                Application.Exit();
            }
        }

        private void LoadNotes()
        {
            if (System.IO.File.Exists(notesFile))
            {
                XDocument doc = XDocument.Load(notesFile);
                notatki.Clear();
                foreach (var elem in doc.Descendants("note"))
                {
                    string encryptedBody = elem.Element("body")?.Value ?? "";
                    string password = elem.Element("password_serwer")?.Value ?? "";
                    string decryptedBody = encryptedBody;

                    if (!string.IsNullOrEmpty(password) && !string.IsNullOrEmpty(encryptedBody))
                    {
                        try
                        {
                            decryptedBody = szyfr.Odszyfruj(encryptedBody, password);
                        }
                        catch
                        {
                            decryptedBody = "[BŁĄD ODSZYFROWANIA]";
                        }
                    }

                    notatki.Add(new Notatka
                    {
                        Id = Guid.Parse(elem.Attribute("id")?.Value ?? Guid.NewGuid().ToString()),
                        Title = elem.Element("title")?.Value ?? "",
                        Body = decryptedBody,
                        EncryptedBody = encryptedBody,
                        Created = elem.Element("created")?.Value ?? DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                        Tags = elem.Element("tags")?.Value ?? "",
                        PasswordSerwer = password
                    });
                }
            }
            RefreshList();
        }

        private void RefreshList()
        {
            lstNotes.Items.Clear();
            filteredNotes = new List<Notatka>(notatki);
            foreach (var n in filteredNotes)
                lstNotes.Items.Add(n.Title);
        }

        private void SearchNotes(string query)
        {
            lstNotes.Items.Clear();
            query = query.ToLower();
            filteredNotes = notatki.Where(n =>
                n.Title.ToLower().Contains(query) ||
                n.Tags.ToLower().Contains(query) ||
                n.Body.ToLower().Contains(query)
            ).ToList();
            foreach (var n in filteredNotes)
                lstNotes.Items.Add(n.Title);
        }

        private void DisplayNote()
        {
            if (lstNotes.SelectedIndex < 0) return;
            Notatka n = filteredNotes[lstNotes.SelectedIndex];
            txtTitle.Text = n.Title;
            txtDate.Text = n.Created;
            txtBody.Text = n.Body;
            txtTags.Text = n.Tags;
        }

        private void NewNote()
        {
            Form editForm = new Form();
            editForm.Text = "Nowa notatka";
            editForm.Size = new System.Drawing.Size(550, 480);
            editForm.StartPosition = FormStartPosition.CenterScreen;

            Label lblTitle = new Label { Text = "Tytuł:", Location = new System.Drawing.Point(10, 10), AutoSize = true };
            TextBox txtTitle = new TextBox { Location = new System.Drawing.Point(10, 30), Width = 520 };

            Label lblBody = new Label { Text = "Zawartość:", Location = new System.Drawing.Point(10, 60), AutoSize = true };
            TextBox txtBody = new TextBox { Location = new System.Drawing.Point(10, 80), Width = 520, Height = 200, Multiline = true, ScrollBars = ScrollBars.Vertical };

            Label lblTags = new Label { Text = "Tagi:", Location = new System.Drawing.Point(10, 290), AutoSize = true };
            TextBox txtTags = new TextBox { Location = new System.Drawing.Point(10, 310), Width = 520 };

            Label lblEncrypt = new Label { Text = "Hasło do szyfrowania:", Location = new System.Drawing.Point(10, 340), AutoSize = true };
            TextBox txtPassword = new TextBox { Location = new System.Drawing.Point(10, 360), Width = 520, UseSystemPasswordChar = true };

            Button btnOK = new Button { Text = "Zapisz", Location = new System.Drawing.Point(440, 410), Width = 90 };
            Button btnCancel = new Button { Text = "Anuluj", Location = new System.Drawing.Point(10, 410), Width = 90 };

            btnOK.Click += (s, e) =>
            {
                if (!string.IsNullOrEmpty(txtTitle.Text))
                {
                    string bodyToSave = txtBody.Text;
                    string password = txtPassword.Text;
                    string encryptedBody = txtBody.Text;

                    if (!string.IsNullOrEmpty(password))
                    {
                        encryptedBody = szyfr.Szyfruj(txtBody.Text, password);
                    }

                    notatki.Add(new Notatka
                    {
                        Id = Guid.NewGuid(),
                        Title = txtTitle.Text,
                        Body = bodyToSave,
                        EncryptedBody = encryptedBody,
                        Tags = txtTags.Text,
                        Created = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                        PasswordSerwer = password
                    });
                    SaveNotes();
                    RefreshList();
                    editForm.Close();
                }
            };
            btnCancel.Click += (s, e) => editForm.Close();

            editForm.Controls.Add(lblTitle);
            editForm.Controls.Add(txtTitle);
            editForm.Controls.Add(lblBody);
            editForm.Controls.Add(txtBody);
            editForm.Controls.Add(lblTags);
            editForm.Controls.Add(txtTags);
            editForm.Controls.Add(lblEncrypt);
            editForm.Controls.Add(txtPassword);
            editForm.Controls.Add(btnOK);
            editForm.Controls.Add(btnCancel);

            editForm.ShowDialog();
        }

        private void EditNote()
        {
            if (lstNotes.SelectedIndex < 0) return;
            Notatka n = filteredNotes[lstNotes.SelectedIndex];

            Form editForm = new Form();
            editForm.Text = "Edytuj notatkę";
            editForm.Size = new System.Drawing.Size(550, 480);
            editForm.StartPosition = FormStartPosition.CenterScreen;

            Label lblTitle = new Label { Text = "Tytuł:", Location = new System.Drawing.Point(10, 10), AutoSize = true };
            TextBox txtTitle = new TextBox { Location = new System.Drawing.Point(10, 30), Width = 520, Text = n.Title };

            Label lblBody = new Label { Text = "Zawartość:", Location = new System.Drawing.Point(10, 60), AutoSize = true };
            TextBox txtBody = new TextBox { Location = new System.Drawing.Point(10, 80), Width = 520, Height = 220, Multiline = true, ScrollBars = ScrollBars.Vertical, Text = n.Body };

            Label lblTags = new Label { Text = "Tagi:", Location = new System.Drawing.Point(10, 310), AutoSize = true };
            TextBox txtTags = new TextBox { Location = new System.Drawing.Point(10, 330), Width = 520, Text = n.Tags };

            Button btnOK = new Button { Text = "Zapisz", Location = new System.Drawing.Point(440, 410), Width = 90 };
            Button btnCancel = new Button { Text = "Anuluj", Location = new System.Drawing.Point(10, 410), Width = 90 };

            btnOK.Click += (s, e) =>
            {
                int idx = notatki.FindIndex(x => x.Id == n.Id);
                notatki[idx].Title = txtTitle.Text;
                notatki[idx].Body = txtBody.Text;

                if (!string.IsNullOrEmpty(n.PasswordSerwer))
                {
                    notatki[idx].EncryptedBody = szyfr.Szyfruj(txtBody.Text, n.PasswordSerwer);
                }
                else
                {
                    notatki[idx].EncryptedBody = txtBody.Text;
                }

                notatki[idx].Tags = txtTags.Text;
                SaveNotes();
                RefreshList();
                DisplayNote();
                editForm.Close();
            };
            btnCancel.Click += (s, e) => editForm.Close();

            editForm.Controls.Add(lblTitle);
            editForm.Controls.Add(txtTitle);
            editForm.Controls.Add(lblBody);
            editForm.Controls.Add(txtBody);
            editForm.Controls.Add(lblTags);
            editForm.Controls.Add(txtTags);
            editForm.Controls.Add(btnOK);
            editForm.Controls.Add(btnCancel);

            editForm.ShowDialog();
        }

        private void DeleteNote()
        {
            if (lstNotes.SelectedIndex < 0) return;
            if (MessageBox.Show("Usunąć notatkę?", "Potwierdzenie", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                Notatka n = filteredNotes[lstNotes.SelectedIndex];
                notatki.RemoveAll(x => x.Id == n.Id);
                SaveNotes();
                RefreshList();
            }
        }

        private void SaveNotes()
        {
            XDocument doc = new XDocument(new XElement("notes"));
            foreach (var n in notatki)
            {
                doc.Root.Add(new XElement("note",
                    new XAttribute("id", n.Id),
                    new XAttribute("version", 1),
                    new XElement("title", n.Title),
                    new XElement("created", n.Created),
                    new XElement("body", n.EncryptedBody),
                    new XElement("tags", n.Tags),
                    new XElement("password_serwer", n.PasswordSerwer)
                ));
            }
            doc.Save(notesFile);
        }

        private void ConnectToServer()
        {
            try
            {
                client = new TcpClient();
                client.Connect("127.0.0.1", 5000);
                byte[] request = Encoding.UTF8.GetBytes(("SYNC|{username}"));
                client.GetStream().Write(request, 0, request.Length);
            }
            catch { }
        }

        private void btnSearch_Click(object sender, EventArgs e) => SearchNotes(txtSearch.Text);
        private void btnClear_Click(object sender, EventArgs e) { txtSearch.Clear(); RefreshList(); }
        private void lstNotes_SelectedIndexChanged(object sender, EventArgs e) => DisplayNote();
        private void btnNew_Click(object sender, EventArgs e) => NewNote();
        private void btnEdit_Click(object sender, EventArgs e) => EditNote();
        private void btnDelete_Click(object sender, EventArgs e) => DeleteNote();
        private void btnSave_Click(object sender, EventArgs e) { SaveNotes(); MessageBox.Show("Zapisano!"); }

        public class Notatka
        {
            public Guid Id { get; set; }
            public string Title { get; set; }
            public string Body { get; set; }
            public string EncryptedBody { get; set; }
            public string Created { get; set; }
            public string Tags { get; set; }
            public string PasswordSerwer { get; set; } = "";
        }
    }

    public class Szyfrowanie
    {
        public string Szyfruj(string tekst, string haslo)
        {
            byte[] text = Encoding.UTF8.GetBytes(tekst);
            byte[] pass = Encoding.UTF8.GetBytes(haslo);
            byte[] enc = new byte[text.Length];
            for (int i = 0; i < text.Length; i++)
                enc[i] = (byte)(text[i] ^ pass[i % pass.Length]);
            return Convert.ToBase64String(enc);
        }

        public string Odszyfruj(string encrypted, string haslo)
        {
            byte[] enc = Convert.FromBase64String(encrypted);
            byte[] pass = Encoding.UTF8.GetBytes(haslo);
            byte[] dec = new byte[enc.Length];
            for (int i = 0; i < enc.Length; i++)
                dec[i] = (byte)(enc[i] ^ pass[i % pass.Length]);
            return Encoding.UTF8.GetString(dec);
        }
    }
}