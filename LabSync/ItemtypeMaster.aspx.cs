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

public partial class Payer_ItemtypeMaster : System.Web.UI.Page
{
    double CacheExp = 10;  //Cache Expiration in Minutes
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["IBMConn"].ConnectionString);

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["userid"] == null)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "popup_window=window.open('../hConnect/LoginPPN.aspx','_top','menubar=1,scrollbars=1,resizable=1');", true);
        }
        else
        {
            Lblmsg.Text = "";
            if (!IsPostBack)
            {
            }
        }
    }
}
