/*
 * Creado por SharpDevelop.
 * Usuario: Blasito
 * Fecha: 14/02/2026
 * Hora: 10:19
 * 
 * Para cambiar esta plantilla use Herramientas | Opciones | Codificación | Editar Encabezados Estándar
 */
namespace ProyectoContactosTXT
{
	partial class MainForm
	{
		/// <summary>
		/// Designer variable used to keep track of non-visual components.
		/// </summary>
		private System.ComponentModel.IContainer components = null;
		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.Label label2;
		private System.Windows.Forms.Label label3;
		private System.Windows.Forms.TextBox TxtID;
		private System.Windows.Forms.TextBox TxtNombre;
		private System.Windows.Forms.TextBox TxtTelefono;
		private System.Windows.Forms.Button BtnNuevo;
		private System.Windows.Forms.Button BtnGuardar;
		private System.Windows.Forms.Button BtnCancelar;
		private System.Windows.Forms.Button BtnEditar;
		private System.Windows.Forms.Button BtnEliminar;
		private System.Windows.Forms.DataGridView DgvContactos;
		private System.Windows.Forms.PictureBox pictureBox1;
		
		/// <summary>
		/// Disposes resources used by the form.
		/// </summary>
		/// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
		protected override void Dispose(bool disposing)
		{
			if (disposing) {
				if (components != null) {
					components.Dispose();
				}
			}
			base.Dispose(disposing);
		}
		
