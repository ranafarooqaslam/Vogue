using System;
using BusinessLayer;

public partial class Worker : System.Web.UI.Page
{
    WorkerController clsWorker = new WorkerController();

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