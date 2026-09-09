using System;
using BusinessLayer;

public partial class Order : System.Web.UI.Page
{
    ReceiveOrderController clsReceive = new ReceiveOrderController();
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
}