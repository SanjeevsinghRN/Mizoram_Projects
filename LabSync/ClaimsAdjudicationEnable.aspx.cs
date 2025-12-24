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

public partial class LabSync_ClaimsAdjudicationEnable : System.Web.UI.Page
{
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["IBMConn"].ConnectionString);

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["userid"] == null)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "popup_window=window.open('LoginSync.aspx','_top','menubar=1,scrollbars=1,resizable=1');", true);
        }
        else
        {
            if (!IsPostBack)
            {
                string userRole = Session["userrole"].ToString().Trim();
                if (userRole.Contains("HS Power User") || userRole.Contains("Super"))
                {
                    Display();
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "popup_window=window.open('LoginSync.aspx','_top','menubar=1,scrollbars=1,resizable=1');", true);
                }
            }
        }
    }

    public void Display()
    {
        string sql = "SELECT a.tpacode entitycode,a.tpaname entityname,(CASE WHEN vstatus IS NULL THEN 'N' ELSE vstatus END) vstatus,(CASE WHEN vstatus IS NULL THEN 'I' ELSE 'U' END) OPTYPE FROM MASTERTPA a LEFT OUTER JOIN ENTITY_CLAIMADJUDI_ENGINE b ON (a.tpacode=b.entitycode) ORDER BY LOWER(tpaname)";
        OleDbCommand cmd = new OleDbCommand(sql, conn);
        DataTable dt = new DataTable();
        OleDbDataAdapter da = new OleDbDataAdapter(cmd);
        da.Fill(dt);

        GrdCliamAdjEnable.DataSource = dt;
        GrdCliamAdjEnable.DataBind();
    }

    protected void GrdCliamAdjEnable_OnRowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            Object ob = DataBinder.Eval(e.Row.DataItem, "VSTATUS");
            string status = ob.ToString();
            LinkButton link1 = (LinkButton)e.Row.Cells[3].Controls[0];
            if (status.Equals("N"))
            {
                link1.Text = "Enable";
            }
            else
            {
                link1.Text = "Disable";
            }
        }
    }

    protected void GrdCliamAdjEnable_SelectedIndexChanged(object sender, EventArgs e)
    {
        OleDbCommand cmd = null;
        string flag = "";
        Label lstatus = (Label)GrdCliamAdjEnable.SelectedRow.FindControl("Lblstatus");
        string key = GrdCliamAdjEnable.SelectedDataKey.Value.ToString();
        string entitycode = GrdCliamAdjEnable.SelectedRow.Cells[1].Text;
        string entityname = GrdCliamAdjEnable.SelectedRow.Cells[0].Text;
        string msg = "Claims AutoAdjudication and Validation Engine has been";

        if (lstatus.Text.Equals("Y"))
        {
            flag = "N";
        }
        else if (lstatus.Text.Equals("N"))
        {
            flag = "Y";
        }

        if (key == "U")
        {
            string sqlUpdate = "UPDATE ENTITY_CLAIMADJUDI_ENGINE SET VSTATUS=? WHERE ENTITYCODE=?";
            cmd = new OleDbCommand(sqlUpdate, conn);
            cmd.Parameters.AddWithValue("@vStatus", flag);
            cmd.Parameters.AddWithValue("@vEntitycode", entitycode);
        }
        else if (key == "I")
        {
            string sql = "INSERT INTO ENTITY_CLAIMADJUDI_ENGINE(ENTITYCODE,ENTITYNAME,VSTATUS) VALUES(?,?,?)";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vEntityName", entitycode);
            cmd.Parameters.AddWithValue("@vEntityCode", entityname);
            cmd.Parameters.AddWithValue("@vStatus", flag);
        }
        try
        {
            conn.Open();
            cmd.ExecuteNonQuery();

            Payer.CreateClaimsAdjudicationEnableCache(entitycode);
            if (lstatus.Text.Equals("Y"))
            {
                Lblmsg.Text = msg + " Disabled for " + entityname;
            }
            else if (lstatus.Text.Equals("N"))
            {
                Lblmsg.Text = msg + " Enabled for " + entityname;
            }

            cmd.Dispose();
            conn.Close();
            Display();
        }
        catch (Exception Ex)
        {
            Lblmsg.Text = "There Seems to be an Exception. Please Inform the IT Team !!";
        }
        finally
        {
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
    }

}
