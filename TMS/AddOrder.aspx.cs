using System;
using BusinessLayer;
using System.Web.UI;
using System.Data;
using System.Web.UI.WebControls;
using System.IO;

public partial class AddOrder : System.Web.UI.Page
{
    CustomerController clsCustomer = new CustomerController();
    OrderController clsOrder = new OrderController();
    ProductController clsProduct = new ProductController();
    ReceiveOrderController clsReceive = new ReceiveOrderController();

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            hfOldOrderNo.Value = "";
            if (Session["UserID"] == null)
            {
                Response.Redirect("Login.aspx");
            }
            this.GetProducts();            
            this.txtDeliveryDate.Text = DateTime.Now.ToString("dd-MMM-yyyy");
            if (Request.QueryString["OrderID"] != null)
            {
                txtContactNo.Enabled = false; ;
                txtCustomerName.Enabled = false;
                GetOrderDetail(Convert.ToInt32(Request.QueryString["OrderID"]));
                btnAdd.Text = "Update";
            }            
        }
    }

    protected void btnAdd_Click(object sender, EventArgs e)
    {
        if (hfOldOrderNo.Value != txtOrderNo.Text)
        {
            if (IsManualOrderNoExists())
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "msg", "javascript:alert('This Manual Order No already exists.')", true);
                return;
            }
        }
        if (ValidateInput())
        {
            int OrderID = 0;
            string ManualOrderNo = null;
            int CustomerID = GetCustomerID();
            DateTime dtOrderdate = new DateTime(1900, 1, 1);
            DateTime dtTryDate = new DateTime(1900, 1, 1);
            DateTime dtDeliveryDate = new DateTime(1900, 1, 1);
            string Notes = null;
            string ImagePath = null;

            if (txtOrderNo.Text.Trim().Length > 0)
            {
                ManualOrderNo = txtOrderNo.Text;
            }

            dtOrderdate = System.DateTime.Now.Date;

            if (txtTryDate.Text.Trim().Length > 0)
            {
                dtTryDate = Convert.ToDateTime(txtTryDate.Text);
            }

            if (txtDeliveryDate.Text.Trim().Length > 0)
            {
                dtDeliveryDate = Convert.ToDateTime(txtDeliveryDate.Text);
            }

            if (txtNote.Text.Trim().Length > 0)
            {
                Notes = txtNote.Text;
            }

            if (fuImage.HasFile)
            {
                ImagePath = System.DateTime.Now.ToString("yyyyMMddHHmmss") + "_" + fuImage.PostedFile.FileName;
                fuImage.SaveAs(Server.MapPath("~/Docs/" + ImagePath));
            }

            if (btnAdd.Text == "Add Order" && Request.QueryString["OrderID"] == null)
            {
                OrderID = clsOrder.InsertOrder(ManualOrderNo, CustomerID, dtOrderdate, dtTryDate, dtDeliveryDate, Notes, ImagePath);
                if (OrderID > 0)
                {
                    foreach (RepeaterItem ri in rptProduct.Items)
                    {
                        CheckBox cbProduct = (CheckBox)ri.FindControl("cbProduct");
                        TextBox txtQuantity = (TextBox)ri.FindControl("txtQuantity");
                        HiddenField hfProduct = (HiddenField)ri.FindControl("hfProduct");
                        int Qty = 0;
                        if (cbProduct.Checked)
                        {
                            try
                            {
                                Qty = Convert.ToInt32(txtQuantity.Text);
                            }
                            catch (Exception ex)
                            {
                                Qty = 0;
                            }

                            if (Qty > 0)
                            {
                                clsOrder.InsertOrderDetail(OrderID, Convert.ToInt32(hfProduct.Value), Qty);
                            }
                        }
                    }
                }
                Response.Redirect("Default.aspx");
            }
            else
            {
                if (clsOrder.UpdateOrder(Convert.ToInt32(Request.QueryString["OrderID"]),ManualOrderNo, CustomerID, dtTryDate, dtDeliveryDate, Notes, ImagePath))
                {
                    foreach (RepeaterItem ri in rptProduct.Items)
                    {
                        CheckBox cbProduct = (CheckBox)ri.FindControl("cbProduct");
                        TextBox txtQuantity = (TextBox)ri.FindControl("txtQuantity");
                        HiddenField hfProduct = (HiddenField)ri.FindControl("hfProduct");
                        int Qty = 0;
                        if (cbProduct.Enabled)
                        {
                            if (cbProduct.Checked)
                            {
                                try
                                {
                                    Qty = Convert.ToInt32(txtQuantity.Text);
                                }
                                catch (Exception ex)
                                {
                                    Qty = 0;
                                }

                                if (Qty > 0)
                                {
                                    clsOrder.InsertOrderDetail(Convert.ToInt32(Request.QueryString["OrderID"]), Convert.ToInt32(hfProduct.Value), Qty);
                                }
                            }
                        }
                        else
                        {
                            clsOrder.DeleteOrderDetail(Convert.ToInt32(Request.QueryString["OrderID"]), Convert.ToInt32(hfProduct.Value));
                        }
                    }
                    Response.Redirect("Default.aspx");
                }
            }
        }
        else
        {

        }
    }

    private bool ValidateInput()
    {
        bool flag = true;
        if (hfCustomerID.Value.Trim().Length < 1)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "msg", "javascript:alert('Please enter Customer Name.')", true);
            flag = false;
        }
        else
        {
            int TotalQty = 0;
            foreach (RepeaterItem ri in rptProduct.Items)
            {
                CheckBox cbProduct = (CheckBox)ri.FindControl("cbProduct");
                TextBox txtQuantity = (TextBox)ri.FindControl("txtQuantity");                
                int Qty = 0;
                if (cbProduct.Checked)
                {
                    try
                    {
                        Qty = Convert.ToInt32(txtQuantity.Text);
                    }
                    catch (Exception ex)
                    {
                        Qty = 0;
                    }
                    TotalQty += Qty;
                }
            }
            

            if (TotalQty > 0)
            {
                //Do nothing....
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "msg", "javascript:alert('No product selected or no quantity entered.')", true);
                flag = false;
            }
        }
        return flag;
    }

    private void GetProducts()
    {
        DataTable dtProduct = clsProduct.GetProducts(0);
        rptProduct.DataSource = dtProduct;
        rptProduct.DataBind();
    }

    private int GetCustomerID()
    {
        int CustomerID = 0;
        DataTable dtCustomer = clsCustomer.GetCustomerID(txtCustomerName.Text.Trim(),txtContactNo.Text.Trim());
        if(dtCustomer.Rows.Count > 0)
        {
            CustomerID = Convert.ToInt32(dtCustomer.Rows[0]["intID"]);
        }
        return CustomerID;
    }

    private void GetOrderDetail(int OrderID)
    {
        DataTable dtOrder = clsOrder.GetOrders(OrderID,4);
        if (dtOrder.Rows.Count > 0)
        {
            txtContactNo.Text = dtOrder.Rows[0]["strCustomerPhone"].ToString();
            txtCustomerName.Text = dtOrder.Rows[0]["strCustomerName"].ToString();
            txtOrderNo.Text = dtOrder.Rows[0]["ManualOrderNo"].ToString();
            hfOldOrderNo.Value = txtOrderNo.Text;
            if (dtOrder.Rows[0]["dtTryDate"].ToString() != "")
            {
                txtTryDate.Text = Convert.ToDateTime(dtOrder.Rows[0]["dtTryDate"]).ToString("dd-MMM-yyyy");
            }
            if (dtOrder.Rows[0]["dtDeliveryDate"].ToString() != "")
            {
                txtDeliveryDate.Text = Convert.ToDateTime(dtOrder.Rows[0]["dtDeliveryDate"]).ToString("dd-MMM-yyyy");
            }
            txtNote.Text = dtOrder.Rows[0]["strNotes"].ToString();            
            DataTable dtOrderDetail = clsOrder.GetOrders(OrderID, 5);
            if (dtOrderDetail.Rows.Count > 0)
            {
                foreach (DataRow dr in dtOrderDetail.Rows)
                {
                    foreach (RepeaterItem ri in rptProduct.Items)
                    {
                        HiddenField hfProduct = (HiddenField)ri.FindControl("hfProduct");
                        CheckBox cbProduct = (CheckBox)ri.FindControl("cbProduct");
                        TextBox txtQuantity = (TextBox)ri.FindControl("txtQuantity");

                        if (dr["intProductID"].ToString() == hfProduct.Value)
                        {
                            cbProduct.Checked = true;
                            txtQuantity.Text = dr["intQuantity"].ToString();
                            if (dr["Status"].ToString() != "0")
                            {
                                cbProduct.Enabled = false;
                                txtQuantity.Enabled = false;
                            }
                            break;
                        }
                    }
                }
            }
        }
    }

    private bool IsManualOrderNoExists()
    {        
        DataTable dtManualOrderNo =  clsCustomer.SearchDatabase(7,txtOrderNo.Text.Trim());
        if (dtManualOrderNo.Rows.Count > 0)
        {
            return true;
        }
        else
        {
            return false;
        }
    }    
}