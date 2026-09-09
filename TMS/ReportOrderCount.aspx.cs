using System;
using System.Data;
using System.Web.UI;
using BusinessLayer;
using System.Web.UI.WebControls;
using System.IO;
using System.Web;

public partial class ReportOrderTracking : System.Web.UI.Page
{
    OrderController clsOrder = new OrderController();
    IssueOrderController clsIssueOrder = new IssueOrderController();
    ProductController clsProduct = new ProductController();

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if (Session["UserID"] == null)
            {
                ClearCrystalReportsTempFiles();
                Response.Redirect("Login.aspx");
            }
            GetProducts();
        }
    }

    private void GetProducts()
    {
        DataTable dtProduct = clsProduct.GetProducts(0);
        cblProduct.DataValueField = "intID";
        cblProduct.DataTextField = "strProductName";
        cblProduct.DataSource = dtProduct;
        cblProduct.DataBind();
        foreach (ListItem li in cblProduct.Items)
        {
            li.Selected = true;
        }
    }

    protected void btnShow_Click(object sender, EventArgs e)
    {
        try
        {
            string strProductIDs = string.Empty;
            foreach (ListItem li in cblProduct.Items)
            {
                if (li.Selected)
                {
                    strProductIDs += li.Value + ",";
                }
            }

            if (txtDateFrom.Text.Length > 0 && txtDateTo.Text.Length > 0)
            {
                ShowOrderCount(Convert.ToDateTime(txtDateFrom.Text), Convert.ToDateTime(txtDateTo.Text),strProductIDs);
            }
            else
            {
                ShowOrderCount(Convert.ToDateTime(System.DateTime.Now), Convert.ToDateTime(System.DateTime.Now), strProductIDs);
            }
        }
        catch (Exception ex)
        {

        }
    }

    private void ShowOrderCount(DateTime dtFrom, DateTime dtTo, string strProduct)
    {
        string pdFileName = "ShowOrderCount.pdf";
        int ParamType = 1;
        if (rblType.SelectedItem.Value == "4")
        {
            ParamType = 2;
        }
        DataTable dtShop = clsOrder.GetOrderCount(ParamType, dtFrom, dtTo,strProduct);
        if (dtShop.Rows.Count > 0)
        {
            try
            {
                CrystalDecisions.CrystalReports.Engine.ReportDocument CrpReport = new CrystalDecisions.CrystalReports.Engine.ReportDocument();
                CrpReport = new BusinessLayer.Reports.crpOrderCount();
                CrpReport.SetDataSource(dtShop);
                CrpReport.Refresh();

                if (ParamType == 1)
                {
                    CrpReport.SetParameterValue("ReportName", "Order Count Report (By Delivery Date)");
                }
                else
                {
                    CrpReport.SetParameterValue("ReportName", "Order Count Report (By Try Date)");
                }
                CrpReport.SetParameterValue("dtFrom", dtFrom);
                CrpReport.SetParameterValue("dtTo", dtTo);
                CrpReport.SetDatabaseLogon(System.Configuration.ConfigurationManager.AppSettings["dbUser"].ToString(), System.Configuration.ConfigurationManager.AppSettings["dbPass"].ToString(), System.Configuration.ConfigurationManager.AppSettings["dbServer"].ToString(), System.Configuration.ConfigurationManager.AppSettings["dbName"].ToString());
                Response.ClearContent();
                Response.ClearHeaders();
                Response.Clear();
                Response.Cache.SetCacheability(HttpCacheability.NoCache);
                Response.Cache.SetNoStore();
                CrpReport.ExportToHttpResponse(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat,Response,true,"ShowOrderCount");
                Response.End();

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

    private void ClearCrystalReportsTempFiles()
    {
        try
        {
            string tempPath = Path.GetTempPath();
            string[] tempFiles = Directory.GetFiles(tempPath, "*.rpt");
            foreach (string file in tempFiles)
            {
                try
                {
                    File.Delete(file);
                }
                catch { }
            }

            // Clear Crystal Reports viewer temp files
            string crystalTempPath = Path.Combine(tempPath, "CrystalReports");
            if (Directory.Exists(crystalTempPath))
            {
                foreach (string file in Directory.GetFiles(crystalTempPath, "*.rpt"))
                {
                    try
                    {
                        File.Delete(file);
                    }
                    catch { }
                }
            }
        }
        catch { }
    }
}