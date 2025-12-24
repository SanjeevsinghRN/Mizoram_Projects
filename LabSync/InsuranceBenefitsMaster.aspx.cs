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
using System.Data.OleDb;

public partial class LabSync_InsuranceBenefitsMaster : System.Web.UI.Page
{
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["IBMConn"].ConnectionString);
    int cacheExp = 1; // Cache Duration in Days
    protected void Page_Load(object sender, EventArgs e)
    {

        TxtItemType.Attributes.Add("OnKeyPress", "javascript:return CharacterValidate(event);");


        if (Session["userid"] == null)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "popup_window=window.open('LoginSync.aspx','_top','menubar=1,scrollbars=1,resizable=1');", true);
        }
        else
        {
            LblItem.Text = "";

            if (!IsPostBack)
            {
                string userrole = Session["userrole"].ToString().Trim();
                string entitytype = Session["entitytype"].ToString();
                
                if (userrole.Contains("Manager") || userrole.Contains("Admin") || userrole.Contains("Power"))
                {

                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "popup_window=window.open('LoginSync.aspx','_top','menubar=1,scrollbars=1,resizable=1');", true);
                }

            }
        }

    }
}
