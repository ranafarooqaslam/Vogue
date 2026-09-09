using System;
using System.Web.UI;
using BusinessLayer;
using System.Data;
using System.Web.UI.WebControls;

public partial class AddRecieveOrder : System.Web.UI.Page
{
    OrderController clsOrder = new OrderController();
    ReceiveOrderController clsReceiveOrder = new ReceiveOrderController();

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            Session.Remove("WorkerShopID");
            if (Session["UserID"] == null)
            {
                Response.Redirect("Login.aspx");
            }
        }
    }

    protected void btnDummay_Click(object sender, EventArgs e)
    {
        DataTable dtOrderDetail = clsOrder.GetOrderDetail(Convert.ToInt32(hfWorkerID.Value), 3);
        Session.Add("dtOrderDetail", dtOrderDetail);
        rptOrderDetail.DataSource = dtOrderDetail.DefaultView.ToTable(true, "intID", "intOrderID", "ManualOrderNo");
        rptOrderDetail.DataBind();
        if (dtOrderDetail.Rows.Count > 0)
        {
            hfOrderStatus.Value = dtOrderDetail.Rows[0]["Status"].ToString();
        }
    }

    protected void rptOrderDetail_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == System.Web.UI.WebControls.ListItemType.Item || e.Item.ItemType == System.Web.UI.WebControls.ListItemType.AlternatingItem)
        {
            System.Web.UI.WebControls.Repeater rptWorker = (System.Web.UI.WebControls.Repeater)e.Item.FindControl("rptWorker");
            System.Web.UI.WebControls.HiddenField hfIssueOrderID = (System.Web.UI.WebControls.HiddenField)e.Item.FindControl("hfIssueOrderID");
            
            DataTable dtOrderDetail = (DataTable)Session["dtOrderDetail"];
            DataTable dtWorker = dtOrderDetail.Clone();

            foreach (DataRow dr in dtOrderDetail.Rows)
            {
                if (hfIssueOrderID.Value == dr["intID"].ToString())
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
            TextBox txtQuntity2 = (TextBox)e.Item.FindControl("txtQuntity2");
            HiddenField hfQuantity = (HiddenField)e.Item.FindControl("hfQuantity");
            string strScript = "validateQuantity(" + txtQuntity.ClientID + "," + txtQuntity2.ClientID + "," + hfQuantity.Value + ");";
            txtQuntity.Attributes.Add("onchange", strScript);
            txtQuntity.Attributes.Add("onblur", strScript);
            txtQuntity2.Attributes.Add("onchange", strScript);
            txtQuntity2.Attributes.Add("onblur", strScript);
        }
    }
        
    protected void btnAdd_Click(object sender, EventArgs e)
    {
        bool flag = false;
        int QtyFinished = 0;
        Session.Remove("WorkerShopID");
        foreach (RepeaterItem ri in rptOrderDetail.Items)
        {
            Repeater rptWorker = (Repeater)ri.FindControl("rptWorker");            
            foreach (RepeaterItem ri2 in rptWorker.Items)
            {
                int Quantity = 0;
                int Quantity2 = 0;

                TextBox txtQuntity = (TextBox)ri2.FindControl("txtQuntity");
                TextBox txtQuntity2 = (TextBox)ri2.FindControl("txtQuntity2");
                
                try
                {
                    Quantity = Convert.ToInt32(txtQuntity.Text);
                }
                catch (Exception ex)
                {
                    Quantity = 0;
                }

                try
                {
                    Quantity2 = Convert.ToInt32(txtQuntity2.Text);
                }
                catch (Exception ex)
                {
                    Quantity2 = 0;
                }

                if (Quantity > 0 || Quantity2 > 0)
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

        if (rptOrderDetail.Items.Count > 0)
        {
            if (hfOrderStatus.Value == "1")
            {
                int ReceiveOrderID = 0;
                ReceiveOrderID = clsReceiveOrder.InsertReceiveOrder(Convert.ToInt32(hfWorkerID.Value), System.DateTime.Now.Date);
                if (ReceiveOrderID > 0)
                {
                    Session.Add("WorkerShopID", ReceiveOrderID);
                    flag = true;
                    foreach (RepeaterItem ri in rptOrderDetail.Items)
                    {
                        Repeater rptWorker = (Repeater)ri.FindControl("rptWorker");
                        HiddenField hfIssueOrderID = (HiddenField)ri.FindControl("hfIssueOrderID");
                        HiddenField hfOrderID = (HiddenField)ri.FindControl("hfOrderID");

                        foreach (RepeaterItem ri2 in rptWorker.Items)
                        {
                            HiddenField hfProductID = (HiddenField)ri2.FindControl("hfProductID");
                            HiddenField hfOrderDetailID = (HiddenField)ri2.FindControl("hfOrderDetailID");
                            TextBox txtQuntity = (TextBox)ri2.FindControl("txtQuntity");
                            TextBox txtQuntity2 = (TextBox)ri2.FindControl("txtQuntity2");

                            int Quantity = 0;
                            int Quantity2 = 0;
                            try
                            {
                                Quantity = Convert.ToInt32(txtQuntity.Text);
                                QtyFinished += Quantity;
                            }
                            catch (Exception ex)
                            {
                                Quantity = 0;
                            }

                            try
                            {
                                Quantity2 = Convert.ToInt32(txtQuntity2.Text);
                            }
                            catch (Exception ex)
                            {
                                Quantity2 = 0;
                            }

                            if (Quantity + Quantity2 > 0)
                            {
                                flag = clsReceiveOrder.InsertReceiveOrderDetail(ReceiveOrderID, Convert.ToInt32(hfIssueOrderID.Value), Convert.ToInt32(hfOrderID.Value), Convert.ToInt32(hfWorkerID.Value), Convert.ToInt32(hfProductID.Value), Quantity, Quantity2, Convert.ToInt32(hfOrderDetailID.Value));
                            }
                        }
                    }
                }
            }
            else
            {
                int ReceiveOrderID = 0;
                ReceiveOrderID = clsReceiveOrder.InsertReceiveOrder2(Convert.ToInt32(hfWorkerID.Value), System.DateTime.Now.Date);
                if (ReceiveOrderID > 0)
                {
                    Session.Add("WorkerShopID", ReceiveOrderID);
                    flag = true;
                    foreach (RepeaterItem ri in rptOrderDetail.Items)
                    {
                        Repeater rptWorker = (Repeater)ri.FindControl("rptWorker");
                        HiddenField hfIssueOrderID = (HiddenField)ri.FindControl("hfIssueOrderID");
                        HiddenField hfOrderID = (HiddenField)ri.FindControl("hfOrderID");

                        foreach (RepeaterItem ri2 in rptWorker.Items)
                        {
                            HiddenField hfProductID = (HiddenField)ri2.FindControl("hfProductID");
                            HiddenField hfOrderDetailID = (HiddenField)ri2.FindControl("hfOrderDetailID");
                            TextBox txtQuntity = (TextBox)ri2.FindControl("txtQuntity");
                            TextBox txtQuntity2 = (TextBox)ri2.FindControl("txtQuntity2");

                            int Quantity = 0;
                            int Quantity2 = 0;
                            try
                            {
                                Quantity = Convert.ToInt32(txtQuntity.Text);
                                QtyFinished += Quantity;
                            }
                            catch (Exception ex)
                            {
                                Quantity = 0;
                            }

                            try
                            {
                                Quantity2 = Convert.ToInt32(txtQuntity2.Text);
                            }
                            catch (Exception ex)
                            {
                                Quantity2 = 0;
                            }

                            if (Quantity + Quantity2 > 0)
                            {
                                flag = clsReceiveOrder.InsertReceiveOrderDetail2(ReceiveOrderID, Convert.ToInt32(hfIssueOrderID.Value), Convert.ToInt32(hfOrderID.Value), Convert.ToInt32(hfWorkerID.Value), Convert.ToInt32(hfProductID.Value), Quantity, Quantity2, Convert.ToInt32(hfOrderDetailID.Value));
                            }
                        }
                    }
                }
            }
        }

        if (flag)
        {            
                rptOrderDetail.DataSource = null;
                rptOrderDetail.DataBind();
                txtWorkerName.Text = string.Empty;
                hfOrderStatus.Value = string.Empty;
                hfWorkerID.Value = string.Empty;
                if (QtyFinished > 0)
                {
                    Session.Add("ReportType", "1");
                    string url = "'Dummy.aspx'";
                    string script = "<script language='JavaScript' type='text/javascript'> window.open(" + url + ",\"Link\",\"toolbar=0,location=0,directories=0,status=0,menubar=0,scrollbars=1,resizable=1,width=800,height=600,left=10,top=10\");</script>";
                    Type cstype = this.GetType();
                    ClientScriptManager cs = Page.ClientScript;
                    cs.RegisterStartupScript(cstype, "OpenWindow", script);
                }
        }
    }    
}