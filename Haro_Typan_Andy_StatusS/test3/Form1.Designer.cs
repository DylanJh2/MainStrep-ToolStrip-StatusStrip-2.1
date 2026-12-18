namespace test3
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
            components = new System.ComponentModel.Container();
            textBox1 = new TextBox();
            btnGuardar = new Button();
            statusStrip1 = new StatusStrip();
            lblEstadoEdicion = new ToolStripStatusLabel();
            lblCursor = new ToolStripStatusLabel();
            pbGuardado = new ToolStripProgressBar();
            lblHoraSistema = new ToolStripStatusLabel();
            btnLimpiar = new Button();
            timer1 = new System.Windows.Forms.Timer(components);
            timer2 = new System.Windows.Forms.Timer(components);
            timer3 = new System.Windows.Forms.Timer(components);
            statusStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // textBox1
            // 
            textBox1.Location = new Point(12, 26);
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(338, 169);
            textBox1.TabIndex = 0;
            textBox1.Click += textBox1_Actualizar;
            textBox1.TextChanged += textBox1_Actualizar;
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(12, 227);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(94, 29);
            btnGuardar.TabIndex = 1;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // statusStrip1
            // 
            statusStrip1.ImageScalingSize = new Size(20, 20);
            statusStrip1.Items.AddRange(new ToolStripItem[] { lblEstadoEdicion, lblCursor, pbGuardado, lblHoraSistema });
            statusStrip1.Location = new Point(0, 420);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(800, 30);
            statusStrip1.TabIndex = 2;
            statusStrip1.Text = "statusStrip1";
            // 
            // lblEstadoEdicion
            // 
            lblEstadoEdicion.Name = "lblEstadoEdicion";
            lblEstadoEdicion.Size = new Size(214, 24);
            lblEstadoEdicion.Spring = true;
            lblEstadoEdicion.Text = "Sin cambios";
            // 
            // lblCursor
            // 
            lblCursor.Name = "lblCursor";
            lblCursor.Size = new Size(214, 24);
            lblCursor.Spring = true;
            lblCursor.Text = "Pos: 0";
            // 
            // pbGuardado
            // 
            pbGuardado.Name = "pbGuardado";
            pbGuardado.Size = new Size(100, 22);
            // 
            // lblHoraSistema
            // 
            lblHoraSistema.BorderSides = ToolStripStatusLabelBorderSides.Left;
            lblHoraSistema.BorderStyle = Border3DStyle.Etched;
            lblHoraSistema.Name = "lblHoraSistema";
            lblHoraSistema.Size = new Size(214, 24);
            lblHoraSistema.Spring = true;
            lblHoraSistema.Text = "--:--:--";
            // 
            // btnLimpiar
            // 
            btnLimpiar.Location = new Point(165, 227);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(94, 29);
            btnLimpiar.TabIndex = 3;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = true;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // timer1
            // 
            timer1.Enabled = true;
            timer1.Interval = 1000;
            timer1.Tick += timer1_Tick;
            // 
            // timer3
            // 
            timer3.Enabled = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnLimpiar);
            Controls.Add(statusStrip1);
            Controls.Add(btnGuardar);
            Controls.Add(textBox1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBox1;
        private Button btnGuardar;
        private StatusStrip statusStrip1;
        private ToolStripStatusLabel lblEstadoEdicion;
        private ToolStripStatusLabel lblCursor;
        private ToolStripProgressBar pbGuardado;
        private Button btnLimpiar;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.Timer timer2;
        private System.Windows.Forms.Timer timer3;
        private ToolStripStatusLabel lblHoraSistema;
    }
}
