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

public partial class LabSync_PayerWelfareBoard : System.Web.UI.Page
{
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
                DataTable EntitynameDT = new DataTable();
                if (Application["AllTPA"] == null)
                {
                    Application["AllTPA"] = Helper.GetALLTPA();
                }
                EntitynameDT = (DataTable)Application["AllTPA"];
                if (EntitynameDT != null)
                {
                    if (EntitynameDT.Rows.Count > 0)
                    {
                        ddlEntity.DataSource = EntitynameDT;
                        ddlEntity.DataTextField = Convert.ToString(EntitynameDT.Columns[1]);
                        ddlEntity.DataValueField = Convert.ToString(EntitynameDT.Columns[0]);
                        ddlEntity.DataBind();
                    }
                }
                ddlEntity.Items.Insert(0, "Select");
                ddlEntity.Items[0].Value = "0";
                string userRole = Session["userrole"].ToString().Trim();
                if (userRole.Contains("HS Power User") || userRole.Contains("Super"))
                { 
                    FillDistrict();
                }
                else if (userRole.Contains("Hospital Power User") || userRole.Contains("Admin"))
                {
                    string entitycode = Session["entitycode"].ToString();
                    if (ddlEntity.Items.FindByValue(entitycode) != null)
                    {
                        ddlEntity.ClearSelection();
                        ddlEntity.Items.FindByValue(entitycode).Selected = true;
                        ddlEntity.Enabled = false;
                        FillDistrict();
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "popup_window=window.open('../hConnect/LoginPPN.aspx','_top','menubar=1,scrollbars=1,resizable=1');", true);
                    }
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "popup_window=window.open('../hConnect/LoginPPN.aspx','_top','menubar=1,scrollbars=1,resizable=1');", true);
                }

            }
        }
    }
    protected void BtnSave_Click(object sender, EventArgs e)
    {
        if (ddlEntity.SelectedIndex > 0)
        {
            string boardname = TxtDistrict.Text.Trim().ToUpper();
            if (boardname.Contains("|"))
            {
                boardname = boardname.Replace("|", "");
            }
            if (boardname.Length > 2)
            {
                string entitycode = ddlEntity.SelectedValue;
                string Cachekey = "PayerBoard_" + Session.SessionID;
                if (Cache[Cachekey] == null)
                {
                    FillDistrict();
                }
                DataTable Gdt = (DataTable)Cache[Cachekey];
                bool isUpdate = false;
                bool isDuplicate = false;
                foreach (DataRow Grow in Gdt.Rows)
                {
                    if (Grow[0].ToString().Equals(entitycode))
                    {
                        isUpdate = true;
                        if (Grow[2].ToString().ToUpper().Equals(boardname))
                        {
                            isDuplicate = true;
                            break;
                        }
                    }
                }
                if (isDuplicate)
                {
                    Lblmsg.Text = "Welfare Board " + boardname + " is already Added to " + ddlEntity.SelectedItem.Text + " !!";
                }
                else
                {
                    string sql = "";
                    if (isUpdate)
                    {
                        sql = "UPDATE PAYER_WELFAREBOARD SET BOARDNAME=BOARDNAME||'|'||? WHERE ENTITYCODE=?";
                    }
                    else
                    {
                        sql = "INSERT INTO PAYER_WELFAREBOARD(BOARDNAME,ENTITYCODE) VALUES(?,?)";
                    }
                    
                    OleDbCommand cmd = new OleDbCommand(sql, conn);
                    cmd.Parameters.AddWithValue("vboardname", boardname);
                    cmd.Parameters.AddWithValue("vEntitycode", entitycode);
                    try
                    {
                        conn.Open();
                        cmd.ExecuteNonQuery();
                        conn.Close();
                        FillDistrict();
                        Lblmsg.Text = "Welfare Board '" + boardname + "' has been added to " + ddlEntity.SelectedItem.Text + " !!";
                        PowerUser.GetPayerWelfareBoard(entitycode);
                    }
                    catch (Exception ex)
                    {
                        Lblmsg.Text = "There seems to be an Exception !!";
                    }
                    finally
                    {
                        if (conn.State != ConnectionState.Closed)
                        {
                            conn.Close();
                        }
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "ResetFields();", true);
                    }

                }
            }
            else
            {
                Lblmsg.Text = "Please Enter District !!";
            }
        }
        else
        {
            Lblmsg.Text = "Please Select Entity !!";
        }
    }

    private void FillDistrict()
    {
        DataTable globalDataTable = new DataTable();
        string query_main = "";
        string userRole = Session["userrole"].ToString().Trim();
        string entitycode = "";
        if (userRole.Contains("HS Power User") || userRole.Contains("Super"))
        {
            query_main = " SELECT a.ENTITYCODE,b.entityname,a.BOARDNAME FROM PAYER_WELFAREBOARD a,HSENTITY_VIEW b WHERE a.entitycode=b.entitycode ORDER BY b.entityname ";
        }
        else if (userRole.Contains("Hospital Power User") || userRole.Contains("Admin"))
        {
            entitycode = Session["entitycode"].ToString();            
            query_main = " SELECT a.ENTITYCODE,b.entityname,a.BOARDNAME FROM PAYER_WELFAREBOARD a,HSENTITY_VIEW b WHERE a.entitycode=b.entitycode and a.entitycode=? ORDER BY b.entityname ";
        }

        OleDbCommand cmd = new OleDbCommand(query_main, conn);
        if (entitycode.Length > 2)
        {
            cmd.Parameters.AddWithValue("vENTITYCODE", entitycode);
        }
        OleDbDataAdapter adpt = new OleDbDataAdapter(cmd);
        adpt.Fill(globalDataTable);
        string Cachekey = "PayerBoard_" + Session.SessionID;
        DataTable DistDt = globalDataTable.Clone();
        string[] Districts = null;
        DataRow grow = null;
        foreach (DataRow Grow in globalDataTable.Rows)
        {
            Districts = Grow[2].ToString().Split('|');
            Array.Sort((Array)Districts);
            for (int i = 0; i < Districts.Length; i++)
            {
                grow = DistDt.NewRow();
                grow["ENTITYCODE"] = Grow[0].ToString();
                grow["entityname"] = Grow[1].ToString();
                grow["BOARDNAME"] = Districts[i];
                DistDt.Rows.Add(grow);
            }
        }
        Cache.Insert(Cachekey, DistDt, null, DateTime.MaxValue, TimeSpan.FromMinutes(5));
        GridView1.DataSource = DistDt;
        GridView1.DataBind();

        if (DistDt.Rows.Count < 1)
        {
            Lblmsg.Text = "There is no Item to Show !!";
        }
    }

    protected void GV_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        string Cachekey = "PayerBoard_" + Session.SessionID;
        if (Cache[Cachekey] == null)
        {
            FillDistrict();
        }
        DataTable dt = (DataTable)Cache[Cachekey];
        GridView1.PageIndex = e.NewPageIndex;
        GridView1.DataSource = dt;
        GridView1.DataBind();
    }
    protected void GridView1_SelectedIndexChanged(object sender, EventArgs e)
    {
        string entitycode = GridView1.SelectedRow.Cells[1].Text;
        string Del_dist = GridView1.SelectedRow.Cells[2].Text.Replace("&lt;", "<").Replace("&amp;", "&");
        string Cachekey = "PayerBoard_" + Session.SessionID;
        if (Cache[Cachekey] == null)
        {
            FillDistrict();
        }
        DataTable Gdt = (DataTable)Cache[Cachekey];
        string boardname = "";
        foreach (DataRow Grow in Gdt.Rows)
        {
            if (Grow[0].ToString().Equals(entitycode))
            {
                if (!Grow[2].ToString().Equals(Del_dist))
                {
                    boardname += "|" + Grow[2].ToString();
                }
            }
        }
        boardname = boardname.Trim('|');
        OleDbCommand cmd = null;
        if (boardname.Length > 2)
        {
            string sql = "UPDATE PAYER_WELFAREBOARD SET BOARDNAME=? WHERE ENTITYCODE=?";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("vboardname", boardname.Trim('|'));
            cmd.Parameters.AddWithValue("vEntitycode", entitycode);
        }
        else
        {
            string sql = "DELETE FROM PAYER_WELFAREBOARD WHERE ENTITYCODE=?";
            cmd = new OleDbCommand(sql, conn);         
            cmd.Parameters.AddWithValue("vEntitycode", entitycode);
        }        
        try
        {
            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();
            FillDistrict();
            Lblmsg.Text = "Welfare Board " + Del_dist + " has been Deleted !!";
            PowerUser.GetPayerWelfareBoard(entitycode);
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception !!";
        }
        finally
        {
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
    }

    protected void GV_OnRowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            LinkButton btn = (LinkButton)e.Row.Cells[3].Controls[0];
            string filename = e.Row.Cells[2].Text.Trim().Replace("&lt;", "<").Replace("&amp;", "&");
            btn.Attributes.Add("onclick", "javascript:return confirm('Are you sure to delete the Board Name " + filename + " ?');");
        }
    }
}
