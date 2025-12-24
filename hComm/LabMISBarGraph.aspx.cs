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

public partial class hComm_LabMISBarGraph : System.Web.UI.Page
{
    DataTable dt = new DataTable();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["userid"] == null)
        {
            Response.Redirect("~/hConnect/SessionExpiredhCon.htm");
        }

        string cachekey = "HCOMLabBR_" + Session.SessionID;
        if (Cache[cachekey] != null)
        {
            dt = (DataTable)Cache[cachekey];
        }

        string temp = "";
        string temp1 = "";
        string temp2 = "";

        char[] ch = new char[] { '|' };

        if (dt.Rows.Count > 0)
        {
            Label1.Text = Convert.ToString(Request.QueryString["msg"]);
            foreach (DataRow dr in dt.Rows)
            {
                temp = dr[0].ToString() + "\\n" + "(" + dr[1].ToString() + ")";
                temp2 = temp2 + "|" + temp;
                temp1 = temp1 + "|" + dr[2].ToString();
            }

            ViewState["my"] = temp2.Trim(ch);
            ViewState["value"] = temp1.Trim(ch);
        }
        else
        {
            Label1.Text = Convert.ToString(Request.QueryString["msg"]) + "<br> There is No Bar Graph to Display !!";
        }

    }
}
