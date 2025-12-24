using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using System.IO;
using System.Threading;
using RN.CLAIM_COMMON;
using RN.CLAIM_MODEL;

public partial class CGHS_FieldDoctorPreAuth : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    NewEntityBAL objNewEntityBAL = null;
    ZoneBAL objZoneBAL = null;
    PreAuthBAL objPreAuthBAL = null;
    Common_Model objCommon_model = new Common_Model();
    FieldDoctorBAL objFieldDoctorBAL = null;
    DownloadBAL fBAL = new DownloadBAL(); //added by Karthick on 15-12-2014 - file upload download
    int UploadFileMaxSize = Convert.ToInt32(ConfigurationManager.AppSettings["UploadFile_MaxSize"]);
    int Uploadinmb = 0;
    double cacheExp = 5;
    #endregion

    #region EVENT METHODS
    protected void Page_Load(object sender, EventArgs e)
    {
        Uploadinmb = ((UploadFileMaxSize / 1024) / 1024);
        try
        {
            
            if (Session["userid"] == null)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "popup_window=window.open('../hConnect/LoginPPN.aspx','_top','menubar=1,scrollbars=1,resizable=1');", true);
            }
            else
            {
                ObjectDataSource1.SelectMethod = "Select";
                ObjectDataSource1.TypeName = "Fieldpreauth";
                ClaimsGrid.DataSourceID = "ObjectDataSource1";
                Lblmsg.Text = "";
                if (!IsPostBack)
                {

                    getAffHospitals();
                    getTPAZOne();
                    hidType.Value = "Unprocessed";
                    fillgridview();
                    string entitytype = Convert.ToString(Session["entitytype"]);
                    if (entitytype.Equals("T") || entitytype.Equals("I"))
                    {

                    }
                    else if (entitytype.Equals("H"))
                    {
                        DDLtpaZone.Visible = false;
                        ddlHosp.Visible = false;
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "popup_window=window.open('../hConnect/LoginPPN.aspx','_top','menubar=1,scrollbars=1,resizable=1');", true);
                    }

                }
            }

        }
		catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. !!" + ex.ToString();
        }
    }

    protected void BtnSaveUpdate_Click(object sender, EventArgs e)
    {
        try
        {
            preauthclass objpreauthclass = new preauthclass();
            PPNPatientAdditionalInfoBO objPPNPatientAdditionalInfoBO = new PPNPatientAdditionalInfoBO();
            objPreAuthBAL = new PreAuthBAL();
            string refno = "";
            string hid = "";
            if (ViewState["refno"] != null)
            {
                refno = Convert.ToString(ViewState["refno"]);
            }
            if (ViewState["hid"] != null)
            {
                hid = Convert.ToString(ViewState["hid"]);
            }
            if (refno.Length > 0 && hid.Length > 0)
            {
                string status = "FIELD REPORTS UPLOADED";
                string SaveLocation = fBAL.getUploadPath("PREAUTH"); //added by Karthick on 15-12-2014 - file upload download
                bool emailsend = false;
                string fileName = "";
                string fileExt = "";
                string msg = "";
                if (fileReport.HasFile)
                {
                    fileExt = System.IO.Path.GetExtension(fileReport.PostedFile.FileName);
                    if (!(fileExt.ToLower().EndsWith(".doc") || fileExt.ToLower().EndsWith(".pdf")))
                    {
                        Lblmsg.Text = "Only pdf and doc File Format is Allowed !!";
                        return;
                    }
                    fileName = refno + "_" + hid + "_FieldReport" + fileExt;
                    if ((fileReport.PostedFile.ContentLength > 0) && (fileReport.PostedFile.ContentLength < UploadFileMaxSize))
                    {
                        SaveLocation = SaveLocation + fileName;
                        try
                        {
                            fileReport.PostedFile.SaveAs(SaveLocation);
                        }
                        catch (Exception ex)
                        {
                            msg = "File " + fileName + " Cannot be Uploaded ... Invalid File !!";
                            fileName = "";
                        }
                    }
                    else
                    {
                        msg = "File " + fileName + " Cannot be Uploaded ... Size Should be Less Than " + Uploadinmb + " MB !!";
                        fileName = "";
                    }
                }
                else if (TxtFieldRem.Text.Trim().Length < 3)
                {
                    Lblmsg.Text = "Please Select Report File or Enter Field Doctor Remarks !!";
                    return;
                }
                string updatefile = "";
                objpreauthclass.REMARKS = updatefile;
                objpreauthclass.FVSTATUS = status;
                if (DdlFieldDoctor.SelectedIndex > 0)
                {
                    objpreauthclass.FIELD_DOCTOR = DdlFieldDoctor.SelectedItem.Text.Trim();
                }
                else
                {
                    objpreauthclass.FIELD_DOCTOR = "";
                }
                string remarks = TxtFieldRem.Text.Trim();
                if (remarks.Length > 1000)
                {
                    remarks = remarks.Substring(0, 1000);
                }
                objpreauthclass.FIELD_REMARKS = remarks;
                if (fileName.Length > 3)
                {
                    objpreauthclass.FIELD_REPORT = fileName;
                }
                objpreauthclass.REPORTBY = Convert.ToString(Session["userid"]);
                if (DdlFieldDoctor.SelectedIndex > 0)
                {
                    objpreauthclass.FIELD_DOCTORID = DdlFieldDoctor.SelectedValue.Trim();
                }
                else
                {
                    objpreauthclass.FIELD_DOCTORID = "";
                }
                objpreauthclass.REFNO = refno;

                try
                {
                    emailsend = true;

                    objCommon_model.UpdateFieldDoctorInfo(objpreauthclass);

                }
                finally
                {
                    if (emailsend)
                    {
                        if (BtnSaveUpdate.Text.Equals("Save"))
                        {
                            Lblmsg.Text = "Patient " + LblPatient.Text + "'s Preauth Field Report has been Saved. " + msg;
                        }
                        else
                        {
                            Lblmsg.Text = "Patient " + LblPatient.Text + "'s Preauth Field Report has been Updated. " + msg;
                        }
                        hidType.Value = "Processed";
                        fillgridview();
                        Tab_FieldReport.Visible = false;
                        ClearFields();
                    }
                }
            }
            else
            {
                Lblmsg.Text = "Invalid RefNo or Histroy ID !!";
            }
        }
		catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. !!" + ex.ToString();
        }
    }

    protected void lbReport_OnCommand(object sender, CommandEventArgs e)
    {
        try
        {
            byte[] returnFile = fBAL.downloadFiles("PREAUTH", e.CommandName.ToString());   //added by Karthick on 15-12-2014 - file upload download
            if (returnFile != null)
            {
                string result = System.Text.Encoding.ASCII.GetString(returnFile);
                if (result.Equals("FileServerDown"))
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('The server is busy. Please download the file after sometime.');", true);
                    Lblmsg.Text = "The server is busy. Please download the file after sometime.";
                }
                else
                {
                    Response.Clear();
                    Response.AddHeader("Content-Disposition", "attachment; filename=" + e.CommandName.ToString());
                    Response.AddHeader("Content-Length", returnFile.Length.ToString());
                    Response.ContentType = "application/octet-stream";
                    Response.BinaryWrite(returnFile);
                    Response.End();
                }
            }
            else
            {
                Lblmsg.Text = "The File " + e.CommandName.ToString() + " doesn't Exists !!";
            }
        }
		catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. !!" + ex.ToString();
        }
    }

    protected void BtnClear_Click(object sender, EventArgs e)
    {
        try
        {
            ClearFields();
        }
		catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. !!" + ex.ToString();
        }
    }

    protected void BtnProcessed_Click(object sender, EventArgs e)
    {
        try
        {
            hidType.Value = "Processed";
            fillgridview();
            Tab_FieldReport.Visible = false;
        }
		catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. !!" + ex.ToString();
        }
    }

    protected void BtnUnProcessed_Click(object sender, EventArgs e)
    {
        try
        {
            hidType.Value = "Unprocessed";
            fillgridview();
            Tab_FieldReport.Visible = false;
        }
		catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. !!" + ex.ToString();
        }
    }

    protected void Btnsearch_Click(object sender, EventArgs e)
    {
        try
        {
            Tab_FieldReport.Visible = false;
            string serachkey = Textsearch.Text.Trim();
            if (serachkey.Length > 2)
            {
                hidType.Value = "Search";
                fillgridview();
            }
            else
            {
                Lblmsg.Text = "Please Enter Search input of atleast 3 Character !!";
            }
        }
		catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. !!" + ex.ToString();
        }
    }

    protected void DDLtpaZone_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            hidType.Value = "Zone";
            fillgridview();
            Tab_FieldReport.Visible = false;
        }
		catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. !!" + ex.ToString();
        }
    }

    protected void ddlHosp_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            hidType.Value = "Hospital";
            fillgridview();
            Tab_FieldReport.Visible = false;
        }
		catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. !!" + ex.ToString();
        }
    }

    protected void ClaimsGrid_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            objFieldDoctorBAL = new FieldDoctorBAL();
            string Cachkey = "Fieldpreauth_" + Session.SessionID;
            if (Cache[Cachkey] == null)
            {
                fillgridview();
            }
            Tab_FieldReport.Visible = true;
            ViewState["refno"] = ClaimsGrid.SelectedDataKey.Values[0].ToString().Trim();
            ViewState["hid"] = ClaimsGrid.SelectedDataKey.Values[2].ToString().Trim();
            LblPatient.Text = ClaimsGrid.SelectedRow.Cells[1].Text.Trim();
            LblHosp.Text = ClaimsGrid.SelectedRow.Cells[3].Text.Trim();
            TxtFieldRem.Text = ClaimsGrid.SelectedDataKey.Values[1].ToString().Trim().Replace("&nbsp;", "");
            if (ClaimsGrid.SelectedRow.Cells[7].Text.Replace("&nbsp;", "").Trim().Length > 9)
            {
                BtnSaveUpdate.Text = "Update";
            }
            else
            {
                BtnSaveUpdate.Text = "Save";
            }
            ViewState["TPARESPONSE"] = ClaimsGrid.SelectedDataKey.Values[5].ToString().Trim();
            ViewState["HOSPCODE"] = ClaimsGrid.SelectedDataKey.Values[3].ToString().Trim();
            string payercode = Convert.ToString(Session["entitycode"]);
            string providercode = Convert.ToString(ViewState["HOSPCODE"]);
            string cachkey = payercode + "_" + providercode + "_" + "FD";
            if (Cache[cachkey] == null)
            {
                objFieldDoctorBAL.CreateFieldDoctor(payercode, providercode);
            }
            DataTable dt = new DataTable();
            dt = (DataTable)Cache[cachkey];
            DdlFieldDoctor.DataSource = dt;
            DdlFieldDoctor.DataTextField = dt.Columns[1].ToString();
            DdlFieldDoctor.DataValueField = dt.Columns[0].ToString();
            DdlFieldDoctor.DataBind();
            DdlFieldDoctor.Items.Insert(0, "Select Field Doctor");
            string docname = ClaimsGrid.SelectedRow.Cells[8].Text.Trim().Replace("&nbsp;", "");
            string field = ClaimsGrid.SelectedRow.Cells[9].Text.Trim().Replace("&nbsp;", "");
            if (field.Length > 3)
            {
                if (DdlFieldDoctor.Items.FindByText(field) != null)
                {
                    DdlFieldDoctor.ClearSelection();
                    DdlFieldDoctor.Items.FindByText(field).Selected = true;
                }
            }
            else
            {
                if (DdlFieldDoctor.Items.FindByText(docname) != null)
                {
                    DdlFieldDoctor.ClearSelection();
                    DdlFieldDoctor.Items.FindByText(docname).Selected = true;
                }
            }
        }
		catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. !!" + ex.ToString();
        }
    }

    protected void ClaimsGrid_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        try
        {
            string Cachkey = "Fieldpreauth_" + Session.SessionID;
            if (Cache[Cachkey] == null)
            {
                fillgridview();
            }
            DataTable dt = (DataTable)Cache[Cachkey];
            ClaimsGrid.PageIndex = e.NewPageIndex;
        }
		catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. !!" + ex.ToString();
        }
    }

    protected void ClaimsGrid_OnRowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                LinkButton lbDownload = (LinkButton)e.Row.FindControl("lbReport");
                ScriptManager ScriptManager1 = ScriptManager.GetCurrent(this.Page);
                ScriptManager1.RegisterPostBackControl(lbDownload);
            }
        }
		catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. !!" + ex.ToString();
        }
    }
    #endregion

    #region PRIVATE METHODS

    private void ClearFields()
    {
        Tab_FieldReport.Visible = false;
        BtnSaveUpdate.Text = "Save";
        LblPatient.Text = "";
        LblHosp.Text = "";
        TxtFieldRem.Text = "";
    }

    public void getAffHospitals()
    {
        objNewEntityBAL = new NewEntityBAL();
        string entitycode = Convert.ToString(Session["entitycode"]);
        string keyEntityCodeCahe = entitycode + "_AFF";
        DataTable getAffHospDT;
        if (Cache[keyEntityCodeCahe] == null)
        {
            getAffHospDT = new DataTable();
            getAffHospDT = objNewEntityBAL.GetAffHospitals(entitycode);
            Cache.Insert(keyEntityCodeCahe, getAffHospDT, null, DateTime.MaxValue, TimeSpan.FromMinutes(25));
        }
        else
        {
            getAffHospDT = (DataTable)Cache[keyEntityCodeCahe];
        }
        ddlHosp.DataSource = getAffHospDT;
        ddlHosp.DataTextField = Convert.ToString(getAffHospDT.Columns[1]);
        ddlHosp.DataValueField = Convert.ToString(getAffHospDT.Columns[0]);
        ddlHosp.DataBind();
        ddlHosp.Items.Insert(0, "  All ");
    }

    public void getTPAZOne()
    {
        objZoneBAL = new ZoneBAL();
        string entitycode = Convert.ToString(Session["entitycode"]);
        if (Cache["AffZone"] == null)
        {
            objZoneBAL.GetAffZone();
        }
        DataTable zonedt = (DataTable)Cache["AffZone"];
        bool flag = false;
        int i = 0;
        if (entitycode.Contains("CGHS"))
        {
            DDLtpaZone.Items.Insert(i, "Select CGHS Dispensary");
            DDLtpaZone.Items[i].Value = "0";
        }
        else if (entitycode.Contains("ECHS"))
        {
            DDLtpaZone.Items.Insert(i, "Select ECHS Polyclinics");
            DDLtpaZone.Items[i].Value = "0";
        }
        else
        {
            DDLtpaZone.Items.Insert(i, "Select  Zone");
            DDLtpaZone.Items[i].Value = "0";
        }
        foreach (DataRow row in zonedt.Rows)
        {
            if (row["PAYERCODE"].ToString().Equals(entitycode))
            {
                flag = true;
                string[] Zonename = row["ZONENAME"].ToString().Split('|');
                for (i = 0; i < Zonename.Length; i++)
                {
                    DDLtpaZone.Items.Insert(i + 1, Zonename[i]);
                    DDLtpaZone.Items[i + 1].Value = Zonename[i];
                }
                break;
            }
        }
        if (!flag)
        {
            if (Application["TPAZONE"] == null)
            {
                Application["TPAZONE"] = objZoneBAL.GetTPAZone();
            }
            zonedt = (DataTable)Application["TPAZONE"];
            DDLtpaZone.DataSource = zonedt;
            DDLtpaZone.DataTextField = Convert.ToString(zonedt.Columns[0]);
            DDLtpaZone.DataBind();
            DDLtpaZone.Items.Insert(0, "Select  Zone");
        }
    }

    private void fillgridview()
    {
        objPreAuthBAL = new PreAuthBAL();
        string query = "";
        string condition = "";
        string entitytype = Convert.ToString(Session["entitytype"]);
        string searchType = hidType.Value.Trim();
        string searchStr = Textsearch.Text.Trim().ToLower();
        string entitycode = Convert.ToString(Session["entitycode"]);
        string userid = Convert.ToString(Session["userid"]);
        string userRole = Convert.ToString(Session["userrole"]).Trim();
        string hospcode = "";
        string tpazone = "";
        string conditonQuery = " AND a.DATETIME1 >=getdate()-45 ";
        if (userRole.Contains("FieldDoctor"))
        {
            DdlFieldDoctor.Enabled = false;
        }
        
        if (ddlHosp.SelectedIndex > 0)
        {
            hospcode = ddlHosp.SelectedValue.Trim();
        }
        if (DDLtpaZone.SelectedIndex > 0)
        {
            tpazone = DDLtpaZone.SelectedItem.Text.Trim();
        }
        objPreAuthBAL.fillFieldDoctorPreauth(entitytype, entitycode, userRole, searchType, userid, searchStr, hospcode, tpazone);
        DataTable globalDataTable = new DataTable();


        string cacheKey = "Fieldpreauth_" + Session.SessionID;
        globalDataTable = (DataTable)Cache[cacheKey];


        if (globalDataTable.Rows.Count < 1)
        {
            Lblmsg.Text = "There is No Item to Show !!";
        }

        hidType.Value = "";
    }
    #endregion
}
