using System;
using System.Data;
using System.Web.UI;
using BusinessLayer;
using System.Web.UI.WebControls;

public partial class AddIssueOrder : System.Web.UI.Page
{
    OrderController clsOrder = new OrderController();
    IssueOrderController clsIssueOrder = new IssueOrderController();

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
        try
        {
            hfOrderStatus.Value = "0";
            DataTable dtOrderDetail = clsOrder.GetWorkerOrderDetail(Convert.ToInt32(hfOrderID.Value), Convert.ToInt32(hfWorkerID.Value));
            rpProduct.DataSource = dtOrderDetail;
            rpProduct.DataBind();
            if (dtOrderDetail.Rows.Count > 0)
            {
                hfOrderStatus.Value = dtOrderDetail.Rows[0]["Status"].ToString();
            }
        }
        catch (Exception ex)
        {
            
        }        
    }
        
    protected void btnAdd_Click(object sender, EventArgs e)
    {
        bool flag = false;
        foreach (RepeaterItem ri in rpProduct.Items)
        {
            CheckBox cbSelect = (CheckBox)ri.FindControl("cbSelect");
            TextBox txtQuntity = (TextBox)ri.FindControl("txtQuntity");
            if (cbSelect.Checked)
            {
                int Quantity = 0;

                try
                {
                    Quantity = Convert.ToInt32(txtQuntity.Text);
                }
                catch (Exception ex)
                {
                    Quantity = 0;
                }

                if (Quantity > 0)
                {
                    flag = true;
                    break;
                }
            }
        }

        if (!flag)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "msg", "javascript:alert('No product selected or no quantity entered.')", true);
            return;
        }

        if (rpProduct.Items.Count > 0)
        {
            int IssueOrderID = 0;
            if (hfOrderStatus.Value == "1")
            {
                IssueOrderID = clsIssueOrder.InsertIssueOrder(Convert.ToInt32(hfOrderID.Value), System.DateTime.Now.Date);
                if (IssueOrderID > 0)
                {
                    flag = true;
                    foreach (RepeaterItem ri in rpProduct.Items)
                    {
                        CheckBox cbSelect = (CheckBox)ri.FindControl("cbSelect");
                        HiddenField hfProductID = (HiddenField)ri.FindControl("hfProductID");
                        HiddenField hfOrderDetailID = (HiddenField)ri.FindControl("hfOrderDetailID");
                        TextBox txtQuntity = (TextBox)ri.FindControl("txtQuntity");
                        if (cbSelect.Checked)
                        {
                            int Quantity = 0;

                            try
                            {
                                Quantity = Convert.ToInt32(txtQuntity.Text);
                            }
                            catch (Exception ex)
                            {
                                Quantity = 0;
                            }

                            if (Quantity > 0)
                            {
                                flag = clsIssueOrder.InsertIssueOrderDetail(IssueOrderID, Convert.ToInt32(hfWorkerID.Value), Convert.ToInt32(hfProductID.Value), Quantity, Convert.ToInt32(hfOrderDetailID.Value));
                            }
                        }
                    }
                }
            }
            else // Return Order    
            {
                IssueOrderID = clsIssueOrder.InsertIssueOrder2(Convert.ToInt32(hfOrderID.Value));
                if (IssueOrderID > 0)
                {
                    flag = true;
                    foreach (RepeaterItem ri in rpProduct.Items)
                    {
                        CheckBox cbSelect = (CheckBox)ri.FindControl("cbSelect");
                        HiddenField hfProductID = (HiddenField)ri.FindControl("hfProductID");
                        HiddenField hfOrderDetailID = (HiddenField)ri.FindControl("hfOrderDetailID");
                        TextBox txtQuntity = (TextBox)ri.FindControl("txtQuntity");
                        if (cbSelect.Checked)
                        {
                            int Quantity = 0;

                            try
                            {
                                Quantity = Convert.ToInt32(txtQuntity.Text);
                            }
                            catch (Exception ex)
                            {
                                Quantity = 0;
                            }

                            if (Quantity > 0)
                            {
                                flag = clsIssueOrder.InsertIssueOrderDetail2(IssueOrderID, Convert.ToInt32(hfWorkerID.Value), Convert.ToInt32(hfProductID.Value), Quantity, Convert.ToInt32(hfOrderDetailID.Value));
                            }
                        }
                    }
                }
            }
        }

        if (flag)
        {
            Session.Remove("WorkerShopID");
            Response.Redirect("Order.aspx");
        }
    }
    
    protected void rpProduct_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            TextBox txtQuntity = (TextBox) e.Item.FindControl("txtQuntity");
            HiddenField hfQuantity = (HiddenField) e.Item.FindControl("hfQuantity");
            string strScript = "validateQuantity(" + txtQuntity.ClientID + "," + hfQuantity.Value + ");";
            txtQuntity.Attributes.Add("onchange", strScript);
            txtQuntity.Attributes.Add("onblur", strScript);
        }
    }
}