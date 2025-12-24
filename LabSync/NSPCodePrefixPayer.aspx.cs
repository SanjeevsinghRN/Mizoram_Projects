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

public partial class LabSync_TollFreeFaxNumPayer : System.Web.UI.Page
{
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["IBMConn"].ConnectionString);
    int cachexp = 5;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["userid"] == null)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "popup_window=window.open('LoginSync.aspx','_top','menubar=1,scrollbars=1,resizable=1');", true);
        }
        else
        {
            Lblmsg.Text = "";
            if (!IsPostBack)
            {
                TxtTollFree.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                string userRole = Session["userrole"].ToString().Trim();
                if (userRole.Contains("HS Power User") || userRole.Contains("Super"))
                {
                    if (Application["AllTPA"] == null)
                    {
                        Application["AllTPA"] = Helper.GetALLTPA();
                    }
                    DataTable PayerDt = (DataTable)Application["AllTPA"];
                    DdlPayer.DataSource = PayerDt;
                    DdlPayer.DataTextField = Convert.ToString(PayerDt.Columns[1]);
                    DdlPayer.DataValueField = Convert.ToString(PayerDt.Columns[0]);
                    DdlPayer.DataBind();
                    DdlPayer.Items.Insert(0, new ListItem("Select Payer", "0"));

                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "popup_window=window.open('LoginSync.aspx','_top','menubar=1,scrollbars=1,resizable=1');", true);
                }

            }

        }
    }
}
