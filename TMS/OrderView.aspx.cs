using System;
using BusinessLayer;
using System.Data;

public partial class OrderView : System.Web.UI.Page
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
            this.GetOrders();
        }
    }

    protected void rptOrder_ItemCommand(object source, System.Web.UI.WebControls.RepeaterCommandEventArgs e)
    {
        if (e.CommandName == "del")
        {

            DataTable exist = clsOrder.GetOrders(Convert.ToInt32(e.CommandArgument), 2);
                if (exist.Rows.Count > 0)
                {
                    System.Web.UI.ScriptManager.RegisterStartupScript(this, GetType(), "msg", "alert('Order cannot be deleted!');", true);

                }
                else
                {
                    if (clsOrder.DeleteOrder(Convert.ToInt32(e.CommandArgument)))
                    {
                        this.GetOrders();
                    }
                    else
                    {
                        System.Web.UI.ScriptManager.RegisterStartupScript(this, GetType(), "msg", "alert('some error occurred!');", true);
                    }
                }
        }
    }

    private void GetOrders()
    {
        DataTable dtOrder = clsOrder.GetOrders(0, 1);
        Session.Add("dtOrder", dtOrder);
        rptOrder.DataSource = dtOrder.DefaultView.ToTable(true, "ManualOrderNo", "strCustomerName", "dtTryDate", "dtDeliveryDate", "strImagePath", "intID");
        rptOrder.DataBind();
    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        if (txtSearch.Text.Length > 0)
        {
            rptOrder.DataSource = clsOrder.GetOrders(txtSearch.Text, 1);
            rptOrder.DataBind();
        }
        else
        {
            rptOrder.DataSource = clsOrder.GetOrders(0, 1);
            rptOrder.DataBind();
        }
    }

    protected void rptOrder_ItemDataBound(object sender, System.Web.UI.WebControls.RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == System.Web.UI.WebControls.ListItemType.Item || e.Item.ItemType == System.Web.UI.WebControls.ListItemType.AlternatingItem)
        {
            System.Web.UI.WebControls.HiddenField hfOrderID = (System.Web.UI.WebControls.HiddenField)e.Item.FindControl("hfOrderID");
            System.Web.UI.WebControls.Repeater rptDetail = (System.Web.UI.WebControls.Repeater)e.Item.FindControl("rptDetail");
            DataTable dtOrder = (DataTable)Session["dtOrder"];
            DataTable dtDetail = dtOrder.Clone();

            foreach (DataRow dr in dtOrder.Rows)
            {
                if (hfOrderID.Value == dr["intID"].ToString())
                {
                    dtDetail.ImportRow(dr);
                }
            }

            rptDetail.DataSource = dtDetail;
            rptDetail.DataBind();
        }
    }
}