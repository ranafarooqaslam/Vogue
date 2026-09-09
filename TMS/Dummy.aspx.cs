using System;
using System.Data;
using System.IO;
using BusinessLayer;

public partial class Dummy : System.Web.UI.Page
{
    ReceiveOrderController clsReceive = new ReceiveOrderController();
    OrderController clsOrder = new OrderController();

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if (Session["WorkerShopID"] != null)
            {
                if (Session["ReportType"].ToString() == "1")
                {
                    ShowWorkerReceive();
                }
                else if (Session["ReportType"].ToString() == "2")
                {
                    ShowSendShop();
                }
            }
        }
    }

    private void ShowWorkerReceive()
    {
        string pdFileName = "WorkerReceive.pdf";
        DataTable dtWorker = clsReceive.GetWorkerRecive(1, Session["WorkerShopID"].ToString());
        if (dtWorker.Rows.Count > 0)
        {
            try
            {
                CrystalDecisions.CrystalReports.Engine.ReportDocument CrpReport = new CrystalDecisions.CrystalReports.Engine.ReportDocument();
                CrpReport = new BusinessLayer.Reports.crpWorker();
                CrpReport.SetDataSource(dtWorker);
                CrpReport.Refresh();
                pdFileName = AppDomain.CurrentDomain.BaseDirectory + @"\Docs\" + pdFileName;
                CrpReport.SetDatabaseLogon(System.Configuration.ConfigurationManager.AppSettings["dbUser"].ToString(), System.Configuration.ConfigurationManager.AppSettings["dbPass"].ToString(), System.Configuration.ConfigurationManager.AppSettings["dbServer"].ToString(), System.Configuration.ConfigurationManager.AppSettings["dbName"].ToString());
                CrpReport.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, pdFileName);

            }
            catch (Exception ex)
            {

            }
            DownLoadFile(pdFileName);
        }
    }

    private void ShowSendShop()
    {
        string pdFileName = "SendToShop.pdf";
        DataTable dtShop = clsReceive.GetWorkerRecive(2, Session["WorkerShopID"].ToString());
        if (dtShop.Rows.Count > 0)
        {
            try
            {
                CrystalDecisions.CrystalReports.Engine.ReportDocument CrpReport = new CrystalDecisions.CrystalReports.Engine.ReportDocument();
                CrpReport = new BusinessLayer.Reports.crpShop();
                CrpReport.SetDataSource(dtShop);
                CrpReport.Refresh();
                pdFileName = AppDomain.CurrentDomain.BaseDirectory + @"\Docs\" + pdFileName;
                CrpReport.SetDatabaseLogon(System.Configuration.ConfigurationManager.AppSettings["dbUser"].ToString(), System.Configuration.ConfigurationManager.AppSettings["dbPass"].ToString(), System.Configuration.ConfigurationManager.AppSettings["dbServer"].ToString(), System.Configuration.ConfigurationManager.AppSettings["dbName"].ToString());
                CrpReport.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, pdFileName);

            }
            catch (Exception ex)
            {

            }
            DownLoadFile(pdFileName);
        }
    }
    
    private void DownLoadFile(string path)
    {
        FileInfo fi = new FileInfo(path);
        if (fi.Exists)
        {
            long sz = fi.Length;
            Response.ClearContent();
            Response.ContentType = MimeType(Path.GetExtension(path));
            Response.AddHeader("Content-Disposition", string.Format("attachment; filename = {0}", System.IO.Path.GetFileName(path)));
            Response.AddHeader("Content-Length", sz.ToString("F0"));
            Response.TransmitFile(path);
            Response.End();
        }
        else
        {

        }

    }

    public static string MimeType(string Extension)
    {
        string mime = "application/octetstream";
        if (string.IsNullOrEmpty(Extension))
            return mime;
        string ext = Extension.ToLower();
        Microsoft.Win32.RegistryKey rk = Microsoft.Win32.Registry.ClassesRoot.OpenSubKey(ext);
        if (rk != null && rk.GetValue("Content Type") != null)
            mime = rk.GetValue("Content Type").ToString();
        return mime;
    }
}