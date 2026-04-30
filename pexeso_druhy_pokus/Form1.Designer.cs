namespace pexeso_druhy_pokus
{
    partial class PEXESO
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
            LVysledek = new Label();
            LPocetTahu = new Label();
            LPravidla = new Label();
            BStart = new Button();
            BExit = new Button();
            BDalsiHra = new Button();
            LPravidlaText = new Label();
            SuspendLayout();
            // 
            // LVysledek
            // 
            LVysledek.AutoSize = true;
            LVysledek.Font = new Font("Lucida Fax", 36F, FontStyle.Regular, GraphicsUnit.Point, 0);
            LVysledek.Location = new Point(222, 130);
            LVysledek.Name = "LVysledek";
            LVysledek.Size = new Size(380, 81);
            LVysledek.TabIndex = 0;
            LVysledek.Text = "Gratuluji!";
            // 
            // LPocetTahu
            // 
            LPocetTahu.AutoSize = true;
            LPocetTahu.Font = new Font("Lucida Fax", 16F);
            LPocetTahu.Location = new Point(336, 34);
            LPocetTahu.Name = "LPocetTahu";
            LPocetTahu.Size = new Size(137, 37);
            LPocetTahu.TabIndex = 1;
            LPocetTahu.Text = "123456";
            // 
            // LPravidla
            // 
            LPravidla.AutoSize = true;
            LPravidla.Font = new Font("Lucida Fax", 16F);
            LPravidla.Location = new Point(211, 176);
            LPravidla.Name = "LPravidla";
            LPravidla.Size = new Size(410, 74);
            LPravidla.TabIndex = 2;
            LPravidla.Text = "Pojďte si zahrát PEXESO!\r\n\r\n";
            LPravidla.Click += LPravidla_Click;
            // 
            // BStart
            // 
            BStart.AutoSize = true;
            BStart.BackColor = Color.IndianRed;
            BStart.Font = new Font("Lucida Fax", 14F, FontStyle.Bold);
            BStart.Location = new Point(351, 283);
            BStart.Name = "BStart";
            BStart.Size = new Size(122, 42);
            BStart.TabIndex = 3;
            BStart.Text = "START";
            BStart.UseVisualStyleBackColor = false;
            BStart.Click += START_Click;
            // 
            // BExit
            // 
            BExit.AutoSize = true;
            BExit.BackColor = Color.IndianRed;
            BExit.Font = new Font("Lucida Fax", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            BExit.Location = new Point(717, 12);
            BExit.Name = "BExit";
            BExit.Size = new Size(71, 37);
            BExit.TabIndex = 4;
            BExit.Text = "EXIT";
            BExit.UseVisualStyleBackColor = false;
            BExit.Click += BExit_Click;
            // 
            // BDalsiHra
            // 
            BDalsiHra.AutoSize = true;
            BDalsiHra.BackColor = Color.IndianRed;
            BDalsiHra.Font = new Font("Lucida Fax", 14F, FontStyle.Bold);
            BDalsiHra.Location = new Point(316, 283);
            BDalsiHra.Name = "BDalsiHra";
            BDalsiHra.Size = new Size(193, 42);
            BDalsiHra.TabIndex = 5;
            BDalsiHra.Text = "DALSI HRA";
            BDalsiHra.UseVisualStyleBackColor = false;
            BDalsiHra.Click += START_Click;
            // 
            // LPravidlaText
            // 
            LPravidlaText.AutoSize = true;
            LPravidlaText.Font = new Font("Palatino Linotype", 10F, FontStyle.Regular, GraphicsUnit.Point, 238);
            LPravidlaText.Location = new Point(210, 223);
            LPravidlaText.Name = "LPravidlaText";
            LPravidlaText.Size = new Size(411, 27);
            LPravidlaText.TabIndex = 6;
            LPravidlaText.Text = "otáčejte postupně kartičky a hledejte dvojice";
            // 
            // PEXESO
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(803, 518);
            Controls.Add(LPravidlaText);
            Controls.Add(BDalsiHra);
            Controls.Add(BExit);
            Controls.Add(BStart);
            Controls.Add(LPravidla);
            Controls.Add(LPocetTahu);
            Controls.Add(LVysledek);
            Name = "PEXESO";
            Text = "Form1";
            Load += PEXESO_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label LVysledek;
        private Label LPocetTahu;
        private Label LPravidla;
        private Button BStart;
        private Button BExit;
        private Button BDalsiHra;
        private Label LPravidlaText;
    }
}
