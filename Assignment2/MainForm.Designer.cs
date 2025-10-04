
namespace Assignment2
{
    partial class MainForm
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
            lstMakeModel = new ListBox();
            lblMakeModel = new Label();
            txtYear = new TextBox();
            lblYear = new Label();
            grpColor = new GroupBox();
            radWhite = new RadioButton();
            radBlack = new RadioButton();
            radBlue = new RadioButton();
            radRed = new RadioButton();
            grpFeatures = new GroupBox();
            chkBx4 = new CheckBox();
            chkBx3 = new CheckBox();
            chkBx2 = new CheckBox();
            chkBx1 = new CheckBox();
            btnPurchase = new Button();
            lblOutput = new Label();
            grpColor.SuspendLayout();
            grpFeatures.SuspendLayout();
            SuspendLayout();
            // 
            // lstMakeModel
            // 
            lstMakeModel.FormattingEnabled = true;
            lstMakeModel.Items.AddRange(new object[] { "Chevy Silverado", "Ford F-150 ", "Toyota Yaris", "Honda Element" });
            lstMakeModel.Location = new Point(20, 56);
            lstMakeModel.Name = "lstMakeModel";
            lstMakeModel.Size = new Size(162, 104);
            lstMakeModel.TabIndex = 1;
            lstMakeModel.SelectedIndexChanged += lstBx1_SelectedIndexChanged;
            // 
            // lblMakeModel
            // 
            lblMakeModel.AutoSize = true;
            lblMakeModel.Location = new Point(20, 33);
            lblMakeModel.Name = "lblMakeModel";
            lblMakeModel.Size = new Size(121, 20);
            lblMakeModel.TabIndex = 0;
            lblMakeModel.Text = "&Make and Model";
            // 
            // txtYear
            // 
            txtYear.Location = new Point(230, 56);
            txtYear.Name = "txtYear";
            txtYear.Size = new Size(129, 27);
            txtYear.TabIndex = 3;
            txtYear.TextChanged += txtBx1_TextChanged;
            // 
            // lblYear
            // 
            lblYear.AutoSize = true;
            lblYear.Location = new Point(230, 37);
            lblYear.Name = "lblYear";
            lblYear.Size = new Size(37, 20);
            lblYear.TabIndex = 2;
            lblYear.Text = "&Year";
            // 
            // grpColor
            // 
            grpColor.Controls.Add(radWhite);
            grpColor.Controls.Add(radBlack);
            grpColor.Controls.Add(radBlue);
            grpColor.Controls.Add(radRed);
            grpColor.Location = new Point(396, 61);
            grpColor.Name = "grpColor";
            grpColor.Size = new Size(160, 155);
            grpColor.TabIndex = 4;
            grpColor.TabStop = false;
            grpColor.Text = "&Color";
            // 
            // radWhite
            // 
            radWhite.AutoSize = true;
            radWhite.Location = new Point(22, 116);
            radWhite.Name = "radWhite";
            radWhite.Size = new Size(69, 24);
            radWhite.TabIndex = 3;
            radWhite.TabStop = true;
            radWhite.Text = "White";
            radWhite.UseVisualStyleBackColor = true;
            radWhite.CheckedChanged += rdBttn4_CheckedChanged;
            // 
            // radBlack
            // 
            radBlack.AutoSize = true;
            radBlack.Location = new Point(22, 86);
            radBlack.Name = "radBlack";
            radBlack.Size = new Size(65, 24);
            radBlack.TabIndex = 2;
            radBlack.TabStop = true;
            radBlack.Text = "Black";
            radBlack.UseVisualStyleBackColor = true;
            radBlack.CheckedChanged += rdBttn3_CheckedChanged;
            // 
            // radBlue
            // 
            radBlue.AutoSize = true;
            radBlue.Location = new Point(22, 56);
            radBlue.Name = "radBlue";
            radBlue.Size = new Size(59, 24);
            radBlue.TabIndex = 1;
            radBlue.TabStop = true;
            radBlue.Text = "Blue";
            radBlue.UseVisualStyleBackColor = true;
            radBlue.CheckedChanged += rdBttn2_CheckedChanged;
            // 
            // radRed
            // 
            radRed.AutoSize = true;
            radRed.Location = new Point(22, 26);
            radRed.Name = "radRed";
            radRed.Size = new Size(56, 24);
            radRed.TabIndex = 0;
            radRed.TabStop = true;
            radRed.Text = "Red";
            radRed.UseVisualStyleBackColor = true;
            radRed.CheckedChanged += rdBttn1_CheckedChanged;
            // 
            // grpFeatures
            // 
            grpFeatures.Controls.Add(chkBx4);
            grpFeatures.Controls.Add(chkBx3);
            grpFeatures.Controls.Add(chkBx2);
            grpFeatures.Controls.Add(chkBx1);
            grpFeatures.Location = new Point(597, 61);
            grpFeatures.Name = "grpFeatures";
            grpFeatures.Size = new Size(171, 155);
            grpFeatures.TabIndex = 5;
            grpFeatures.TabStop = false;
            grpFeatures.Text = "&Features";
            // 
            // chkBx4
            // 
            chkBx4.AutoSize = true;
            chkBx4.Location = new Point(6, 116);
            chkBx4.Name = "chkBx4";
            chkBx4.Size = new Size(103, 24);
            chkBx4.TabIndex = 3;
            chkBx4.Text = "Lane Assist";
            chkBx4.UseVisualStyleBackColor = true;
            chkBx4.CheckedChanged += chckBx4_CheckedChanged;
            // 
            // chkBx3
            // 
            chkBx3.AutoSize = true;
            chkBx3.Location = new Point(6, 86);
            chkBx3.Name = "chkBx3";
            chkBx3.Size = new Size(112, 24);
            chkBx3.TabIndex = 2;
            chkBx3.Text = "Syrius Radio";
            chkBx3.UseVisualStyleBackColor = true;
            chkBx3.CheckedChanged += chckBx3_CheckedChanged;
            // 
            // chkBx2
            // 
            chkBx2.AutoSize = true;
            chkBx2.Location = new Point(6, 56);
            chkBx2.Name = "chkBx2";
            chkBx2.Size = new Size(136, 24);
            chkBx2.TabIndex = 1;
            chkBx2.Text = "Power Windows";
            chkBx2.UseVisualStyleBackColor = true;
            chkBx2.CheckedChanged += chckBx2_CheckedChanged;
            // 
            // chkBx1
            // 
            chkBx1.AutoSize = true;
            chkBx1.Location = new Point(6, 26);
            chkBx1.Name = "chkBx1";
            chkBx1.Size = new Size(50, 24);
            chkBx1.TabIndex = 0;
            chkBx1.Text = "AC";
            chkBx1.UseVisualStyleBackColor = true;
            chkBx1.CheckedChanged += chckBx1_CheckedChanged;
            // 
            // btnPurchase
            // 
            btnPurchase.Location = new Point(38, 345);
            btnPurchase.Name = "btnPurchase";
            btnPurchase.Size = new Size(117, 31);
            btnPurchase.TabIndex = 6;
            btnPurchase.Text = "&Purchase";
            btnPurchase.UseVisualStyleBackColor = true;
            btnPurchase.Click += btn1_Click;
            // 
            // lblOutput
            // 
            lblOutput.BorderStyle = BorderStyle.FixedSingle;
            lblOutput.Location = new Point(292, 306);
            lblOutput.Name = "lblOutput";
            lblOutput.Size = new Size(447, 79);
            lblOutput.TabIndex = 7;
            lblOutput.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblOutput);
            Controls.Add(btnPurchase);
            Controls.Add(grpFeatures);
            Controls.Add(grpColor);
            Controls.Add(lblYear);
            Controls.Add(txtYear);
            Controls.Add(lblMakeModel);
            Controls.Add(lstMakeModel);
            Name = "MainForm";
            Text = "Assignment 2";
            grpColor.ResumeLayout(false);
            grpColor.PerformLayout();
            grpFeatures.ResumeLayout(false);
            grpFeatures.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }


        #endregion

        private ListBox lstMakeModel;
        private Label lblMakeModel;
        private TextBox txtYear;
        private Label lblYear;
        private GroupBox grpColor;
        private RadioButton radWhite;
        private RadioButton radBlack;
        private RadioButton radBlue;
        private RadioButton radRed;
        private GroupBox grpFeatures;
        private CheckBox chkBx4;
        private CheckBox chkBx3;
        private CheckBox chkBx2;
        private CheckBox chkBx1;
        private Button btnPurchase;
        private Label lblOutput;
    }
}
