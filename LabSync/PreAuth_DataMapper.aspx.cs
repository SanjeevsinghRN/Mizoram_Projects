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

public partial class LabSync_PreAuth_DataMapper : System.Web.UI.Page
{
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["IBMConn"].ConnectionString);
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["userid"] == null)
        {
            Response.Redirect("~/hConnect/LoginPPN.aspx");
        }
        else
        {
            Lblmsg.Text = "";
            if (!IsPostBack)
            {
                string userRole = Session["userRole"].ToString();
                if (userRole.Contains("HS Power User") || userRole.Contains("Super"))
                {
                    if (Application["AllTPA"] == null)
                    {
                        Application["AllTPA"] = Helper.GetALLTPA();
                    }
                    DataTable zonedt = (DataTable)Application["AllTPA"];
                    ddlTPA.DataSource = zonedt;
                    ddlTPA.DataTextField = Convert.ToString(zonedt.Columns[1]);
                    ddlTPA.DataValueField = Convert.ToString(zonedt.Columns[0]);
                    ddlTPA.DataBind();
                    ddlTPA.Items.Insert(0, "Select Payer");
                    ddlTPA.Items[0].Value = "0";
                    Filltable();
                    Filltype();
                }
                else
                {
                    Response.Redirect("~/hConnect/LoginPPN.aspx");
                }
            }
        }
    }
    protected void DdlexcelColumnNo_OnSelectedIndexChanged(object sender, EventArgs e)
    {
        Fillfieldname();
        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "setTimeout('onUpdated()',200);", true);
    }
    private void Filltable()
    {
        Ddltabname.Items.Add("Select Table Name");
        Ddltabname.Items.Add("BROWSER");
        Ddltabname.Items.Add("CLAIMSBROWSER");
        Ddltabname.Items.Add("CLAIMSHISTORYTABLE");
        Ddltabname.Items.Add("EXTENDED_CLAIMS");
        Ddltabname.Items.Add("HOSPDETAILS");
        Ddltabname.Items.Add("PATIENTINFODETAILS");
        Ddltabname.Items.Add("PATIENTMEDIDETAIL");
        Ddltabname.Items.Add("TPACLAIMSINFO");
        Ddltabname.Items.Add("TPADETAILS");
        Ddltabname.Items.Add("PPN_PATADDINFO");
        Ddltabname.Items.Add("CGHS_CLAIM_VALID");
        Ddltabname.Items.Add("CGHS_PREAUTH_VALID");
        
    }
    private void Filltype()
    {
        ddltype.Items.Add("Select Data Type");
        ddltype.Items.Add("BIGINT");
        ddltype.Items.Add("BOOLEAN");
        ddltype.Items.Add("CHAR");
        ddltype.Items.Add("CLOB");
        ddltype.Items.Add("DATE");
        ddltype.Items.Add("DATETIME");
        ddltype.Items.Add("DECIMAL");
        ddltype.Items.Add("INT");
        ddltype.Items.Add("INTEGER");
        ddltype.Items.Add("NVARCHAR");
        ddltype.Items.Add("NUMBER");
        ddltype.Items.Add("NUMEREIC");
        ddltype.Items.Add("VARCHAR");
        ddltype.Items.Add("VARCHAR2");
        ddltype.Items.Add("TIMESTAMP");
        ddltype.Items.Add("TINYINT");
    }
    private void Fillfieldname()
    {
        string entitycode = Convert.ToString(Session["entitycode"]);
        string tablename = Ddltabname.SelectedItem.Text.Trim();
        string sql = "";
        sql = "SELECT COLUMN_NAME FROM USER_TAB_COLUMNS WHERE TABLE_NAME =? ";
        OleDbCommand cmd = new OleDbCommand(sql, conn);
        cmd.Parameters.AddWithValue("@tab2", tablename);
        OleDbDataAdapter adpt = new OleDbDataAdapter(cmd);
        DataTable columnDt = new DataTable();
        adpt.Fill(columnDt);
        DdlMappedField.DataSource = columnDt;
        DdlMappedField.DataTextField = Convert.ToString(columnDt.Columns[0]);
        DdlMappedField.DataValueField = Convert.ToString(columnDt.Columns[0]);
        DdlMappedField.DataBind();
        DdlMappedField.Items.Insert(0, "Select Mapping Field");
        DdlMappedField.Items[0].Value = "0";
    }
    protected void DdlMappedField_OnSelectedIndexChanged(object sender, EventArgs e)
    {
        FillDATATYPE();
        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "setTimeout('onUpdated()',200);", true);
    }
    private void FillDATATYPE()
    {
        string entitycode = Convert.ToString(Session["entitycode"]);
        string tablename = Ddltabname.SelectedItem.Text.Trim();
        string fieldname = DdlMappedField.SelectedItem.Text;
        string sql = "SELECT data_type,data_length FROM USER_TAB_COLUMNS WHERE TABLE_NAME =? AND COLUMN_NAME=? ";
        OleDbCommand cmd = new OleDbCommand(sql, conn);
        cmd.Parameters.AddWithValue("@tab1", tablename);
        cmd.Parameters.AddWithValue("@tab1", fieldname);
        OleDbDataAdapter adpt = new OleDbDataAdapter(cmd);
        DataTable columnDt = new DataTable();
        adpt.Fill(columnDt);
        lbltype.Text = Convert.ToString(columnDt.Rows[0].ItemArray.GetValue(0));
        lbllength.Text = Convert.ToString(columnDt.Rows[0].ItemArray.GetValue(1));
    }
    protected void BtnReset_Click(object sender, EventArgs e)
    {
        BTNUpdate.Text = "Save";
        Ddltabname.Enabled = true;
        Ddltabname.ClearSelection();
        DdlMappedField.ClearSelection();
        DdlMappedField.Enabled = true;

        CBMandatory.Checked = false;
        CBMandatorytpa.Checked = false;
        lbllength.Text = "";
        lbltype.Text = "";
        TxtMapper.Text = "";
        ddltype.ClearSelection();
        txtleng.Text = "";
        ViewState["mapfld"] = "";
    }
    protected void BTNUpdate_Click(object sender, EventArgs e)
    { 
        string payercode = ddlTPA.SelectedValue;
        if (ddlTPA.SelectedIndex > 0)
        {
            if (Ddltabname.SelectedIndex > 0)
            {
                if (DdlMappedField.SelectedIndex > 0)
                {
                    string tablename = Ddltabname.SelectedItem.Text.Trim();
                    string mapfield = DdlMappedField.SelectedItem.Text.Trim();
                    string hstype = lbltype.Text.Trim();
                    string hsleng = lbllength.Text.Trim();
                    string mandatory = "N";
                    if (CBMandatory.Checked)
                    {
                        mandatory = "Y";
                    }
                    string header = TxtMapper.Text.Trim();
                    string maptype = ddltype.SelectedItem.Text;
                    string maplen = txtleng.Text.Trim();
                    string mapermandatory = "N";
                    if (CBMandatorytpa.Checked)
                    {
                        mapermandatory = "Y";
                    }
                    string sql = "";
                    OleDbCommand cmd;
                    try
                    {
                        if (BTNUpdate.Text.Equals("Save"))
                        {
                            sql = "INSERT INTO FIELD_MAPPER(ENTITYCODE,HSTABLENAME,HSFIELDNAME,HSFIELDTYPE,HSFIELDLEN,HSMANDATORY,MAPPERFIELDNAME,MAPPERFIELDTYPE,MAPPERFIELDLEN,TPAMANDATORY) VALUES(?,?,?,?,?,?,?,?,?,?)";
                            cmd = new OleDbCommand(sql, conn);
                            cmd.Parameters.AddWithValue("@vENTITYCODE", payercode);
                            cmd.Parameters.AddWithValue("@vHSTABLENAME", tablename);
                            cmd.Parameters.AddWithValue("@vHSFIELDNAME", mapfield);
                            cmd.Parameters.AddWithValue("@vHSFIELDTYPE", hstype);
                            cmd.Parameters.AddWithValue("@vHSFIELDLEN", hsleng);
                            cmd.Parameters.AddWithValue("@vHSMANDATORY", mandatory);
                            cmd.Parameters.AddWithValue("@vMAPPERFIELDNAME", header);
                            cmd.Parameters.AddWithValue("@vMAPPERFIELDTYPE", maptype);
                            cmd.Parameters.AddWithValue("@vMAPPERFIELDLEN", maplen);
                            cmd.Parameters.AddWithValue("@TPAMANDATORY", mapermandatory);
                            conn.Open();
                            cmd.ExecuteNonQuery();
                            conn.Close();
                            Lblmsg.Text = " HS Table " + tablename + " Field :" + header + " is Mapped to Payer Mapper Field: " + mapfield + " !!";
                        }
                        else
                        {
                            sql = "UPDATE FIELD_MAPPER set HSFIELDTYPE=?,HSFIELDLEN=?,HSMANDATORY=?,MAPPERFIELDTYPE=?,MAPPERFIELDLEN=?,TPAMANDATORY=?,MAPPERFIELDNAME=?  where ENTITYCODE=? and HSTABLENAME=? and HSFIELDNAME=? and MAPPERFIELDNAME=? ";
                            cmd = new OleDbCommand(sql, conn);
                            cmd.Parameters.AddWithValue("@vHSFIELDTYPE", hstype);
                            cmd.Parameters.AddWithValue("@vHSFIELDLEN", hsleng);
                            cmd.Parameters.AddWithValue("@vHSMANDATORY", mandatory);
                            cmd.Parameters.AddWithValue("@vMAPPERFIELDTYPE", maptype);
                            cmd.Parameters.AddWithValue("@vMAPPERFIELDLEN", maplen);
                            cmd.Parameters.AddWithValue("@TPAMANDATORY", mapermandatory);
                            cmd.Parameters.AddWithValue("@vMAPPERFIELDNAME", header);
                            cmd.Parameters.AddWithValue("@vENTITYCODE", payercode);
                            cmd.Parameters.AddWithValue("@vHSTABLENAME", tablename);
                            cmd.Parameters.AddWithValue("@vHSFIELDNAME", mapfield);
                            cmd.Parameters.AddWithValue("@vMAPPERFIELDNAME", Convert.ToString(ViewState["mapfld"]));
                            conn.Open();
                            cmd.ExecuteNonQuery();
                            conn.Close();
                            Lblmsg.Text = "HS Table " + tablename + " Field :" + header + " is Mapped to Payer Mapper Field: " + mapfield + " is Updated !!";
                            BTNUpdate.Text = "Save";
                        }
                    }
                    catch (System.Exception ex)
                    {
                        Lblmsg.Text = "There seems to be an exception !!";
                    }
                    finally
                    {
                        if (conn.State != ConnectionState.Closed)
                        {
                            conn.Close();
                        }
                    }
                    DdlMappedField.Enabled = true;
                    DdlMappedField.ClearSelection();
                    Ddltabname.Enabled = true;
                    Ddltabname.ClearSelection();
                    lbllength.Text = "";
                    lbltype.Text = "";
                    TxtMapper.Text = "";
                    ddltype.ClearSelection();
                    txtleng.Text = "";
                    CBMandatory.Checked = false;
                    CBMandatorytpa.Checked = false;
                   // PowerUser.XMlFieldMapping_Entity(payercode);
                    FillTemplate();
                }
                else
                {
                    Lblmsg.Text = "Please Select a Mapping Field";
                }
            }
            else
            {
                Lblmsg.Text = "Please Select a Excel column No.";
            }
        }
        else
        {
            Lblmsg.Text = "Please Select a Payer";
        }
    }
    protected void GVExcelTemplate_SelectedIndexChanged(object sender, EventArgs e)
    {
        BTNUpdate.Text = "Update";
        ViewState["mapfld"] = GVExcelTemplate.SelectedDataKey.Value.ToString().Trim();
        string excelcolmn = GVExcelTemplate.SelectedRow.Cells[0].Text;
        string mapfield = GVExcelTemplate.SelectedRow.Cells[1].Text;
        string hsfieldtype = GVExcelTemplate.SelectedRow.Cells[2].Text;
        string hsfieldlen = GVExcelTemplate.SelectedRow.Cells[3].Text;
        string mandatory = GVExcelTemplate.SelectedRow.Cells[4].Text;
        string tpafield = GVExcelTemplate.SelectedRow.Cells[5].Text;
        string pdatatype = GVExcelTemplate.SelectedRow.Cells[6].Text;
        string tpafieldlen = GVExcelTemplate.SelectedRow.Cells[7].Text;
        string tpamandatory = GVExcelTemplate.SelectedRow.Cells[8].Text;
        Ddltabname.ClearSelection();
        if (Ddltabname.Items.FindByText(excelcolmn) != null)
        {
            Ddltabname.Items.FindByText(excelcolmn).Selected = true;
        }
        Ddltabname.Enabled = false;
        Fillfieldname();
        
        DdlMappedField.ClearSelection();
        if (DdlMappedField.Items.FindByText(mapfield) != null)
        {
            DdlMappedField.Items.FindByText(mapfield).Selected = true;
        }

        DdlMappedField.Enabled = false;
        lbltype.Text = hsfieldtype;
        lbllength.Text = hsfieldlen;
        if (mandatory.Equals("Y"))
        {
            CBMandatory.Checked = true;
        }
        else
        {
            CBMandatory.Checked = false;
        }
        TxtMapper.Text = tpafield;
        ddltype.ClearSelection();
        if (ddltype.Items.FindByText(pdatatype) != null)
        {
            ddltype.Items.FindByText(pdatatype).Selected = true;
        }
        txtleng.Text = tpafieldlen;
        if (tpamandatory.Equals("Y"))
        {
            CBMandatorytpa.Checked = true;
        }
        else
        {
            CBMandatorytpa.Checked = false;
        }
    }
    protected void ddlTPA_SelectedIndexChanged(object sender, EventArgs e)
    {
        FillTemplate();
    }
    private void FillTemplate()
    {
        if (ddlTPA.SelectedIndex > 0)
        {
            string sql = "SELECT * FROM FIELD_MAPPER where ENTITYCODE=? order by HSFIELDNAME asc ";
            OleDbCommand cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vPayercode", ddlTPA.SelectedValue);
            OleDbDataAdapter adpt = new OleDbDataAdapter(cmd);
            DataTable columnDt = new DataTable();
            adpt.Fill(columnDt);
            if (columnDt.Rows.Count > 0)
            {
                GVExcelTemplate.DataSource = columnDt;
                GVExcelTemplate.DataBind();
            }
            else
            {
                GVExcelTemplate.DataSource = "";
                GVExcelTemplate.DataBind();
                Lblmsg.Text = "No Item to Show !!";
            }
        }
        else
        {
            GVExcelTemplate.DataSource = "";
            GVExcelTemplate.DataBind();
        }
    }
}
