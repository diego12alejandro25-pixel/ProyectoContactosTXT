/*
 * Creado por SharpDevelop.
 * Usuario: Blasito
 * Fecha: 14/02/2026
 * Hora: 11:14
 * 
 * Para cambiar esta plantilla use Herramientas | Opciones | Codificación | Editar Encabezados Estándar
 */
using System;
using System.IO;
using System.Data;

namespace ProyectoContactosTXT
{
	/// <summary>
	/// Description of Funciones.
	/// </summary>
	public class Funciones
	{
		public static string RutaNombreArchivo="C:\\DatosTXT\\Datos.txt";
		public static string RutaNombreArchivoCopia="C:\\DatosTXT\\DatosCopia.txt";
		public static string excepcion="";
		public static DataTable tabla = new DataTable();
		//funcion que dectecta si un archivo existe o no
		public static bool Func_ExisteArchivo()
		{
			bool rpta=false;
			if (File.Exists(RutaNombreArchivo))
			{
				rpta=true;
			}
			else
			{
				rpta=false;
			}
			return rpta;
		}
		//funcion crear el archivo de texto
		//id,nombre,telefono (retono de carro - ENTER)
		public static bool Func_AgregarLinea(string linea)
		{
			try
			{
				
				File.AppendAllText(RutaNombreArchivo,linea+Environment.NewLine);
				return true;
			}
			catch (Exception e)
			{
				excepcion=e.Message;
				return false;
			}
			
		}
		public static bool Func_Eliminar(DataTable tabla)
		{
			try
			{
				int contador=0;
				File.Delete(RutaNombreArchivoCopia);
				//hago una copia del txt antes de eliminar
				File.Copy(RutaNombreArchivo,RutaNombreArchivoCopia);
				//elimino el archivo de txt
				File.Delete(RutaNombreArchivo);
				//recorro el datatable
				for(int i=0;i<tabla.Rows.Count;i++)
				{
					long id= Convert.ToInt64(tabla.Rows[i]["ID"].ToString());
					string name= tabla.Rows[i]["Nombre"].ToString();
					string tel= tabla.Rows[i]["Telefono"].ToString();
					string linea = id.ToString()+","+name+","+tel;
					if (Func_AgregarLinea(linea))
					{
						contador++;
					}
				}
				//pregunto si el contador de las lineas es igual al contador
				//de filas del datatable
				if (tabla.Rows.Count==contador)
				{
					return true;
				}
				else
				{
					return false;
				}
				
			}
			catch (Exception e)
			{
				//elimino el archivo de txt
				File.Delete(RutaNombreArchivo);
				//retono la copia
				File.Copy(RutaNombreArchivoCopia,RutaNombreArchivo);
				excepcion=e.Message;
				return false;
			}
			
		}
		//traer los datos del txt y retornar un DataTable
		public static DataTable Func_TraerDatos()
		{
			//limpiar y crear la estructura del DT
			tabla.Rows.Clear();
			tabla.Columns.Clear();
			tabla.Columns.Add("ID",typeof(long));
			tabla.Columns.Add("Nombre",typeof(string));
			tabla.Columns.Add("Telefono",typeof(string));
			try
			{
				//leo todo el archivo TXT
				string datos= File.ReadAllText(RutaNombreArchivo);
				//para quitar n
				string[]arreglolinea = datos.Split('\n');
				//recorro el arreglo
				for (int i=0;i<arreglolinea.Length-1;i++)
				{
					//elimino el \r de cada linea
					string linea = arreglolinea[i].Substring(0,arreglolinea[i].Length-1);
					string[]arreglonuevalinea = linea.Split(',');
					//llevo a variables
					long id= Convert.ToInt64(arreglonuevalinea[0]);
					string name= arreglonuevalinea[1];
					string tel= arreglonuevalinea[2];
					//agregar fila al DataTable
					tabla.Rows.Add(id,name,tel);
				}
				return tabla;
			}
			catch (Exception e)
			{
				excepcion=e.Message;
				return tabla;
			}
			
		}
	}
}
