namespace Examen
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
            button1 = new Button();
            textusr1 = new TextBox();
            textcontra2 = new TextBox();
            SuspendLayout();
            // 
            // button1
            // 
            button1.Location = new Point(474, 138);
            button1.Name = "button1";
            button1.Size = new Size(94, 29);
            button1.TabIndex = 0;
            button1.Text = "button1";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // textusr1
            // 
            textusr1.Location = new Point(628, 107);
            textusr1.Name = "textusr1";
            textusr1.Size = new Size(125, 27);
            textusr1.TabIndex = 1;
            // 
            // textcontra2
            // 
            textcontra2.Location = new Point(626, 171);
            textcontra2.Name = "textcontra2";
            textcontra2.Size = new Size(125, 27);
            textcontra2.TabIndex = 2;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(textcontra2);
            Controls.Add(textusr1);
            Controls.Add(button1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button1;
        private TextBox textusr1;
        private TextBox textcontra2;
    }
}
