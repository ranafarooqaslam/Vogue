using System;
using System.Web.UI;
using BusinessLayer;
using System.Data;
using System.Web.UI.WebControls;

public partial class SendToShop : System.Web.UI.Page
{
    OrderController clsOrder = new OrderController();
    ShopController clsShop = new ShopController();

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
                this.LoadGrid();
            }
        }
    }

    private void LoadGrid()
    {
        DataTable dtOrderDetail = clsOrder.GetOrderDetail(0,5);
        Session.Add("dtOrderDetail", dtOrderDetail);
        rptOrderDetail.DataSource = dtOrderDetail.DefaultView.ToTable(true,"ManualOrderNo","intID","Status");
        rptOrderDetail.DataBind();
    }

    protected void rptOrderDetail_ItemDataBound(object sender, System.Web.UI.WebControls.RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == System.Web.UI.WebControls.ListItemType.Item || e.Item.ItemType == System.Web.UI.WebControls.ListItemType.AlternatingItem)
        {
            System.Web.UI.WebControls.Repeater rptWorker = (System.Web.UI.WebControls.Repeater)e.Item.FindControl("rptWorker");
            System.Web.UI.WebControls.HiddenField hfReceiveOrderID = (System.Web.UI.WebControls.HiddenField)e.Item.FindControl("hfReceiveOrderID");
            
            DataTable dtOrderDetail = (DataTable)Session["dtOrderDetail"];
            DataTable dtWorker = dtOrderDetail.Clone();

            foreach (DataRow dr in dtOrderDetail.Rows)
            {
                if (hfReceiveOrderID.Value == dr["intID"].ToString())
                {
                    dtWorker.ImportRow(dr);
                }
            }

            rptWorker.DataSource = dtWorker;
            rptWorker.DataBind();
        }
    }

    protected void rptWorker_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            TextBox txtQuntity = (TextBox)e.Item.FindControl("txtQuntity");
            HiddenField hfQuantity = (HiddenField)e.Item.FindControl("hfQuantity");
            string strScript = "validateQuantity(" + txtQuntity.ClientID + "," + hfQuantity.Value + ");";
            txtQuntity.Attributes.Add("onchange", strScript);
            txtQuntity.Attributes.Add("onblur", strScript);
        }
    }

    protected void btnAdd_Click(object sender, EventArgs e)
    {
        Session.Remove("WorkerShopID");
        string strWorkerShopID = string.Empty;
        bool flag = false;
        int QtyFinished = 0;
        foreach (RepeaterItem ri in rptOrderDetail.Items)
        {
            Repeater rptWorker = (Repeater)ri.FindControl("rptWorker");
            foreach (RepeaterItem ri2 in rptWorker.Items)
            {
                TextBox txtQuntity = (TextBox)ri2.FindControl("txtQuntity");
                CheckBox cbSelect = (CheckBox)ri2.FindControl("cbSelect");
                if (cbSelect.Checked)
                {
                    int Quantity = 0;

                    try
                    {
                        Quantity = Convert.ToInt32(txtQuntity.Text);
                        QtyFinished += Quantity;
                    }
                    catch (Exception ex)
                    {
                        Quantity = 0;
                    }

                    if (Quantity > 0)
                    {
                        flag = true;
                    }
                }
            }
        }

        if (!flag)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "msg", "javascript:alert('No product selected or no quantity entered.')", true);
            return;
        }

        if (rptOrderDetail.Items.Count > 0)
        {
            int ShopID = 0;
            flag = true;

            foreach (RepeaterItem ri in rptOrderDetail.Items)
            {
                Repeater rptWorker = (Repeater)ri.FindControl("rptWorker");
                HiddenField hfReceiveOrderID = (HiddenField)ri.FindControl("hfReceiveOrderID");
                HiddenField hfOrderStatus = (HiddenField)ri.FindControl("hfOrderStatus");
                
                foreach (RepeaterItem ri2 in rptWorker.Items)
                {
                    TextBox txtQuntity = (TextBox)ri2.FindControl("txtQuntity");
                    CheckBox cbSelect = (CheckBox)ri2.FindControl("cbSelect");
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
                            if (hfOrderStatus.Value == "1")
                            {
                                ShopID = clsShop.InsertShop(Convert.ToInt32(hfReceiveOrderID.Value), System.DateTime.Now.Date);
                                strWorkerShopID += ShopID.ToString() + ",";
                            }
                            else
                            {
                                ShopID = clsShop.InsertShop2(Convert.ToInt32(hfReceiveOrderID.Value), System.DateTime.Now.Date);
                                strWorkerShopID += ShopID.ToString() + ",";
                            }
                            break;
                        }
                    }
                }

                foreach (RepeaterItem ri2 in rptWorker.Items)
                {
                    HiddenField hfProductID = (HiddenField)ri2.FindControl("hfProductID");
                    HiddenField hfOrderDetailID = (HiddenField)ri2.FindControl("hfOrderDetailID");
                    TextBox txtQuntity = (TextBox)ri2.FindControl("txtQuntity");
                    CheckBox cbSelect = (CheckBox)ri2.FindControl("cbSelect");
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
                            if (hfOrderStatus.Value == "1")
                            {
                                flag = clsShop.InsertShopDetail(ShopID, Convert.ToInt32(hfProductID.Value), Quantity, Convert.ToInt32(hfOrderDetailID.Value));
                            }
                            else
                            {
                                flag = clsShop.InsertShopDetail2(ShopID, Convert.ToInt32(hfProductID.Value), Quantity, Convert.ToInt32(hfOrderDetailID.Value));
                            }
                        }
                    }
                }
            }
        }

        if (flag)
        {
            this.LoadGrid();
            if (QtyFinished > 0)
            {
                Session.Add("WorkerShopID", strWorkerShopID);
                Session.Add("ReportType", "2");
                string url = "'Dummy.aspx'";
                string script = "<script language='JavaScript' type='text/javascript'> window.open(" + url + ",\"Link\",\"toolbar=0,location=0,directories=0,status=0,menubar=0,scrollbars=1,resizable=1,width=800,height=600,left=10,top=10\");</script>";
                Type cstype = this.GetType();
                ClientScriptManager cs = Page.ClientScript;
                cs.RegisterStartupScript(cstype, "OpenWindow", script);
            }            
        }
    }
}