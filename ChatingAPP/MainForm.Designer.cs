namespace ChatingAPP
{
    partial class MainForm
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
            this.lblTitle = new System.Windows.Forms.Label();
            this.btnOpenUser1 = new System.Windows.Forms.Button();
            this.btnOpenUser2 = new System.Windows.Forms.Button();
            this.btnOpenBoth = new System.Windows.Forms.Button();
            this.btnClearAll = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(122)))), ((int)(((byte)(204)))));
            this.lblTitle.Location = new System.Drawing.Point(50, 50);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(400, 60);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Chat Uygulaması";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnOpenUser1
            // 
            this.btnOpenUser1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(122)))), ((int)(((byte)(204)))));
            this.btnOpenUser1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOpenUser1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnOpenUser1.ForeColor = System.Drawing.Color.White;
            this.btnOpenUser1.Location = new System.Drawing.Point(50, 150);
            this.btnOpenUser1.Name = "btnOpenUser1";
            this.btnOpenUser1.Size = new System.Drawing.Size(200, 50);
            this.btnOpenUser1.TabIndex = 1;
            this.btnOpenUser1.Text = "Kullanıcı1 için Chat Aç";
            this.btnOpenUser1.UseVisualStyleBackColor = false;
            this.btnOpenUser1.Click += new System.EventHandler(this.btnOpenUser1_Click);
            // 
            // btnOpenUser2
            // 
            this.btnOpenUser2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(167)))), ((int)(((byte)(69)))));
            this.btnOpenUser2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOpenUser2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnOpenUser2.ForeColor = System.Drawing.Color.White;
            this.btnOpenUser2.Location = new System.Drawing.Point(300, 150);
            this.btnOpenUser2.Name = "btnOpenUser2";
            this.btnOpenUser2.Size = new System.Drawing.Size(200, 50);
            this.btnOpenUser2.TabIndex = 2;
            this.btnOpenUser2.Text = "Kullanıcı2 için Chat Aç";
            this.btnOpenUser2.UseVisualStyleBackColor = false;
            this.btnOpenUser2.Click += new System.EventHandler(this.btnOpenUser2_Click);
            // 
            // btnOpenBoth
            // 
            this.btnOpenBoth.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(193)))), ((int)(((byte)(7)))));
            this.btnOpenBoth.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOpenBoth.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnOpenBoth.ForeColor = System.Drawing.Color.White;
            this.btnOpenBoth.Location = new System.Drawing.Point(175, 220);
            this.btnOpenBoth.Name = "btnOpenBoth";
            this.btnOpenBoth.Size = new System.Drawing.Size(200, 50);
            this.btnOpenBoth.TabIndex = 3;
            this.btnOpenBoth.Text = "Her İkisini de Aç";
            this.btnOpenBoth.UseVisualStyleBackColor = false;
            this.btnOpenBoth.Click += new System.EventHandler(this.btnOpenBoth_Click);
            // 
            // btnClearAll
            // 
            this.btnClearAll.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(53)))), ((int)(((byte)(69)))));
            this.btnClearAll.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClearAll.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnClearAll.ForeColor = System.Drawing.Color.White;
            this.btnClearAll.Location = new System.Drawing.Point(175, 290);
            this.btnClearAll.Name = "btnClearAll";
            this.btnClearAll.Size = new System.Drawing.Size(200, 40);
            this.btnClearAll.TabIndex = 4;
            this.btnClearAll.Text = "Tüm Mesajları Temizle";
            this.btnClearAll.UseVisualStyleBackColor = false;
            this.btnClearAll.Click += new System.EventHandler(this.btnClearAll_Click);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(550, 400);
            this.Controls.Add(this.btnClearAll);
            this.Controls.Add(this.btnOpenBoth);
            this.Controls.Add(this.btnOpenUser2);
            this.Controls.Add(this.btnOpenUser1);
            this.Controls.Add(this.lblTitle);
            this.MinimumSize = new System.Drawing.Size(550, 400);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Chat Launcher";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Button btnOpenUser1;
        private System.Windows.Forms.Button btnOpenUser2;
        private System.Windows.Forms.Button btnOpenBoth;
        private System.Windows.Forms.Button btnClearAll;
    }
}
