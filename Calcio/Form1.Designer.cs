namespace Calcio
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
            label1 = new Label();
            label2 = new Label();
            txtCasa = new TextBox();
            txtOspiti = new TextBox();
            listBox1 = new ListBox();
            btnSalva = new Button();
            label3 = new Label();
            txtGoalCasa = new TextBox();
            label4 = new Label();
            txtGoalOspiti = new TextBox();
            label5 = new Label();
            txtCerca = new TextBox();
            btnStatistica = new Button();
            btnCerca = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(135, 15);
            label1.Name = "label1";
            label1.Size = new Size(89, 15);
            label1.TabIndex = 0;
            label1.Text = "Squadra di casa";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(603, 19);
            label2.Name = "label2";
            label2.Size = new Size(85, 15);
            label2.TabIndex = 1;
            label2.Text = "Squadra ospite";
            // 
            // txtCasa
            // 
            txtCasa.Location = new Point(29, 12);
            txtCasa.Name = "txtCasa";
            txtCasa.Size = new Size(100, 23);
            txtCasa.TabIndex = 2;
            txtCasa.KeyPress += Squadra_KeyPress;
            // 
            // txtOspiti
            // 
            txtOspiti.Location = new Point(497, 16);
            txtOspiti.Name = "txtOspiti";
            txtOspiti.Size = new Size(100, 23);
            txtOspiti.TabIndex = 3;
            txtOspiti.KeyPress += Squadra_KeyPress;
            // 
            // listBox1
            // 
            listBox1.FormattingEnabled = true;
            listBox1.Location = new Point(12, 84);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(900, 304);
            listBox1.TabIndex = 4;
            // 
            // btnSalva
            // 
            btnSalva.Location = new Point(610, 415);
            btnSalva.Name = "btnSalva";
            btnSalva.Size = new Size(302, 68);
            btnSalva.TabIndex = 5;
            btnSalva.Text = "Salva";
            btnSalva.UseVisualStyleBackColor = true;
            btnSalva.Click += btnSalva_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(360, 18);
            label3.Name = "label3";
            label3.Size = new Size(116, 15);
            label3.TabIndex = 6;
            label3.Text = "Goal Squadra di casa";
            // 
            // txtGoalCasa
            // 
            txtGoalCasa.Location = new Point(254, 15);
            txtGoalCasa.Name = "txtGoalCasa";
            txtGoalCasa.Size = new Size(100, 23);
            txtGoalCasa.TabIndex = 7;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(800, 18);
            label4.Name = "label4";
            label4.Size = new Size(112, 15);
            label4.TabIndex = 8;
            label4.Text = "Goal Squadra ospite";
            // 
            // txtGoalOspiti
            // 
            txtGoalOspiti.Location = new Point(694, 16);
            txtGoalOspiti.Name = "txtGoalOspiti";
            txtGoalOspiti.Size = new Size(100, 23);
            txtGoalOspiti.TabIndex = 9;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(507, 60);
            label5.Name = "label5";
            label5.Size = new Size(107, 15);
            label5.TabIndex = 10;
            label5.Text = "Sqaudra da cercare";
            // 
            // txtCerca
            // 
            txtCerca.Location = new Point(401, 55);
            txtCerca.Name = "txtCerca";
            txtCerca.Size = new Size(100, 23);
            txtCerca.TabIndex = 11;
            // 
            // btnStatistica
            // 
            btnStatistica.Location = new Point(302, 415);
            btnStatistica.Name = "btnStatistica";
            btnStatistica.Size = new Size(302, 68);
            btnStatistica.TabIndex = 12;
            btnStatistica.Text = "Statistiche";
            btnStatistica.UseVisualStyleBackColor = true;
            btnStatistica.Click += btnStatistica_Click;
            // 
            // btnCerca
            // 
            btnCerca.Location = new Point(12, 415);
            btnCerca.Name = "btnCerca";
            btnCerca.Size = new Size(285, 68);
            btnCerca.TabIndex = 13;
            btnCerca.Text = "Cerca";
            btnCerca.UseVisualStyleBackColor = true;
            btnCerca.Click += btnCerca_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(924, 495);
            Controls.Add(btnCerca);
            Controls.Add(btnStatistica);
            Controls.Add(txtCerca);
            Controls.Add(label5);
            Controls.Add(txtGoalOspiti);
            Controls.Add(label4);
            Controls.Add(txtGoalCasa);
            Controls.Add(label3);
            Controls.Add(btnSalva);
            Controls.Add(listBox1);
            Controls.Add(txtOspiti);
            Controls.Add(txtCasa);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox txtCasa;
        private TextBox txtOspiti;
        private ListBox listBox1;
        private Button btnSalva;
        private Label label3;
        private TextBox txtGoalCasa;
        private Label label4;
        private TextBox txtGoalOspiti;
        private Label label5;
        private TextBox txtCerca;
        private Button btnStatistica;
        private Button btnCerca;
    }
}
