namespace Library_Application
{
    partial class frmBorrows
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
            this.buttonMANAGE = new System.Windows.Forms.Button();
            this.dateTimePickerDUE = new System.Windows.Forms.DateTimePicker();
            this.labelBOOKSLIST = new System.Windows.Forms.Label();
            this.textBoxSEARCHBOOKS = new System.Windows.Forms.TextBox();
            this.dataGridViewBOOKS = new System.Windows.Forms.DataGridView();
            this.labelMEMBERSLIST = new System.Windows.Forms.Label();
            this.labelBOOK = new System.Windows.Forms.Label();
            this.labelMEMBER = new System.Windows.Forms.Label();
            this.labelTITLE = new System.Windows.Forms.Label();
            this.labelBORROWDATE = new System.Windows.Forms.Label();
            this.labelDUEDATE = new System.Windows.Forms.Label();
            this.labelNAME = new System.Windows.Forms.Label();
            this.textBoxMEMBER = new System.Windows.Forms.TextBox();
            this.textBoxBOOK = new System.Windows.Forms.TextBox();
            this.textBoxNAME = new System.Windows.Forms.TextBox();
            this.textBoxTITLE = new System.Windows.Forms.TextBox();
            this.textBoxSEARCHMEMBERS = new System.Windows.Forms.TextBox();
            this.dataGridViewMEMBERS = new System.Windows.Forms.DataGridView();
            this.buttonLOGBORROW = new System.Windows.Forms.Button();
            this.dateTimePickerBORROW = new System.Windows.Forms.DateTimePicker();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewBOOKS)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewMEMBERS)).BeginInit();
            this.SuspendLayout();
            // 
            // buttonMANAGE
            // 
            this.buttonMANAGE.Location = new System.Drawing.Point(620, 210);
            this.buttonMANAGE.Name = "buttonMANAGE";
            this.buttonMANAGE.Size = new System.Drawing.Size(94, 28);
            this.buttonMANAGE.TabIndex = 0;
            this.buttonMANAGE.Text = "Manage";
            this.buttonMANAGE.UseVisualStyleBackColor = true;
            this.buttonMANAGE.Click += new System.EventHandler(this.buttonMANAGE_Click);
            // 
            // dateTimePickerDUE
            // 
            this.dateTimePickerDUE.Location = new System.Drawing.Point(456, 464);
            this.dateTimePickerDUE.Name = "dateTimePickerDUE";
            this.dateTimePickerDUE.Size = new System.Drawing.Size(258, 22);
            this.dateTimePickerDUE.TabIndex = 1;
            // 
            // labelBOOKSLIST
            // 
            this.labelBOOKSLIST.AutoSize = true;
            this.labelBOOKSLIST.Location = new System.Drawing.Point(24, 28);
            this.labelBOOKSLIST.Name = "labelBOOKSLIST";
            this.labelBOOKSLIST.Size = new System.Drawing.Size(69, 16);
            this.labelBOOKSLIST.TabIndex = 2;
            this.labelBOOKSLIST.Text = "Books List";
            // 
            // textBoxSEARCHBOOKS
            // 
            this.textBoxSEARCHBOOKS.Location = new System.Drawing.Point(99, 22);
            this.textBoxSEARCHBOOKS.Name = "textBoxSEARCHBOOKS";
            this.textBoxSEARCHBOOKS.Size = new System.Drawing.Size(423, 22);
            this.textBoxSEARCHBOOKS.TabIndex = 3;
            this.textBoxSEARCHBOOKS.TextChanged += new System.EventHandler(this.textBoxSEARCHBOOKS_TextChanged);
            this.textBoxSEARCHBOOKS.Enter += new System.EventHandler(this.textBoxSEARCHBOOKS_Enter);
            this.textBoxSEARCHBOOKS.Leave += new System.EventHandler(this.textBoxSEARCHBOOKS_Leave);
            // 
            // dataGridViewBOOKS
            // 
            this.dataGridViewBOOKS.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridViewBOOKS.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewBOOKS.Location = new System.Drawing.Point(27, 50);
            this.dataGridViewBOOKS.Name = "dataGridViewBOOKS";
            this.dataGridViewBOOKS.RowHeadersWidth = 51;
            this.dataGridViewBOOKS.RowTemplate.Height = 24;
            this.dataGridViewBOOKS.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridViewBOOKS.Size = new System.Drawing.Size(717, 150);
            this.dataGridViewBOOKS.TabIndex = 4;
            this.dataGridViewBOOKS.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridViewBOOKS_CellClick);
            // 
            // labelMEMBERSLIST
            // 
            this.labelMEMBERSLIST.AutoSize = true;
            this.labelMEMBERSLIST.Location = new System.Drawing.Point(24, 219);
            this.labelMEMBERSLIST.Name = "labelMEMBERSLIST";
            this.labelMEMBERSLIST.Size = new System.Drawing.Size(87, 16);
            this.labelMEMBERSLIST.TabIndex = 5;
            this.labelMEMBERSLIST.Text = "Members List";
            // 
            // labelBOOK
            // 
            this.labelBOOK.AutoSize = true;
            this.labelBOOK.Location = new System.Drawing.Point(24, 399);
            this.labelBOOK.Name = "labelBOOK";
            this.labelBOOK.Size = new System.Drawing.Size(39, 16);
            this.labelBOOK.TabIndex = 6;
            this.labelBOOK.Text = "Book";
            // 
            // labelMEMBER
            // 
            this.labelMEMBER.AutoSize = true;
            this.labelMEMBER.Location = new System.Drawing.Point(24, 447);
            this.labelMEMBER.Name = "labelMEMBER";
            this.labelMEMBER.Size = new System.Drawing.Size(57, 16);
            this.labelMEMBER.TabIndex = 7;
            this.labelMEMBER.Text = "Member";
            // 
            // labelTITLE
            // 
            this.labelTITLE.AutoSize = true;
            this.labelTITLE.Location = new System.Drawing.Point(162, 399);
            this.labelTITLE.Name = "labelTITLE";
            this.labelTITLE.Size = new System.Drawing.Size(33, 16);
            this.labelTITLE.TabIndex = 8;
            this.labelTITLE.Text = "Title";
            // 
            // labelBORROWDATE
            // 
            this.labelBORROWDATE.AutoSize = true;
            this.labelBORROWDATE.Location = new System.Drawing.Point(453, 399);
            this.labelBORROWDATE.Name = "labelBORROWDATE";
            this.labelBORROWDATE.Size = new System.Drawing.Size(81, 16);
            this.labelBORROWDATE.TabIndex = 9;
            this.labelBORROWDATE.Text = "Borrow Date";
            // 
            // labelDUEDATE
            // 
            this.labelDUEDATE.AutoSize = true;
            this.labelDUEDATE.Location = new System.Drawing.Point(453, 443);
            this.labelDUEDATE.Name = "labelDUEDATE";
            this.labelDUEDATE.Size = new System.Drawing.Size(67, 16);
            this.labelDUEDATE.TabIndex = 10;
            this.labelDUEDATE.Text = "Due Date ";
            // 
            // labelNAME
            // 
            this.labelNAME.AutoSize = true;
            this.labelNAME.Location = new System.Drawing.Point(162, 443);
            this.labelNAME.Name = "labelNAME";
            this.labelNAME.Size = new System.Drawing.Size(44, 16);
            this.labelNAME.TabIndex = 11;
            this.labelNAME.Text = "Name";
            // 
            // textBoxMEMBER
            // 
            this.textBoxMEMBER.Location = new System.Drawing.Point(27, 466);
            this.textBoxMEMBER.Name = "textBoxMEMBER";
            this.textBoxMEMBER.ReadOnly = true;
            this.textBoxMEMBER.Size = new System.Drawing.Size(100, 22);
            this.textBoxMEMBER.TabIndex = 12;
            // 
            // textBoxBOOK
            // 
            this.textBoxBOOK.Location = new System.Drawing.Point(27, 418);
            this.textBoxBOOK.Name = "textBoxBOOK";
            this.textBoxBOOK.ReadOnly = true;
            this.textBoxBOOK.Size = new System.Drawing.Size(100, 22);
            this.textBoxBOOK.TabIndex = 13;
            // 
            // textBoxNAME
            // 
            this.textBoxNAME.Location = new System.Drawing.Point(165, 464);
            this.textBoxNAME.Name = "textBoxNAME";
            this.textBoxNAME.ReadOnly = true;
            this.textBoxNAME.Size = new System.Drawing.Size(204, 22);
            this.textBoxNAME.TabIndex = 14;
            // 
            // textBoxTITLE
            // 
            this.textBoxTITLE.Location = new System.Drawing.Point(165, 418);
            this.textBoxTITLE.Name = "textBoxTITLE";
            this.textBoxTITLE.ReadOnly = true;
            this.textBoxTITLE.Size = new System.Drawing.Size(204, 22);
            this.textBoxTITLE.TabIndex = 15;
            // 
            // textBoxSEARCHMEMBERS
            // 
            this.textBoxSEARCHMEMBERS.Location = new System.Drawing.Point(117, 213);
            this.textBoxSEARCHMEMBERS.Name = "textBoxSEARCHMEMBERS";
            this.textBoxSEARCHMEMBERS.Size = new System.Drawing.Size(423, 22);
            this.textBoxSEARCHMEMBERS.TabIndex = 16;
            this.textBoxSEARCHMEMBERS.TextChanged += new System.EventHandler(this.textBoxSEARCHMEMBERS_TextChanged);
            this.textBoxSEARCHMEMBERS.Enter += new System.EventHandler(this.textBoxSEARCHMEMBERS_Enter);
            this.textBoxSEARCHMEMBERS.Leave += new System.EventHandler(this.textBoxSEARCHMEMBERS_Leave);
            // 
            // dataGridViewMEMBERS
            // 
            this.dataGridViewMEMBERS.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridViewMEMBERS.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewMEMBERS.Location = new System.Drawing.Point(27, 241);
            this.dataGridViewMEMBERS.Name = "dataGridViewMEMBERS";
            this.dataGridViewMEMBERS.RowHeadersWidth = 51;
            this.dataGridViewMEMBERS.RowTemplate.Height = 24;
            this.dataGridViewMEMBERS.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridViewMEMBERS.Size = new System.Drawing.Size(717, 150);
            this.dataGridViewMEMBERS.TabIndex = 17;
            this.dataGridViewMEMBERS.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridViewMEMBERS_CellClick);
            // 
            // buttonLOGBORROW
            // 
            this.buttonLOGBORROW.Location = new System.Drawing.Point(27, 506);
            this.buttonLOGBORROW.Name = "buttonLOGBORROW";
            this.buttonLOGBORROW.Size = new System.Drawing.Size(717, 31);
            this.buttonLOGBORROW.TabIndex = 18;
            this.buttonLOGBORROW.Text = "Log Borrow";
            this.buttonLOGBORROW.UseVisualStyleBackColor = true;
            this.buttonLOGBORROW.Click += new System.EventHandler(this.buttonLOGBORROW_Click);
            // 
            // dateTimePickerBORROW
            // 
            this.dateTimePickerBORROW.Location = new System.Drawing.Point(456, 416);
            this.dateTimePickerBORROW.Name = "dateTimePickerBORROW";
            this.dateTimePickerBORROW.Size = new System.Drawing.Size(258, 22);
            this.dateTimePickerBORROW.TabIndex = 19;
            // 
            // frmBorrows
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 549);
            this.Controls.Add(this.dateTimePickerBORROW);
            this.Controls.Add(this.buttonLOGBORROW);
            this.Controls.Add(this.dataGridViewMEMBERS);
            this.Controls.Add(this.textBoxSEARCHMEMBERS);
            this.Controls.Add(this.textBoxTITLE);
            this.Controls.Add(this.textBoxNAME);
            this.Controls.Add(this.textBoxBOOK);
            this.Controls.Add(this.textBoxMEMBER);
            this.Controls.Add(this.labelNAME);
            this.Controls.Add(this.labelDUEDATE);
            this.Controls.Add(this.labelBORROWDATE);
            this.Controls.Add(this.labelTITLE);
            this.Controls.Add(this.labelMEMBER);
            this.Controls.Add(this.labelBOOK);
            this.Controls.Add(this.labelMEMBERSLIST);
            this.Controls.Add(this.dataGridViewBOOKS);
            this.Controls.Add(this.textBoxSEARCHBOOKS);
            this.Controls.Add(this.labelBOOKSLIST);
            this.Controls.Add(this.dateTimePickerDUE);
            this.Controls.Add(this.buttonMANAGE);
            this.Name = "frmBorrows";
            this.Text = "Library Borrowing System";
            this.Load += new System.EventHandler(this.frmBorrows_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewBOOKS)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewMEMBERS)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button buttonMANAGE;
        private System.Windows.Forms.DateTimePicker dateTimePickerDUE;
        private System.Windows.Forms.Label labelBOOKSLIST;
        private System.Windows.Forms.TextBox textBoxSEARCHBOOKS;
        private System.Windows.Forms.DataGridView dataGridViewBOOKS;
        private System.Windows.Forms.Label labelMEMBERSLIST;
        private System.Windows.Forms.Label labelBOOK;
        private System.Windows.Forms.Label labelMEMBER;
        private System.Windows.Forms.Label labelTITLE;
        private System.Windows.Forms.Label labelBORROWDATE;
        private System.Windows.Forms.Label labelDUEDATE;
        private System.Windows.Forms.Label labelNAME;
        private System.Windows.Forms.TextBox textBoxMEMBER;
        private System.Windows.Forms.TextBox textBoxBOOK;
        private System.Windows.Forms.TextBox textBoxNAME;
        private System.Windows.Forms.TextBox textBoxTITLE;
        private System.Windows.Forms.TextBox textBoxSEARCHMEMBERS;
        private System.Windows.Forms.DataGridView dataGridViewMEMBERS;
        private System.Windows.Forms.Button buttonLOGBORROW;
        private System.Windows.Forms.DateTimePicker dateTimePickerBORROW;
    }
}

