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

public partial class LabSync_ClaimsPackageRuleDataBulkImport : System.Web.UI.Page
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
            if (!IsPostBack)
            {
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
                ddlTPA.DataSource = payerdt;
                ddlTPA.DataTextField = payerdt.Columns[1].ToString();
                ddlTPA.DataValueField = payerdt.Columns[0].ToString();
                payerdt.DefaultView.Sort = payerdt.Columns[1].ColumnName;
                ddlTPA.DataBind();
                ddlTPA.Items.Insert(0, "Select Payer");
                ddlTPA.Items[0].Value = "0";
                string userRole = Session["userrole"].ToString().Trim();
                if (userRole.Contains("HS Power User") || userRole.Contains("Super"))
                {
                }
                else if (userRole.Contains("Hospital Power User") || userRole.Contains("Admin") || userRole.Contains("Manager"))
                {
                    string entitycode = Session["entitycode"].ToString();
                    ddlTPA.Enabled = false;
                    if (ddlTPA.Items.FindByValue(entitycode) != null)
                    {
                        ddlTPA.ClearSelection();
                        ddlTPA.Items.FindByValue(entitycode).Selected = true;
                        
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
                DdlCitysource.Items.AddRange(Helper.GetCity());
                DdlCitydesti.Items.AddRange(Helper.GetCity());
            }
        }
    }
    private void FillICDPCScopy()
    {
        string entitycode = Convert.ToString(Session["entitycode"]);
        string userRole = Session["userrole"].ToString().Trim();
        string sql = "";
        bool flag = false;
        if (userRole.Contains("HS Power User") || userRole.Contains("Super"))
        {
            sql = "SELECT a.ENTITYCODE,PKGICDCODE,PROVIDERCITY,GENDER,AGEGROUP,(STAYDURMIN ||'-'||STAYDURMAX) duration, ('A:'||PKG_GAMIN ||'-'||PKG_GAMAX || '  B:'||PKG_GBMIN||'-'||PKG_GBMAX || ' C:'||PKG_GCMIN ||'-'||PKG_GCMAX || ' D:'||PKG_GCMIN ||'-'||PKG_GCMAX)TAXMALE,ROOMRENT_MIN ||' - '|| ROOMRENT_MAX ||':'||(' A:'||ROOMRENT_GAMIN ||'-'||ROOMRENT_GAMAX || '  B:'||ROOMRENT_GBMIN||'-'||ROOMRENT_GBMAX || ' C:'||ROOMRENT_GCMIN ||'-'||ROOMRENT_GCMAX || ' D:'||ROOMRENT_GDMIN ||'-'||ROOMRENT_GDMAX)roomrent,ICU_MIN ||' - '|| ICU_MAX ||':'||(' A:'||ICU_GAMIN ||'-'||ICU_GAMAX || '  B:'||ICU_GBMIN||'-'||ICU_GBMAX || ' C:'||ICU_GCMIN ||'-'||ICU_GCMAX || ' D:'||ICU_GDMIN ||'-'||ICU_GDMAX)ICUrent,SURGEONFEE_MIN ||' - '|| SURGEONFEE_MAX ||':'||(' A:'||SURGEONFEE_GAMIN ||'-'||SURGEONFEE_GAMAX || '  B:'||SURGEONFEE_GBMIN||'-'||SURGEONFEE_GBMAX || ' C:'||SURGEONFEE_GCMIN ||'-'||SURGEONFEE_GCMAX || ' D:'||SURGEONFEE_GDMIN ||'-'||SURGEONFEE_GDMAX)SURGEONFEE,DOCFEE_MIN ||' - '|| DOCFEE_MAX ||':'||(' A:'||DOCFEE_GAMIN ||'-'||DOCFEE_GAMAX || '  B:'||DOCFEE_GBMIN||'-'||DOCFEE_GBMAX || ' C:'||DOCFEE_GCMIN ||'-'||DOCFEE_GCMAX || ' D:'||DOCFEE_GDMIN ||'-'||DOCFEE_GDMAX)DOCRATE,NURSEFEE_MIN ||' - '|| NURSEFEE_MAX ||':'||(' A:'||NURSEFEE_GAMIN ||'-'||NURSEFEE_GAMAX || '  B:'||NURSEFEE_GBMIN||'-'||NURSEFEE_GBMAX || ' C:'||NURSEFEE_GCMIN ||'-'||NURSEFEE_GCMAX || ' D:'||NURSEFEE_GDMIN ||'-'||NURSEFEE_GDMAX)NURSRATE,PHARMA_MIN ||' - '|| PHARMA_MAX ||':'||(' A:'||PHARMA_GAMIN ||'-'||PHARMA_GAMAX || '  B:'||PHARMA_GBMIN||'-'||PHARMA_GBMAX || ' C:'||PHARMA_GCMIN ||'-'||PHARMA_GCMAX || ' D:'||PHARMA_GDMIN ||'-'||PHARMA_GDMAX)PHARMARATE,LAB_MIN ||' - '|| LAB_MAX ||':'||(' A:'||LAB_GAMIN ||'-'||LAB_GAMAX || '  B:'||LAB_GBMIN||'-'||LAB_GBMAX || ' C:'||LAB_GCMIN ||'-'||LAB_GCMAX || ' D:'||LAB_GDMIN ||'-'||LAB_GDMAX)LABRATE,IMPLANT_MIN ||' - '|| IMPLANT_MAX ||':'||(' A:'||IMPLANT_GAMIN ||'-'||IMPLANT_GAMAX || '  B:'||IMPLANT_GBMIN||'-'||IMPLANT_GBMAX || ' C:'||IMPLANT_GCMIN ||'-'||IMPLANT_GCMAX || ' D:'||IMPLANT_GDMIN ||'-'||IMPLANT_GDMAX)IMPLANTRATE,OT_MIN ||' - '|| OT_MAX ||':'||(' A:'||OT_GAMIN ||'-'||OT_GAMAX || '  B:'||OT_GBMIN||'-'||OT_GBMAX || ' C:'||OT_GCMIN ||'-'||OT_GCMAX || ' D:'||OT_GDMIN ||'-'||OT_GDMAX)OTRATE,DIALYSIS_MIN ||' - '|| DIALYSIS_MAX ||':'||(' A:'||DIALYSIS_GAMIN ||'-'||DIALYSIS_GAMAX || '  B:'||DIALYSIS_GBMIN||'-'||DIALYSIS_GBMAX|| ' C:'||DIALYSIS_GCMIN ||'-'||DIALYSIS_GCMAX || ' D:'||DIALYSIS_GDMIN ||'-'||DIALYSIS_GDMAX)DIALYSISRATE,ENTITYNAME,ROWNUM,PKGICDDESC FROM PPN_PACKAGEICD_RULES a,HSENTITY_VIEW b WHERE a.ENTITYCODE=b.ENTITYCODE ";
        }
        else
        {
            flag = true;
            sql = "SELECT a.ENTITYCODE,PKGICDCODE,PROVIDERCITY,GENDER,AGEGROUP,(STAYDURMIN ||'-'||STAYDURMAX) duration, ('A:'||PKG_GAMIN ||'-'||PKG_GAMAX || '  B:'||PKG_GBMIN||'-'||PKG_GBMAX || ' C:'||PKG_GCMIN ||'-'||PKG_GCMAX || ' D:'||PKG_GCMIN ||'-'||PKG_GCMAX)TAXMALE,ROOMRENT_MIN ||' - '|| ROOMRENT_MAX ||':'||(' A:'||ROOMRENT_GAMIN ||'-'||ROOMRENT_GAMAX || '  B:'||ROOMRENT_GBMIN||'-'||ROOMRENT_GBMAX || ' C:'||ROOMRENT_GCMIN ||'-'||ROOMRENT_GCMAX || ' D:'||ROOMRENT_GDMIN ||'-'||ROOMRENT_GDMAX)roomrent,ICU_MIN ||' - '|| ICU_MAX ||':'||(' A:'||ICU_GAMIN ||'-'||ICU_GAMAX || '  B:'||ICU_GBMIN||'-'||ICU_GBMAX || ' C:'||ICU_GCMIN ||'-'||ICU_GCMAX || ' D:'||ICU_GDMIN ||'-'||ICU_GDMAX)ICUrent,SURGEONFEE_MIN ||' - '|| SURGEONFEE_MAX ||':'||(' A:'||SURGEONFEE_GAMIN ||'-'||SURGEONFEE_GAMAX || '  B:'||SURGEONFEE_GBMIN||'-'||SURGEONFEE_GBMAX || ' C:'||SURGEONFEE_GCMIN ||'-'||SURGEONFEE_GCMAX || ' D:'||SURGEONFEE_GDMIN ||'-'||SURGEONFEE_GDMAX)SURGEONFEE,DOCFEE_MIN ||' - '|| DOCFEE_MAX ||':'||(' A:'||DOCFEE_GAMIN ||'-'||DOCFEE_GAMAX || '  B:'||DOCFEE_GBMIN||'-'||DOCFEE_GBMAX || ' C:'||DOCFEE_GCMIN ||'-'||DOCFEE_GCMAX || ' D:'||DOCFEE_GDMIN ||'-'||DOCFEE_GDMAX)DOCRATE,NURSEFEE_MIN ||' - '|| NURSEFEE_MAX ||':'||(' A:'||NURSEFEE_GAMIN ||'-'||NURSEFEE_GAMAX || '  B:'||NURSEFEE_GBMIN||'-'||NURSEFEE_GBMAX || ' C:'||NURSEFEE_GCMIN ||'-'||NURSEFEE_GCMAX || ' D:'||NURSEFEE_GDMIN ||'-'||NURSEFEE_GDMAX)NURSRATE,PHARMA_MIN ||' - '|| PHARMA_MAX ||':'||(' A:'||PHARMA_GAMIN ||'-'||PHARMA_GAMAX || '  B:'||PHARMA_GBMIN||'-'||PHARMA_GBMAX || ' C:'||PHARMA_GCMIN ||'-'||PHARMA_GCMAX || ' D:'||PHARMA_GDMIN ||'-'||PHARMA_GDMAX)PHARMARATE,LAB_MIN ||' - '|| LAB_MAX ||':'||(' A:'||LAB_GAMIN ||'-'||LAB_GAMAX || '  B:'||LAB_GBMIN||'-'||LAB_GBMAX || ' C:'||LAB_GCMIN ||'-'||LAB_GCMAX || ' D:'||LAB_GDMIN ||'-'||LAB_GDMAX)LABRATE,IMPLANT_MIN ||' - '|| IMPLANT_MAX ||':'||(' A:'||IMPLANT_GAMIN ||'-'||IMPLANT_GAMAX || '  B:'||IMPLANT_GBMIN||'-'||IMPLANT_GBMAX || ' C:'||IMPLANT_GCMIN ||'-'||IMPLANT_GCMAX || ' D:'||IMPLANT_GDMIN ||'-'||IMPLANT_GDMAX)IMPLANTRATE,OT_MIN ||' - '|| OT_MAX ||':'||(' A:'||OT_GAMIN ||'-'||OT_GAMAX || '  B:'||OT_GBMIN||'-'||OT_GBMAX || ' C:'||OT_GCMIN ||'-'||OT_GCMAX || ' D:'||OT_GDMIN ||'-'||OT_GDMAX)OTRATE,DIALYSIS_MIN ||' - '|| DIALYSIS_MAX ||':'||(' A:'||DIALYSIS_GAMIN ||'-'||DIALYSIS_GAMAX || '  B:'||DIALYSIS_GBMIN||'-'||DIALYSIS_GBMAX|| ' C:'||DIALYSIS_GCMIN ||'-'||DIALYSIS_GCMAX || ' D:'||DIALYSIS_GDMIN ||'-'||DIALYSIS_GDMAX)DIALYSISRATE,ENTITYNAME,ROWNUM,PKGICDDESC FROM PPN_PACKAGEICD_RULES a,HSENTITY_VIEW b WHERE a.ENTITYCODE=b.ENTITYCODE and a.ENTITYCODE=? and PROVIDERCITY=? ";
        }
        OleDbCommand cmd = new OleDbCommand(sql, conn);
        if (flag)
        {
            cmd.Parameters.AddWithValue("ventitycode", entitycode);
            cmd.Parameters.AddWithValue("vcity", DdlCitydesti.SelectedItem.Text);
        }
        OleDbDataAdapter adpt = new OleDbDataAdapter(cmd);
        DataTable columnDt = new DataTable();
        try
        {
            adpt.Fill(columnDt);
            string cachkey = "ICDPCSBULKCOPY" + Session.SessionID;
            Cache.Insert(cachkey, columnDt, null, DateTime.MaxValue, TimeSpan.FromMinutes(cachexp));
            GV1.DataSource = columnDt;
            GV1.DataBind();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an exception !!" + ex.ToString();
        }
        finally
        {
            columnDt.Dispose();
            cmd.Dispose();
            adpt.Dispose();
        }
    }
    protected void BTNUpdate_Click(object sender, EventArgs e)
    {
        string entitycode = ddlTPA.SelectedValue.Trim();
        string entityname = ddlTPA.SelectedItem.Text;
        string Sourcecity = DdlCitysource.SelectedItem.Text;
        string Destinationcity = DdlCitydesti.SelectedItem.Text;
        DataTable soudt = new DataTable();
        DataTable destdt = new DataTable();
        OleDbDataAdapter ada = null;
        OleDbCommand cmd = null;
        OleDbCommand insertcmd = null;
        string sql = "";


        if (FinalValidation())
        {
            sql = "select * from PPN_PACKAGEICD_RULES where ENTITYCODE=? and PROVIDERCITY =? ";
            OleDbCommand soucmd = new OleDbCommand(sql, conn);
            soucmd.Parameters.AddWithValue("vENTITYCODE", entitycode);
            soucmd.Parameters.AddWithValue("vPROVIDERCITY", Sourcecity);
            OleDbDataAdapter souada = new OleDbDataAdapter(soucmd);
            souada.Fill(soudt);

            if (soudt.Rows.Count > 0)
            {
                sql = "select * from PPN_PACKAGEICD_RULES where ENTITYCODE=? and PROVIDERCITY =? ";
                cmd = new OleDbCommand(sql, conn);
                cmd.Parameters.AddWithValue("vENTITYCODE", entitycode);
                cmd.Parameters.AddWithValue("vPROVIDERCITY", Destinationcity);
                ada = new OleDbDataAdapter(cmd);
                ada.Fill(destdt);
                double sourcecnt = soudt.Rows.Count;
                double destcnt = destdt.Rows.Count;
                if (destcnt >= (sourcecnt / 2))
                {
                    ViewState["piename"] = Destinationcity;
                    ViewState["desicnt"] = destdt.Rows.Count;
                    ViewState["sourcnt"] = soudt.Rows.Count;
                    ViewState["source"] = Sourcecity;
                    ModalPopupExtender2.Show();
                }
                else
                {
                    insertcmd = conn.CreateCommand();
                    insertcmd.CommandText = "Payer_DELETEImportbulkicdpcs";
                    insertcmd.CommandType = CommandType.StoredProcedure;
                    insertcmd.Parameters.AddWithValue("@vENTITYCODE", entitycode);
                    insertcmd.Parameters.AddWithValue("@vSourcecity", Sourcecity);
                    insertcmd.Parameters.AddWithValue("@vPROVIDERCITY", Destinationcity);
                    try
                    {
                        conn.Open();
                        insertcmd.ExecuteNonQuery();
                        conn.Close();
                        Lblmsg.Text = "Bulk Import of Package Validation/Alerts Rules from Source City:" + Sourcecity + " having " + soudt.Rows.Count + " Records insert to Destination City:" + Destinationcity + "  !!";
                        FillICDPCScopy();
                    }
                    catch (Exception ex)
                    {
                        Lblmsg.Text = "There seems to be an exception !!" + ex.ToString();
                    }
                    finally
                    {
                        if (conn.State != ConnectionState.Closed)
                            conn.Close();
                        if (insertcmd != null)
                            insertcmd.Dispose();
                    }
                }
            }
            else
            {
                Lblmsg.Text = "There is no Item to Show !!";
            }
        }

    }
    private bool FinalValidation()
    {
        if (ddlTPA.SelectedIndex < 1)
        {
            Lblmsg.Text = "Please Select Payer !!";
            return false;
        }
        else if (DdlCitysource.SelectedIndex < 1)
        {
            Lblmsg.Text = "Please Select Source City !!";
            return false;
        }
        else if (DdlCitydesti.SelectedIndex < 1)
        {
            Lblmsg.Text = "Please Select Destination City !!";
            return false;
        }
        else if (DdlCitysource.SelectedItem.Text == DdlCitydesti.SelectedItem.Text)
        {
            Lblmsg.Text = "You Can Not Select same Source City and Destination City !!";
            return false;
        }
        return true;
    }
    protected void GV1_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        string cachkey = "ICDPCSBULKCOPY" + Session.SessionID;
        if (Cache[cachkey] == null)
        {
            FillICDPCScopy();
        }
        DataTable dt = null;
        dt = (DataTable)Cache[cachkey];
        GV1.PageIndex = e.NewPageIndex;
    }
    protected void BtnSMSYes_Click(object sender, EventArgs e)
    {
        string entitycode = ddlTPA.SelectedValue.Trim();
        string entityname = ddlTPA.SelectedItem.Text;
        string Sourcecity = DdlCitysource.SelectedItem.Text;
        string Destinationcity = DdlCitydesti.SelectedItem.Text;
        OleDbCommand delcmd = null;
        delcmd = conn.CreateCommand();
        delcmd.CommandText = "Payer_DELETEImportbulkicdpcs";
        delcmd.CommandType = CommandType.StoredProcedure;
        delcmd.Parameters.AddWithValue("@vENTITYCODE", entitycode);
        delcmd.Parameters.AddWithValue("@vSourcecity", Sourcecity);
        delcmd.Parameters.AddWithValue("@vPROVIDERCITY", Destinationcity);
        try
        {
            conn.Open();
            delcmd.ExecuteNonQuery();
            conn.Close();
            Lblmsg.Text = "Bulk Import of Package Validation/Alerts Rules from Destination City:" + Destinationcity + " having " + Convert.ToString(ViewState["desicnt"]) + " Records  deleted and Source City:" + Sourcecity + " having " + Convert.ToString(ViewState["sourcnt"]) + " Records Inserted !!";
            FillICDPCScopy();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an exception !!" + ex.ToString();
        }
        finally
        {
            if (conn.State != ConnectionState.Closed)
                conn.Close();
            if (delcmd != null)
                delcmd.Dispose();
        }
    }
}
