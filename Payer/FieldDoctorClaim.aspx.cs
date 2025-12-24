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
using System.IO;
using Oracle.ManagedDataAccess.Client;
using System.Threading;

public partial class CGHS_FieldDoctorClaim : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    ZoneBAL objZoneBAL = null;
    NewEntityBAL objNewEntityBAL = null;
    FieldDoctorBAL objFieldDoctorBAL = null;
    ClaimsBAL objClaimsBAL = null;
    DownloadBAL fBAL = new DownloadBAL(); //added by Karthick on 15-12-2014 - file upload download
    int UploadFileMaxSize = Convert.ToInt32(ConfigurationManager.AppSettings["UploadFile_MaxSize"]);
    UnZipFile objUnZipFile = new UnZipFile(); 
    int Uploadinmb = 0;
    double cacheExp = 5;
    #endregion

    #region EVENT METHODS
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            Uploadinmb = ((UploadFileMaxSize / 1024) / 1024);
            if (Session["userid"] == null)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "popup_window=window.open('../hConnect/LoginPPN.aspx','_top','menubar=1,scrollbars=1,resizable=1');", true);
            }
            else
            {
                ObjectDataSource1.SelectMethod = "Select";
                ObjectDataSource1.TypeName = "PayerFRClaims";
                ClaimsGrid.DataSourceID = "ObjectDataSource1";
                Lblmsg.Text = "";
                if (!IsPostBack)
                {
                    FillZone();
                    GetAffHospitals();
                    hidType.Value = "Unprocessed";
                    FillClaimsData();
                    string entitytype = Session["entitytype"].ToString();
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

    protected void lbReport_OnCommand(object sender, CommandEventArgs e)
    {
        try
        {

            byte[] returnFile = fBAL.downloadFiles("CLAIMS", e.CommandName.ToString());   //added by Karthick on 15-12-2014 - file upload download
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

    protected void DDLtpaZone_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            Tab_FieldReport.Visible = false;
            hidType.Value = "Zone";
            FillClaimsData();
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
            objClaimsBAL = new ClaimsBAL();
            ExtendedClaimsBO objExtendedClaimsBO = new ExtendedClaimsBO();
            string refNo = "";
            string hid = "";
            if (ViewState["REFNO"] != null)
            {
                refNo = Convert.ToString(ViewState["REFNO"]);
            }
            if (ViewState["HID"] != null)
            {
                hid = Convert.ToString(ViewState["HID"]);
            }
            if (refNo.Length > 0 && hid.Length > 0)
            {
                string status = "FIELD REPORTS UPLOADED";
                string SaveLocation = fBAL.getUploadPath("CLAIMS"); //added by Karthick on 15-12-2014 - file upload download
                bool emailsend = false;
                string fileName = "";
                string fileExt = "";
                string msg = "";

                if (fileReport.HasFile)
                {
                    fileExt = System.IO.Path.GetExtension(fileReport.PostedFile.FileName);

                    if (!(fileExt.ToLower().Equals(".doc") || fileExt.ToLower().Equals(".pdf")))
                    {
                        Lblmsg.Text = "Only pdf and doc File Format is Allowed !!";
                        return;
                    }

                    fileName = refNo + "_" + hid + "_FieldReport" + fileExt;

                    if ((fileReport.PostedFile.ContentLength > 0) && (fileReport.PostedFile.ContentLength < UploadFileMaxSize))
                    {
                        fileName = objUnZipFile.ReplaceSpecialCharacters(fileName);      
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
                        msg = "File " + fileName + " Cannot be Uploaded ... Size Should be Less Than " + Uploadinmb + "MB !!";
                        fileName = "";
                    }
                }
                else if (TxtFieldRem.Text.Trim().Length < 3)
                {
                    Lblmsg.Text = "Please Select Report File or Enter Field Doctor Remarks !!";
                    return;
                }
                string updatefile = "";
                if (fileName.Length > 3)
                {
                    updatefile = " FIELD_REPORT=:vFIELD_REPORT, ";

                }
                if (DdlFieldDoctor.SelectedIndex > 0)
                {
                    objExtendedClaimsBO.FIELD_DOCTOR = DdlFieldDoctor.SelectedItem.Text.Trim();
                }
                else
                {
                    objExtendedClaimsBO.FIELD_DOCTOR = "";
                }
                string remarks = TxtFieldRem.Text.Trim();
                if (remarks.Length > 1000)
                {
                    remarks = remarks.Substring(0, 1000);
                }
                objExtendedClaimsBO.FIELD_REMARKS = remarks;
                if (fileName.Length > 3)
                {
                    objExtendedClaimsBO.FIELD_REPORT = fileName;
                }
                objExtendedClaimsBO.REPORTBY = Convert.ToString(Session["userid"]);
                if (DdlFieldDoctor.SelectedIndex > 0)
                {
                    objExtendedClaimsBO.FIELD_DOCTORID = DdlFieldDoctor.SelectedValue.Trim();
                }
                else
                {
                    objExtendedClaimsBO.FIELD_DOCTORID = "";
                }
                objExtendedClaimsBO.REFNO = refNo;

                try
                {
                    objClaimsBAL.FieldDoctorClaimUpdate(objExtendedClaimsBO);
                    emailsend = true;

                }
                finally
                {
                    if (emailsend)
                    {
                        if (BtnSaveUpdate.Text.Equals("Save"))
                        {
                            Lblmsg.Text = "Patient " + LblPatient.Text + "'s Claims Field Report has been Saved. " + msg;
                        }
                        else
                        {
                            Lblmsg.Text = "Patient " + LblPatient.Text + "'s Claims Field Report has been Updated. " + msg;
                        }
                        Tab_FieldReport.Visible = false;
                        TxtFieldRem.Text = "";
                        hidType.Value = "Processed";
                        FillClaimsData();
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

    protected void ddlHosp_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            Tab_FieldReport.Visible = false;
            hidType.Value = "Hospital";
            FillClaimsData();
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
            if (Textsearch.Text.Trim().Length > 2)
            {
                Tab_FieldReport.Visible = false;
                hidType.Value = "Search";
                FillClaimsData();
            }
            else
            {
                Lblmsg.Text = "Please Enter 3 Characters to Start Search !!";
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

    protected void BtnUnProcessed_Click(object sender, EventArgs e)
    {
        try
        {
            Tab_FieldReport.Visible = false;
            hidType.Value = "Unprocessed";
            FillClaimsData();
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
            Tab_FieldReport.Visible = false;
            hidType.Value = "Processed";
            FillClaimsData();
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
            string cacheKey = "PayerFRClaims_" + Session.SessionID;
            if (Cache[cacheKey] == null)
            {
                FillClaimsData();
            }

            Tab_FieldReport.Visible = true;
            LblPatient.Text = ClaimsGrid.SelectedRow.Cells[1].Text.Trim();
            LblHosp.Text = ClaimsGrid.SelectedRow.Cells[3].Text.Trim();
            TxtFieldRem.Text = ClaimsGrid.SelectedDataKey.Values[0].ToString();

            ViewState["REFNO"] = ClaimsGrid.SelectedRow.Cells[0].Text.Trim();
            ViewState["HID"] = Convert.ToString(ClaimsGrid.SelectedDataKey.Values[1]);
            ViewState["CLAIMRESPSTATUS"] = ClaimsGrid.SelectedDataKey.Values[3].ToString().Trim();
            if (ClaimsGrid.SelectedRow.Cells[7].Text.Replace("&nbsp;", "").Trim().Length > 9)
            {
                BtnSaveUpdate.Text = "Update";
            }
            else
            {
                BtnSaveUpdate.Text = "Save";
            }
            ViewState["HOSPCODE"] = ClaimsGrid.SelectedDataKey.Values[2].ToString().Trim();
            string payercode = Session["entitycode"].ToString();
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

    protected void ClaimsGrid_OnPageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        try
        {
            string cacheKey = "PayerFRClaims_" + Session.SessionID;
            if (Cache[cacheKey] == null)
            {
                FillClaimsData();
            }
            DataTable dt = (DataTable)Cache[cacheKey];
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

    protected void BtnClear_Click(object sender, EventArgs e)
    {
        try
        {
            Tab_FieldReport.Visible = false;
            BtnSaveUpdate.Text = "Save";
            TxtFieldRem.Text = "";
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

    private void FillZone()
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
        DDLtpaZone.Items.Insert(i, "Select Zone");
        DDLtpaZone.Items[i].Value = "0";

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
            DDLtpaZone.DataValueField = Convert.ToString(zonedt.Columns[0]);
            DDLtpaZone.DataBind();
            DDLtpaZone.Items.Insert(0, "Select Zone");
            DDLtpaZone.Items[0].Value = "0";
        }
    }

    private void GetAffHospitals()
    {
        string entitycode = Convert.ToString(Session["entitycode"]);
        string keyEntityCodeCahe = entitycode + "_AFF";
        objNewEntityBAL = new NewEntityBAL();
        DataTable getAffHospDT;
        if (Cache[keyEntityCodeCahe] == null)
        {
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

    private void FillClaimsData()
    {
        try
        {

            string entitycode = Convert.ToString(Session["entitycode"]);
            string entitytype = Convert.ToString(Session["entitytype"]);
            string tpaView = Convert.ToString(Session["getview"]);
            string searchStr = Textsearch.Text.Trim().ToLower();
            string searchType = hidType.Value.Trim();
            string userid = Convert.ToString(Session["userid"]);
            string userRole = Convert.ToString(Session["userrole"]).Trim();
            string hospcode = "";
            string zonecode = "";
            objClaimsBAL = new ClaimsBAL();

            if (userRole.Contains("FieldDoctor"))
            {
                //conditonQuery += " and ASSIGNED_DOCTORID = :vASSIGNED_DOCTORID ";
                DdlFieldDoctor.Enabled = false;
            }
            if (searchType.Length > 2)
            {

                if (ddlHosp.SelectedIndex > 0)
                {
                    hospcode = ddlHosp.SelectedItem.Text;
                }
                if (DDLtpaZone.SelectedIndex > 0)
                {
                    zonecode = DDLtpaZone.SelectedItem.Text;
                }
            }
            DataTable dt = new DataTable();

            hidType.Value = "";
            objClaimsBAL.FillFieldDoctorClaimData(entitytype, entitycode, userRole, userid, searchType, searchStr, hospcode, zonecode, tpaView);
            string cacheKey = "PayerFRClaims_" + Session.SessionID;
            dt = (DataTable)Cache[cacheKey];

            if (dt.Rows.Count < 1)
            {
                Lblmsg.Text = "There is No Item to Show !!";
            }
        }
		catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be Network Problem !!";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString();
        }
    }

    #endregion
}

