namespace Innovatec.Formulario
{
    partial class FrmGrafos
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
            this.tbEdificio = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.cbEdificioOrigen = new System.Windows.Forms.ComboBox();
            this.cbEdificioDestino = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.lbConexiones = new System.Windows.Forms.ListBox();
            this.btnMostrarConexiones = new System.Windows.Forms.Button();
            this.btnValidarConexiones = new System.Windows.Forms.Button();
            this.cbOrigen = new System.Windows.Forms.ComboBox();
            this.cbDestino = new System.Windows.Forms.ComboBox();
            this.btnRutaCorta = new System.Windows.Forms.Button();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.opcionesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.btnAbrirNodos = new System.Windows.Forms.ToolStripMenuItem();
            this.tbPeso = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // tbEdificio
            // 
            this.tbEdificio.Location = new System.Drawing.Point(52, 102);
            this.tbEdificio.Name = "tbEdificio";
            this.tbEdificio.Size = new System.Drawing.Size(285, 26);
            this.tbEdificio.TabIndex = 0;
            this.tbEdificio.KeyDown += new System.Windows.Forms.KeyEventHandler(this.tbEdificio_KeyDown);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.PaleTurquoise;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(47, 65);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(165, 25);
            this.label1.TabIndex = 1;
            this.label1.Text = "Agregar Edificio";
            // 
            // cbEdificioOrigen
            // 
            this.cbEdificioOrigen.FormattingEnabled = true;
            this.cbEdificioOrigen.Location = new System.Drawing.Point(52, 181);
            this.cbEdificioOrigen.Name = "cbEdificioOrigen";
            this.cbEdificioOrigen.Size = new System.Drawing.Size(121, 28);
            this.cbEdificioOrigen.TabIndex = 2;
            // 
            // cbEdificioDestino
            // 
            this.cbEdificioDestino.FormattingEnabled = true;
            this.cbEdificioDestino.Location = new System.Drawing.Point(216, 181);
            this.cbEdificioDestino.Name = "cbEdificioDestino";
            this.cbEdificioDestino.Size = new System.Drawing.Size(121, 28);
            this.cbEdificioDestino.TabIndex = 3;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.LightPink;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(47, 143);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(188, 25);
            this.label2.TabIndex = 5;
            this.label2.Text = "Distancia (metros)";
            // 
            // lbConexiones
            // 
            this.lbConexiones.FormattingEnabled = true;
            this.lbConexiones.ItemHeight = 20;
            this.lbConexiones.Location = new System.Drawing.Point(402, 102);
            this.lbConexiones.Name = "lbConexiones";
            this.lbConexiones.Size = new System.Drawing.Size(303, 244);
            this.lbConexiones.TabIndex = 6;
            // 
            // btnMostrarConexiones
            // 
            this.btnMostrarConexiones.Location = new System.Drawing.Point(402, 374);
            this.btnMostrarConexiones.Name = "btnMostrarConexiones";
            this.btnMostrarConexiones.Size = new System.Drawing.Size(131, 53);
            this.btnMostrarConexiones.TabIndex = 7;
            this.btnMostrarConexiones.Text = "Mostrar Conexiones";
            this.btnMostrarConexiones.UseVisualStyleBackColor = true;
            this.btnMostrarConexiones.Click += new System.EventHandler(this.btnMostrarConexiones_Click);
            // 
            // btnValidarConexiones
            // 
            this.btnValidarConexiones.Location = new System.Drawing.Point(574, 374);
            this.btnValidarConexiones.Name = "btnValidarConexiones";
            this.btnValidarConexiones.Size = new System.Drawing.Size(131, 53);
            this.btnValidarConexiones.TabIndex = 8;
            this.btnValidarConexiones.Text = "Validar Conexidad";
            this.btnValidarConexiones.UseVisualStyleBackColor = true;
            this.btnValidarConexiones.Click += new System.EventHandler(this.btnValidarConexiones_Click);
            // 
            // cbOrigen
            // 
            this.cbOrigen.FormattingEnabled = true;
            this.cbOrigen.Location = new System.Drawing.Point(52, 329);
            this.cbOrigen.Name = "cbOrigen";
            this.cbOrigen.Size = new System.Drawing.Size(121, 28);
            this.cbOrigen.TabIndex = 9;
            // 
            // cbDestino
            // 
            this.cbDestino.FormattingEnabled = true;
            this.cbDestino.Location = new System.Drawing.Point(197, 329);
            this.cbDestino.Name = "cbDestino";
            this.cbDestino.Size = new System.Drawing.Size(121, 28);
            this.cbDestino.TabIndex = 10;
            // 
            // btnRutaCorta
            // 
            this.btnRutaCorta.Location = new System.Drawing.Point(52, 374);
            this.btnRutaCorta.Name = "btnRutaCorta";
            this.btnRutaCorta.Size = new System.Drawing.Size(131, 53);
            this.btnRutaCorta.TabIndex = 11;
            this.btnRutaCorta.Text = "Buscar";
            this.btnRutaCorta.UseVisualStyleBackColor = true;
            this.btnRutaCorta.Click += new System.EventHandler(this.btnRutaCorta_Click);
            // 
            // menuStrip1
            // 
            this.menuStrip1.GripMargin = new System.Windows.Forms.Padding(2, 2, 0, 2);
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.opcionesToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(778, 33);
            this.menuStrip1.TabIndex = 13;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // opcionesToolStripMenuItem
            // 
            this.opcionesToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.btnAbrirNodos});
            this.opcionesToolStripMenuItem.Name = "opcionesToolStripMenuItem";
            this.opcionesToolStripMenuItem.Size = new System.Drawing.Size(103, 32);
            this.opcionesToolStripMenuItem.Text = "Opciones";
            // 
            // btnAbrirNodos
            // 
            this.btnAbrirNodos.Name = "btnAbrirNodos";
            this.btnAbrirNodos.Size = new System.Drawing.Size(270, 34);
            this.btnAbrirNodos.Text = "Ir a Nodos";
            this.btnAbrirNodos.Click += new System.EventHandler(this.btnAbrirNodos_Click);
            // 
            // tbPeso
            // 
            this.tbPeso.Location = new System.Drawing.Point(52, 215);
            this.tbPeso.Name = "tbPeso";
            this.tbPeso.Size = new System.Drawing.Size(285, 26);
            this.tbPeso.TabIndex = 14;
            this.tbPeso.KeyDown += new System.Windows.Forms.KeyEventHandler(this.tbPeso_KeyDown);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.LightSkyBlue;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(397, 65);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(127, 25);
            this.label3.TabIndex = 15;
            this.label3.Text = "Conexiones";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.MistyRose;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(47, 258);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(234, 25);
            this.label4.TabIndex = 16;
            this.label4.Text = "Buscar Ruta mas Corta";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.BackColor = System.Drawing.Color.Snow;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(72, 301);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(77, 25);
            this.label6.TabIndex = 18;
            this.label6.Text = "Origen";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.BackColor = System.Drawing.Color.Snow;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(212, 301);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(85, 25);
            this.label7.TabIndex = 19;
            this.label7.Text = "Destino";
            // 
            // FrmGrafos
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Lavender;
            this.ClientSize = new System.Drawing.Size(778, 485);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.tbPeso);
            this.Controls.Add(this.btnRutaCorta);
            this.Controls.Add(this.cbDestino);
            this.Controls.Add(this.cbOrigen);
            this.Controls.Add(this.btnValidarConexiones);
            this.Controls.Add(this.btnMostrarConexiones);
            this.Controls.Add(this.lbConexiones);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.cbEdificioDestino);
            this.Controls.Add(this.cbEdificioOrigen);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.tbEdificio);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "FrmGrafos";
            this.Text = "Innovatec";
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox tbEdificio;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cbEdificioOrigen;
        private System.Windows.Forms.ComboBox cbEdificioDestino;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ListBox lbConexiones;
        private System.Windows.Forms.Button btnMostrarConexiones;
        private System.Windows.Forms.Button btnValidarConexiones;
        private System.Windows.Forms.ComboBox cbOrigen;
        private System.Windows.Forms.ComboBox cbDestino;
        private System.Windows.Forms.Button btnRutaCorta;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem opcionesToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem btnAbrirNodos;
        private System.Windows.Forms.TextBox tbPeso;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
    }
}