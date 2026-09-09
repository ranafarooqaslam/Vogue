using System;
using BusinessLayer;

public partial class Customer : System.Web.UI.Page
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
            this.GetCustomers();
        }
    }

    private void GetCustomers()
    {
        rptCustomer.DataSource = clsCustomer.GetCustomers(0,null);
        rptCustomer.DataBind();
    }

    protected void rptCustomer_ItemCommand(object source, System.Web.UI.WebControls.RepeaterCommandEventArgs e)
    {
        if (e.CommandName == "del")
        {
            if (clsCustomer.DeleteCustomer(Convert.ToInt32(e.CommandArgument)))
            {
                this.GetCustomers();
            }
        }
    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        if (txtSearch.Text.Length > 0)
        {
            rptCustomer.DataSource = clsCustomer.GetCustomers(0, txtSearch.Text.Trim());
            rptCustomer.DataBind();
        }
        else
        {
            rptCustomer.DataSource = clsCustomer.GetCustomers(0, null);
            rptCustomer.DataBind();
        }
    }
}