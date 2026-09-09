using System;
using System.Web.UI;
using BusinessLayer;
using System.Data;
using System.Web.UI.WebControls;

public partial class ReportCustomerOrderHistory : System.Web.UI.Page
{
    OrderController clsOrder = new OrderController();
    ReceiveOrderController clsReceiveOrder = new ReceiveOrderController();

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if (Session["UserID"] == null)
            {
                Response.Redirect("Login.aspx");
            }
        }
    }

    protected void btnDummay_Click(object sender, EventArgs e)
    {
        DataTable dtOrderDetail = clsOrder.GetOrders(Convert.ToInt32(hfCustomerID.Value), 6);        
        rptOrderDetail.DataSource = dtOrderDetail;
        rptOrderDetail.DataBind();        
    }
}