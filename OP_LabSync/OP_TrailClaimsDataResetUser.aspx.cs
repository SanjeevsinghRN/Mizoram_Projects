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

public partial class LabSync_OP_TrailClaimsDataResetUser : System.Web.UI.Page
{
    //OracleConnection conn = new OracleConnection(ConfigurationManager.ConnectionStrings["OracleConn"].ConnectionString);
    OPClaimsBAL objClaimsBAL = null;
    string sql = "";
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["userid"] == null)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "popup_window=window.open('../hConnect/LoginPPN.aspx','_top','menubar=1,scrollbars=1,resizable=1');", true);
        }
        else
        {
            LblUserIdName.Text = "";
            if (!IsPostBack)
            {
                string userrole =Convert.ToString( Session["userrole"]).Trim();
                if (!IsPostBack)
                {
                    string entityType = Convert.ToString(Session["entitytype"]);
                    string userid = Convert.ToString(Request.QueryString["userid"]);
                    string username =Convert.ToString( Request.QueryString["username"]);
                    userid = userid.Trim();
                    username = username.Trim();
                    if ((userid.Length < 3) || (username.Length < 3))
                    {
                        LblUserIdName.Text = "In-Valid User ID or User Name";
                    }
                    else
                    {
                        if ((userid.Contains("'")) || (userid.Contains("--")) || (userid.Contains(";")))
                        {
                            LblUserIdName.Text = "In-Valid User ID or User Name";
                        }
                        else
                        {
                            LblUserIdName.Text = " USERID: " + userid + "; UserName: " + username;
                            
                            //sql = " SELECT RESETDATE RESETDATE1,(convert(varchar(10),RESETDATE,103) +' '+ RIGHT(convert(varchar, RESETDATE,100),7)) RESETDATE,REFNO,RESETTYPE FROM PPN_CLAIMRESETTRAIL where USERID is not null and USERID=? order by RESETDATE1 DESC ";
                            //DataTable globalDataTable = new DataTable();
                            //OracleCommand cmd = new OracleCommand(sql, conn);
                            //cmd.Parameters.AddWithValue("@useridparam", userid.Trim());
                            //OracleDataAdapter adpt = new OracleDataAdapter(cmd);
                            //adpt.Fill(globalDataTable);

                            DataTable globalDataTable = new DataTable();
                            objClaimsBAL = new OPClaimsBAL();
                            globalDataTable = objClaimsBAL.ClaimsResetTrail(userid.Trim());
                            GVPrintTrail.DataSource = globalDataTable;
                            GVPrintTrail.DataBind();
                            globalDataTable.Dispose();
                        }
                    }
                }
            }
        }
    }
}
