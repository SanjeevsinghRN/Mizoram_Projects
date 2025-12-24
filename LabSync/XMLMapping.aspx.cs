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

public partial class LabSync_XMLMapping : System.Web.UI.Page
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
                    gridviewdisplay();
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "popup_window=window.open('LoginSync.aspx','_top','menubar=1,scrollbars=1,resizable=1');", true);
                }
            }
        }
    }
    private void gridviewdisplay()
    {
        OleDbDataAdapter da = null;
        DataTable dt = new DataTable();
        string sql = "SELECT entitycode, entityname,(CASE WHEN MAPPERSTATUS IS NULL THEN 'N' ELSE MAPPERSTATUS END) MAPPERSTATUS FROM(SELECT a.tpacode entitycode,a.tpaname entityname,b.MAPPERSTATUS  FROM MASTERTPA a LEFT OUTER JOIN XML_MAPPER b ON a.tpacode=b.entitycode) ORDER BY entityname";
        da = new OleDbDataAdapter(sql, conn);
        da.Fill(dt);
        GridAff.DataSource = dt;
        GridAff.DataBind();
    }
    protected void GridAff_OnRowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            Object ob = DataBinder.Eval(e.Row.DataItem, "MAPPERSTATUS");
            string status = ob.ToString();
            LinkButton link1 = (LinkButton)e.Row.Cells[4].Controls[0];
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
        string sql = "select * from XML_MAPPER where entitycode=? ";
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
                    Query = "UPDATE XML_MAPPER SET MAPPERSTATUS=? WHERE entitycode=? ";
                    message = "XMl Server Mapping has been Disabled for " + entityname;
                    flag = "N";
                }
                else if (lstatus.Text.Equals("N"))
                {
                    Query = "UPDATE XML_MAPPER SET MAPPERSTATUS=? WHERE entitycode=? ";
                    message = "XMl Server Mapping has been Enabled for " + entityname;
                    flag = "Y";
                }
                cmd = new OleDbCommand(Query, conn);
                cmd.Parameters.AddWithValue("@MAPPERSTATUS", flag);
                cmd.Parameters.AddWithValue("@ventitycode", entitycode);
                cmd.ExecuteNonQuery();
                emailsend = true;
            }
            else
            {
                string Query = "INSERT INTO XML_MAPPER(entitycode,entityname,MAPPERSTATUS) VALUES(?,?,?)";
                cmd = new OleDbCommand(Query, conn);
                cmd.Parameters.AddWithValue("@ventitycode", entitycode);
                cmd.Parameters.AddWithValue("@ventityname", entityname);
                cmd.Parameters.AddWithValue("@v_status", "Y");
                cmd.ExecuteNonQuery();
                message = "XMl Server Mapping has been Enabled for " + entityname;
                emailsend = true;
            }
            conn.Close();
        }
        finally
        {
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
            cmd.Dispose();
            if (emailsend)
            {
                Lblmsg.Text = message;
              //  PowerUser.XMlMapping_Entity(entitycode);
                gridviewdisplay();
            }
        }
    }
}
