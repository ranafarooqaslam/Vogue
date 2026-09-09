using System;
using System.Data;
using BusinessLayer;

public partial class ReportSendToShop : System.Web.UI.Page
{
    OrderController clsOrder = new OrderController();

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if (Session["UserID"] == null)
            {
                Response.Redirect("Login.aspx");
            }
            this.lblDateTime.Text = System.DateTime.Now.ToString("dd-MMM-yyyy hh:mm:ss tt");
            this.GetOrders();
        }
    }

    private void GetOrders()
    {
        DataTable dtOrder = clsOrder.GetOrderDetail(0, 6);
        rptCustomer.DataSource = dtOrder;
        rptCustomer.DataBind();
    }
}