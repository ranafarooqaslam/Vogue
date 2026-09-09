using System;
using System.Web.UI;
using BusinessLayer;
using System.Data;
using System.Web.UI.WebControls;

public partial class ReportOrderLedger : System.Web.UI.Page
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
        DataTable dtOrderDetail = clsOrder.GetOrderLedger(Convert.ToInt32(hfOrderID.Value));
        Session.Add("dtOrderDetail", dtOrderDetail);
        rptOrder.DataSource = dtOrderDetail.DefaultView.ToTable(true, "intProductID", "strProductName");
        rptOrder.DataBind();        
    }

    protected void rptOrder_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            Repeater rptDetail = (Repeater)e.Item.FindControl("rptDetail");
            HiddenField hfProductID = (HiddenField)e.Item.FindControl("hfProductID");

            DataTable dtOrderDetail = (DataTable)Session["dtOrderDetail"];
            DataTable dtDetail = dtOrderDetail.Clone();

            foreach (DataRow dr in dtOrderDetail.Rows)
            {
                if (hfProductID.Value == dr["intProductID"].ToString())
                {
                    dtDetail.ImportRow(dr);
                }
            }
            rptDetail.DataSource = dtDetail;
            rptDetail.DataBind();
        }
    }
}