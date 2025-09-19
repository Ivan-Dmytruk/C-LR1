namespace lr1_3
{
    partial class Menu_Club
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
            Sport_viddil = new Button();
            raddioFootbal = new RadioButton();
            raddioBascketbal = new RadioButton();
            raddioVoleybal = new RadioButton();
            groupBox1 = new GroupBox();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // Sport_viddil
            // 
            Sport_viddil.Location = new Point(18, 322);
            Sport_viddil.Name = "Sport_viddil";
            Sport_viddil.Size = new Size(163, 71);
            Sport_viddil.TabIndex = 0;
            Sport_viddil.Text = "Перейти до спортивного відділу";
            Sport_viddil.UseVisualStyleBackColor = true;
            Sport_viddil.Click += Sport_viddil_Click;
            // 
            // raddioFootbal
            // 
            raddioFootbal.AutoSize = true;
            raddioFootbal.Location = new Point(6, 44);
            raddioFootbal.Name = "raddioFootbal";
            raddioFootbal.Size = new Size(129, 24);
            raddioFootbal.TabIndex = 1;
            raddioFootbal.TabStop = true;
            raddioFootbal.Text = " Відділ Футбол";
            raddioFootbal.UseVisualStyleBackColor = true;
            // 
            // raddioBascketbal
            // 
            raddioBascketbal.AutoSize = true;
            raddioBascketbal.Location = new Point(6, 74);
            raddioBascketbal.Name = "raddioBascketbal";
            raddioBascketbal.Size = new Size(153, 24);
            raddioBascketbal.TabIndex = 2;
            raddioBascketbal.TabStop = true;
            raddioBascketbal.Text = "Відділ Баскетболу";
            raddioBascketbal.UseVisualStyleBackColor = true;
            // 
            // raddioVoleybal
            // 
            raddioVoleybal.AutoSize = true;
            raddioVoleybal.Location = new Point(6, 104);
            raddioVoleybal.Name = "raddioVoleybal";
            raddioVoleybal.Size = new Size(151, 24);
            raddioVoleybal.TabIndex = 3;
            raddioVoleybal.TabStop = true;
            raddioVoleybal.Text = "Відділ Волейболу";
            raddioVoleybal.UseVisualStyleBackColor = true;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(raddioVoleybal);
            groupBox1.Controls.Add(raddioBascketbal);
            groupBox1.Controls.Add(raddioFootbal);
            groupBox1.Location = new Point(12, 118);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(192, 155);
            groupBox1.TabIndex = 4;
            groupBox1.TabStop = false;
            groupBox1.Text = "groupBox1";
            // 
            // Menu_Club
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(754, 495);
            Controls.Add(groupBox1);
            Controls.Add(Sport_viddil);
            Name = "Menu_Club";
            Text = "Menu_Club";
            Load += Menu_Club_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Button Sport_viddil;
        private RadioButton raddioFootbal;
        private RadioButton raddioBascketbal;
        private RadioButton raddioVoleybal;
        private GroupBox groupBox1;
    }
}