		/// <summary>
		/// This method is required for Windows Forms designer support.
		/// Do not change the method contents inside the source code editor. The Forms designer might
		/// not be able to load this method if it was changed manually.
		/// </summary>
		private void InitializeComponent()
		{
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
			this.label1 = new System.Windows.Forms.Label();
			this.label2 = new System.Windows.Forms.Label();
			this.label3 = new System.Windows.Forms.Label();
			this.TxtID = new System.Windows.Forms.TextBox();
			this.TxtNombre = new System.Windows.Forms.TextBox();
			this.TxtTelefono = new System.Windows.Forms.TextBox();
			this.BtnNuevo = new System.Windows.Forms.Button();
			this.BtnGuardar = new System.Windows.Forms.Button();
			this.BtnCancelar = new System.Windows.Forms.Button();
			this.BtnEditar = new System.Windows.Forms.Button();
			this.BtnEliminar = new System.Windows.Forms.Button();
			this.DgvContactos = new System.Windows.Forms.DataGridView();
			this.pictureBox1 = new System.Windows.Forms.PictureBox();
			((System.ComponentModel.ISupportInitialize)(this.DgvContactos)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
			this.SuspendLayout();
			// 
			// label1
			// 
			this.label1.Location = new System.Drawing.Point(32, 36);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(100, 23);
			this.label1.TabIndex = 0;
			this.label1.Text = "ID";
			// 
			// label2
			// 
			this.label2.Location = new System.Drawing.Point(32, 88);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(100, 23);
			this.label2.TabIndex = 1;
			this.label2.Text = "Nombre";
			// 
			// label3
			// 
			this.label3.Location = new System.Drawing.Point(32, 141);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(100, 23);
			this.label3.TabIndex = 2;
			this.label3.Text = "Telefono";
			// 
			// TxtID
			// 
			this.TxtID.BackColor = System.Drawing.Color.White;
			this.TxtID.Enabled = false;
			this.TxtID.Location = new System.Drawing.Point(115, 32);
			this.TxtID.Name = "TxtID";
			this.TxtID.Size = new System.Drawing.Size(192, 26);
			this.TxtID.TabIndex = 3;
			// 
			// TxtNombre
			// 
			this.TxtNombre.BackColor = System.Drawing.Color.White;
			this.TxtNombre.Enabled = false;
			this.TxtNombre.Location = new System.Drawing.Point(115, 85);
			this.TxtNombre.Name = "TxtNombre";
			this.TxtNombre.Size = new System.Drawing.Size(451, 26);
			this.TxtNombre.TabIndex = 4;
			// 
			// TxtTelefono
			// 
			this.TxtTelefono.BackColor = System.Drawing.Color.White;
			this.TxtTelefono.Enabled = false;
			this.TxtTelefono.Location = new System.Drawing.Point(115, 138);
			this.TxtTelefono.Name = "TxtTelefono";
			this.TxtTelefono.Size = new System.Drawing.Size(192, 26);
			this.TxtTelefono.TabIndex = 5;
			// 
			// BtnNuevo
			// 
			this.BtnNuevo.Image = ((System.Drawing.Image)(resources.GetObject("BtnNuevo.Image")));
			this.BtnNuevo.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.BtnNuevo.Location = new System.Drawing.Point(21, 183);
			this.BtnNuevo.Name = "BtnNuevo";
			this.BtnNuevo.Size = new System.Drawing.Size(138, 89);
			this.BtnNuevo.TabIndex = 6;
			this.BtnNuevo.Text = "Nuevo";
			this.BtnNuevo.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.BtnNuevo.UseVisualStyleBackColor = true;
			this.BtnNuevo.Click += new System.EventHandler(this.BtnNuevoClick);
			// 
			// BtnGuardar
			// 
			this.BtnGuardar.Enabled = false;
			this.BtnGuardar.Image = ((System.Drawing.Image)(resources.GetObject("BtnGuardar.Image")));
			this.BtnGuardar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.BtnGuardar.Location = new System.Drawing.Point(167, 183);
			this.BtnGuardar.Name = "BtnGuardar";
			this.BtnGuardar.Size = new System.Drawing.Size(148, 89);
			this.BtnGuardar.TabIndex = 7;
			this.BtnGuardar.Text = "Guardar";
			this.BtnGuardar.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.BtnGuardar.UseVisualStyleBackColor = true;
			this.BtnGuardar.Click += new System.EventHandler(this.BtnGuardarClick);
			// 
			// BtnCancelar
			// 
			this.BtnCancelar.Enabled = false;
			this.BtnCancelar.Image = ((System.Drawing.Image)(resources.GetObject("BtnCancelar.Image")));
			this.BtnCancelar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.BtnCancelar.Location = new System.Drawing.Point(316, 183);
			this.BtnCancelar.Name = "BtnCancelar";
			this.BtnCancelar.Size = new System.Drawing.Size(154, 89);
			this.BtnCancelar.TabIndex = 8;
			this.BtnCancelar.Text = "Cancelar";
			this.BtnCancelar.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.BtnCancelar.UseVisualStyleBackColor = true;
			this.BtnCancelar.Click += new System.EventHandler(this.BtnCancelarClick);
			// 
			// BtnEditar
			// 
			this.BtnEditar.Image = ((System.Drawing.Image)(resources.GetObject("BtnEditar.Image")));
			this.BtnEditar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.BtnEditar.Location = new System.Drawing.Point(482, 183);
			this.BtnEditar.Name = "BtnEditar";
			this.BtnEditar.Size = new System.Drawing.Size(136, 89);
			this.BtnEditar.TabIndex = 9;
			this.BtnEditar.Text = "Editar";
			this.BtnEditar.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.BtnEditar.UseVisualStyleBackColor = true;
			// 
			// BtnEliminar
			// 
			this.BtnEliminar.Image = ((System.Drawing.Image)(resources.GetObject("BtnEliminar.Image")));
			this.BtnEliminar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.BtnEliminar.Location = new System.Drawing.Point(628, 183);
			this.BtnEliminar.Name = "BtnEliminar";
			this.BtnEliminar.Size = new System.Drawing.Size(145, 89);
			this.BtnEliminar.TabIndex = 10;
			this.BtnEliminar.Text = "Eliminar";
			this.BtnEliminar.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.BtnEliminar.UseVisualStyleBackColor = true;
			this.BtnEliminar.Click += new System.EventHandler(this.BtnEliminarClick);
			// 
			// DgvContactos
			// 
			this.DgvContactos.AllowUserToAddRows = false;
			this.DgvContactos.AllowUserToDeleteRows = false;
			this.DgvContactos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.DgvContactos.Location = new System.Drawing.Point(12, 293);
			this.DgvContactos.Name = "DgvContactos";
			this.DgvContactos.ReadOnly = true;
			this.DgvContactos.RowTemplate.Height = 28;
			this.DgvContactos.Size = new System.Drawing.Size(761, 261);
			this.DgvContactos.TabIndex = 11;
			// 
			// pictureBox1
			// 
			this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
			this.pictureBox1.Location = new System.Drawing.Point(589, 12);
			this.pictureBox1.Name = "pictureBox1";
			this.pictureBox1.Size = new System.Drawing.Size(184, 152);
			this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
			this.pictureBox1.TabIndex = 12;
			this.pictureBox1.TabStop = false;
			// 
			// MainForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(785, 575);
			this.Controls.Add(this.pictureBox1);
			this.Controls.Add(this.DgvContactos);
			this.Controls.Add(this.BtnEliminar);
			this.Controls.Add(this.BtnEditar);
			this.Controls.Add(this.BtnCancelar);
			this.Controls.Add(this.BtnGuardar);
			this.Controls.Add(this.BtnNuevo);
			this.Controls.Add(this.TxtTelefono);
			this.Controls.Add(this.TxtNombre);
			this.Controls.Add(this.TxtID);
			this.Controls.Add(this.label3);
			this.Controls.Add(this.label2);
			this.Controls.Add(this.label1);
			this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
			this.MaximizeBox = false;
			this.MinimizeBox = false;
			this.Name = "MainForm";
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Gestion Contactos";
			this.Load += new System.EventHandler(this.MainFormLoad);
			((System.ComponentModel.ISupportInitialize)(this.DgvContactos)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
			this.ResumeLayout(false);
			this.PerformLayout();

		}
	}
}
