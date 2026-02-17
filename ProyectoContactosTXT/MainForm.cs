/*
 * Creado por SharpDevelop.
 * Usuario: Blasito
 * Fecha: 14/02/2026
 * Hora: 10:19
 * 
 * Para cambiar esta plantilla use Herramientas | Opciones | Codificación | Editar Encabezados Estándar
 */
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
//libreria para uso de archivos de texto
using System.IO;
//libreria para uso datatable
using System.Data;

namespace ProyectoContactosTXT
{
	/// <summary>
	/// Description of MainForm.
	/// </summary>
	public partial class MainForm : Form
	{
		public MainForm()
		{
			//
			// The InitializeComponent() call is required for Windows Forms designer support.
			//
			InitializeComponent();
			
			//
			// TODO: Add constructor code after the InitializeComponent() call.
			//
		}
		void BtnNuevoClick(object sender, EventArgs e)
		{
			//habilito cajas de texto
			TxtNombre.Enabled=true;
			TxtTelefono.Enabled=true;
			//habilito los botones guardar y cancelar
			BtnGuardar.Enabled=true;
			BtnCancelar.Enabled=true;
			//deshabilito los botones Nuevo,Editar,Eliminar
			TxtID.Enabled=false;
			BtnNuevo.Enabled=false;
			BtnEditar.Enabled=false;
			BtnEliminar.Enabled=false;
			//limpio las cajas de texto
			TxtID.Clear();
			TxtNombre.Clear();
			TxtTelefono.Clear();
			//calcular el ID autoincremental
			//1. leer DT
			DataTable tabla = new DataTable();
			tabla= Funciones.Func_TraerDatos();
			//pregunto si el DataTable esta vacio
			if (tabla.Rows.Count==0)
			{
				TxtID.Text="1";
			}
			else
			{
				//2. Ordenar DT
				DataTable OrdenadoDT = new DataTable();
				tabla.DefaultView.Sort="ID DESC";
				OrdenadoDT= tabla.DefaultView.ToTable();
				//3. Capturar Ultimo ID (0)
				long ultimoID= Convert.ToInt64(OrdenadoDT.Rows[0]["ID"].ToString());
				//4. Mostrar el UltimoID +1
				TxtID.Text=(ultimoID+1).ToString();
			}
			//mando el foco o el cursor al textbox nombre
			TxtNombre.Focus();
			
		}
		void BtnCancelarClick(object sender, EventArgs e)
		{
			//deshabilito cajas de texto
			TxtID.Enabled=false;
			TxtNombre.Enabled=false;
			TxtTelefono.Enabled=false;
			//deshabilito los botones guardar y cancelar
			BtnGuardar.Enabled=false;
			BtnCancelar.Enabled=false;
			//habilito los botones Nuevo,Editar,Eliminar
			BtnNuevo.Enabled=true;
			BtnEditar.Enabled=true;
			BtnEliminar.Enabled=true;
			//mando el foco o al boton nuevo
			BtnNuevo.Focus();
			
		}
		void BtnGuardarClick(object sender, EventArgs e)
		{
			//crear y escibir linea
			//escribir linea
			string linea= TxtID.Text+","+TxtNombre.Text+","+TxtTelefono.Text;
			if (Funciones.Func_AgregarLinea(linea))
			{
				// llamo evento cancelar click
				BtnCancelarClick(sender,e);
				DataTable tabla= Funciones.Func_TraerDatos();
				DgvContactos.DataSource=tabla;
				MessageBox.Show("Contacto Agregado en TXT","Felicitaciones!!!",MessageBoxButtons.OK,MessageBoxIcon.Information);
			}
			else
			{
				MessageBox.Show("Error Excepcion-->"+Funciones.excepcion);
			}
		}
		void MainFormLoad(object sender, EventArgs e)
		{
			
			DataTable tabla= Funciones.Func_TraerDatos();
			DgvContactos.DataSource=tabla;
		}
		void BtnEliminarClick(object sender, EventArgs e)
		{
			//pregunto si el DataGrid tiene filas
			if (DgvContactos.Rows.Count>0)
			{
				//selecciono el ID que quiero eliminar
				long id= Convert.ToInt64(DgvContactos.CurrentRow.Cells["ID"].Value.ToString());
				//creo un mensaje de dialogo
				DialogResult rpta = new DialogResult();
				rpta=MessageBox.Show("Desea Eliminar el ID -->"+id.ToString(),"Pregunta?",MessageBoxButtons.OKCancel,MessageBoxIcon.Question);
				//pregunto si la respuesta es OK
				if (rpta==DialogResult.OK)
				{
					//llamar la funcion eliminar
					DataTable tabla = new DataTable();
					tabla=Funciones.Func_TraerDatos();
					//Elimino recorriendo el datatable
					for(int i=0;i<tabla.Rows.Count;i++)
					{
						//el id esta la columna 0
						long ideliminar = Convert.ToInt64(tabla.Rows[i]["ID"].ToString());
						//pregunto si los ID's son iguales
						if (id==ideliminar)
						{
							//elimine del datatable
							tabla.Rows.RemoveAt(i);
							DgvContactos.DataSource=tabla;
							break;
						}
					}
					//guardar el DataTable en el Archivo TXT
					//eliminar del archivo txt le envio la tabla
					if (Funciones.Func_Eliminar(tabla))
					{
						MessageBox.Show("Contacto Eliminado en TXT","Felicitaciones!!!",MessageBoxButtons.OK,MessageBoxIcon.Information);
					}
				}
				
			}
			else
			{
				MessageBox.Show("No Hay Filas para Eliminar","Error!!!",MessageBoxButtons.OK,MessageBoxIcon.Error);
			}
			
		}
	}
}
