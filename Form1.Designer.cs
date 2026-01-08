namespace QualquerCoisaAi
{
    partial class Form1
    {
        /// <summary>
        /// Variável de designer necessária.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpar os recursos que estão sendo usados.
        /// </summary>
        /// <param name="disposing">true se for necessário descartar os recursos gerenciados; caso contrário, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código gerado pelo Windows Form Designer

        /// <summary>
        /// Método necessário para suporte ao Designer - não modifique 
        /// o conteúdo deste método com o editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.paresEImparesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.regraDeFenoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.fatorialToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.btnclean = new System.Windows.Forms.Button();
            this.btnExecutar = new System.Windows.Forms.Button();
            this.btnSair = new System.Windows.Forms.Button();
            this.txtFT = new System.Windows.Forms.TextBox();
            this.txtCT = new System.Windows.Forms.TextBox();
            this.Resultado = new System.Windows.Forms.ListBox();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Segoe Script", 18F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.Window;
            this.label1.Location = new System.Drawing.Point(378, 24);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(249, 85);
            this.label1.TabIndex = 0;
            this.label1.Text = "Tabuada";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Segoe Script", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.SystemColors.Window;
            this.label2.Location = new System.Drawing.Point(50, 121);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(236, 47);
            this.label2.TabIndex = 1;
            this.label2.Text = "Início da Tabuada:";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label3
            // 
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.Font = new System.Drawing.Font("Segoe Script", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.SystemColors.Window;
            this.label3.Location = new System.Drawing.Point(50, 187);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(236, 47);
            this.label3.TabIndex = 2;
            this.label3.Text = "Final da Tabuada:";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // menuStrip1
            // 
            this.menuStrip1.BackColor = System.Drawing.Color.Transparent;
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.paresEImparesToolStripMenuItem,
            this.regraDeFenoToolStripMenuItem,
            this.fatorialToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(961, 28);
            this.menuStrip1.TabIndex = 5;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // paresEImparesToolStripMenuItem
            // 
            this.paresEImparesToolStripMenuItem.AutoSize = false;
            this.paresEImparesToolStripMenuItem.BackColor = System.Drawing.Color.WhiteSmoke;
            this.paresEImparesToolStripMenuItem.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.paresEImparesToolStripMenuItem.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.paresEImparesToolStripMenuItem.Name = "paresEImparesToolStripMenuItem";
            this.paresEImparesToolStripMenuItem.Size = new System.Drawing.Size(122, 24);
            this.paresEImparesToolStripMenuItem.Text = "Pares e Impares";
            this.paresEImparesToolStripMenuItem.Click += new System.EventHandler(this.paresEImparesToolStripMenuItem_Click);
            // 
            // regraDeFenoToolStripMenuItem
            // 
            this.regraDeFenoToolStripMenuItem.BackColor = System.Drawing.Color.WhiteSmoke;
            this.regraDeFenoToolStripMenuItem.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.regraDeFenoToolStripMenuItem.Name = "regraDeFenoToolStripMenuItem";
            this.regraDeFenoToolStripMenuItem.Size = new System.Drawing.Size(154, 24);
            this.regraDeFenoToolStripMenuItem.Text = "Série de Fibonacchi";
            this.regraDeFenoToolStripMenuItem.Click += new System.EventHandler(this.regraDeFenoToolStripMenuItem_Click);
            // 
            // fatorialToolStripMenuItem
            // 
            this.fatorialToolStripMenuItem.BackColor = System.Drawing.Color.WhiteSmoke;
            this.fatorialToolStripMenuItem.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.fatorialToolStripMenuItem.Name = "fatorialToolStripMenuItem";
            this.fatorialToolStripMenuItem.Size = new System.Drawing.Size(74, 24);
            this.fatorialToolStripMenuItem.Text = "Fatorial";
            this.fatorialToolStripMenuItem.Click += new System.EventHandler(this.fatorialToolStripMenuItem_Click);
            // 
            // btnclean
            // 
            this.btnclean.BackColor = System.Drawing.Color.Black;
            this.btnclean.BackgroundImage = global::QualquerCoisaAi.Properties.Resources.Captura_de_tela_2025_05_13_193236;
            this.btnclean.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnclean.Location = new System.Drawing.Point(524, 390);
            this.btnclean.Name = "btnclean";
            this.btnclean.Size = new System.Drawing.Size(194, 117);
            this.btnclean.TabIndex = 8;
            this.btnclean.UseVisualStyleBackColor = false;
            this.btnclean.Click += new System.EventHandler(this.btnclean_Click);
            // 
            // btnExecutar
            // 
            this.btnExecutar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btnExecutar.BackgroundImage = global::QualquerCoisaAi.Properties.Resources.Captura_de_tela_2025_05_13_193855;
            this.btnExecutar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnExecutar.Location = new System.Drawing.Point(324, 435);
            this.btnExecutar.Name = "btnExecutar";
            this.btnExecutar.Size = new System.Drawing.Size(194, 72);
            this.btnExecutar.TabIndex = 9;
            this.btnExecutar.UseVisualStyleBackColor = false;
            this.btnExecutar.Click += new System.EventHandler(this.btnExecutar_Click);
            // 
            // btnSair
            // 
            this.btnSair.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btnSair.BackgroundImage = global::QualquerCoisaAi.Properties.Resources.ChatGPT_Image_13_de_mai__de_2025__19_49_31;
            this.btnSair.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnSair.Location = new System.Drawing.Point(724, 312);
            this.btnSair.Name = "btnSair";
            this.btnSair.Size = new System.Drawing.Size(194, 195);
            this.btnSair.TabIndex = 10;
            this.btnSair.UseVisualStyleBackColor = false;
            this.btnSair.Click += new System.EventHandler(this.btnSair_Click);
            // 
            // txtFT
            // 
            this.txtFT.BackColor = System.Drawing.SystemColors.InactiveBorder;
            this.txtFT.Font = new System.Drawing.Font("Segoe Script", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtFT.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.txtFT.Location = new System.Drawing.Point(278, 187);
            this.txtFT.Multiline = true;
            this.txtFT.Name = "txtFT";
            this.txtFT.Size = new System.Drawing.Size(77, 36);
            this.txtFT.TabIndex = 11;
            this.txtFT.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txtCT
            // 
            this.txtCT.BackColor = System.Drawing.SystemColors.InactiveBorder;
            this.txtCT.Font = new System.Drawing.Font("Segoe Script", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCT.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.txtCT.Location = new System.Drawing.Point(278, 130);
            this.txtCT.Multiline = true;
            this.txtCT.Name = "txtCT";
            this.txtCT.Size = new System.Drawing.Size(77, 36);
            this.txtCT.TabIndex = 12;
            this.txtCT.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // Resultado
            // 
            this.Resultado.Font = new System.Drawing.Font("Segoe Script", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Resultado.FormattingEnabled = true;
            this.Resultado.ItemHeight = 30;
            this.Resultado.Location = new System.Drawing.Point(56, 256);
            this.Resultado.Name = "Resultado";
            this.Resultado.Size = new System.Drawing.Size(224, 244);
            this.Resultado.TabIndex = 14;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::QualquerCoisaAi.Properties.Resources.Design_sem_nome__1_;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.ClientSize = new System.Drawing.Size(961, 541);
            this.Controls.Add(this.Resultado);
            this.Controls.Add(this.txtCT);
            this.Controls.Add(this.txtFT);
            this.Controls.Add(this.btnSair);
            this.Controls.Add(this.btnExecutar);
            this.Controls.Add(this.btnclean);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.menuStrip1);
            this.DoubleBuffered = true;
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem paresEImparesToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem regraDeFenoToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem fatorialToolStripMenuItem;
        private System.Windows.Forms.Button btnclean;
        private System.Windows.Forms.Button btnExecutar;
        private System.Windows.Forms.Button btnSair;
        private System.Windows.Forms.TextBox txtFT;
        private System.Windows.Forms.TextBox txtCT;
        private System.Windows.Forms.ListBox Resultado;
    }
}

