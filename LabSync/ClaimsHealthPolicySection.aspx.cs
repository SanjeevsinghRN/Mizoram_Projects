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
public partial class LabSync_ClaimsHealthPolicySection : System.Web.UI.Page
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
            ObjectDataSource1.SelectMethod = "Select";
            ObjectDataSource1.TypeName = "Policysection";
            Gridpolicy.DataSourceID = "ObjectDataSource1";
            if (!IsPostBack)
            {
                Fillpolicysection();
                
                if (Application["AllTPA"] == null)
                {
                    Application["AllTPA"] = Helper.GetALLTPA();
                }
                if (Application["AllInsuranceCompany"] == null)
                {
                    Application["AllInsuranceCompany"] = Helper.GetALLInsuranceCompany();
                }
                DataTable tpadt = (DataTable)Application["AllTPA"];
                DataTable allinsdt = (DataTable)Application["AllInsuranceCompany"];
                DataTable payerdt = new DataTable();
                payerdt.Merge(tpadt);
                payerdt.Merge(allinsdt);
                ddlEntity.DataSource = payerdt;
                ddlEntity.DataTextField = payerdt.Columns[1].ToString();
                ddlEntity.DataValueField = payerdt.Columns[0].ToString();
                payerdt.DefaultView.Sort = payerdt.Columns[1].ColumnName;
                ddlEntity.DataBind();
                ddlEntity.Items.Insert(0, "Select Payer");
                ddlEntity.Items[0].Value = "0";

                string userRole = Session["userrole"].ToString().Trim();
                if (userRole.Contains("HS Power User") || userRole.Contains("Super"))
                {
                }
                else if (userRole.Contains("Hospital Power User") || userRole.Contains("Admin")|| userRole.Contains("Manager"))
                {
                    string entitycode = Session["entitycode"].ToString();
                    if (ddlEntity.Items.FindByValue(entitycode) != null)
                    {
                        ddlEntity.ClearSelection();
                        ddlEntity.Items.FindByValue(entitycode).Selected = true;
                        ddlEntity.Enabled = false;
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
    private void Fillpolicysection()
    {
        string entitycode = Convert.ToString(Session["entitycode"]);
        string userRole = Session["userrole"].ToString().Trim();
        string sql="";
        bool flag = false;
        if (userRole.Contains("HS Power User") || userRole.Contains("Super"))
        {
            sql = " SELECT SECTIONID,ENTITYCODE,SECTIONCODE,SECTIONDESC,TPANAME FROM PPN_POLICYSECTION a,MASTERTPA b WHERE a.ENTITYCODE=b.TPACODE ORDER BY TPANAME ASC ";
        }
        else
        {
             flag = true;
             sql = " SELECT SECTIONID,ENTITYCODE,SECTIONCODE,SECTIONDESC,TPANAME FROM PPN_POLICYSECTION a,MASTERTPA b WHERE a.ENTITYCODE=b.TPACODE and entitycode= ? ";
        }
        OleDbCommand cmd = new OleDbCommand(sql, conn);
        if (flag)
        {
            cmd.Parameters.AddWithValue("ventitycode", entitycode);
        }
        OleDbDataAdapter adpt = new OleDbDataAdapter(cmd);
        DataTable columnDt = new DataTable();
        adpt.Fill(columnDt);
        string cachkey = "_PolicySection" + Session.SessionID;
        Cache.Insert(cachkey, columnDt, null, DateTime.MaxValue, TimeSpan.FromMinutes(cachexp));
        if (columnDt.Rows.Count < 1)
        {
            Lblmsg.Text = "There is no Item to Show !!";
        }
        adpt.Dispose();
        columnDt.Dispose();
    }
    protected void BtnSave_Click(object sender, EventArgs e)
    {
        if (FinalValidation())
        {
            string entitycode = ddlEntity.SelectedValue.Trim();
            string section = TxtSection.Text.Trim();
            string description = TxtSecDescription.Text.Trim();
            try
            {
                OleDbCommand cmd = null;
                cmd = conn.CreateCommand();
                string sql = "";
                if (BtnSave.Text == "Add New Section")
                {
                    sql = "INSERT INTO PPN_POLICYSECTION(SECTIONID,ENTITYCODE,SECTIONCODE,SECTIONDESC) VALUES(SEQ_HRNEWSID.NEXTVAL,?,?,?)";
                    cmd = new OleDbCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@vENTITYCODE", entitycode);
                    cmd.Parameters.AddWithValue("@vSECTIONCODE", section);
                    cmd.Parameters.AddWithValue("@vSECTIONDESC", description);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    Lblmsg.Text = "Policy Section Management has been Created !!";
                    conn.Close();
                }
                else
                {
                    sql = " UPDATE PPN_POLICYSECTION SET ENTITYCODE=?,SECTIONCODE=?,SECTIONDESC=?  WHERE SECTIONID=? ";
                    cmd = new OleDbCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@vENTITYCODE", entitycode);
                    cmd.Parameters.AddWithValue("@vSECTIONCODE", section);
                    cmd.Parameters.AddWithValue("@vSECTIONDESC", description);
                    cmd.Parameters.AddWithValue("@vSECTIONID", Convert.ToString(ViewState["SECTIONID"]));
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    conn.Close();
                    Lblmsg.Text = "Policy Section Management has been Updated !!";
                    BtnSave.Text = "Add New Section";
                    PowerUser.GetPayerPolicySection(entitycode);
                }
            }
            catch (System.Exception ex)
            {
                Lblmsg.Text = "There seems to be an exception !!" + ex.ToString();
            }
            finally
            {
                if (conn.State != ConnectionState.Closed)
                {
                    conn.Close();
                }
            }
           // ddlEntity.ClearSelection();
            TxtSection.Text = "";
            TxtSecDescription.Text = "";
            Fillpolicysection();
        }
    }
    protected void Gridpolicy_SelectedIndexChanged(object sender, EventArgs e)
    {
        BtnSave.Text = "Update Policy Section";
        ViewState["SECTIONID"] = Gridpolicy.SelectedDataKey.Values["SECTIONID"].ToString();
        string entitycode = Gridpolicy.SelectedDataKey.Values["ENTITYCODE"].ToString();
        if (ddlEntity.Items.FindByValue(entitycode) != null)
        {
            ddlEntity.ClearSelection();
            ddlEntity.Items.FindByValue(entitycode).Selected = true;
        }
        string Section = Gridpolicy.SelectedRow.Cells[3].Text;
        TxtSection.Text = Section;
        string Description = Gridpolicy.SelectedRow.Cells[4].Text;
        TxtSecDescription.Text = Description;
    }
    private bool FinalValidation()
    {
        if (ddlEntity.SelectedIndex < 1)
        {
            Lblmsg.Text = "Please Select Entity !!";
            return false;
        }
        else if (TxtSection.Text.Length < 3)
        {
            Lblmsg.Text = "Please Enter Policy Section !!";
            return false;
        }
        else if (TxtSecDescription.Text.Length < 3)
        {
            Lblmsg.Text = "Please Enter Section Description !!";
            return false;
        }
        return true;
    }
    protected void Gridpolicy_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        string cachkey = "_PolicySection" + Session.SessionID;
        if (Cache[cachkey] == null)
        {
            Fillpolicysection();
        }
        DataTable dt = null;
        dt = (DataTable)Cache[cachkey];
        Gridpolicy.PageIndex = e.NewPageIndex;
    }
}
