namespace Assignment
{
    partial class HomePage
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
            components = new System.ComponentModel.Container();
            DataGridViewCellStyle dataGridViewCellStyle13 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle14 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle15 = new DataGridViewCellStyle();
            lblName = new Label();
            imageList1 = new ImageList(components);
            Num = new Label();
            Destination = new Label();
            Namebox = new TextBox();
            Numbox = new TextBox();
            Destibox = new TextBox();
            Create = new Button();
            Update = new Button();
            Delete = new Button();
            Search = new Button();
            Clear = new Button();
            dataGridView1 = new DataGridView();
            label1 = new Label();
            Searchbox = new TextBox();
            Idbox = new TextBox();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.BackColor = Color.Transparent;
            lblName.BorderStyle = BorderStyle.Fixed3D;
            lblName.Font = new Font("Segoe UI", 13.2000008F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblName.ForeColor = Color.Black;
            lblName.Location = new Point(46, 126);
            lblName.Name = "lblName";
            lblName.Size = new Size(79, 33);
            lblName.TabIndex = 0;
            lblName.Text = "Name";
            // 
            // imageList1
            // 
            imageList1.ColorDepth = ColorDepth.Depth32Bit;
            imageList1.ImageSize = new Size(16, 16);
            imageList1.TransparentColor = Color.Transparent;
            // 
            // Num
            // 
            Num.AutoSize = true;
            Num.BackColor = Color.Transparent;
            Num.BorderStyle = BorderStyle.Fixed3D;
            Num.Font = new Font("Segoe UI", 13.2000008F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Num.ForeColor = Color.Black;
            Num.Location = new Point(46, 199);
            Num.Name = "Num";
            Num.Size = new Size(178, 33);
            Num.TabIndex = 1;
            Num.Text = "Phone Number";
            // 
            // Destination
            // 
            Destination.AutoSize = true;
            Destination.BackColor = Color.Transparent;
            Destination.BorderStyle = BorderStyle.Fixed3D;
            Destination.Font = new Font("Segoe UI", 13.2000008F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Destination.ForeColor = Color.Black;
            Destination.Location = new Point(46, 277);
            Destination.Name = "Destination";
            Destination.Size = new Size(141, 33);
            Destination.TabIndex = 2;
            Destination.Text = "Destination";
            Destination.Click += Destination_Click;
            // 
            // Namebox
            // 
            Namebox.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Namebox.Location = new Point(247, 126);
            Namebox.Multiline = true;
            Namebox.Name = "Namebox";
            Namebox.Size = new Size(179, 34);
            Namebox.TabIndex = 3;
            Namebox.TextChanged += Namebox_TextChanged;
            // 
            // Numbox
            // 
            Numbox.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Numbox.Location = new Point(247, 200);
            Numbox.Multiline = true;
            Numbox.Name = "Numbox";
            Numbox.Size = new Size(179, 34);
            Numbox.TabIndex = 4;
            // 
            // Destibox
            // 
            Destibox.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Destibox.Location = new Point(247, 276);
            Destibox.Multiline = true;
            Destibox.Name = "Destibox";
            Destibox.Size = new Size(179, 34);
            Destibox.TabIndex = 5;
            // 
            // Create
            // 
            Create.BackColor = SystemColors.ActiveBorder;
            Create.Font = new Font("Segoe UI", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            Create.ForeColor = Color.Black;
            Create.Location = new Point(46, 435);
            Create.Name = "Create";
            Create.Size = new Size(94, 52);
            Create.TabIndex = 6;
            Create.Text = "Create";
            Create.UseVisualStyleBackColor = false;
            Create.Click += Create_Click;
            // 
            // Update
            // 
            Update.BackColor = SystemColors.ActiveBorder;
            Update.Font = new Font("Segoe UI", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            Update.ForeColor = Color.Black;
            Update.Location = new Point(163, 437);
            Update.Name = "Update";
            Update.Size = new Size(94, 52);
            Update.TabIndex = 7;
            Update.Text = "Update";
            Update.UseVisualStyleBackColor = false;
            Update.Click += Update_Click;
            // 
            // Delete
            // 
            Delete.BackColor = SystemColors.ActiveBorder;
            Delete.Font = new Font("Segoe UI", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            Delete.ForeColor = Color.Black;
            Delete.Location = new Point(283, 437);
            Delete.Name = "Delete";
            Delete.Size = new Size(84, 52);
            Delete.TabIndex = 8;
            Delete.Text = "Delete";
            Delete.UseVisualStyleBackColor = false;
            Delete.Click += Delete_Click;
            // 
            // Search
            // 
            Search.BackColor = SystemColors.ActiveBorder;
            Search.Font = new Font("Segoe UI", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            Search.ForeColor = Color.Black;
            Search.Location = new Point(663, 437);
            Search.Name = "Search";
            Search.Size = new Size(97, 52);
            Search.TabIndex = 9;
            Search.Text = "Search";
            Search.UseVisualStyleBackColor = false;
            Search.Click += Search_Click;
            // 
            // Clear
            // 
            Clear.BackColor = SystemColors.ActiveBorder;
            Clear.Font = new Font("Segoe UI", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            Clear.ForeColor = Color.Black;
            Clear.Location = new Point(392, 437);
            Clear.Name = "Clear";
            Clear.Size = new Size(93, 52);
            Clear.TabIndex = 10;
            Clear.Text = "Clear";
            Clear.UseVisualStyleBackColor = false;
            Clear.Click += Clear_Click;
            // 
            // dataGridView1
            // 
            dataGridViewCellStyle13.ForeColor = Color.Black;
            dataGridView1.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle13;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.BackgroundColor = SystemColors.ButtonHighlight;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle14.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle14.BackColor = Color.White;
            dataGridViewCellStyle14.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle14.ForeColor = SystemColors.ButtonHighlight;
            dataGridViewCellStyle14.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle14.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle14.WrapMode = DataGridViewTriState.False;
            dataGridView1.DefaultCellStyle = dataGridViewCellStyle14;
            dataGridView1.EnableHeadersVisualStyles = false;
            dataGridView1.Location = new Point(491, 12);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.RowHeadersWidth = 51;
            dataGridViewCellStyle15.ForeColor = Color.Black;
            dataGridView1.RowsDefaultCellStyle = dataGridViewCellStyle15;
            dataGridView1.Size = new Size(530, 394);
            dataGridView1.TabIndex = 11;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // label1
            // 
            label1.BackColor = Color.Transparent;
            label1.BorderStyle = BorderStyle.Fixed3D;
            label1.Font = new Font("Segoe UI", 13.2000008F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ActiveCaptionText;
            label1.Location = new Point(46, 51);
            label1.Name = "label1";
            label1.Size = new Size(79, 38);
            label1.TabIndex = 12;
            label1.Text = "Id";
            label1.Click += label1_Click;
            // 
            // Searchbox
            // 
            Searchbox.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Searchbox.Location = new Point(786, 444);
            Searchbox.Multiline = true;
            Searchbox.Name = "Searchbox";
            Searchbox.Size = new Size(179, 34);
            Searchbox.TabIndex = 13;
            // 
            // Idbox
            // 
            Idbox.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Idbox.Location = new Point(247, 51);
            Idbox.Multiline = true;
            Idbox.Name = "Idbox";
            Idbox.Size = new Size(179, 34);
            Idbox.TabIndex = 14;
            // 
            // HomePage
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.NavajoWhite;
            ClientSize = new Size(1033, 523);
            Controls.Add(Idbox);
            Controls.Add(Searchbox);
            Controls.Add(label1);
            Controls.Add(dataGridView1);
            Controls.Add(Clear);
            Controls.Add(Search);
            Controls.Add(Delete);
            Controls.Add(Update);
            Controls.Add(Create);
            Controls.Add(Destibox);
            Controls.Add(Numbox);
            Controls.Add(Namebox);
            Controls.Add(Destination);
            Controls.Add(Num);
            Controls.Add(lblName);
            ForeColor = SystemColors.ButtonHighlight;
            Name = "HomePage";
            Text = "Home Page";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblName;
        private ImageList imageList1;
        private Label Num;
        private Label Destination;
        private TextBox Namebox;
        private TextBox Numbox;
        private TextBox Destibox;
        private Button Create;
        private Button Update;
        private Button Delete;
        private Button Search;
        private Button Clear;
        private DataGridView dataGridView1;
        private Label label1;
        private TextBox Searchbox;
        private TextBox Idbox;
    }
}