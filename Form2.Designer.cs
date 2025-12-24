namespace ThiTruongChungKhoan
{
    partial class Form2
    {
        private System.ComponentModel.IContainer components = null;
        private Button btnLoad;
        private Label lblTitle;
        private Label lblTime;
        private SplitContainer splitContainer1;
        private RichTextBox richTextBox1;
        private PictureBox pictureBox1;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            btnLoad = new Button();
            lblTitle = new Label();
            lblTime = new Label();
            splitContainer1 = new SplitContainer();
            richTextBox1 = new RichTextBox();
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // btnLoad
            // 
            btnLoad.Location = new Point(12, 12);
            btnLoad.Name = "btnLoad";
            btnLoad.Size = new Size(200, 35);
            btnLoad.TabIndex = 3;
            btnLoad.Text = "Tải bài viết mới nhất";
            btnLoad.Click += btnLoad_Click;
            // 
            // lblTitle
            // 
            lblTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblTitle.Location = new Point(12, 55);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(1060, 50);
            lblTitle.TabIndex = 2;
            // 
            // lblTime
            // 
            lblTime.ForeColor = Color.Gray;
            lblTime.Location = new Point(12, 105);
            lblTime.Name = "lblTime";
            lblTime.Size = new Size(1060, 20);
            lblTime.TabIndex = 1;
            // 
            // splitContainer1
            // 
            splitContainer1.Location = new Point(12, 130);
            splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            splitContainer1.Panel1.Controls.Add(richTextBox1);
            // 
            // splitContainer1.Panel2
            // 
            splitContainer1.Panel2.Controls.Add(pictureBox1);
            splitContainer1.Size = new Size(1060, 500);
            splitContainer1.SplitterDistance = 720;
            splitContainer1.TabIndex = 0;
            // 
            // richTextBox1
            // 
            richTextBox1.Dock = DockStyle.Fill;
            richTextBox1.Location = new Point(0, 0);
            richTextBox1.Name = "richTextBox1";
            richTextBox1.ReadOnly = true;
            richTextBox1.Size = new Size(720, 500);
            richTextBox1.TabIndex = 0;
            richTextBox1.Text = "";
            // 
            // pictureBox1
            // 
            pictureBox1.Dock = DockStyle.Fill;
            pictureBox1.Location = new Point(0, 0);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(336, 500);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // Form2
            // 
            BackColor = Color.White;
            ClientSize = new Size(1084, 650);
            Controls.Add(splitContainer1);
            Controls.Add(lblTime);
            Controls.Add(lblTitle);
            Controls.Add(btnLoad);
            Name = "Form2";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Bài viết mới nhất";
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }
    }
}