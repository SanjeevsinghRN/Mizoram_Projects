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

public partial class LabSync_EnablePayerValidatorRole : System.Web.UI.Page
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
                    display();
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "popup_window=window.open('LoginSync.aspx','_top','menubar=1,scrollbars=1,resizable=1');", true);
                }
            }
        }
    }
    private void display()
    {
        OleDbDataAdapter da = null;
        DataTable dt = new DataTable();
        string sql = "SELECT entitycode, entityname,(CASE WHEN vstatus IS NULL THEN 'N' ELSE vstatus END) vstatus FROM(SELECT a.tpacode entitycode,a.tpaname entityname,b.vstatus  FROM MASTERTPA a LEFT OUTER JOIN AGENTROLE_ENABLE b ON a.tpacode=b.entitycode) order by entityname";
        da = new OleDbDataAdapter(sql, conn);
        da.Fill(dt);
        GridAff.DataSource = dt;
        GridAff.DataBind();
    }
    protected void GridAff_OnRowDataBound(object sender, GridViewRowEventArgs e)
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
    protected void GridAff_SelectedIndexChanged(object sender, EventArgs e)
    {
        bool emailsend = false;
        Label lstatus = (Label)GridAff.SelectedRow.FindControl("Lblstatus");
        string entitycode = GridAff.SelectedRow.Cells[1].Text.Trim();
        string entityname = GridAff.SelectedRow.Cells[0].Text.Trim();
        conn.Open();
        OleDbCommand cmd = null;
        string message = "";
        string sql = "select * from AGENTROLE_ENABLE where entitycode=? ";
        cmd = new OleDbCommand(sql, conn);
        cmd.Parameters.AddWithValue("@ventitycode", entitycode);
        try
        {
            OleDbDataReader odr = cmd.ExecuteReader();
            if (odr.Read())
            {
                string Query = "";
                string flag = "";
                if (lstatus.Text.Equals("Y"))
                {
                    Query = "UPDATE AGENTROLE_ENABLE SET VSTATUS=? WHERE entitycode=? ";
                    message = "Agent Workflow Role has been Disabled for " + entityname;
                    flag = "N";
                }
                else if (lstatus.Text.Equals("N"))
                {
                    Query = "UPDATE AGENTROLE_ENABLE SET VSTATUS=? WHERE entitycode=? ";
                    message = "Agent Workflow Role has been Enabled for " + entityname;
                    flag = "Y";
                }
                cmd = new OleDbCommand(Query, conn);
                cmd.Parameters.AddWithValue("@VSTATUS", flag);
                cmd.Parameters.AddWithValue("@ventitycode", entitycode);
                cmd.ExecuteNonQuery();
                emailsend = true;
            }
            else
            {
                string Query = "INSERT INTO AGENTROLE_ENABLE(entitycode,entityname,vstatus) VALUES(?,?,?)";
                cmd = new OleDbCommand(Query, conn);
                cmd.Parameters.AddWithValue("@ventitycode", entitycode);
                cmd.Parameters.AddWithValue("@ventityname", entityname);
                cmd.Parameters.AddWithValue("@v_status", "Y");
                cmd.ExecuteNonQuery();
                message = "Agent Workflow Role has been Enabled for " + entityname;
                emailsend = true;
            }
           
        }
        finally
        {
            cmd.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
            if (emailsend)
            {
                Lblmsg.Text = message;
                AgentRoleEnable.AgentroleEnable_Entity(entitycode);
                display();
            }
        }   
    }
}
