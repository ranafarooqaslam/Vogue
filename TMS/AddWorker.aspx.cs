using System;
using System.Web.UI;
using BusinessLayer;
using System.Data;
using System.Web.UI.WebControls;

public partial class AddWorker : System.Web.UI.Page
{
    WorkerController clsWorker = new WorkerController();
    ProductController clsProduct = new ProductController();
    
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if (Session["UserID"] == null)
            {
                Response.Redirect("Login.aspx");
            }
            this.GetProducts();
            if (Request.QueryString["WorkerID"] != null)
            {
                GetWorkerData();
            }
        }
    }
    
    protected void btnAdd_Click(object sender, EventArgs e)
    {
        if (ValidateInput())
        {
            int WorkerID = 0;
            string Name = null;
            string Phone = null;
            string CNIC = null;
            string Address = null;

            if (txtWorkerName.Text.Trim().Length > 0)
            {
                Name = txtWorkerName.Text;
            }

            if (txtWorkerPhone.Text.Trim().Length > 0)
            {
                Phone = txtWorkerPhone.Text;
            }

            if (txtWorkerCNIC.Text.Trim().Length > 0)
            {
                CNIC = txtWorkerCNIC.Text;
            }

            if (txtWorkerAddress.Text.Trim().Length > 0)
            {
                Address = txtWorkerAddress.Text;
            }
            if (btnAdd.Text == "Add" && Request.QueryString["WorkerID"] == null)
            {
                WorkerID = clsWorker.InsertWorker(Name, Phone, CNIC, Address);
            }
            else
            {
                WorkerID = Convert.ToInt32(Request.QueryString["WorkerID"]);
                clsWorker.UpdatetWorker(WorkerID, Name, Phone, CNIC, Address);                

            }
            if (WorkerID > 0)
            {
                foreach (RepeaterItem ri in rptProduct.Items)
                {
                    CheckBox cbProduct = (CheckBox)ri.FindControl("cbProduct");
                    HiddenField hfProduct = (HiddenField)ri.FindControl("hfProduct");                    
                    if (cbProduct.Checked)
                    {
                        clsWorker.InsertWorkerProduct(WorkerID, Convert.ToInt32(hfProduct.Value));
                    }
                }                                    
                Response.Redirect("Worker.aspx");
            }
        }
    }

    private bool ValidateInput()
    {
        bool flag = true;
        if (txtWorkerName.Text.Trim().Length < 1)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "msg", "javascript:alert('Please enter Worker Name.')", true);
            flag = false;
        }
        if (txtWorkerPhone.Text.Trim().Length < 1)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "msg", "javascript:alert('Please enter Worker Phone.')", true);
            flag = false;
        }
        return flag;
    }

    private void GetWorkerData()
    {
        DataTable dtWorker = clsWorker.GetWorkers(Convert.ToInt32(Request.QueryString["WorkerID"]),null);
        if (dtWorker.Rows.Count > 0)
        {
            txtWorkerName.Text = dtWorker.Rows[0]["strWorkerName"].ToString();
            txtWorkerPhone.Text = dtWorker.Rows[0]["strWorkerPhone"].ToString();
            txtWorkerCNIC.Text = dtWorker.Rows[0]["strCNIC"].ToString();
            txtWorkerAddress.Text = dtWorker.Rows[0]["strWorkerAddress"].ToString();
            GetWorkerProduct(Convert.ToInt32(Request.QueryString["WorkerID"]));
            btnAdd.Text = "Update";
        }
    }

    private void GetWorkerProduct(int WorkerID)
    {
        DataTable dtWorkerProduct = clsWorker.GetWorkerProducts(WorkerID);
        if (dtWorkerProduct != null)
        {
            foreach (DataRow dr in dtWorkerProduct.Rows)
            {
                foreach (RepeaterItem ri in rptProduct.Items)
                {
                    CheckBox cbProduct = (CheckBox)ri.FindControl("cbProduct");
                    HiddenField hfProduct = (HiddenField)ri.FindControl("hfProduct");
                    if (dr["intProductID"].ToString() == hfProduct.Value)
                    {
                        cbProduct.Checked = true;
                        break;
                    }
                }             
            }
        }
    }

    private void GetProducts()
    {
        DataTable dtProduct = clsProduct.GetProducts(0);
        rptProduct.DataSource = dtProduct;
        rptProduct.DataBind();
    }
}