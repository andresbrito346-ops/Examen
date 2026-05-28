namespace Examen
{
    partial class Form4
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
            textnt4 = new TextBox();
            textnt3 = new TextBox();
            textnt2 = new TextBox();
            textnt1 = new TextBox();
            button1 = new Button();
            SuspendLayout();
            // 
            // textnt4
            // 
            textnt4.Location = new Point(421, 302);
            textnt4.Name = "textnt4";
            textnt4.Size = new Size(125, 27);
            textnt4.TabIndex = 9;
            // 
            // textnt3
            // 
            textnt3.Location = new Point(415, 233);
            textnt3.Name = "textnt3";
            textnt3.Size = new Size(125, 27);
            textnt3.TabIndex = 8;
            // 
            // textnt2
            // 
            textnt2.Location = new Point(413, 178);
            textnt2.Name = "textnt2";
            textnt2.Size = new Size(125, 27);
            textnt2.TabIndex = 7;
            // 
            // textnt1
            // 
            textnt1.Location = new Point(413, 122);
            textnt1.Name = "textnt1";
            textnt1.Size = new Size(125, 27);
            textnt1.TabIndex = 6;
            // 
            // button1
            // 
            button1.Location = new Point(255, 175);
            button1.Name = "button1";
            button1.Size = new Size(94, 29);
            button1.TabIndex = 5;
            button1.Text = "Calcular";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // Form4
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(textnt4);
            Controls.Add(textnt3);
            Controls.Add(textnt2);
            Controls.Add(textnt1);
            Controls.Add(button1);
            Name = "Form4";
            Text = "Form4";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textnt4;
        private TextBox textnt3;
        private TextBox textnt2;
        private TextBox textnt1;
        private Button button1;
    }
}