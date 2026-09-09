using System;
using System.Web.UI;
using BusinessLayer;
using System.Data;

public partial class AddCustomer : System.Web.UI.Page
{
    CustomerController clsCustomer = new CustomerController();
    
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if (Session["UserID"] == null)
            {
                Response.Redirect("Login.aspx");
            }
            if (Request.QueryString["CustomerID"] != null)
            {
                GetCustomerData();
            }
        }
    }
    
    protected void btnAdd_Click(object sender, EventArgs e)
    {
        if (ValidateInput())
        {
            string Name = null;
            string Phone = null;
            string Email = null;
            string Address1 = null;
            string Address2 = null;
            string Remarks = null;
            DateTime DOB = new DateTime(1900, 1, 1);

            if (txtCustomerName.Text.Trim().Length > 0)
            {
                Name = txtCustomerName.Text;
            }

            if (txtCustomerPhone.Text.Trim().Length > 0)
            {
                Phone = txtCustomerPhone.Text;
            }

            if (txtCustomerEmail.Text.Trim().Length > 0)
            {
                Email = txtCustomerEmail.Text;
            }

            if (txtCustomerAddress1.Text.Trim().Length > 0)
            {
                Address1 = txtCustomerAddress1.Text;
            }

            if (txtCustomerAddress2.Text.Trim().Length > 0)
            {
                Address2 = txtCustomerAddress2.Text;
            }

            if (txtRemarks.Text.Trim().Length > 0)
            {
                Remarks = txtRemarks.Text;
            }

            if (txtCustomerDOB.Text.Trim().Length > 0)
            {
                DOB = Convert.ToDateTime(txtCustomerDOB.Text);
            }

            if (btnAdd.Text == "Add" && Request.QueryString["CustomerID"] == null)
            {
                if (clsCustomer.InsertCustomer(Name, Phone, Email, Address1, Address2, Remarks, DOB))
                {                    
                    if (Request.QueryString["path"] == null)
                    {
                        Response.Redirect("Customer.aspx");
                    }
                    else if (Request.QueryString["path"].ToString() == "cust")
                    {
                        Response.Redirect("AddOrder.aspx");
                    }
                }
            }
            else
            {
                if (clsCustomer.UpdateCustomer(Convert.ToInt32(Request.QueryString["CustomerID"]),Name, Phone, Email, Address1, Address2,Remarks, DOB))
                {
                    Response.Redirect("Customer.aspx");
                }

            }
        }
    }

    private bool ValidateInput()
    {
        bool flag = true;
        if (txtCustomerName.Text.Trim().Length < 1)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "msg", "javascript:alert('Please enter Customer Name.')", true);
            flag = false;
        }        
        return flag;
    }

    private void GetCustomerData()
    {
        DataTable dtCustomer = clsCustomer.GetCustomers(Convert.ToInt32(Request.QueryString["CustomerID"]),null);
        if (dtCustomer.Rows.Count > 0)
        {
            txtCustomerName.Text = dtCustomer.Rows[0]["strCustomerName"].ToString();
            txtCustomerPhone.Text = dtCustomer.Rows[0]["strCustomerPhone"].ToString();
            txtCustomerEmail.Text = dtCustomer.Rows[0]["strCustomerEmail"].ToString();
            txtCustomerAddress1.Text = dtCustomer.Rows[0]["strCustomerAddress1"].ToString();
            txtCustomerAddress2.Text = dtCustomer.Rows[0]["strCustomerAddress2"].ToString();
            txtRemarks.Text = dtCustomer.Rows[0]["strRemarks"].ToString();
            if (dtCustomer.Rows[0]["dtCustomerDOB"].ToString().Length > 0)
            {
                txtCustomerDOB.Text = Convert.ToDateTime(dtCustomer.Rows[0]["dtCustomerDOB"]).ToString("dd-MMM-yyyy");
            }
            btnAdd.Text = "Update";
        }
    }
}