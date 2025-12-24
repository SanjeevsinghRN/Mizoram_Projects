using RN.CLAIM_COMMON;
using RN.CLAIM_MODEL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using System.Globalization;
using System.IO;

public partial class CallCenter_ComplaintHistory : System.Web.UI.Page
{
    Err_Log appErr = new Err_Log();
    CallCenterBAL cbal = new CallCenterBAL();
    DownloadBAL fBAL = new DownloadBAL();
    Grievance_ComplaintDeatils_Model objModel_ComplaintDeatils = new Grievance_ComplaintDeatils_Model();
    UnZipFile objUnZipFile = new UnZipFile();
    Common_Model objModel_Common = new Common_Model();
    protected void Page_Load(object sender, EventArgs e)
    {
        string userRole = Session["userRole"].ToString();
        if (Session["userid"] == null)
        {
            Response.Redirect("~/hConnect/LoginPPN.aspx");
        }
        else
        {

            if (!IsPostBack)
            {
                lblUser.Text = "Welcome " + Session["userid"].ToString();
                Master_Data();
                if (Request.QueryString["REFNO"] != null)
                {
                    string hid = Request.QueryString["historyid"] != null ? Request.QueryString["historyid"].ToString() : "0";
                    display(Request.QueryString["REFNO"].ToString(), hid);
                }
                switch (userRole)
                {
                    case "DGNO":
                        divdgnotaken.Visible = true;
                        break;
                    case "SGNO":
                        divsgnotaken.Visible = true;
                        break;
                    default:
                        divsaataken.Visible = true;
                        break;
                }

            }
        }
    }
    public void display(string complainNo, string historyid)
    {
        string userRole = Session["userRole"].ToString();
        DataSet CallCenteData = null;
        CallCenteData = new DataSet();
        DataTable CallCenterDt = null;
        string GetHisData = objModel_ComplaintDeatils.GetHistoryData(complainNo, historyid, out CallCenterDt);
        DataTable selectedDataTable = CallCenterDt;
        int maxHistoryId = selectedDataTable.AsEnumerable()
        .Max(row => Convert.ToInt32(row["HISTORYID"])); // Convert to int
        DataTable filteredDataTable = selectedDataTable.AsEnumerable()
           .Where(row => Convert.ToInt32(row["HISTORYID"]) == maxHistoryId)
           .CopyToDataTable();

        if (userRole == "SGNO")
        {
            foreach (DataRow row in filteredDataTable.Select("ESCALATED_TO = 'SGNO'"))
            {
                filteredDataTable.ImportRow(row);
                if (filteredDataTable.Rows.Count > 0)
                {

                    DataRow CallCenterinfo = filteredDataTable.Rows[0];
                    txtGrievanceby.Text = CallCenterinfo["GRIEVANCE_BY"].ToString();
                    txtName.Text = CallCenterinfo["COMPLAINANT_NAME"].ToString();
                    txtugn.Text = CallCenterinfo["REFNO"].ToString();
                    txtMob.Text = CallCenterinfo["MOBILENO"].ToString();
                    txtEmailid.Text = CallCenterinfo["EMAIL"].ToString();
                    // txtComplainant.Text = CallCenterinfo["COMPLAINANT_NAME"].ToString();
                    txtDOB.Text = Convert.ToDateTime(CallCenterinfo["DOB"]).ToString("dd/MM/yyyy");
                    txtState.Text = CallCenterinfo["STATE"].ToString();
                    // txtBeneficiary.Text = CallCenterinfo["BENEFICIARY_NAME"].ToString();
                    txtGrievanceAgainst.Text = CallCenterinfo["GRIEVANCE_AGAINST"].ToString();
                    txtGender.Text = CallCenterinfo["GENDER"].ToString();
                    string Priority = CallCenterinfo["PRIORITY"].ToString().Trim();
                    ddlPriority.ClearSelection();
                    if (ddlPriority.Items.FindByText(Priority.Trim()) != null)
                    {
                        ddlPriority.Items.FindByText(Priority.Trim()).Selected = true;
                    }
                    string status = CallCenterinfo["COMPLAIN_STATUS"].ToString().Trim();
                    ddlStatus.ClearSelection();
                    if (ddlStatus.Items.FindByText(status.Trim()) != null)
                    {
                        ddlStatus.Items.FindByText(status.Trim()).Selected = true;
                    }
                    string natureofcomp = CallCenterinfo["NATUE_OF_COMP"].ToString();
                    ddlNature.ClearSelection();
                    if (ddlNature.Items.FindByText(natureofcomp.Trim()) != null)
                    {
                        ddlNature.Items.FindByText(natureofcomp.Trim()).Selected = true;
                    }

                    txtHospital.Text = CallCenterinfo["HOSPNAME"].ToString();
                    txtMuchspmjay.Text = CallCenterinfo["MUCHS_PMJAY"].ToString();
                    string district = CallCenterinfo["DISTRICT"].ToString();
                    ddlDistrict.ClearSelection();
                    if (ddlDistrict.Items.FindByText(district.Trim()) != null)
                    {
                        ddlDistrict.Items.FindByText(district.Trim()).Selected = true;
                    }
                    txtsgnoaction.Text = CallCenterinfo["SgnoActionTaken"].ToString();
                    ViewState["CC_HISTORYID"] = CallCenterinfo["HISTORYID"].ToString();
                    ViewState["CC_STATUS"] = CallCenterinfo["COMPLAIN_STATUS"].ToString();
                    txtIssuedetails.Text = CallCenterinfo["ISSUEDETAILS"].ToString();
                    if (CallCenterinfo["UPLOAD_FILE1"].ToString().Length > 3)
                    {
                        LBFile1.Text = CallCenterinfo["UPLOAD_FILE1"].ToString();
                    }
                    if (CallCenterinfo["UPLOAD_FILE2"].ToString().Length > 3)
                    {
                        LBFile2.Text = CallCenterinfo["UPLOAD_FILE2"].ToString();
                    }
                    if (CallCenterinfo["UPLOAD_FILE3"].ToString().Length > 3)
                    {
                        LBFile3.Text = CallCenterinfo["UPLOAD_FILE3"].ToString();
                    }

                    HistoryGridView.DataSource = CallCenterDt;
                    HistoryGridView.DataBind();
                    btnDisable();
                }
            }
        }
        else if (userRole == "DGNO")
        {
            foreach (DataRow row in filteredDataTable.Select("ESCALATED_TO = 'DGNO'"))
            {
                filteredDataTable.ImportRow(row);
                if (filteredDataTable.Rows.Count > 0)
                {

                    DataRow CallCenterinfo = filteredDataTable.Rows[0];
                    txtGrievanceby.Text = CallCenterinfo["GRIEVANCE_BY"].ToString();
                    txtName.Text = CallCenterinfo["COMPLAINANT_NAME"].ToString();
                    txtugn.Text = CallCenterinfo["REFNO"].ToString();
                    txtMob.Text = CallCenterinfo["MOBILENO"].ToString();
                    txtEmailid.Text = CallCenterinfo["EMAIL"].ToString();
                    txtDOB.Text = Convert.ToDateTime(CallCenterinfo["DOB"]).ToString("dd/MM/yyyy");
                    txtState.Text = CallCenterinfo["STATE"].ToString();
                    txtGrievanceAgainst.Text = CallCenterinfo["GRIEVANCE_AGAINST"].ToString();
                    txtGender.Text = CallCenterinfo["GENDER"].ToString();
                    ddlPriority.SelectedValue = CallCenterinfo["PRIORITY"].ToString().Trim();
                    ddlStatus.SelectedValue = CallCenterinfo["COMPLAIN_STATUS"].ToString().Trim();
                    string natureofcomp = CallCenterinfo["NATUE_OF_COMP"].ToString();
                    ddlNature.ClearSelection();
                    if (ddlNature.Items.FindByText(natureofcomp.Trim()) != null)
                    {
                        ddlNature.Items.FindByText(natureofcomp.Trim()).Selected = true;
                    }

                    txtHospital.Text = CallCenterinfo["HOSPNAME"].ToString();
                    txtMuchspmjay.Text = CallCenterinfo["MUCHS_PMJAY"].ToString();
                    string district = CallCenterinfo["DISTRICT"].ToString();
                    ddlDistrict.ClearSelection();
                    if (ddlDistrict.Items.FindByText(district.Trim()) != null)
                    {
                        ddlDistrict.Items.FindByText(district.Trim()).Selected = true;
                    }
                    txtdgnoaction.Text = CallCenterinfo["ACTION_TAKEN"].ToString();
                    ViewState["CC_HISTORYID"] = CallCenterinfo["HISTORYID"].ToString();
                    ViewState["CC_STATUS"] = CallCenterinfo["COMPLAIN_STATUS"].ToString();
                    txtIssuedetails.Text = CallCenterinfo["ISSUEDETAILS"].ToString();
                    if (CallCenterinfo["UPLOAD_FILE1"].ToString().Length > 3)
                    {
                        LBFile1.Text = CallCenterinfo["UPLOAD_FILE1"].ToString();
                    }
                    if (CallCenterinfo["UPLOAD_FILE2"].ToString().Length > 3)
                    {
                        LBFile2.Text = CallCenterinfo["UPLOAD_FILE2"].ToString();
                    }
                    if (CallCenterinfo["UPLOAD_FILE3"].ToString().Length > 3)
                    {
                        LBFile3.Text = CallCenterinfo["UPLOAD_FILE3"].ToString();
                    }

                    HistoryGridView.DataSource = CallCenterDt;
                    HistoryGridView.DataBind();
                    btnDisable();
                }
            }
        }
        else
        {
            if (filteredDataTable.Rows.Count > 0)
            {

                DataRow CallCenterinfo = filteredDataTable.Rows[0];
                string district = CallCenterinfo["DISTRICT"].ToString();
                txtGrievanceby.Text = CallCenterinfo["GRIEVANCE_BY"].ToString();
                txtName.Text = CallCenterinfo["COMPLAINANT_NAME"].ToString();
                txtugn.Text = CallCenterinfo["REFNO"].ToString();
                txtMob.Text = CallCenterinfo["MOBILENO"].ToString();
                txtEmailid.Text = CallCenterinfo["EMAIL"].ToString();
                txtDOB.Text = Convert.ToDateTime(CallCenterinfo["DOB"]).ToString("dd/MM/yyyy");
                txtState.Text = CallCenterinfo["STATE"].ToString();
                txtGrievanceAgainst.Text = CallCenterinfo["GRIEVANCE_AGAINST"].ToString();
                txtGender.Text = CallCenterinfo["GENDER"].ToString();
                ddlPriority.SelectedValue = CallCenterinfo["PRIORITY"].ToString().Trim();
                ddlStatus.SelectedValue = CallCenterinfo["COMPLAIN_STATUS"].ToString().Trim();
                string natureofcomp = CallCenterinfo["NATUE_OF_COMP"].ToString();
                ddlNature.ClearSelection();
                if (ddlNature.Items.FindByText(natureofcomp.Trim()) != null)
                {
                    ddlNature.Items.FindByText(natureofcomp.Trim()).Selected = true;
                }

                txtHospital.Text = CallCenterinfo["HOSPNAME"].ToString();
                txtMuchspmjay.Text = CallCenterinfo["MUCHS_PMJAY"].ToString();
                ddlDistrict.ClearSelection();
                if (ddlDistrict.Items.FindByText(district.Trim()) != null)
                {
                    ddlDistrict.Items.FindByText(district.Trim()).Selected = true;
                }
                txtsaaaction.Text = CallCenterinfo["SaaActionTaken"].ToString();
                ViewState["CC_HISTORYID"] = CallCenterinfo["HISTORYID"].ToString();
                ViewState["CC_STATUS"] = CallCenterinfo["COMPLAIN_STATUS"].ToString();
                txtIssuedetails.Text = CallCenterinfo["ISSUEDETAILS"].ToString();
                if (CallCenterinfo["UPLOAD_FILE1"].ToString().Length > 3)
                {
                    LBFile1.Text = CallCenterinfo["UPLOAD_FILE1"].ToString();
                }
                if (CallCenterinfo["UPLOAD_FILE2"].ToString().Length > 3)
                {
                    LBFile2.Text = CallCenterinfo["UPLOAD_FILE2"].ToString();
                }
                if (CallCenterinfo["UPLOAD_FILE3"].ToString().Length > 3)
                {
                    LBFile3.Text = CallCenterinfo["UPLOAD_FILE3"].ToString();
                }

                HistoryGridView.DataSource = CallCenterDt;
                HistoryGridView.DataBind();
                btnDisable();
            }
        }
    }
    protected void LBFile1_Click(object sender, EventArgs e)
    {
        try
        {
            string SaveLocation = ConfigurationManager.AppSettings["Phical_Path"];
            string filename = LBFile1.Text.Trim();
            string strURL = SaveLocation + filename;
            if (File.Exists(strURL))
            {
                Response.ContentType = "application/pdf";
                Response.AddHeader("Content-Disposition", "attachment; filename=" + Path.GetFileName(strURL));
                Response.WriteFile(strURL);
                Response.End();
            }
            else
            {
                Response.Write("File not found.");
            }
        }

        catch (Exception ex)
        {
            appErr.Err_Log_Write("LBFile1_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
    }
    protected void LBFile2_Click(object sender, EventArgs e)
    {
        try
        {
            string SaveLocation = ConfigurationManager.AppSettings["Phical_Path"];
            string filename = LBFile2.Text.Trim();
            string strURL = SaveLocation + filename;
            if (File.Exists(strURL))
            {
                Response.ContentType = "application/pdf";
                Response.AddHeader("Content-Disposition", "attachment; filename=" + Path.GetFileName(strURL));
                Response.WriteFile(strURL);
                Response.End();
            }
            else
            {
                Response.Write("File not found.");
            }
        }

        catch (Exception ex)
        {
            appErr.Err_Log_Write("LBFile1_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
    }
    protected void LBFile3_Click(object sender, EventArgs e)
    {
        try
        {
            string SaveLocation = ConfigurationManager.AppSettings["Phical_Path"];
            string filename = LBFile3.Text.Trim();
            string strURL = SaveLocation + filename;
            if (File.Exists(strURL))
            {
                Response.ContentType = "application/pdf";
                Response.AddHeader("Content-Disposition", "attachment; filename=" + Path.GetFileName(strURL));
                Response.WriteFile(strURL);
                Response.End();
            }
            else
            {
                Response.Write("File not found.");
            }
        }

        catch (Exception ex)
        {
            appErr.Err_Log_Write("LBFile1_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
    }
    protected void BtnSave_Click(object sender, EventArgs e)
    {
        try
        {
            string refid = "";
            string[] ArrFileNames = new string[3];
            string strResponse = string.Empty;
            List<Grievance_Complaint> objListComplaintDtls = new List<Grievance_Complaint>();
            Grievance_Complaint objcCenterBO = new Grievance_Complaint();
            string userrole_dist = Session["District"].ToString();
            objcCenterBO.HISTORY_ID = Convert.ToInt32(ViewState["CC_HISTORYID"]);
            objcCenterBO.REFNO = txtugn.Text;
            objcCenterBO.CALLCENTER_CODE = "DEMOH01";
            objcCenterBO.CALL_REGARDING = txtGrievanceby.Text;
            objcCenterBO.COMPLAINANT_NAME = txtName.Text.Trim();
            objcCenterBO.COMPLAINT_DATE = string.Empty;
            objcCenterBO.EMAIL = txtEmailid.Text.Trim();
            objcCenterBO.MOBILE_NO = Convert.ToInt64(txtMob.Text.Trim());
            objcCenterBO.LANDLINENO = string.Empty;
            objcCenterBO.COMPLAIN_TYPE = string.Empty;
            objcCenterBO.SOURCECOMPLAINT = string.Empty;
            objcCenterBO.SOURCECOMPLAINT_REFNO = string.Empty;
            objcCenterBO.PRIORITY = ddlPriority.SelectedItem.Text;
            objcCenterBO.COMPLAIN_STATUS = ddlStatus.SelectedItem.Text;
            objcCenterBO.GRIEVANCE_BY = txtGrievanceby.Text;
            objcCenterBO.GRIEVANCE_AGAINST = txtGrievanceAgainst.Text;
            objcCenterBO.GENDER = txtGender.Text;
            objcCenterBO.DISTRICT = ddlDistrict.SelectedItem.Text;
            objcCenterBO.BENEFICIARY_NAME = txtName.Text;
            objcCenterBO.NATUE_OF_COMP = ddlNature.SelectedItem.Text;
            objcCenterBO.MUCHS_PMJAY = txtMuchspmjay.Text;
            if (Session["userRole"].ToString() == "DGNO")
            {
                objcCenterBO.ESCALATED_TO = (userrole_dist == ddlDistrict.SelectedItem.Text) ? "SGNO" : "DGNO";
            }
            else
            {
                objcCenterBO.ESCALATED_TO = ddlEscalated.SelectedItem.Text;
            }
            objcCenterBO.HOSPITAL_ZONE = ddlDistrict.SelectedItem.Text;
            objcCenterBO.RATIONCARD = string.Empty;
            objcCenterBO.AADHAARNO = string.Empty;
            objcCenterBO.ACTION_TAKEN = txtdgnoaction.Text.Trim();           
            objcCenterBO.COMMENTS = txtIssuedetails.Text.Trim();
            objcCenterBO.HOSPNAME = txtHospital.Text;
            objcCenterBO.HOSPCODE = string.Empty;
            objcCenterBO.STATE = txtState.Text.Trim();
            objcCenterBO.USERID = Session["userid"].ToString();
            objcCenterBO.USERROLE = Session["userRole"].ToString();
            objcCenterBO.UPLOADFILE1 = LBFile1.Text;
            objcCenterBO.UPLOADFILE2 = LBFile2.Text;
            objcCenterBO.UPLOADFILE3 = LBFile3.Text;
            objcCenterBO.SGNOACTIONTACKAN = txtsgnoaction.Text.Trim();
            objcCenterBO.SAAACTIONTAKEN = txtsaaaction.Text.Trim();
            DateTime dob;
            if (DateTime.TryParseExact(txtDOB.Text, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out dob))
            {
                objcCenterBO.DOB = dob;
            }
            else
            {
                Response.Write("<script>alert('Invalid Date Format. Please enter the date in dd/MM/yyyy format.');</script>");
            }
            objListComplaintDtls.Add(objcCenterBO);
            refid = objModel_ComplaintDeatils.Grievance_Update_ComplaintDetails(objListComplaintDtls);
            string mstpacode = string.Empty;
            string userid = string.Empty;
            LblMsg.Text = "Your grievance " +txtGrievanceby.Text + " has been successfully registered, and the UGN number " + refid + " has been sent to your registered mobile number.";
            Response.Redirect("ComplaintInbox.aspx");
        }
        catch (Exception ex)
        {
            LblMsg.Text = "Unsucessfully Inserted";
            appErr.Err_Log_Write(ex.ToString() + LblMsg.Text);
        }
        finally
        {
            Page.ClientScript.RegisterStartupScript(this.GetType(), "close", "<script language=javascript>alert('" + LblMsg.Text + "'); self.close(); </script>");
            Response.Redirect("~/CallCenter/ComplaintInbox.aspx");
        }

    }
    protected void BtnClear_Click(object sender, EventArgs e)
    {
        ClearValues();
    }
    private void ClearValues()
    {
        txtGrievanceby.Text = string.Empty;
        txtName.Text = string.Empty;
        txtugn.Text = string.Empty;
        txtMob.Text = string.Empty;
        txtEmailid.Text = string.Empty;
        txtDOB.Text = string.Empty;
        txtState.Text = string.Empty;
        LBFile1.Text = string.Empty;
        LBFile2.Text = string.Empty;
        LBFile3.Text = string.Empty;
        txtGrievanceAgainst.Text = string.Empty;
        txtGender.Text = string.Empty;
        ddlDistrict.SelectedValue = string.Empty;
        ddlPriority.SelectedValue = string.Empty;
        ddlNature.Text = string.Empty;
        txtHospital.Text = string.Empty;
        txtMuchspmjay.Text = string.Empty;
    }
    protected void btnDisable()
    {

        txtGrievanceby.Enabled = false;
        txtName.Enabled = false;
        txtugn.Enabled = false;
        txtMob.Enabled = false;
        txtEmailid.Enabled = false;
        txtDOB.Enabled = false;
        txtState.Enabled = false;
        txtGrievanceAgainst.Enabled = false;
        txtGender.Enabled = false;
        ddlDistrict.SelectedValue = string.Empty;
        ddlPriority.SelectedValue = string.Empty;
        ddlPriority.Enabled = true;
        txtHospital.Enabled = false;
        txtMuchspmjay.Enabled = false;


    }
    private void Master_Data()
    {

        DataSet ds = new DataSet();
        DataTable dt = objModel_ComplaintDeatils.GetMasterData();
        int filterTypeId = 0;
        DataTable filteredTable = null;
        try
        {

            filterTypeId = 4;
            DataTable filteredTable4 = FilterDataTable(dt, "type_id = " + filterTypeId);
            ddlEscalated.Items.Clear();
            ddlEscalated.DataSource = filteredTable4;
            ddlEscalated.DataTextField = Convert.ToString(filteredTable4.Columns["VALUE_DESC"]);
            ddlEscalated.DataValueField = Convert.ToString(filteredTable4.Columns["DISPLAY_ORDER"]);
            ddlEscalated.DataBind();
            ddlEscalated.ClearSelection();
            ddlEscalated.Items.Insert(0, new ListItem("Select Escalated", "0"));
            string userrole = Session["userRole"].ToString().Trim();
            if (userrole == "SGNO")
            {
                ddlEscalated.Items.Remove(ddlEscalated.Items.FindByValue("3"));
                ddlEscalated.Items.Remove(ddlEscalated.Items.FindByValue("2"));
            }
            else if (userrole == "DGNO")
            {
                ddlEscalated.Items.Remove(ddlEscalated.Items.FindByValue("2"));
                ddlEscalated.Items.Remove(ddlEscalated.Items.FindByValue("1"));
            }
            else
            {
                divEscalated.Visible = false;
            }
            //------------------- ddlStatus----------------------//                    
            filterTypeId = 6;
            DataTable filteredTable6 = FilterDataTable(dt, "type_id = " + filterTypeId);
            ddlStatus.Items.Clear();
            ddlStatus.DataSource = filteredTable6;
            ddlStatus.DataTextField = Convert.ToString(filteredTable6.Columns["VALUE_DESC"]);
            ddlStatus.DataValueField = Convert.ToString(filteredTable6.Columns["DISPLAY_ORDER"]);
            ddlStatus.DataBind();
            ddlStatus.ClearSelection();
            ddlStatus.Items.Insert(0, new ListItem("Select Status", "0"));

            //------------------- ddlStatus----------------------//                    
            filterTypeId = 8;
            DataTable filteredTable8 = FilterDataTable(dt, "type_id = " + filterTypeId);
            ddlPriority.DataSource = filteredTable8;
            ddlPriority.DataTextField = Convert.ToString(filteredTable8.Columns["VALUE_DESC"]);
            ddlPriority.DataValueField = Convert.ToString(filteredTable8.Columns["DISPLAY_ORDER"]);
            ddlPriority.DataBind();
            ddlPriority.ClearSelection();
            ddlPriority.Items.Insert(0, new ListItem("Select Priority", "0"));

            //------------------- ddlNature----------------------//
            filterTypeId = 3;
            DataTable filteredTable3 = FilterDataTable(dt, "type_id = " + filterTypeId);
            ddlNature.Items.Clear();
            ddlNature.DataSource = filteredTable3;
            ddlNature.DataTextField = Convert.ToString(filteredTable3.Columns["VALUE_DESC"]);
            ddlNature.DataValueField = Convert.ToString(filteredTable3.Columns["DISPLAY_ORDER"]);
            ddlNature.DataBind();
            ddlNature.ClearSelection();
            ddlNature.Items.Insert(0, new ListItem("Select Nature", "0"));
            //------------------- ddlDistrict----------------------//                    
            DataTable Dt_LGD_Districts = new DataTable();
            objModel_Common.Common_FetchAllDistricts(15, out Dt_LGD_Districts);
            if (Dt_LGD_Districts != null && Dt_LGD_Districts.Rows.Count > 0)
            {
                var filteredRows = from row in Dt_LGD_Districts.AsEnumerable()
                                   where row.IsNull("isactive") == false && row.Field<string>("isactive") == "True"
                                   select row;
                DataTable filteredDataTable = filteredRows.CopyToDataTable();
                ddlDistrict.DataSource = filteredDataTable;
                ddlDistrict.DataTextField = "districtNameEnglish";
                ddlDistrict.DataValueField = "districtCode";
                ddlDistrict.DataBind();
                ddlDistrict.Items.Insert(0, new ListItem("Select", "0"));
                ddlDistrict.SelectedValue = "0";
                ViewState["BIS_DISTRICT"] = filteredDataTable;
            }
            else
            {
                ddlDistrict.DataSource = null;//objTwoFields.Where(c => c.Type == "BIS_DISTRICT").ToList();
                ddlDistrict.DataTextField = "Text";
                ddlDistrict.DataValueField = "Value";
                ddlDistrict.DataBind();

            }
        }
        catch (Exception ex)
        {
            appErr.Err_Log_Write(ex.ToString() + " There seems to be an HttpException. Please inform the IT Team. ");
        }
    }
    static DataTable FilterDataTable(DataTable table, string filterExpression)
    {
        DataRow[] filteredRows = table.Select(filterExpression);
        DataTable filteredTable = table.Clone();
        foreach (DataRow row in filteredRows)
        {
            filteredTable.ImportRow(row);
        }

        return filteredTable;
    }
    private string[] UploadDocuement(FileUpload[] FileUploadDoc, string reffno)
    {
        string ext = string.Empty;
        string[] ArrFileNames = new string[3];
        string strFilename = string.Empty;
        int UploadFileMaxSize = Convert.ToInt32(ConfigurationManager.AppSettings["UploadFile_MaxSize"]);

        for (int i = 0; i < FileUploadDoc.Length; i++)
        {
            if (FileUploadDoc[i].HasFile)
            {
                string SaveLocation = ConfigurationManager.AppSettings["Phical_Path"];
                string temp = ConfigurationManager.AppSettings["Temp_path"];
                strFilename = "";
                ext = System.IO.Path.GetExtension(FileUploadDoc[i].PostedFile.FileName);
                strFilename = System.IO.Path.GetFileName(FileUploadDoc[i].PostedFile.FileName);
                strFilename = objUnZipFile.ReplaceSpecialCharacters(strFilename);
                if (reffno.Length < 3)
                {
                    reffno = hidRefno.Value;
                }
                int hid = 1;
                if (ViewState["CC_HISTORYID"] != null)
                {
                    hid = Convert.ToInt32(ViewState["CC_HISTORYID"]) + 1;
                }
                strFilename = reffno + "_" + hid + "_" + strFilename;
                if (strFilename.Length > 200)
                {
                    strFilename = strFilename.Substring(0, 196);
                    strFilename = strFilename + "...";
                }
                if ((FileUploadDoc[i].PostedFile.ContentLength > 0) && (FileUploadDoc[i].PostedFile.ContentLength < UploadFileMaxSize))
                {
                    SaveLocation = SaveLocation + strFilename;
                    FileUploadDoc[i].PostedFile.SaveAs(SaveLocation);
                    ArrFileNames[i] = strFilename;
                    strFilename = "";
                }
                else
                {
                    ArrFileNames[i] = "";
                }
            }
        }
        return ArrFileNames;
    }
}