namespace Innovatec
{
    partial class Form1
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
            this.components = new System.ComponentModel.Container();
            this.tvParque = new System.Windows.Forms.TreeView();
            this.cmsEliminarNodo = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.cmsEliminar = new System.Windows.Forms.ToolStripMenuItem();
            this.label1 = new System.Windows.Forms.Label();
            this.tbSitio = new System.Windows.Forms.TextBox();
            this.btnPreOrden = new System.Windows.Forms.Button();
            this.btnPostOrden = new System.Windows.Forms.Button();
            this.btnContar = new System.Windows.Forms.Button();
            this.btnNivel = new System.Windows.Forms.Button();
            this.lbRecorrido = new System.Windows.Forms.ListBox();
            this.tbBuscar = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.grafosToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.btnAbrirGrafos = new System.Windows.Forms.ToolStripMenuItem();
            this.btnSalir = new System.Windows.Forms.ToolStripMenuItem();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.cmsEliminarNodo.SuspendLayout();
            this.menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // tvParque
            // 
            this.tvParque.ContextMenuStrip = this.cmsEliminarNodo;
            this.tvParque.Location = new System.Drawing.Point(44, 200);
            this.tvParque.Name = "tvParque";
            this.tvParque.Size = new System.Drawing.Size(423, 373);
            this.tvParque.TabIndex = 0;
            this.tvParque.TabStop = false;
            // 
            // cmsEliminarNodo
            // 
            this.cmsEliminarNodo.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.cmsEliminarNodo.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.cmsEliminar});
            this.cmsEliminarNodo.Name = "cmsEliminarNodo";
            this.cmsEliminarNodo.Size = new System.Drawing.Size(198, 36);
            this.cmsEliminarNodo.Opening += new System.ComponentModel.CancelEventHandler(this.contextMenuStrip1_Opening);
            // 
            // cmsEliminar
            // 
            this.cmsEliminar.Name = "cmsEliminar";
            this.cmsEliminar.Size = new System.Drawing.Size(197, 32);
            this.cmsEliminar.Text = "Eliminar Nodo";
            this.cmsEliminar.Click += new System.EventHandler(this.cmsEliminar_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.SystemColors.ScrollBar;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(47, 65);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(167, 29);
            this.label1.TabIndex = 1;
            this.label1.Text = "Agregar Area";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // tbSitio
            // 
            this.tbSitio.Location = new System.Drawing.Point(44, 97);
            this.tbSitio.Name = "tbSitio";
            this.tbSitio.Size = new System.Drawing.Size(319, 26);
            this.tbSitio.TabIndex = 1;
            this.tbSitio.KeyDown += new System.Windows.Forms.KeyEventHandler(this.tbSitio_KeyDown_1);
            // 
            // btnPreOrden
            // 
            this.btnPreOrden.BackColor = System.Drawing.Color.LightGoldenrodYellow;
            this.btnPreOrden.Location = new System.Drawing.Point(931, 589);
            this.btnPreOrden.Name = "btnPreOrden";
            this.btnPreOrden.Size = new System.Drawing.Size(126, 55);
            this.btnPreOrden.TabIndex = 6;
            this.btnPreOrden.Text = "PreOrden";
            this.btnPreOrden.UseVisualStyleBackColor = false;
            this.btnPreOrden.Click += new System.EventHandler(this.btnPreOrden_Click);
            // 
            // btnPostOrden
            // 
            this.btnPostOrden.BackColor = System.Drawing.Color.LightGoldenrodYellow;
            this.btnPostOrden.Location = new System.Drawing.Point(661, 589);
            this.btnPostOrden.Name = "btnPostOrden";
            this.btnPostOrden.Size = new System.Drawing.Size(126, 55);
            this.btnPostOrden.TabIndex = 5;
            this.btnPostOrden.Text = "PostOrden";
            this.btnPostOrden.UseVisualStyleBackColor = false;
            this.btnPostOrden.Click += new System.EventHandler(this.btnPostOrden_Click);
            // 
            // btnContar
            // 
            this.btnContar.BackColor = System.Drawing.Color.LightGoldenrodYellow;
            this.btnContar.Location = new System.Drawing.Point(44, 589);
            this.btnContar.Name = "btnContar";
            this.btnContar.Size = new System.Drawing.Size(126, 55);
            this.btnContar.TabIndex = 3;
            this.btnContar.Text = "Contar";
            this.btnContar.UseVisualStyleBackColor = false;
            this.btnContar.Click += new System.EventHandler(this.btnContar_Click_1);
            // 
            // btnNivel
            // 
            this.btnNivel.BackColor = System.Drawing.Color.LightGoldenrodYellow;
            this.btnNivel.Location = new System.Drawing.Point(199, 589);
            this.btnNivel.Name = "btnNivel";
            this.btnNivel.Size = new System.Drawing.Size(126, 55);
            this.btnNivel.TabIndex = 4;
            this.btnNivel.Text = "Nivel";
            this.btnNivel.UseVisualStyleBackColor = false;
            this.btnNivel.Click += new System.EventHandler(this.btnNivel_Click_1);
            // 
            // lbRecorrido
            // 
            this.lbRecorrido.FormattingEnabled = true;
            this.lbRecorrido.ItemHeight = 20;
            this.lbRecorrido.Location = new System.Drawing.Point(661, 209);
            this.lbRecorrido.Name = "lbRecorrido";
            this.lbRecorrido.Size = new System.Drawing.Size(396, 364);
            this.lbRecorrido.TabIndex = 10;
            this.lbRecorrido.TabStop = false;
            // 
            // tbBuscar
            // 
            this.tbBuscar.Location = new System.Drawing.Point(44, 168);
            this.tbBuscar.Name = "tbBuscar";
            this.tbBuscar.Size = new System.Drawing.Size(390, 26);
            this.tbBuscar.TabIndex = 2;
            this.tbBuscar.Text = "        ";
            this.tbBuscar.TextChanged += new System.EventHandler(this.tbBuscar_TextChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.SystemColors.ScrollBar;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(47, 136);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(123, 29);
            this.label2.TabIndex = 14;
            this.label2.Text = "Buscador";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.SystemColors.ScrollBar;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(660, 177);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(240, 29);
            this.label3.TabIndex = 15;
            this.label3.Text = "Recorrido del árbol";
            // 
            // menuStrip1
            // 
            this.menuStrip1.GripMargin = new System.Windows.Forms.Padding(2, 2, 0, 2);
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.grafosToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1142, 36);
            this.menuStrip1.TabIndex = 16;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // grafosToolStripMenuItem
            // 
            this.grafosToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.btnAbrirGrafos,
            this.btnSalir});
            this.grafosToolStripMenuItem.Name = "grafosToolStripMenuItem";
            this.grafosToolStripMenuItem.Size = new System.Drawing.Size(103, 29);
            this.grafosToolStripMenuItem.Text = "Opciones";
            this.grafosToolStripMenuItem.Click += new System.EventHandler(this.grafosToolStripMenuItem_Click);
            // 
            // btnAbrirGrafos
            // 
            this.btnAbrirGrafos.Name = "btnAbrirGrafos";
            this.btnAbrirGrafos.Size = new System.Drawing.Size(196, 34);
            this.btnAbrirGrafos.Text = "Ir a Grafos";
            this.btnAbrirGrafos.Click += new System.EventHandler(this.btnAbrirGrafos_Click);
            // 
            // btnSalir
            // 
            this.btnSalir.Name = "btnSalir";
            this.btnSalir.Size = new System.Drawing.Size(196, 34);
            this.btnSalir.Text = "Salir";
            this.btnSalir.Click += new System.EventHandler(this.btnSalir_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.White;
            this.pictureBox1.Image = global::Innovatec.Properties.Resources.pngwing_com__1_;
            this.pictureBox1.Location = new System.Drawing.Point(53, 168);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(19, 26);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 13;
            this.pictureBox1.TabStop = false;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.ClientSize = new System.Drawing.Size(1142, 667);
            this.Controls.Add(this.menuStrip1);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.tbBuscar);
            this.Controls.Add(this.lbRecorrido);
            this.Controls.Add(this.btnNivel);
            this.Controls.Add(this.btnContar);
            this.Controls.Add(this.btnPostOrden);
            this.Controls.Add(this.btnPreOrden);
            this.Controls.Add(this.tbSitio);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.tvParque);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "Form1";
            this.Text = "Innovatec";
            this.cmsEliminarNodo.ResumeLayout(false);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TreeView tvParque;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox tbSitio;
        private System.Windows.Forms.Button btnPreOrden;
        private System.Windows.Forms.Button btnPostOrden;
        private System.Windows.Forms.Button btnContar;
        private System.Windows.Forms.Button btnNivel;
        private System.Windows.Forms.ListBox lbRecorrido;
        private System.Windows.Forms.TextBox tbBuscar;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.ContextMenuStrip cmsEliminarNodo;
        private System.Windows.Forms.ToolStripMenuItem cmsEliminar;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem grafosToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem btnAbrirGrafos;
        private System.Windows.Forms.ToolStripMenuItem btnSalir;
    }
}

