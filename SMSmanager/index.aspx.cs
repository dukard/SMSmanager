using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Text;
using System.IO.Ports;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.IO;
using System.Data;
using ClosedXML.Excel;

namespace SMSmanager
{
    public partial class index : System.Web.UI.Page
    {
        SerialPort puerto;


        protected void Page_Load(object sender, EventArgs e)
        {
            Response.ExpiresAbsolute = DateTime.Now.AddDays(-1d);
            Response.Expires = -1500;
            Response.CacheControl = "no-cache";

            if (Page.IsPostBack)
            {
                if (cmd.Value == "enviar")
                {
                    if (!((tmensaje.Text.Trim() == "")||(htelefonos.Value.Trim() == "")))
                    {
                        enviar_sms1(tmensaje.Text.Trim(), htelefonos.Value.Trim());
                    }
                }
                else if (cmd.Value == "delete")
                {
                    if (existeono(filename.Value))
                    {
                        File.Delete(System.Web.HttpContext.Current.Server.MapPath("~/excelfiles/" + filename.Value));
                    }
                }
                else if(cmd.Value == "abrir")
                {
                    if (existeono(filename.Value))
                    {
                        string tele = "";
                        string ruta= System.Web.HttpContext.Current.Server.MapPath("~/excelfiles/" + filename.Value);

                        using (XLWorkbook wb = new XLWorkbook(ruta))
                        {
                            IXLWorksheet ws = wb.Worksheet(1);
                            DataTable Texcel = new DataTable();
                            bool firstrow = true;

                            foreach (IXLRow row in ws.Rows())
                            {
                                if (firstrow)
                                {
                                    foreach (IXLCell cell in row.Cells())
                                    {
                                        if (!string.IsNullOrEmpty(cell.Value.ToString().Trim()))
                                        {
                                            Texcel.Columns.Add(cell.Value.ToString().Trim());
                                            tele += cell.Value.ToString().Trim() + ",";
                                        }
                                        else
                                        {
                                            break;
                                        }                                        
                                    }

                                    firstrow = false;
                                }
                                else
                                {
                                    int j = 0;
                                    DataRow toinsert = Texcel.NewRow();                                    

                                    foreach (IXLCell cell in row.Cells(1, Texcel.Columns.Count))
                                    {
                                        try
                                        {
                                            if (!string.IsNullOrEmpty(cell.Value.ToString().Trim()))
                                            {
                                                toinsert[j] = cell.Value.ToString().Trim();
                                                tele += cell.Value.ToString().Trim() + ",";
                                            }
                                        }
                                        catch (Exception ex)
                                        {
                                        }

                                        j++;
                                    }

                                    Texcel.Rows.Add(toinsert);
                                }
                            }

                            if (tele != "") htelefonos.Value = tele.Substring(0, (tele.Length - 1));

                            gv2.DataSource = Texcel;
                            gv2.DataBind();
                            
                            /*foreach (IXLRow row in ws.Rows())
                            {
                                if (firstrow)
                                {
                                    foreach (IXLCell cell in row.Cells())
                                    {
                                        Texcel.Columns.Add(cell.Value.ToString());
                                    }
                                    firstrow = false;
                                }
                                else
                                {
                                    Texcel.Rows.Add();
                                    int j = 0;

                                    foreach (IXLCell cell in row.Cells(row.FirstCellUsed().Address.ColumnNumber,row.LastCellUsed().Address.ColumnNumber))
                                    {
                                        Texcel.Rows[Texcel.Rows.Count - 1][j] = cell.Value.ToString();
                                        j++;
                                    }

                                    gv2.DataSource = Texcel;
                                    gv2.DataBind();
                                    cmd.Value = "";
                                    filename.Value = "";

                                }
                            }*/
                        }
                    }
                }

                if (!laberror.Visible)
                {
                    cmd.Value = "";
                    filename.Value = "";
                }
            }

            llena_grid();
            cmd.Value = "";
            filename.Value = "";

        }

        private void llena_grid() {
            if (!Directory.Exists(System.Web.HttpContext.Current.Server.MapPath("~/excelfiles")))
            {
                Directory.CreateDirectory(System.Web.HttpContext.Current.Server.MapPath("~/excelfiles"));
                //System.Web.HttpContext.Current.Server.MapPath("~/img/lasfuentes/" + arch))
                //Directory.Delete(root);
            }

            DataTable tabla;
            tabla = new DataTable();
            tabla.Clear();
            tabla.Columns.Add("Archivo", typeof(string));
            string[] files = Directory.GetFiles(System.Web.HttpContext.Current.Server.MapPath("~/excelfiles"));

            foreach (var file in files)
            {
                //Response.Write(file.Replace(System.Web.HttpContext.Current.Server.MapPath("~/excelfiles/"),""));
                tabla.Rows.Add(file.Replace(System.Web.HttpContext.Current.Server.MapPath("~/excelfiles/"), ""));
            }

            gv.DataSource = tabla;
            gv.DataBind();
        }

