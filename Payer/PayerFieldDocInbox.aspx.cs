using System;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;

public partial class Payer_PayerInbox : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["userid"] == null)
        {
            Response.Redirect("~/hConnect/LoginPPN.aspx");
        }
        else
        {
            if (!IsPostBack)
            {
                LblUserName.Text =Convert.ToString( Session["username"]);
                string userRole = Convert.ToString(Session["userrole"]).Trim();                
                string entitytype =Convert.ToString( Session["entitytype"]);
                if ((entitytype != "I") && (entitytype != "T") && (entitytype != "H"))
                {
                    Response.Redirect("~/hConnect/LoginPPN.aspx");
                }
                else
                {
                    if (userRole.Contains("CMO") || userRole.Contains("Admin") || userRole.Contains("Head"))
                    {
                       
                    }
                    else
                    {
                        a_claims.Visible = false;
                        a_aff.Visible = false;
                        a_aff1.Visible = false;
                        a_FieldDoc.Visible = false;
                    }

                }
                

            }

        }
    }
}
