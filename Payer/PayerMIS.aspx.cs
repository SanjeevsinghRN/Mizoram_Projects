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

public partial class Payer_PayerMIS : System.Web.UI.Page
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
                //MISGraphLI.Visible = false;
                LblUserName.Text = Session["userid"].ToString();
                string userrole = Session["userrole"].ToString().Trim();
                string entitytype = Session["entitytype"].ToString();
                if ((entitytype != "I") && (entitytype != "T"))
                {
                    Response.Redirect("~/hConnect/LoginPPN.aspx");
                }
                else
                {

                }


            }

        }
    }
}
