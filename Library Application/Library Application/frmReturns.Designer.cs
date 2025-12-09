namespace Library_Application
{
    partial class frmReturns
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
            this.labelMEMBERSLIST = new System.Windows.Forms.Label();
            this.textBoxSEARCHMEMBERS = new System.Windows.Forms.TextBox();
            this.dateTimePickerRETURN = new System.Windows.Forms.DateTimePicker();
            this.dataGridViewMEMBERS = new System.Windows.Forms.DataGridView();
            this.buttonLOGRETURN = new System.Windows.Forms.Button();
            this.labelRECORDID = new System.Windows.Forms.Label();
            this.labelMEMBERiD = new System.Windows.Forms.Label();
            this.labelRETURNDATE = new System.Windows.Forms.Label();
            this.labelBOOKTITLE = new System.Windows.Forms.Label();
            this.labelNAME = new System.Windows.Forms.Label();
            this.labelBOOKID = new System.Windows.Forms.Label();
            this.dataGridViewBORROWRECORDS = new System.Windows.Forms.DataGridView();
            this.textBoxNAME = new System.Windows.Forms.TextBox();
            this.textBoxMEMBERID = new System.Windows.Forms.TextBox();
            this.textBoxBOOKTITLE = new System.Windows.Forms.TextBox();
            this.textBoxBOOKID = new System.Windows.Forms.TextBox();
            this.textBoxRECORDID = new System.Windows.Forms.TextBox();
            this.labelTOTALS = new System.Windows.Forms.Label();
            this.labelTOTALFINES = new System.Windows.Forms.Label();
            this.labelTOTAL = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewMEMBERS)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewBORROWRECORDS)).BeginInit();
            this.SuspendLayout();
            // 
            // labelMEMBERSLIST
            // 
            this.labelMEMBERSLIST.AutoSize = true;
            this.labelMEMBERSLIST.Location = new System.Drawing.Point(21, 19);
            this.labelMEMBERSLIST.Name = "labelMEMBERSLIST";
            this.labelMEMBERSLIST.Size = new System.Drawing.Size(87, 16);
            this.labelMEMBERSLIST.TabIndex = 0;
            this.labelMEMBERSLIST.Text = "Members List";
            // 
            // textBoxSEARCHMEMBERS
            // 
            this.textBoxSEARCHMEMBERS.Location = new System.Drawing.Point(117, 16);
            this.textBoxSEARCHMEMBERS.Name = "textBoxSEARCHMEMBERS";
            this.textBoxSEARCHMEMBERS.Size = new System.Drawing.Size(333, 22);
            this.textBoxSEARCHMEMBERS.TabIndex = 1;
            this.textBoxSEARCHMEMBERS.TextChanged += new System.EventHandler(this.textBoxSEARCHMEMBERS_TextChanged);
            this.textBoxSEARCHMEMBERS.Enter += new System.EventHandler(this.textBoxSEARCHMEMBERS_Enter);
            this.textBoxSEARCHMEMBERS.Leave += new System.EventHandler(this.textBoxSEARCHMEMBERS_Leave);
            // 
            // dateTimePickerRETURN
            // 
            this.dateTimePickerRETURN.Location = new System.Drawing.Point(476, 444);
            this.dateTimePickerRETURN.Name = "dateTimePickerRETURN";
            this.dateTimePickerRETURN.Size = new System.Drawing.Size(252, 22);
            this.dateTimePickerRETURN.TabIndex = 2;
            // 
            // dataGridViewMEMBERS
            // 
            this.dataGridViewMEMBERS.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridViewMEMBERS.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewMEMBERS.Location = new System.Drawing.Point(24, 44);
            this.dataGridViewMEMBERS.Name = "dataGridViewMEMBERS";
            this.dataGridViewMEMBERS.RowHeadersWidth = 51;
            this.dataGridViewMEMBERS.RowTemplate.Height = 24;
            this.dataGridViewMEMBERS.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridViewMEMBERS.Size = new System.Drawing.Size(721, 150);
            this.dataGridViewMEMBERS.TabIndex = 3;
            this.dataGridViewMEMBERS.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridViewMEMBERS_CellClick);
            // 
            // buttonLOGRETURN
            // 
            this.buttonLOGRETURN.Location = new System.Drawing.Point(24, 512);
            this.buttonLOGRETURN.Name = "buttonLOGRETURN";
            this.buttonLOGRETURN.Size = new System.Drawing.Size(721, 28);
            this.buttonLOGRETURN.TabIndex = 4;
            this.buttonLOGRETURN.Text = "Log Return";
            this.buttonLOGRETURN.UseVisualStyleBackColor = true;
            // 
            // labelRECORDID
            // 
            this.labelRECORDID.AutoSize = true;
            this.labelRECORDID.Location = new System.Drawing.Point(26, 427);
            this.labelRECORDID.Name = "labelRECORDID";
            this.labelRECORDID.Size = new System.Drawing.Size(68, 16);
            this.labelRECORDID.TabIndex = 5;
            this.labelRECORDID.Text = "Record ID";
            // 
            // labelMEMBERiD
            // 
            this.labelMEMBERiD.AutoSize = true;
            this.labelMEMBERiD.Location = new System.Drawing.Point(21, 213);
            this.labelMEMBERiD.Name = "labelMEMBERiD";
            this.labelMEMBERiD.Size = new System.Drawing.Size(73, 16);
            this.labelMEMBERiD.TabIndex = 6;
            this.labelMEMBERiD.Text = "Member ID";
            // 
            // labelRETURNDATE
            // 
            this.labelRETURNDATE.AutoSize = true;
            this.labelRETURNDATE.Location = new System.Drawing.Point(473, 427);
            this.labelRETURNDATE.Name = "labelRETURNDATE";
            this.labelRETURNDATE.Size = new System.Drawing.Size(78, 16);
            this.labelRETURNDATE.TabIndex = 7;
            this.labelRETURNDATE.Text = "Return Date";
            // 
            // labelBOOKTITLE
            // 
            this.labelBOOKTITLE.AutoSize = true;
            this.labelBOOKTITLE.Location = new System.Drawing.Point(217, 427);
            this.labelBOOKTITLE.Name = "labelBOOKTITLE";
            this.labelBOOKTITLE.Size = new System.Drawing.Size(68, 16);
            this.labelBOOKTITLE.TabIndex = 8;
            this.labelBOOKTITLE.Text = "Book Title";
            // 
            // labelNAME
            // 
            this.labelNAME.AutoSize = true;
            this.labelNAME.Location = new System.Drawing.Point(146, 213);
            this.labelNAME.Name = "labelNAME";
            this.labelNAME.Size = new System.Drawing.Size(44, 16);
            this.labelNAME.TabIndex = 9;
            this.labelNAME.Text = "Name";
            // 
            // labelBOOKID
            // 
            this.labelBOOKID.AutoSize = true;
            this.labelBOOKID.Location = new System.Drawing.Point(114, 427);
            this.labelBOOKID.Name = "labelBOOKID";
            this.labelBOOKID.Size = new System.Drawing.Size(55, 16);
            this.labelBOOKID.TabIndex = 10;
            this.labelBOOKID.Text = "Book ID";
            // 
            // dataGridViewBORROWRECORDS
            // 
            this.dataGridViewBORROWRECORDS.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridViewBORROWRECORDS.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewBORROWRECORDS.Location = new System.Drawing.Point(24, 260);
            this.dataGridViewBORROWRECORDS.Name = "dataGridViewBORROWRECORDS";
            this.dataGridViewBORROWRECORDS.RowHeadersWidth = 51;
            this.dataGridViewBORROWRECORDS.RowTemplate.Height = 24;
            this.dataGridViewBORROWRECORDS.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridViewBORROWRECORDS.Size = new System.Drawing.Size(721, 150);
            this.dataGridViewBORROWRECORDS.TabIndex = 11;
            this.dataGridViewBORROWRECORDS.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridViewBORROWRECORDS_CellClick);
            // 
            // textBoxNAME
            // 
            this.textBoxNAME.Location = new System.Drawing.Point(149, 232);
            this.textBoxNAME.Name = "textBoxNAME";
            this.textBoxNAME.ReadOnly = true;
            this.textBoxNAME.Size = new System.Drawing.Size(301, 22);
            this.textBoxNAME.TabIndex = 12;
            // 
            // textBoxMEMBERID
            // 
            this.textBoxMEMBERID.Location = new System.Drawing.Point(24, 232);
            this.textBoxMEMBERID.Name = "textBoxMEMBERID";
            this.textBoxMEMBERID.ReadOnly = true;
            this.textBoxMEMBERID.Size = new System.Drawing.Size(100, 22);
            this.textBoxMEMBERID.TabIndex = 13;
            // 
            // textBoxBOOKTITLE
            // 
            this.textBoxBOOKTITLE.Location = new System.Drawing.Point(220, 446);
            this.textBoxBOOKTITLE.Name = "textBoxBOOKTITLE";
            this.textBoxBOOKTITLE.ReadOnly = true;
            this.textBoxBOOKTITLE.Size = new System.Drawing.Size(204, 22);
            this.textBoxBOOKTITLE.TabIndex = 14;
            // 
            // textBoxBOOKID
            // 
            this.textBoxBOOKID.Location = new System.Drawing.Point(117, 446);
            this.textBoxBOOKID.Name = "textBoxBOOKID";
            this.textBoxBOOKID.ReadOnly = true;
            this.textBoxBOOKID.Size = new System.Drawing.Size(76, 22);
            this.textBoxBOOKID.TabIndex = 15;
            // 
            // textBoxRECORDID
            // 
            this.textBoxRECORDID.Location = new System.Drawing.Point(24, 446);
            this.textBoxRECORDID.Name = "textBoxRECORDID";
            this.textBoxRECORDID.ReadOnly = true;
            this.textBoxRECORDID.Size = new System.Drawing.Size(70, 22);
            this.textBoxRECORDID.TabIndex = 16;
            // 
            // labelTOTALS
            // 
            this.labelTOTALS.AutoSize = true;
            this.labelTOTALS.Location = new System.Drawing.Point(43, 481);
            this.labelTOTALS.Name = "labelTOTALS";
            this.labelTOTALS.Size = new System.Drawing.Size(0, 16);
            this.labelTOTALS.TabIndex = 17;
            // 
            // labelTOTALFINES
            // 
            this.labelTOTALFINES.AutoSize = true;
            this.labelTOTALFINES.Location = new System.Drawing.Point(43, 481);
            this.labelTOTALFINES.Name = "labelTOTALFINES";
            this.labelTOTALFINES.Size = new System.Drawing.Size(0, 16);
            this.labelTOTALFINES.TabIndex = 18;
            // 
            // labelTOTAL
            // 
            this.labelTOTAL.AutoSize = true;
            this.labelTOTAL.Location = new System.Drawing.Point(21, 481);
            this.labelTOTAL.Name = "labelTOTAL";
            this.labelTOTAL.Size = new System.Drawing.Size(121, 16);
            this.labelTOTAL.TabIndex = 19;
            this.labelTOTAL.Text = "Total fines owed: R";
            // 
            // frmReturns
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 552);
            this.Controls.Add(this.labelTOTAL);
            this.Controls.Add(this.labelTOTALFINES);
            this.Controls.Add(this.labelTOTALS);
            this.Controls.Add(this.textBoxRECORDID);
            this.Controls.Add(this.textBoxBOOKID);
            this.Controls.Add(this.textBoxBOOKTITLE);
            this.Controls.Add(this.textBoxMEMBERID);
            this.Controls.Add(this.textBoxNAME);
            this.Controls.Add(this.dataGridViewBORROWRECORDS);
            this.Controls.Add(this.labelBOOKID);
            this.Controls.Add(this.labelNAME);
            this.Controls.Add(this.labelBOOKTITLE);
            this.Controls.Add(this.labelRETURNDATE);
            this.Controls.Add(this.labelMEMBERiD);
            this.Controls.Add(this.labelRECORDID);
            this.Controls.Add(this.buttonLOGRETURN);
            this.Controls.Add(this.dataGridViewMEMBERS);
            this.Controls.Add(this.dateTimePickerRETURN);
            this.Controls.Add(this.textBoxSEARCHMEMBERS);
            this.Controls.Add(this.labelMEMBERSLIST);
            this.Name = "frmReturns";
            this.Text = "Lemar, 09 December 2025";
            this.Load += new System.EventHandler(this.frmReturns_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewMEMBERS)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewBORROWRECORDS)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label labelMEMBERSLIST;
        private System.Windows.Forms.TextBox textBoxSEARCHMEMBERS;
        private System.Windows.Forms.DateTimePicker dateTimePickerRETURN;
        private System.Windows.Forms.DataGridView dataGridViewMEMBERS;
        private System.Windows.Forms.Button buttonLOGRETURN;
        private System.Windows.Forms.Label labelRECORDID;
        private System.Windows.Forms.Label labelMEMBERiD;
        private System.Windows.Forms.Label labelRETURNDATE;
        private System.Windows.Forms.Label labelBOOKTITLE;
        private System.Windows.Forms.Label labelNAME;
        private System.Windows.Forms.Label labelBOOKID;
        private System.Windows.Forms.DataGridView dataGridViewBORROWRECORDS;
        private System.Windows.Forms.TextBox textBoxNAME;
        private System.Windows.Forms.TextBox textBoxMEMBERID;
        private System.Windows.Forms.TextBox textBoxBOOKTITLE;
        private System.Windows.Forms.TextBox textBoxBOOKID;
        private System.Windows.Forms.TextBox textBoxRECORDID;
        private System.Windows.Forms.Label labelTOTALS;
        private System.Windows.Forms.Label labelTOTALFINES;
        private System.Windows.Forms.Label labelTOTAL;
    }
}