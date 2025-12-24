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
            // While Migration: Start
            a_corp.Visible = false;
            a_polSec.Visible = false;
            a_rulesecaff.Visible = false;
            a_score.Visible = false;
            a_FamilyPrm.Visible = false;
            a_MemPrm.Visible = false;
            a_idTemplate.Visible= false;
            a_empgrade.Visible= false;
            //Migration: End

            if (!IsPostBack)
            {
                LblUserName.Text = Session["userid"].ToString();
                string userrole = Session["userrole"].ToString().Trim();
                string entitytype = Session["entitytype"].ToString();

               
                if (userrole.Contains("Manager") || userrole.Contains("Admin") || userrole.Contains("Power"))
                {
                    
                }
                else 
                {
                    Response.Redirect("~/hConnect/LoginPPN.aspx"); 
                }

                
            }

        }
    }

}
