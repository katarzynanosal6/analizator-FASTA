namespace Analizator_FASTA
{
    partial class Form1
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
            btnLoadFiles = new Button();
            lstSequences = new ListBox();
            lblStats = new Label();
            btnExportCsv = new Button();
            btnExportJson = new Button();
            plotViewLengths = new OxyPlot.WindowsForms.PlotView();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            SuspendLayout();
            // 
            // btnLoadFiles
            // 
            btnLoadFiles.Location = new Point(85, 43);
            btnLoadFiles.Name = "btnLoadFiles";
            btnLoadFiles.Size = new Size(172, 29);
            btnLoadFiles.TabIndex = 0;
            btnLoadFiles.Text = "Wczytaj plik/pliki Fasta";
            btnLoadFiles.UseVisualStyleBackColor = true;
            // 
            // lstSequences
            // 
            lstSequences.FormattingEnabled = true;
            lstSequences.Location = new Point(85, 182);
            lstSequences.Name = "lstSequences";
            lstSequences.Size = new Size(402, 104);
            lstSequences.TabIndex = 1;
            // 
            // lblStats
            // 
            lblStats.AutoSize = true;
            lblStats.Location = new Point(712, 43);
            lblStats.Name = "lblStats";
            lblStats.Size = new Size(250, 20);
            lblStats.TabIndex = 2;
            lblStats.Text = "Wyświetlanie szczegółowych danych";
            // 
            // btnExportCsv
            // 
            btnExportCsv.Location = new Point(85, 449);
            btnExportCsv.Name = "btnExportCsv";
            btnExportCsv.Size = new Size(146, 29);
            btnExportCsv.TabIndex = 3;
            btnExportCsv.Text = "Eksport do CSV";
            btnExportCsv.UseVisualStyleBackColor = true;
            // 
            // btnExportJson
            // 
            btnExportJson.Location = new Point(255, 449);
            btnExportJson.Name = "btnExportJson";
            btnExportJson.Size = new Size(137, 29);
            btnExportJson.TabIndex = 4;
            btnExportJson.Text = "Eksport do JSON";
            btnExportJson.UseVisualStyleBackColor = true;
            // 
            // plotViewLengths
            // 
            plotViewLengths.Location = new Point(520, 291);
            plotViewLengths.Name = "plotViewLengths";
            plotViewLengths.PanCursor = Cursors.Hand;
            plotViewLengths.Size = new Size(633, 187);
            plotViewLengths.TabIndex = 5;
            plotViewLengths.Text = "plotView1";
            plotViewLengths.ZoomHorizontalCursor = Cursors.SizeWE;
            plotViewLengths.ZoomRectangleCursor = Cursors.SizeNWSE;
            plotViewLengths.ZoomVerticalCursor = Cursors.SizeNS;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(85, 138);
            label1.Name = "label1";
            label1.Size = new Size(106, 20);
            label1.TabIndex = 6;
            label1.Text = "Lista sekwencji";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(633, 78);
            label2.Name = "label2";
            label2.Size = new Size(0, 20);
            label2.TabIndex = 7;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(768, 266);
            label3.Name = "label3";
            label3.Size = new Size(134, 20);
            label3.TabIndex = 8;
            label3.Text = "Długości sekwencji";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1165, 514);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(plotViewLengths);
            Controls.Add(btnExportJson);
            Controls.Add(btnExportCsv);
            Controls.Add(lblStats);
            Controls.Add(lstSequences);
            Controls.Add(btnLoadFiles);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnLoadFiles;
        private ListBox lstSequences;
        private Label lblStats;
        private Button btnExportCsv;
        private Button btnExportJson;
        private OxyPlot.WindowsForms.PlotView plotViewLengths;
        private Label label1;
        private Label label2;
        private Label label3;
    }
}
