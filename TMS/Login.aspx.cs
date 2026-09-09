using System;
using System.Data;
using System.Web.UI;
using BusinessLayer;

public partial class Login : System.Web.UI.Page
{
    UserController clsUser = new UserController();

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            Session.RemoveAll();
        }
    }
    
    protected void btnAdd_Click(object sender, EventArgs e)
    {
        if (txtUserName.Text.Trim().Length > 0 && txtPassword.Text.Length > 0)
        {
            DataTable dtUser = clsUser.GetUsers(0, txtUserName.Text, txtPassword.Text);
            if (dtUser.Rows.Count > 0)
            {
                Session.Add("UserID", dtUser.Rows[0]["intID"].ToString());
                Response.Redirect("Default.aspx");                
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "msg", "javascript:alert('Invalid UserName or Password')", true);
            }
        }
        else
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "msg", "javascript:alert('Invalid UserName or Password')", true);
        }
    }
}