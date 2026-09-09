using System;
using System.Data;
using System.Web.UI;
using BusinessLayer;
using System.Web.UI.WebControls;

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
                Response.Redirect("Login.aspx");
            }
            else
            {
                Session.Add("Type", rblType.SelectedValue);                
            }

            this.GetProducts();
        }
    }

    protected void btnDummay_Click(object sender, EventArgs e)
    {
        try
        {
            if (rblType.SelectedValue == "1")
            {
                DataTable dtTracking2 = clsOrder.GetOrderLedger(Convert.ToInt32(hfSearchID.Value));
                Session.Add("dtTracking2", dtTracking2);
                rptOrder2.DataSource = dtTracking2.DefaultView.ToTable(true, "intProductID", "strProductName");
                rptOrder2.DataBind();        
            }
            else
            {
                DataTable dtTracking = clsOrder.GetOrderTracking(Convert.ToInt32(hfSearchID.Value), Convert.ToInt32(rblType.SelectedValue));
                Session.Add("dtTracking", dtTracking);
                rpOrder.DataSource = dtTracking.DefaultView.ToTable(true, "ManualOrderNo", "strCustomerName", "intID");
                rpOrder.DataBind();
            }
        }
        catch (Exception ex)
        {

        }
    }

    protected void rpOrder_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            try
            {
                Repeater rpProduct = (Repeater)e.Item.FindControl("rpProduct");
                HiddenField hfOrderID = (HiddenField)e.Item.FindControl("hfOrderID");

                DataTable dtTracking = (DataTable)Session["dtTracking"];
                DataTable dtProduct = dtTracking.Clone();

                foreach (DataRow dr in dtTracking.Rows)
                {
                    if (hfOrderID.Value == dr["intID"].ToString())
                    {
                        dtProduct.ImportRow(dr);
                    }
                }
                rpProduct.DataSource = dtProduct;
                rpProduct.DataBind();
            }
            catch (Exception ex)
            {

            }
        }
    }

    protected void rptOrder2_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            Repeater rptDetail = (Repeater)e.Item.FindControl("rptDetail");
            HiddenField hfProductID = (HiddenField)e.Item.FindControl("hfProductID");

            DataTable dtTracking2 = (DataTable)Session["dtTracking2"];
            DataTable dtDetail = dtTracking2.Clone();

            foreach (DataRow dr in dtTracking2.Rows)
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

    protected void rblType_SelectedIndexChanged(object sender, EventArgs e)
    {
        lblFrom.Visible = false;
        lblTo.Visible = false;
        txtDateFrom.Visible = false;
        txtDateTo.Visible = false;
        cbProduct.Visible = false;
        cblProduct.Visible = false;
        btnShow.Visible = false;
        txtSearch.Visible = true;
        lblTitle.Visible = true;
        txtDateFrom.Text = string.Empty;
        txtDateTo.Text = string.Empty;
        rpOrder.DataSource = null;       
        rpOrder.DataBind();
        rptOrder2.DataSource = null;
        rptOrder2.DataBind();
        txtSearch.Text = string.Empty;
        Session.Add("Type", rblType.SelectedValue);
        if (rblType.SelectedValue == "4")
        {
            txtSearch.Visible = false;
            lblTitle.Visible = false;
            cbProduct.Visible = true;
            cblProduct.Visible = true;
            btnShow.Visible = true;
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

                DataTable dtTracking = clsOrder.GetOrderTracking(strProductIDs, 3, DateTime.Now, DateTime.Now);
                Session.Add("dtTracking", dtTracking);
                rpOrder.DataSource = dtTracking.DefaultView.ToTable(true, "ManualOrderNo", "strCustomerName", "intID");
                rpOrder.DataBind();
            }
            catch (Exception ex)
            {

            }
        }
        else if (rblType.SelectedValue == "5" || rblType.SelectedValue == "6")
        {
            txtSearch.Visible = false;
            lblTitle.Visible = false;
            lblFrom.Visible = true;
            lblTo.Visible = true;
            txtDateFrom.Visible = true;
            txtDateTo.Visible = true;
            cbProduct.Visible = true;
            cblProduct.Visible = true;
            btnShow.Visible = true;
        }
    }

    protected void btnShow_Click(object sender, EventArgs e)
    {
        try
        {
            string strProductIDs = string.Empty;
            int TypeID = 1;
            foreach (ListItem li in cblProduct.Items)
            {
                if (li.Selected)
                {
                    strProductIDs += li.Value + ",";
                }
            }
            if (rblType.SelectedValue == "4")
            {
                TypeID = 3;
            }
            else if (rblType.SelectedValue == "6")
            {
                TypeID = 2;
            }
            if (TypeID == 3)
            {
                DataTable dtTracking = clsOrder.GetOrderTracking(strProductIDs, TypeID, DateTime.Now, DateTime.Now);
                Session.Add("dtTracking", dtTracking);
                rpOrder.DataSource = dtTracking.DefaultView.ToTable(true, "ManualOrderNo", "strCustomerName", "intID");
                rpOrder.DataBind();
            }
            else
            {
                DataTable dtTracking = clsOrder.GetOrderTracking(strProductIDs, TypeID, Convert.ToDateTime(txtDateFrom.Text), Convert.ToDateTime(txtDateTo.Text + " 23:59:59"));
                Session.Add("dtTracking", dtTracking);
                rpOrder.DataSource = dtTracking.DefaultView.ToTable(true, "ManualOrderNo", "strCustomerName", "intID");
                rpOrder.DataBind();
            }
        }
        catch (Exception ex)
        {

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
}