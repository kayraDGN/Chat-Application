using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ChatingAPP
{
    public partial class ChatForm : Form
    {
        private string userName;
        private bool isRegistered = false;

        public ChatForm(string userName)
        {
            this.userName = userName;
            InitializeComponent();
            InitializeChat();
        }

        private void InitializeChat()
        {
            this.Text = $"Chat - {userName}";
            lblUser.Text = $"Kullanıcı: {userName}";
            
            // ChatManager'a kaydol
            ChatManager.RegisterForm(this);
            isRegistered = true;
            
            // Mevcut mesajları yükle
            UpdateMessageDisplay();
        }

        private void btnSend_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtMessage.Text.Trim()))
            {
                Message newMessage = new Message
                {
                    Sender = userName,
                    Content = txtMessage.Text.Trim(),
                    Timestamp = DateTime.Now
                };

                ChatManager.AddMessage(newMessage);
                txtMessage.Clear();
                txtMessage.Focus();
            }
        }

        public void UpdateMessageDisplay()
        {
            if (InvokeRequired)
            {
                Invoke(new Action(UpdateMessageDisplay));
                return;
            }

            lstMessages.Items.Clear();
            List<Message> messages = ChatManager.GetMessages();
            
            foreach (Message msg in messages)
            {
                string displayText = $"[{msg.Timestamp:HH:mm}] {msg.Sender}: {msg.Content}";
                lstMessages.Items.Add(displayText);
            }
            
            // Son mesaja scroll
            if (lstMessages.Items.Count > 0)
            {
                lstMessages.SelectedIndex = lstMessages.Items.Count - 1;
                lstMessages.TopIndex = lstMessages.Items.Count - 1;
            }
        }

        private void txtMessage_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                btnSend_Click(sender, e);
                e.Handled = true;
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ChatManager.ClearMessages();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveDialog = new SaveFileDialog();
            saveDialog.Filter = "Metin Dosyaları (*.txt)|*.txt|Tüm Dosyalar (*.*)|*.*";
            saveDialog.Title = "Chat Geçmişini Kaydet";

            if (saveDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    using (System.IO.StreamWriter writer = new System.IO.StreamWriter(saveDialog.FileName))
                    {
                        List<Message> messages = ChatManager.GetMessages();
                        foreach (Message msg in messages)
                        {
                            writer.WriteLine($"[{msg.Timestamp:yyyy-MM-dd HH:mm:ss}] {msg.Sender}: {msg.Content}");
                        }
                    }
                    MessageBox.Show("Chat geçmişi başarıyla kaydedildi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Kaydetme hatası: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            if (isRegistered)
            {
                ChatManager.UnregisterForm(this);
            }
            base.OnFormClosed(e);
        }
    }
}
