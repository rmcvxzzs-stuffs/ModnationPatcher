namespace ModnationPatcher
{
    partial class Main
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            patch = new Button();
            label2 = new Label();
            rpcs3 = new TextBox();
            mnrserial = new TextBox();
            label3 = new Label();
            label4 = new Label();
            server = new TextBox();
            label5 = new Label();
            bombd = new TextBox();
            label6 = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 36F);
            label1.Location = new Point(117, 35);
            label1.Name = "label1";
            label1.Size = new Size(541, 81);
            label1.TabIndex = 0;
            label1.Text = "Modnation Patcher";
            label1.Click += label1_Click;
            // 
            // patch
            // 
            patch.Location = new Point(323, 463);
            patch.Name = "patch";
            patch.Size = new Size(127, 63);
            patch.TabIndex = 1;
            patch.Text = "Patch!";
            patch.UseVisualStyleBackColor = true;
            patch.Click += button1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(77, 529);
            label2.Name = "label2";
            label2.Size = new Size(648, 20);
            label2.TabIndex = 2;
            label2.Text = "NOTE: THIS WAS MADE SPECIFICALLY FOR RPCS3, AND MODNATION RACERS. Made by rmcvxzz.";
            // 
            // rpcs3
            // 
            rpcs3.Location = new Point(209, 164);
            rpcs3.Name = "rpcs3";
            rpcs3.Size = new Size(372, 27);
            rpcs3.TabIndex = 3;
            // 
            // mnrserial
            // 
            mnrserial.Location = new Point(209, 237);
            mnrserial.Name = "mnrserial";
            mnrserial.Size = new Size(372, 27);
            mnrserial.TabIndex = 4;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(281, 131);
            label3.Name = "label3";
            label3.Size = new Size(169, 20);
            label3.TabIndex = 5;
            label3.Text = "Path to RPCS3 dev_hdd0";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(292, 214);
            label4.Name = "label4";
            label4.Size = new Size(170, 20);
            label4.TabIndex = 6;
            label4.Text = "Modnation Racers Serial";
            // 
            // server
            // 
            server.Location = new Point(209, 322);
            server.Name = "server";
            server.Size = new Size(372, 27);
            server.TabIndex = 7;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(323, 289);
            label5.Name = "label5";
            label5.Size = new Size(80, 20);
            label5.TabIndex = 8;
            label5.Text = "Server URL";
            // 
            // bombd
            // 
            bombd.Location = new Point(209, 408);
            bombd.Name = "bombd";
            bombd.Size = new Size(372, 27);
            bombd.TabIndex = 9;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(315, 362);
            label6.Name = "label6";
            label6.Size = new Size(88, 20);
            label6.TabIndex = 10;
            label6.Text = "Bombd URL";
            // 
            // Main
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 550);
            Controls.Add(label6);
            Controls.Add(bombd);
            Controls.Add(label5);
            Controls.Add(server);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(mnrserial);
            Controls.Add(rpcs3);
            Controls.Add(label2);
            Controls.Add(patch);
            Controls.Add(label1);
            Name = "Main";
            Text = "Modnation Patcher";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button patch;
        private Label label2;
        private TextBox rpcs3;
        private TextBox mnrserial;
        private Label label3;
        private Label label4;
        private TextBox server;
        private Label label5;
        private TextBox bombd;
        private Label label6;
    }
}
