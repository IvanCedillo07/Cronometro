namespace Cronometro
{
    partial class frmCronometro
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
            components = new System.ComponentModel.Container();
            lbTiempo = new Label();
            btnIniciar = new Button();
            btnDetener = new Button();
            btnReiniciar = new Button();
            tpCronometro = new System.Windows.Forms.Timer(components);
            SuspendLayout();
            // 
            // lbTiempo
            // 
            lbTiempo.AutoSize = true;
            lbTiempo.Font = new Font("Arial Narrow", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbTiempo.Location = new Point(171, 46);
            lbTiempo.Name = "lbTiempo";
            lbTiempo.Size = new Size(129, 40);
            lbTiempo.TabIndex = 0;
            lbTiempo.Text = "00:00:00";
            // 
            // btnIniciar
            // 
            btnIniciar.Location = new Point(68, 134);
            btnIniciar.Name = "btnIniciar";
            btnIniciar.Size = new Size(94, 29);
            btnIniciar.TabIndex = 1;
            btnIniciar.Text = "INICIAR";
            btnIniciar.UseVisualStyleBackColor = true;
            btnIniciar.Click += btnIniciar_Click;
            // 
            // btnDetener
            // 
            btnDetener.Location = new Point(206, 134);
            btnDetener.Name = "btnDetener";
            btnDetener.Size = new Size(94, 29);
            btnDetener.TabIndex = 2;
            btnDetener.Text = "DETENER";
            btnDetener.UseVisualStyleBackColor = true;
            btnDetener.Click += btnDetener_Click;
            // 
            // btnReiniciar
            // 
            btnReiniciar.Location = new Point(347, 134);
            btnReiniciar.Name = "btnReiniciar";
            btnReiniciar.Size = new Size(94, 29);
            btnReiniciar.TabIndex = 3;
            btnReiniciar.Text = "REINICIAR";
            btnReiniciar.UseVisualStyleBackColor = true;
            btnReiniciar.Click += btnReiniciar_Click;
            // 
            // tpCronometro
            // 
            tpCronometro.Interval = 200;
            tpCronometro.Tick += tpCronometro_Tick;
            // 
            // frmCronometro
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(518, 226);
            Controls.Add(btnReiniciar);
            Controls.Add(btnDetener);
            Controls.Add(btnIniciar);
            Controls.Add(lbTiempo);
            Name = "frmCronometro";
            Text = "frmCronometro";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lbTiempo;
        private Button btnIniciar;
        private Button btnDetener;
        private Button btnReiniciar;
        private System.Windows.Forms.Timer tpCronometro;
    }
}
