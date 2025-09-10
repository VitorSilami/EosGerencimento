namespace EosGerencimento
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.rbENTRADA = new System.Windows.Forms.RadioButton();
            this.rbSAIDA = new System.Windows.Forms.RadioButton();
            this.cbENTRADA = new System.Windows.Forms.ComboBox();
            this.lbProdutos = new System.Windows.Forms.Label();
            this.lbQuantidade = new System.Windows.Forms.Label();
            this.numQUANT = new System.Windows.Forms.NumericUpDown();
            this.lvPRODUTOS = new System.Windows.Forms.ListView();
            this.btSALVAR = new System.Windows.Forms.Button();
            this.btLIMPAR = new System.Windows.Forms.Button();
            this.labelValor = new System.Windows.Forms.Label();
            this.numVALOR = new System.Windows.Forms.NumericUpDown();
            this.rbRELATORIO = new System.Windows.Forms.RadioButton();
            this.btREMOVER = new System.Windows.Forms.Button();
            this.btSAIR = new System.Windows.Forms.Button();
            this.btADICIONAR = new System.Windows.Forms.Button();
            this.lvENTRADAS = new System.Windows.Forms.ListView();
            this.lvSAIDAS = new System.Windows.Forms.ListView();
            this.btATUALIZAR = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.numQUANT)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numVALOR)).BeginInit();
            this.SuspendLayout();
            // 
            // rbENTRADA
            // 
            this.rbENTRADA.Appearance = System.Windows.Forms.Appearance.Button;
            this.rbENTRADA.AutoSize = true;
            this.rbENTRADA.BackColor = System.Drawing.Color.PeachPuff;
            this.rbENTRADA.CheckAlign = System.Drawing.ContentAlignment.TopCenter;
            this.rbENTRADA.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rbENTRADA.Font = new System.Drawing.Font("Britannic Bold", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbENTRADA.ForeColor = System.Drawing.Color.SaddleBrown;
            this.rbENTRADA.Location = new System.Drawing.Point(31, 29);
            this.rbENTRADA.Name = "rbENTRADA";
            this.rbENTRADA.Size = new System.Drawing.Size(116, 38);
            this.rbENTRADA.TabIndex = 0;
            this.rbENTRADA.Text = "ENTRADA";
            this.rbENTRADA.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.rbENTRADA.UseVisualStyleBackColor = false;
            this.rbENTRADA.CheckedChanged += new System.EventHandler(this.radioButton1_CheckedChanged);
            // 
            // rbSAIDA
            // 
            this.rbSAIDA.Appearance = System.Windows.Forms.Appearance.Button;
            this.rbSAIDA.AutoSize = true;
            this.rbSAIDA.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rbSAIDA.Font = new System.Drawing.Font("Britannic Bold", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbSAIDA.ForeColor = System.Drawing.Color.SaddleBrown;
            this.rbSAIDA.Location = new System.Drawing.Point(161, 29);
            this.rbSAIDA.Name = "rbSAIDA";
            this.rbSAIDA.Size = new System.Drawing.Size(84, 38);
            this.rbSAIDA.TabIndex = 1;
            this.rbSAIDA.Text = "SAÍDA";
            this.rbSAIDA.UseVisualStyleBackColor = true;
            this.rbSAIDA.CheckedChanged += new System.EventHandler(this.rbSAIDA_CheckedChanged);
            // 
            // cbENTRADA
            // 
            this.cbENTRADA.BackColor = System.Drawing.Color.SeaShell;
            this.cbENTRADA.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbENTRADA.FormattingEnabled = true;
            this.cbENTRADA.Location = new System.Drawing.Point(220, 99);
            this.cbENTRADA.Name = "cbENTRADA";
            this.cbENTRADA.Size = new System.Drawing.Size(498, 28);
            this.cbENTRADA.TabIndex = 2;
            this.cbENTRADA.SelectedIndexChanged += new System.EventHandler(this.cbENTRADA_SelectedIndexChanged);
            // 
            // lbProdutos
            // 
            this.lbProdutos.AutoSize = true;
            this.lbProdutos.Font = new System.Drawing.Font("Arial Rounded MT Bold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbProdutos.Location = new System.Drawing.Point(27, 104);
            this.lbProdutos.Name = "lbProdutos";
            this.lbProdutos.Size = new System.Drawing.Size(163, 23);
            this.lbProdutos.TabIndex = 3;
            this.lbProdutos.Text = "PRODUTOS ☕ :";
            this.lbProdutos.Click += new System.EventHandler(this.lbProdutos_Click);
            // 
            // lbQuantidade
            // 
            this.lbQuantidade.AutoSize = true;
            this.lbQuantidade.Font = new System.Drawing.Font("Arial Rounded MT Bold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbQuantidade.Location = new System.Drawing.Point(27, 149);
            this.lbQuantidade.Name = "lbQuantidade";
            this.lbQuantidade.Size = new System.Drawing.Size(184, 23);
            this.lbQuantidade.TabIndex = 4;
            this.lbQuantidade.Text = "QUANTIDADE 🔢 :";
            this.lbQuantidade.Click += new System.EventHandler(this.label1_Click);
            // 
            // numQUANT
            // 
            this.numQUANT.BackColor = System.Drawing.Color.SeaShell;
            this.numQUANT.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.numQUANT.Location = new System.Drawing.Point(220, 145);
            this.numQUANT.Name = "numQUANT";
            this.numQUANT.Size = new System.Drawing.Size(498, 27);
            this.numQUANT.TabIndex = 5;
            this.numQUANT.ValueChanged += new System.EventHandler(this.numQUANT_ValueChanged);
            // 
            // lvPRODUTOS
            // 
            this.lvPRODUTOS.BackColor = System.Drawing.Color.SeaShell;
            this.lvPRODUTOS.HideSelection = false;
            this.lvPRODUTOS.Location = new System.Drawing.Point(31, 252);
            this.lvPRODUTOS.Name = "lvPRODUTOS";
            this.lvPRODUTOS.Size = new System.Drawing.Size(687, 286);
            this.lvPRODUTOS.TabIndex = 8;
            this.lvPRODUTOS.UseCompatibleStateImageBehavior = false;
            this.lvPRODUTOS.SelectedIndexChanged += new System.EventHandler(this.lvPRODUTOS_SelectedIndexChanged);
            // 
            // btSALVAR
            // 
            this.btSALVAR.BackColor = System.Drawing.Color.Bisque;
            this.btSALVAR.Font = new System.Drawing.Font("Arial Rounded MT Bold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btSALVAR.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btSALVAR.Location = new System.Drawing.Point(31, 583);
            this.btSALVAR.Name = "btSALVAR";
            this.btSALVAR.Size = new System.Drawing.Size(139, 32);
            this.btSALVAR.TabIndex = 9;
            this.btSALVAR.Text = "SALVAR";
            this.btSALVAR.UseVisualStyleBackColor = false;
            this.btSALVAR.Click += new System.EventHandler(this.btSALVAR_Click);
            // 
            // btLIMPAR
            // 
            this.btLIMPAR.BackColor = System.Drawing.Color.Bisque;
            this.btLIMPAR.Font = new System.Drawing.Font("Arial Rounded MT Bold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btLIMPAR.ForeColor = System.Drawing.Color.Firebrick;
            this.btLIMPAR.Location = new System.Drawing.Point(427, 583);
            this.btLIMPAR.Name = "btLIMPAR";
            this.btLIMPAR.Size = new System.Drawing.Size(139, 32);
            this.btLIMPAR.TabIndex = 10;
            this.btLIMPAR.Text = "LIMPAR";
            this.btLIMPAR.UseVisualStyleBackColor = false;
            this.btLIMPAR.Click += new System.EventHandler(this.btLIMPAR_Click);
            // 
            // labelValor
            // 
            this.labelValor.AutoSize = true;
            this.labelValor.Font = new System.Drawing.Font("Arial Rounded MT Bold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelValor.Location = new System.Drawing.Point(27, 195);
            this.labelValor.Name = "labelValor";
            this.labelValor.Size = new System.Drawing.Size(118, 23);
            this.labelValor.TabIndex = 11;
            this.labelValor.Text = "VALOR 💸 :";
            // 
            // numVALOR
            // 
            this.numVALOR.BackColor = System.Drawing.Color.SeaShell;
            this.numVALOR.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.numVALOR.Location = new System.Drawing.Point(220, 191);
            this.numVALOR.Name = "numVALOR";
            this.numVALOR.Size = new System.Drawing.Size(498, 27);
            this.numVALOR.TabIndex = 12;
            this.numVALOR.ValueChanged += new System.EventHandler(this.numVALOR_ValueChanged);
            // 
            // rbRELATORIO
            // 
            this.rbRELATORIO.Appearance = System.Windows.Forms.Appearance.Button;
            this.rbRELATORIO.AutoSize = true;
            this.rbRELATORIO.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rbRELATORIO.Font = new System.Drawing.Font("Britannic Bold", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbRELATORIO.ForeColor = System.Drawing.Color.SaddleBrown;
            this.rbRELATORIO.Location = new System.Drawing.Point(261, 30);
            this.rbRELATORIO.Name = "rbRELATORIO";
            this.rbRELATORIO.Size = new System.Drawing.Size(139, 38);
            this.rbRELATORIO.TabIndex = 13;
            this.rbRELATORIO.Text = "RELATÓRIO";
            this.rbRELATORIO.UseVisualStyleBackColor = true;
            this.rbRELATORIO.CheckedChanged += new System.EventHandler(this.rbRELATORIO_CheckedChanged);
            // 
            // btREMOVER
            // 
            this.btREMOVER.Font = new System.Drawing.Font("Arial Rounded MT Bold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btREMOVER.Location = new System.Drawing.Point(416, 26);
            this.btREMOVER.Name = "btREMOVER";
            this.btREMOVER.Size = new System.Drawing.Size(139, 42);
            this.btREMOVER.TabIndex = 14;
            this.btREMOVER.Text = "REMOVER";
            this.btREMOVER.UseVisualStyleBackColor = true;
            // 
            // btSAIR
            // 
            this.btSAIR.BackColor = System.Drawing.Color.Bisque;
            this.btSAIR.Font = new System.Drawing.Font("Arial Rounded MT Bold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btSAIR.ForeColor = System.Drawing.Color.Black;
            this.btSAIR.Location = new System.Drawing.Point(579, 583);
            this.btSAIR.Name = "btSAIR";
            this.btSAIR.Size = new System.Drawing.Size(139, 32);
            this.btSAIR.TabIndex = 15;
            this.btSAIR.Text = "SAIR";
            this.btSAIR.UseVisualStyleBackColor = false;
            this.btSAIR.Click += new System.EventHandler(this.btSAIR_Click);
            // 
            // btADICIONAR
            // 
            this.btADICIONAR.BackColor = System.Drawing.Color.MediumSpringGreen;
            this.btADICIONAR.Font = new System.Drawing.Font("Arial Rounded MT Bold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btADICIONAR.ForeColor = System.Drawing.Color.SeaShell;
            this.btADICIONAR.Location = new System.Drawing.Point(513, 23);
            this.btADICIONAR.Name = "btADICIONAR";
            this.btADICIONAR.Size = new System.Drawing.Size(205, 53);
            this.btADICIONAR.TabIndex = 17;
            this.btADICIONAR.Text = "ADICIONAR ✅";
            this.btADICIONAR.UseVisualStyleBackColor = false;
            this.btADICIONAR.Click += new System.EventHandler(this.btADICIONAR_Click);
            // 
            // lvENTRADAS
            // 
            this.lvENTRADAS.BackColor = System.Drawing.Color.SandyBrown;
            this.lvENTRADAS.ForeColor = System.Drawing.SystemColors.InfoText;
            this.lvENTRADAS.HideSelection = false;
            this.lvENTRADAS.Location = new System.Drawing.Point(31, 133);
            this.lvENTRADAS.Name = "lvENTRADAS";
            this.lvENTRADAS.Size = new System.Drawing.Size(687, 222);
            this.lvENTRADAS.TabIndex = 18;
            this.lvENTRADAS.UseCompatibleStateImageBehavior = false;
            this.lvENTRADAS.SelectedIndexChanged += new System.EventHandler(this.lvENTRADAS_SelectedIndexChanged);
            // 
            // lvSAIDAS
            // 
            this.lvSAIDAS.BackColor = System.Drawing.Color.SandyBrown;
            this.lvSAIDAS.HideSelection = false;
            this.lvSAIDAS.Location = new System.Drawing.Point(31, 376);
            this.lvSAIDAS.Name = "lvSAIDAS";
            this.lvSAIDAS.Size = new System.Drawing.Size(687, 201);
            this.lvSAIDAS.TabIndex = 19;
            this.lvSAIDAS.UseCompatibleStateImageBehavior = false;
            this.lvSAIDAS.SelectedIndexChanged += new System.EventHandler(this.lvSAIDAS_SelectedIndexChanged);
            // 
            // btATUALIZAR
            // 
            this.btATUALIZAR.Font = new System.Drawing.Font("Arial Rounded MT Bold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btATUALIZAR.Location = new System.Drawing.Point(192, 583);
            this.btATUALIZAR.Name = "btATUALIZAR";
            this.btATUALIZAR.Size = new System.Drawing.Size(130, 32);
            this.btATUALIZAR.TabIndex = 20;
            this.btATUALIZAR.Text = "ATUALIZAR";
            this.btATUALIZAR.UseVisualStyleBackColor = true;
            this.btATUALIZAR.Click += new System.EventHandler(this.btATUALIZAR_Click_1);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Bisque;
            this.ClientSize = new System.Drawing.Size(741, 647);
            this.Controls.Add(this.btATUALIZAR);
            this.Controls.Add(this.lvSAIDAS);
            this.Controls.Add(this.lvENTRADAS);
            this.Controls.Add(this.btADICIONAR);
            this.Controls.Add(this.btSAIR);
            this.Controls.Add(this.btREMOVER);
            this.Controls.Add(this.rbRELATORIO);
            this.Controls.Add(this.numVALOR);
            this.Controls.Add(this.labelValor);
            this.Controls.Add(this.btLIMPAR);
            this.Controls.Add(this.btSALVAR);
            this.Controls.Add(this.lvPRODUTOS);
            this.Controls.Add(this.numQUANT);
            this.Controls.Add(this.lbQuantidade);
            this.Controls.Add(this.lbProdutos);
            this.Controls.Add(this.cbENTRADA);
            this.Controls.Add(this.rbSAIDA);
            this.Controls.Add(this.rbENTRADA);
            this.Cursor = System.Windows.Forms.Cursors.Hand;
            this.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.Text = "☕EOS Cafés Especiais☕";
            this.TransparencyKey = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            ((System.ComponentModel.ISupportInitialize)(this.numQUANT)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numVALOR)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.RadioButton rbENTRADA;
        private System.Windows.Forms.RadioButton rbSAIDA;
        private System.Windows.Forms.ComboBox cbENTRADA;
        private System.Windows.Forms.Label lbProdutos;
        private System.Windows.Forms.Label lbQuantidade;
        private System.Windows.Forms.NumericUpDown numQUANT;
        private System.Windows.Forms.ListView lvPRODUTOS;
        private System.Windows.Forms.Button btSALVAR;
        private System.Windows.Forms.Button btLIMPAR;
        private System.Windows.Forms.Label labelValor;
        private System.Windows.Forms.NumericUpDown numVALOR;
        private System.Windows.Forms.RadioButton rbRELATORIO;
        private System.Windows.Forms.Button btREMOVER;
        private System.Windows.Forms.Button btSAIR;
        private System.Windows.Forms.Button btADICIONAR;
        private System.Windows.Forms.ListView lvENTRADAS;
        private System.Windows.Forms.ListView lvSAIDAS;
        private System.Windows.Forms.Button btATUALIZAR;
    }
}

