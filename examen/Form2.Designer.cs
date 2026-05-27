namespace examen
{
    partial class Form2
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
            this.button1 = new System.Windows.Forms.Button();
            this.tecla1 = new System.Windows.Forms.TextBox();
            this.tecla2 = new System.Windows.Forms.TextBox();
            this.tecla3 = new System.Windows.Forms.TextBox();
            this.tecla4 = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(83, 24);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 23);
            this.button1.TabIndex = 0;
            this.button1.Text = "Calcular";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // tecla1
            // 
            this.tecla1.Location = new System.Drawing.Point(179, 96);
            this.tecla1.Name = "tecla1";
            this.tecla1.Size = new System.Drawing.Size(100, 20);
            this.tecla1.TabIndex = 1;
            // 
            // tecla2
            // 
            this.tecla2.Location = new System.Drawing.Point(179, 156);
            this.tecla2.Name = "tecla2";
            this.tecla2.Size = new System.Drawing.Size(100, 20);
            this.tecla2.TabIndex = 2;
            this.tecla2.TextChanged += new System.EventHandler(this.textBox2_TextChanged);
            // 
            // tecla3
            // 
            this.tecla3.Location = new System.Drawing.Point(179, 240);
            this.tecla3.Name = "tecla3";
            this.tecla3.Size = new System.Drawing.Size(100, 20);
            this.tecla3.TabIndex = 3;
            // 
            // tecla4
            // 
            this.tecla4.Location = new System.Drawing.Point(179, 301);
            this.tecla4.Name = "tecla4";
            this.tecla4.Size = new System.Drawing.Size(100, 20);
            this.tecla4.TabIndex = 4;
            // 
            // Form2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.tecla4);
            this.Controls.Add(this.tecla3);
            this.Controls.Add(this.tecla2);
            this.Controls.Add(this.tecla1);
            this.Controls.Add(this.button1);
            this.Name = "Form2";
            this.Text = "Form2";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.TextBox tecla1;
        private System.Windows.Forms.TextBox tecla2;
        private System.Windows.Forms.TextBox tecla3;
        private System.Windows.Forms.TextBox tecla4;
    }
}