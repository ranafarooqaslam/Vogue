using System;
using BusinessLayer;
using System.Data;

public partial class IssueOrder : System.Web.UI.Page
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
            this.GetIssueOrders();
        }
    }

    private void GetIssueOrders()
    {
        DataTable dtOrder = clsOrder.GetOrderDetail(0, 2);
        Session.Add("dtOrder", dtOrder);

        rptIssueOrder.DataSource = dtOrder.DefaultView.ToTable(true, "intOrderID", "strCustomerName", "ManualOrderNo");
        rptIssueOrder.DataBind();
    }

    protected void rptIssueOrder_ItemDataBound(object sender, System.Web.UI.WebControls.RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == System.Web.UI.WebControls.ListItemType.Item || e.Item.ItemType == System.Web.UI.WebControls.ListItemType.AlternatingItem)
        {
            System.Web.UI.WebControls.Repeater rptIssueOrderDetail = (System.Web.UI.WebControls.Repeater)e.Item.FindControl("rptIssueOrderDetail");
            System.Web.UI.WebControls.HiddenField hfOrderID = (System.Web.UI.WebControls.HiddenField)e.Item.FindControl("hfOrderID");
          

            DataTable dtOrder = (DataTable)Session["dtOrder"];
            DataTable dtOrderDetail = dtOrder.Clone();

            foreach (DataRow dr in dtOrder.Rows)
            {
                if (hfOrderID.Value == dr["intOrderID"].ToString())
                {
                    dtOrderDetail.ImportRow(dr);
                }
            }

            rptIssueOrderDetail.DataSource = dtOrderDetail;
            rptIssueOrderDetail.DataBind();
        }
    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        if (txtSearch.Text.Length > 0)
        {
            rptIssueOrder.DataSource = clsOrder.GetOrders(txtSearch.Text, 3).DefaultView.ToTable(true, "intOrderID", "strCustomerName", "ManualOrderNo"); ;
            rptIssueOrder.DataBind();
        }
        else
        {
            rptIssueOrder.DataSource = clsOrder.GetOrders(0, 3).DefaultView.ToTable(true, "intOrderID", "strCustomerName", "ManualOrderNo"); ;
            rptIssueOrder.DataBind();
        }
    }
}