        protected void b1_Click(object sender, EventArgs e)
        {
            try
            {
                if (Page.IsValid)
                {
                    if(tmensaje.Text.Trim() != "")
                    {
                        enviar_sms1(tmensaje.Text.Trim(), "");
                    }
                }
            }
            catch (Exception er)
            {
                Response.Write(er.ToString());
            }

        }

        protected void b2_Click(object sender, EventArgs e)
        {
            try
            {
                if (Page.IsValid)
                {
                    if (!fu1.HasFile)
                    {
                        laberror.Text = "No Hay Archivo";
                        laberror.Visible = true;
                        return;
                    }
                    if (fu1.FileContent.Length < 1L)
                    {
                        laberror.Text = "Tama\x00f1o De Archivo Vacio";
                        laberror.Visible = true;
                        return;
                    }
                    if (!(Path.GetExtension(fu1.FileName) == ".xls") && !(Path.GetExtension(fu1.FileName) == ".xlsx"))
                    {
                        laberror.Text = "Extensi\x00f3n De Archivo Diferente De xls o xlsx";
                        laberror.Visible = true;
                        return;
                    }

                    if (existeono(fu1.FileName))
                    {
                        laberror.Text = "Archivo Excel ya existe";
                        laberror.Visible = true;
                        return;
                    }
                    else
                    {
                        fu1.SaveAs(base.Server.MapPath(@"~/excelfiles/" + fu1.FileName));
                    }

                    llena_grid();
                }
            }
            catch (Exception er)
            {
                Response.Write(er.ToString());
                llena_grid();
            }
        }
        
        private bool existeono(String arch)
        {
            return File.Exists(System.Web.HttpContext.Current.Server.MapPath("~/excelfiles/" + arch));
        }

        protected void data_enlace(object sender, GridViewRowEventArgs e)
        {
            try
            {
                if (e.Row.DataItemIndex > -1)
                {
                    if (e.Row.DataItemIndex == 0)
                    {
                        gv.HeaderRow.Cells[0].Text = "archivos";
                        gv.HeaderRow.Cells[0].HorizontalAlign = HorizontalAlign.Left;
                    }

                    String ids = e.Row.Cells[0].Text.ToString();
                    Panel div = new Panel();
                    div.ID = "nek0_" + ids;
                    div.Controls.Add(new LiteralControl(e.Row.Cells[0].Text.Trim()));
                    e.Row.Cells[0].Text = "";
                    e.Row.Cells[0].Controls.Add(div);
                    div = null;
                }
            }
            catch (Exception er)
            {
                Response.Write(er.ToString());
            }
        }

        protected void data_enlace2(object sender, GridViewRowEventArgs e)
        {
            try
            {
                
            }
            catch (Exception er)
            {
                //Response.Write(er.ToString());
            }
        }

        public void enviar_sms1(String mensaje, String phones)
        {
            try
            {
                int i,j,k;
                String[] telefonos = Regex.Split(phones, ",");

                for (i = 0; i < telefonos.Length; i++)
                {
                    if (telefonos[i].Trim() != "")
                    {
                        enviar_sms2(mensaje,telefonos[i].Trim());
                        for (j=0;j<3000;j++) { k = 12; } 
                    }
                }

                Response.Write("Mensaje(s) Enviado(s)");
            }
            catch (Exception er)
            {
                Response.Write(er.ToString());
            }
        }

        public void enviar_sms2(String mensaje, String phone)
        {
            try
            {
                if (conectar_puerto("COM4"))
                {
                    System.Threading.Thread.Sleep(100);
                    puerto.Write("AT" + "\r\n");          //COMPRUEBA LA CONEXION CON EL MODEM
                    System.Threading.Thread.Sleep(30);
                    puerto.Write("AT+CMGF=1" + "\r\n");   //INDICA QUE VA A ENVIAR SMS
                    System.Threading.Thread.Sleep(30);
                    puerto.Write("AT+CSCS=" + (char)(34) + "GSM" + (char)(34) + "\r\n");   //MODO GSM
                    System.Threading.Thread.Sleep(30);
                    puerto.Write("AT+CMGS=" + (char)(34) + phone + (char)(34) + "\r\n"); //ENVIARA EL MENSAJE SIN ALMACENAMIENTO
                    System.Threading.Thread.Sleep(30);
                    puerto.Write(mensaje + (char)(26));   //ENVIA EL MENSAJE
                    System.Threading.Thread.Sleep(1500);
                    puerto.Close();
                }
                else Response.Write("No Abrió Puerto");
            }
            catch (Exception er)
            {
                puerto.Close();
                Response.Write(er.ToString());
            }
        }

        public bool conectar_puerto(String serial)
        {
            try
            {
                puerto = new SerialPort();
                puerto.PortName = serial;
                puerto.BaudRate = 9600;
                puerto.DataBits = 8;
                puerto.Parity = Parity.None;
                puerto.Open();
                return true;
            }
            catch
            {
                return false;
            }
        }




    }
}