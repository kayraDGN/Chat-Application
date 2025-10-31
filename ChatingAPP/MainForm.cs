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
    public partial class MainForm : Form
    {
        private string user1 = "Kullanıcı1";
        private string user2 = "Kullanıcı2";
        private ChatForm chatForm1;
        private ChatForm chatForm2;

        public MainForm()
        {
            InitializeComponent();
            InitializeLauncher();
        }

        private void InitializeLauncher()
        {
            // İki kullanıcı adı girişi
            string userName1 = Microsoft.VisualBasic.Interaction.InputBox(
                "Birinci kullanıcı adını girin:", 
                "Kullanıcı 1", 
                "Kullanıcı1");
            
            if (!string.IsNullOrEmpty(userName1))
            {
                user1 = userName1;
            }

            string userName2 = Microsoft.VisualBasic.Interaction.InputBox(
                "İkinci kullanıcı adını girin:", 
                "Kullanıcı 2", 
                "Kullanıcı2");
            
            if (!string.IsNullOrEmpty(userName2))
            {
                user2 = userName2;
            }
            
            this.Text = $"Chat Launcher - {user1} & {user2}";
            lblTitle.Text = $"Chat Uygulaması\n{user1} ve {user2} için hazır!";
            btnOpenUser1.Text = $"{user1} için Chat Aç";
            btnOpenUser2.Text = $"{user2} için Chat Aç";
        }

        private void btnOpenUser1_Click(object sender, EventArgs e)
        {
            if (chatForm1 == null || chatForm1.IsDisposed)
            {
                chatForm1 = new ChatForm(user1);
                chatForm1.Show();
            }
            else
            {
                chatForm1.BringToFront();
            }
        }

        private void btnOpenUser2_Click(object sender, EventArgs e)
        {
            if (chatForm2 == null || chatForm2.IsDisposed)
            {
                chatForm2 = new ChatForm(user2);
                chatForm2.Show();
            }
            else
            {
                chatForm2.BringToFront();
            }
        }

        private void btnOpenBoth_Click(object sender, EventArgs e)
        {
            btnOpenUser1_Click(sender, e);
            btnOpenUser2_Click(sender, e);
        }

        private void btnClearAll_Click(object sender, EventArgs e)
        {
            ChatManager.ClearMessages();
        }
    }
}
