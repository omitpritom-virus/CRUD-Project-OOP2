namespace Assignment
{
    partial class Regipage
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
            Regiusername = new Label();
            RegiPass = new Label();
            ConfPass = new Label();
            RegiUserBox = new TextBox();
            ConfPassBox = new TextBox();
            RegiPassBox = new TextBox();
            RegiRegister = new Button();
            SuspendLayout();
            // 
            // Regiusername
            // 
            Regiusername.BackColor = SystemColors.Info;
            Regiusername.BorderStyle = BorderStyle.FixedSingle;
            Regiusername.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Regiusername.ForeColor = Color.Black;
            Regiusername.Location = new Point(95, 93);
            Regiusername.Name = "Regiusername";
            Regiusername.Size = new Size(138, 38);
            Regiusername.TabIndex = 0;
            Regiusername.Text = "User Name";
            // 
            // RegiPass
            // 
            RegiPass.BackColor = SystemColors.Info;
            RegiPass.BorderStyle = BorderStyle.FixedSingle;
            RegiPass.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            RegiPass.ForeColor = Color.Black;
            RegiPass.Location = new Point(95, 180);
            RegiPass.Name = "RegiPass";
            RegiPass.Size = new Size(120, 38);
            RegiPass.TabIndex = 1;
            RegiPass.Text = "Password";
            // 
            // ConfPass
            // 
            ConfPass.BackColor = SystemColors.Info;
            ConfPass.BorderStyle = BorderStyle.FixedSingle;
            ConfPass.Font = new Font("Segoe UI", 13.2000008F, FontStyle.Bold, GraphicsUnit.Point, 0);
            ConfPass.ForeColor = Color.Black;
            ConfPass.Location = new Point(95, 266);
            ConfPass.Name = "ConfPass";
            ConfPass.Size = new Size(210, 38);
            ConfPass.TabIndex = 5;
            ConfPass.Text = "Confirm Password";
            // 
            // RegiUserBox
            // 
            RegiUserBox.BackColor = SystemColors.Control;
            RegiUserBox.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            RegiUserBox.Location = new Point(388, 93);
            RegiUserBox.Multiline = true;
            RegiUserBox.Name = "RegiUserBox";
            RegiUserBox.Size = new Size(242, 34);
            RegiUserBox.TabIndex = 6;
            RegiUserBox.TextChanged += RegiUserBox_TextChanged;
            // 
            // ConfPassBox
            // 
            ConfPassBox.BackColor = SystemColors.Control;
            ConfPassBox.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ConfPassBox.Location = new Point(388, 266);
            ConfPassBox.Multiline = true;
            ConfPassBox.Name = "ConfPassBox";
            ConfPassBox.Size = new Size(242, 34);
            ConfPassBox.TabIndex = 7;
            // 
            // RegiPassBox
            // 
            RegiPassBox.BackColor = SystemColors.Control;
            RegiPassBox.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            RegiPassBox.Location = new Point(388, 180);
            RegiPassBox.Multiline = true;
            RegiPassBox.Name = "RegiPassBox";
            RegiPassBox.Size = new Size(242, 34);
            RegiPassBox.TabIndex = 8;
            // 
            // RegiRegister
            // 
            RegiRegister.BackColor = SystemColors.ActiveBorder;
            RegiRegister.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            RegiRegister.ForeColor = Color.Black;
            RegiRegister.Location = new Point(282, 353);
            RegiRegister.Name = "RegiRegister";
            RegiRegister.Size = new Size(172, 57);
            RegiRegister.TabIndex = 9;
            RegiRegister.Text = "Register";
            RegiRegister.UseVisualStyleBackColor = false;
            RegiRegister.Click += RegiRegister_Click;
            // 
            // Regipage
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSize = true;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(800, 450);
            Controls.Add(RegiRegister);
            Controls.Add(RegiPassBox);
            Controls.Add(ConfPassBox);
            Controls.Add(RegiUserBox);
            Controls.Add(ConfPass);
            Controls.Add(RegiPass);
            Controls.Add(Regiusername);
            Name = "Regipage";
            Text = "Registration Page";
            Load += Regipage_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label Regiusername;
        private Label RegiPass;
        private Label ConfPass;
        private TextBox RegiUserBox;
        private TextBox ConfPassBox;
        private TextBox RegiPassBox;
        private Button RegiRegister;
    }
}