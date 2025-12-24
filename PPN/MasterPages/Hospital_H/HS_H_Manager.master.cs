using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using Oracle.ManagedDataAccess.Client;

public partial class HS_Hosp_User : System.Web.UI.MasterPage
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["userid"] == null)
        {
            Response.Redirect("../../../UserManagement/HS_Gen_Login.aspx");
        }
        string entityType = Session["entitytype"].ToString();
        string userrole = Session["userRole"].ToString();
       // if (entityType != "H")
        if (userrole !="HS Portfolio User")
        {
            Response.Redirect("../../../UserManagement/HS_Gen_Login.aspx");
        }

        if (!IsPostBack)
        {          
            GetUserDetails();
        }
    }
    private void GetUserDetails()
    {
        usernamelbl.Text = Session["userName"].ToString();
        rolenamelbl.Text = Session["userRole"].ToString();
        lastloggedinlbl.Text = Session["LastLoginTime"].ToString();
        currenttimelbl.Text = Session["currentlogintime"].ToString();
        hospitalnamelbl.Text = Session["entityName"].ToString();
    }
   

   
    
    protected void LogoutLink_Click(object sender, EventArgs e)
    {

    }
}
