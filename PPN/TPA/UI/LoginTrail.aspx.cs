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

public partial class PPN_Hospital_UI_LoginTrail : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["userid"] == null)
        {
            Response.Redirect("../../../home.aspx");
        }
        DataTable dt = new DataTable();
        dt.Columns.Add("Date", typeof(System.String));
        dt.Columns.Add("From", typeof(System.String));
        dt.Columns.Add("To", typeof(System.String));
        dt.Rows.Add("29/01/2007", "5:00 PM", "5:30 PM");
        dt.Rows.Add("29/01/2007", "11:30 AM","1:30 PM");
        dt.Rows.Add("28/01/2007", "2:30 PM","3:00 PM");
        GridView1.DataSource = dt;
        GridView1.DataBind();
    }
}
