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

public partial class hConnect_ClaimsMISPieChart : System.Web.UI.Page
{
    DataTable dt = new DataTable();
    protected void Page_Load(object sender, EventArgs e)
    {

        try
        {
            if (Session["userid"] == null)
            {
                Response.Redirect("~/hConnect/SessionExpiredhCon.htm");
            }
            Label1.Text = Convert.ToString(Request.QueryString["msg"]);

            string temp = "";
            string temp1 = "";
            char[] ch = new char[] { '|' };
            string cachkey = "ClaimMISReImbPChart_" + HttpContext.Current.Session.SessionID;
            if (Cache[cachkey] != null)
            {
                dt = (DataTable)Cache[cachkey];
            }

            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    temp = temp + "|" + dr[0].ToString();
                    temp1 = temp1 + "|" + dr[1].ToString();
                }
                temp = temp.Replace("'", "");
                ViewState["my"] = temp.Trim(ch);
                ViewState["value"] = temp1.Trim(ch);
            }
            else
            {
                Label1.Text = Convert.ToString(Request.QueryString["msg"]) + "<br> There is No Pie Chart to Display !!";
            }
        }
        catch (HttpException ex)
        {
            Label1.Text = "There seems to be Network Exception. Please inform the IT Team!!" + ex.ToString();
        }
        catch (Exception ex)
        {
            Label1.Text = "There seems to be an Exception. !!" + ex.Message;
        }
    }
}
