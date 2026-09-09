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
            this.GetWorkers();
        }
    }

    private void GetWorkers()
    {
        rptWorker.DataSource = clsWorker.GetWorkers(0,null);
        rptWorker.DataBind();
    }
    
    protected void rptWorker_ItemCommand(object source, System.Web.UI.WebControls.RepeaterCommandEventArgs e)
    {
        if (e.CommandName == "del")
        {
            if (clsWorker.DeleteWorker(Convert.ToInt32(e.CommandArgument)))
            {
                this.GetWorkers();
            }
        }
    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        if (txtSearch.Text.Length > 0)
        {
            rptWorker.DataSource = clsWorker.GetWorkers(0, txtSearch.Text.Trim());
            rptWorker.DataBind();
        }
        else
        {
            rptWorker.DataSource = clsWorker.GetWorkers(0, null);
            rptWorker.DataBind();
        }
    }
}