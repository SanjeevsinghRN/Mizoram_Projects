using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Configuration;
using System.Net;
using System.IO;
using Newtonsoft.Json;
using System.Linq;
using System.Threading.Tasks;
using RN.CLAIM_COMMON;
using RN.CLAIM_MODEL;
using Newtonsoft.Json.Linq;
using System.Globalization;

public partial class CallCenter_Complaint_New : System.Web.UI.Page
{
    Err_Log appErr = new Err_Log();
    UnZipFile objUnZipFile = new UnZipFile();
    DownloadBAL fBAL = new DownloadBAL();
    int UploadFileMaxSize = Convert.ToInt32(ConfigurationManager.AppSettings["UploadFile_MaxSize"]);
    int Uploadinmb = 0;
    int upload_filelength = Convert.ToInt32(ConfigurationManager.AppSettings["upload_filelength"]);
    NewEntityBAL objNewEntityBAL = new NewEntityBAL();
    string WEBAPI = ConfigurationManager.AppSettings["APIURL"].ToString();
    Grievance_ComplaintDeatils_Model objModel_ComplaintDeatils = new Grievance_ComplaintDeatils_Model();
    readonly Grievance_ComplaintDeatils_Model objModel_BISLogin = new Grievance_ComplaintDeatils_Model();
    Common_Model objModel_Common = new Common_Model();
    protected void Page_Load(object sender, EventArgs e)
    {
        ViewState["upload_size"] = UploadFileMaxSize.ToString();
        ViewState["upload_filelength"] = upload_filelength.ToString();
        Uploadinmb = ((UploadFileMaxSize / 1024) / 1024);
        lblupl_1.Text = "only in pdf, jpeg and jpg files, Size < " + Uploadinmb + " MB";
        try
        {
            if (!IsPostBack)
            {
                Master_Data();
                btnDisable(); ;
                txtState.Text = "MIZORAM";
                ddlEscalated.SelectedItem.Text = "DGNO";
                AATFillZone();              
            }
            if (ddlMuchspmjay.SelectedValue == "1")
            {
                divMuchid.Visible = true;
            }
            else
            {
                divMuchid.Visible = false;
            }

        }
        catch (Exception ex)
        {
            appErr.Err_Log_Write(ex.ToString() + " There seems to be an HttpException. Please inform the IT Team. ");
        }
    }
    protected void rbtnCallRegarding_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            if (rbtnCallRegarding.SelectedValue == "Enquiry")
            {
                lblGrievanceAgainst.Text = "Enquiry For";
                divFeedback.Visible = false;
                divGrievanceby.Visible = true;
            }
            else if (rbtnCallRegarding.SelectedValue == "Complaint")
            {
                lblGrievanceAgainst.Text = "Grievance Against";
                divFeedback.Visible = false;
                divGrievanceby.Visible = true;
            }
            else if (rbtnCallRegarding.SelectedValue == "Request")
            {
                lblGrievanceAgainst.Text = "Request For";
                divFeedback.Visible = false;
                divGrievanceby.Visible = true;
            }
            else if (rbtnCallRegarding.SelectedValue == "Feedback")
            {
                divFeedback.Visible = true;
                divGrievanceby.Visible = false;


            }
        }
        catch (Exception ex)
        {
            appErr.Err_Log_Write(ex.ToString() + " There seems to be an HttpException. Please inform the IT Team. ");
        }
    }

    protected void BtnSave_Click(object sender, EventArgs e)
    {
        string refid = "";
        string[] ArrFileNames = new string[3];
        string[] ArrFileNames_pre = new string[3];
        string strResponse = string.Empty;
        int UploadFileMaxSize = 0;
        List<Grievance_Complaint> objListComplaintDtls = new List<Grievance_Complaint>();
        Grievance_Complaint objcCenterBO = new Grievance_Complaint();
        FileUpload[] FileUploadDoc = null;
        List<GrievanceFiles_Request> objListFiles = null;
        GrievanceFiles_Request objcFiles = null;
        string refno = string.Empty;
        try
        {
            objcCenterBO.HISTORY_ID = 1;
            objcCenterBO.REFNO = string.Empty;
            objcCenterBO.USERROLE = string.Empty;
            objcCenterBO.CALLCENTER_CODE = "DEMOH01";
            objcCenterBO.CALL_REGARDING = rbtnCallRegarding.SelectedItem.Text.Trim();
            objcCenterBO.COMPLAINANT_NAME = txtName.Text.Trim();
            objcCenterBO.COMPLAINT_DATE = string.Empty;
            objcCenterBO.EMAIL = txtEmailid.Text.Trim();
            objcCenterBO.MOBILE_NO = Convert.ToInt64(txtMob.Text.Trim());
            objcCenterBO.LANDLINENO = string.Empty;
            objcCenterBO.COMPLAIN_TYPE = string.Empty;
            objcCenterBO.SOURCECOMPLAINT = string.Empty;
            objcCenterBO.SOURCECOMPLAINT_REFNO = string.Empty;
            objcCenterBO.COMPLAIN_STATUS = "Submitted";
            objcCenterBO.ESCALATED_TO = "DGNO";
            objcCenterBO.STATE = "MIZORAM";
            objcCenterBO.PRIORITY = ddlPriority.SelectedItem.Text;
            if (!string.IsNullOrEmpty(ddlGrievanceby.SelectedItem.Text))
            {
                objcCenterBO.GRIEVANCE_BY = ddlGrievanceby.SelectedItem.Text;
            }
            else
            {
                objcCenterBO.GRIEVANCE_BY = "Other";
            }
            objcCenterBO.GRIEVANCE_AGAINST = ddlGrievanceAgainst.SelectedItem.Text;
            objcCenterBO.GENDER = ddlGender.SelectedItem.Text;
            if (ddlDistrict != null && ddlDistrict.SelectedItem != null && !string.IsNullOrEmpty(ddlDistrict.SelectedItem.Text))
            {
                objcCenterBO.DISTRICT = ddlDistrict.SelectedItem.Text;
            }
            else
            {
                objcCenterBO.DISTRICT = string.Empty;
            }

            objcCenterBO.BENEFICIARY_NAME = txtName.Text;
            objcCenterBO.NATUE_OF_COMP = ddlNature.SelectedItem.Text;
            objcCenterBO.MUCHS_PMJAY = ddlMuchspmjay.SelectedItem.Text;
            if (ddlDistrict.SelectedIndex > 0)
            {
                objcCenterBO.HOSPITAL_ZONE = ddlDistrict.SelectedItem.Text.ToString();
            }
            objcCenterBO.ISSUEDETAILS = txtIssuedetails.Text.Trim();
            objcCenterBO.RATIONCARD = string.Empty;
            objcCenterBO.AADHAARNO = string.Empty;
            objcCenterBO.ACTION_TAKEN = string.Empty;
            objcCenterBO.COMMENTS = txtIssuedetails.Text.Trim();
            DateTime dob;
            if (DateTime.TryParseExact(txtDOB.Text, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out dob))
            {
                objcCenterBO.DOB = dob;
            }
            FileUploadDoc = new FileUpload[3] { ftpUploadFiles1, ftpUploadFiles2, ftpUploadFiles3 };
            ArrFileNames = UploadDocuement_TEMPPATH(FileUploadDoc);
            if ((!string.IsNullOrEmpty(ArrFileNames[0]) || !string.IsNullOrEmpty(ArrFileNames[1]) || !string.IsNullOrEmpty(ArrFileNames[2])))
            {
                objcCenterBO.UPLOADFILE1 = !string.IsNullOrEmpty(ArrFileNames[0]) ? ArrFileNames[0] : (LBFile1.Text.Length > 0 ? LBFile1.Text.Trim() : "");
                LBFile1.Text = objcCenterBO.UPLOADFILE1;
                objcCenterBO.UPLOADFILE2 = !string.IsNullOrEmpty(ArrFileNames[1]) ? ArrFileNames[1] : (LBFile2.Text.Length > 0 ? LBFile2.Text.Trim() : "");
                LBFile2.Text = objcCenterBO.UPLOADFILE2;
                objcCenterBO.UPLOADFILE3 = !string.IsNullOrEmpty(ArrFileNames[2]) ? ArrFileNames[2] : (LBFile3.Text.Length > 0 ? LBFile3.Text.Trim() : "");
                LBFile3.Text = objcCenterBO.UPLOADFILE3;
                objListComplaintDtls.Add(objcCenterBO);
            }
            refid = objModel_ComplaintDeatils.Grievance_Insert_ComplaintDetails(objListComplaintDtls);
            refno = refid.Replace("[\"", "").Replace("\"]", "");
            if (!String.IsNullOrEmpty(refno))
            {
                UploadFileMaxSize = Convert.ToInt32(ConfigurationManager.AppSettings["UploadFile_MaxSize"]);
                hidRefno.Value = refno;
                string fileName = string.Empty;
                string tempLocation = ConfigurationManager.AppSettings["Temp_path"];
                string[] files = Directory.GetFiles(tempLocation);
                ArrFileNames_pre = UploadDocuement(files, refno);
                if (!string.IsNullOrEmpty(LBFile1.Text))
                {
                    fileName = tempLocation + LBFile1.Text;
                }
                else if (!string.IsNullOrEmpty(LBFile1.Text))
                {
                    fileName = tempLocation + LBFile1.Text;

                }
                else if (!string.IsNullOrEmpty(LBFile1.Text))
                {
                    fileName = tempLocation + LBFile1.Text;

                }
                if (!string.IsNullOrEmpty(fileName) && File.Exists(fileName))
                {
                    File.Delete(fileName);
                }

                if (Directory.Exists(tempLocation))
                {
                    objListFiles = new List<GrievanceFiles_Request>();
                    objcFiles = new GrievanceFiles_Request();
                    objcFiles.REFNO = refno;
                    if (ArrFileNames_pre.Length > 0)
                    {
                        objcFiles.UPLOADFILE1 = (ArrFileNames_pre.Length > 0 && !string.IsNullOrEmpty(ArrFileNames_pre[0]))
                         ? ArrFileNames_pre[0] : (LBFile1.Text.Length > 0 ? LBFile1.Text.Trim() : "");

                        objcFiles.UPLOADFILE2 = (ArrFileNames_pre.Length > 1 && !string.IsNullOrEmpty(ArrFileNames_pre[1]))
                            ? ArrFileNames_pre[1] : (LBFile2.Text.Length > 0 ? LBFile2.Text.Trim() : "");

                        objcFiles.UPLOADFILE3 = (ArrFileNames_pre.Length > 2 && !string.IsNullOrEmpty(ArrFileNames_pre[2]))
                            ? ArrFileNames_pre[2] : (LBFile3.Text.Length > 0 ? LBFile3.Text.Trim() : "");
                    }
                }
                objListFiles.Add(objcFiles);
                objModel_ComplaintDeatils.SaveGrievanceFiles(objListFiles);
                LblMsg.Text = "Your grievance " + rbtnCallRegarding.SelectedItem.Text + " has been successfully registered, and the UGN number " + refno + " has been sent to your registered mobile number.";
                ClearValues();
            }
        }
        catch (Exception ex)
        {
            Page.ClientScript.RegisterStartupScript(this.GetType(), "close", "<script language=javascript>alert('" + LblMsg.Text + "'); self.close(); </script>");
            appErr.Err_Log_Write(ex.ToString() + LblMsg.Text);
        }
        finally
        {
            Page.ClientScript.RegisterStartupScript(this.GetType(), "close",
    "<script language='javascript'>alert('" + LblMsg.Text + "'); window.open('', '_self', ''); window.close();</script>");

        }

    }
    private void ClearValues()
    {
        txtMob.Text = string.Empty;
        txtName.Text = string.Empty;
        txtDOB.Text = string.Empty;
        txtEmailid.Text = string.Empty;
        txtActionTaken.Text = string.Empty;
        ddlDistrict.SelectedIndex = 0;
        txtIssuedetails.Text = string.Empty;
        ddlGrievanceby.SelectedValue = "0";
        ddlGrievanceAgainst.SelectedValue = "0";
        ddlGender.SelectedValue = "0";
        ddlEscalated.SelectedValue = "0";
        txtActionTaken.Text = string.Empty;
        ddlHospital.SelectedValue = "0";
        ddlMuchspmjay.SelectedValue = "0";
        ddlNature.SelectedValue = "0";

    }
    private string[] UploadDocuement(string[] filePaths, string reffno)
    {
        string[] ArrFileNames = new string[filePaths.Length];
        string SaveLocation = ConfigurationManager.AppSettings["Phical_Path"];
        int UploadFileMaxSize = Convert.ToInt32(ConfigurationManager.AppSettings["UploadFile_MaxSize"]);
        try
        {
            for (int i = 0; i < filePaths.Length; i++)
            {
                string filePath = filePaths[i];
                string fileName = Path.GetFileName(filePath);
                fileName = objUnZipFile.ReplaceSpecialCharacters(fileName);
                int hid = 1;
                if (ViewState["CC_HISTORYID"] != null)
                {
                    hid = Convert.ToInt32(ViewState["CC_HISTORYID"]) + 1;
                }
                fileName = reffno + "_" + fileName;
                if (fileName.Length > 200)
                {
                    fileName = fileName.Substring(0, 196) + "...";
                }
                FileInfo fileInfo = new FileInfo(filePath);
                if (fileInfo.Length > 0 && fileInfo.Length < UploadFileMaxSize)
                {
                    string destinationPath = Path.Combine(SaveLocation, fileName);
                    File.Copy(filePath, destinationPath, true);
                    ArrFileNames[i] = fileName;
                }
                else
                {
                    ArrFileNames[i] = "";
                }
            }
        }
        catch (Exception ex)
        {
            appErr.Err_Log_Write(ex.ToString() + " There seems to be an HttpException. Please inform the IT Team. ");
        }
        return ArrFileNames;

    }
    private string[] UploadDocuement_TEMPPATH(FileUpload[] FileUploadDoc)
    {
        string ext = string.Empty;
        string[] ArrFileNames = new string[3];
        string strFilename = string.Empty;
        int UploadFileMaxSize = Convert.ToInt32(ConfigurationManager.AppSettings["UploadFile_MaxSize"]);
        try
        {
            for (int i = 0; i < FileUploadDoc.Length; i++)
            {
                if (FileUploadDoc[i].HasFile)
                {
                    string SaveLocation = ConfigurationManager.AppSettings["Temp_path"];
                    strFilename = "";
                    ext = System.IO.Path.GetExtension(FileUploadDoc[i].PostedFile.FileName);
                    strFilename = System.IO.Path.GetFileName(FileUploadDoc[i].PostedFile.FileName);
                    strFilename = objUnZipFile.ReplaceSpecialCharacters(strFilename);

                    int hid = 1;
                    if (ViewState["CC_HISTORYID"] != null)
                    {
                        hid = Convert.ToInt32(ViewState["CC_HISTORYID"]) + 1;
                    }
                    strFilename = hid + "_" + strFilename;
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

        }
        catch (Exception ex)
        {
            appErr.Err_Log_Write(ex.ToString() + " There seems to be an HttpException. Please inform the IT Team. ");
        }
        return ArrFileNames;
    }
    public static bool IsNumeric(string checkvalue)
    {
        foreach (char c in checkvalue)
        {
            if (!char.IsDigit(c) && c != '.')
            {
                return false;
            }
        }
        return true;
    }
    protected void BtnClear_Click(object sender, EventArgs e)
    {
        ClearValues();
    }
    protected void LBFile1_Click(object sender, EventArgs e)
    {
        try
        {
            string SaveLocation = ConfigurationManager.AppSettings["Temp_path"];
            string filename = LBFile1.Text.Trim();
            string strURL = SaveLocation + "\\" + filename + ".pdf";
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
        catch (HttpException ex)
        {
            appErr.Err_Log_Write(ex.ToString() + " There seems to be an HttpException. Please inform the IT Team. ");
        }

    }
    protected void LBFile2_Click(object sender, EventArgs e)
    {
        try
        {
            string SaveLocation = ConfigurationManager.AppSettings["Temp_path"];
            string filename = LBFile2.Text.Trim();
            string strURL = SaveLocation + "\\" + filename + ".pdf";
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
        catch (HttpException ex)
        {
            appErr.Err_Log_Write(ex.ToString() + " There seems to be an HttpException. Please inform the IT Team. ");
        }

    }
    protected void LBFile3_Click(object sender, EventArgs e)
    {
        try
        {
            string SaveLocation = ConfigurationManager.AppSettings["Temp_path"];
            string filename = LBFile3.Text.Trim();
            string strURL = SaveLocation + "\\" + filename + ".pdf";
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
        catch (HttpException ex)
        {
            appErr.Err_Log_Write(ex.ToString() + " There seems to be an HttpException. Please inform the IT Team. ");
        }
    }
    private void Master_Data()
    {

        DataSet ds = new DataSet();
        DataTable dt = objModel_ComplaintDeatils.GetMasterData();
        int filterTypeId = 0;
        DataTable filteredTable = null;
        try
        {
            //------------------- ddlGrievanceby----------------------//            
            filterTypeId = 1;
            filteredTable = FilterDataTable(dt, "type_id = " + filterTypeId);
            ddlGrievanceby.Items.Clear();
            ddlGrievanceby.DataSource = filteredTable;
            ddlGrievanceby.DataTextField = Convert.ToString(filteredTable.Columns["VALUE_DESC"]);
            ddlGrievanceby.DataValueField = Convert.ToString(filteredTable.Columns["DISPLAY_ORDER"]);
            ddlGrievanceby.DataBind();
            ddlGrievanceby.ClearSelection();
            ddlGrievanceby.Items.Insert(0, new ListItem("Select Grievance by", "0"));

            //------------------- ddlGrievanceAgainst----------------------//
            filterTypeId = 2;
            DataTable filteredTable1 = FilterDataTable(dt, "type_id = " + filterTypeId);
            ddlGrievanceAgainst.Items.Clear();
            ddlGrievanceAgainst.DataSource = filteredTable1;
            ddlGrievanceAgainst.DataTextField = Convert.ToString(filteredTable1.Columns["VALUE_DESC"]);
            ddlGrievanceAgainst.DataValueField = Convert.ToString(filteredTable1.Columns["DISPLAY_ORDER"]);
            ddlGrievanceAgainst.DataBind();
            ddlGrievanceAgainst.ClearSelection();
            ddlGrievanceAgainst.Items.Insert(0, new ListItem("Select Grievance Against", "0"));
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
            //------------------- ddlEscalated----------------------//
            filterTypeId = 4;
            DataTable filteredTable4 = FilterDataTable(dt, "type_id = " + filterTypeId);
            ddlEscalated.Items.Clear();
            ddlEscalated.DataSource = filteredTable4;
            ddlEscalated.DataTextField = Convert.ToString(filteredTable4.Columns["VALUE_DESC"]);
            ddlEscalated.DataValueField = Convert.ToString(filteredTable4.Columns["DISPLAY_ORDER"]);
            ddlEscalated.DataBind();
            ddlEscalated.ClearSelection();
            ddlEscalated.Items.Insert(0, new ListItem("Select Escalated", "0"));
            //------------------- ddlGender----------------------//
            filterTypeId = 5;
            DataTable filteredTable5 = FilterDataTable(dt, "type_id = " + filterTypeId);
            ddlGender.Items.Clear();
            ddlGender.DataSource = filteredTable5;
            ddlGender.DataTextField = Convert.ToString(filteredTable5.Columns["VALUE_DESC"]);
            ddlGender.DataValueField = Convert.ToString(filteredTable5.Columns["DISPLAY_ORDER"]);
            ddlGender.DataBind();
            ddlGender.ClearSelection();
            ddlGender.Items.Insert(0, new ListItem("Select Gender", "0"));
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
            //------------------- ddlMuchspmjay----------------------//                    
            filterTypeId = 7;
            DataTable filteredTable7 = FilterDataTable(dt, "type_id = " + filterTypeId);
            ddlMuchspmjay.DataSource = filteredTable7;
            ddlMuchspmjay.DataTextField = Convert.ToString(filteredTable7.Columns["VALUE_DESC"]);
            ddlMuchspmjay.DataValueField = Convert.ToString(filteredTable7.Columns["DISPLAY_ORDER"]);
            ddlMuchspmjay.DataBind();
            ddlMuchspmjay.ClearSelection();
            ddlMuchspmjay.Items.Insert(0, new ListItem("Select", "0"));

            //------------------- ddlPriority----------------------//                    
            filterTypeId = 8;
            DataTable filteredTable8 = FilterDataTable(dt, "type_id = " + filterTypeId);
            ddlPriority.DataSource = filteredTable8;
            ddlPriority.DataTextField = Convert.ToString(filteredTable8.Columns["VALUE_DESC"]);
            ddlPriority.DataValueField = Convert.ToString(filteredTable8.Columns["DISPLAY_ORDER"]);
            ddlPriority.DataBind();
            ddlPriority.ClearSelection();
            ddlPriority.Items.Insert(0, new ListItem("Select Priority", "0"));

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
    protected void btnEnable()
    {
        txtName.Enabled = true;
        txtEmailid.Enabled = true;
        ddlGrievanceAgainst.Enabled = true;
        ddlGender.Enabled = true;
        txtDOB.Enabled = true;
        ddlDistrict.Enabled = true;
        ddlNature.Enabled = true;
        ddlHospital.Enabled = true;
        ddlMuchspmjay.Enabled = true;
        txtIssuedetails.Enabled = true;
        ftpUploadFiles1.Enabled = true;
        ftpUploadFiles2.Enabled = true;
        ftpUploadFiles3.Enabled = true;
    }
    protected void btnDisable()
    {
        txtName.Enabled = true;
        txtEmailid.Enabled = true;
        ddlGrievanceAgainst.Enabled = false;
        ddlGender.Enabled = false;
        txtDOB.Enabled = false;
        txtState.Enabled = false;
        ddlDistrict.Enabled = false;
        ddlNature.Enabled = false;
        ddlEscalated.Enabled = false;
        ddlHospital.Enabled = false;
        ddlMuchspmjay.Enabled = false;
        txtIssuedetails.Enabled = false;
        ftpUploadFiles1.Enabled = false;
        ftpUploadFiles2.Enabled = false;
        ftpUploadFiles3.Enabled = false;
    }
    protected void btn_Generate_Click(object sender, EventArgs e)
    {
        Grievance_Request_OTP objLoginOTP = new Grievance_Request_OTP();
        try
        {
            objLoginOTP.MobileNumber = txtMob.Text.Trim();
            if (!string.IsNullOrEmpty(objLoginOTP.MobileNumber))
            {
                int maxAttempts = int.Parse(ConfigurationManager.AppSettings["MaxAttempts"]);
                string strResponse = string.Empty;
                strResponse = objModel_ComplaintDeatils.Grievance_InsertUpdate_OTP(objLoginOTP);
                JObject objResponse = JObject.Parse(strResponse);
                string responseCode = objResponse["ResponseCode"].ToString();
                if (responseCode == "OK")
                {
                    txtotp.Enabled = true;
                    txtMob.Enabled = true;
                    LblMsg.ForeColor = System.Drawing.Color.Green;
                    LblMsg.Text = "OTP has been sent to the register mobile number.";
                    Hdn_OTP.Value = "Resend OTP";
                    btn_Generate.Style.Add("display", "none");
                    string script = "updateTimer();";
                    ScriptManager.RegisterStartupScript(this, GetType(), "startTimer", "startTimer();", true);
                    divOtp.Visible = true;

                }
                else
                {
                    LblMsg.Text = "Can not send OTP, contact administrator";

                }
            }
            else
            {
                LblMsg.Text = "Please Enter Mobile no.";

            }

        }
        catch (Exception ex)
        {
            Page.ClientScript.RegisterStartupScript(this.GetType(), "close", "<script language=javascript>alert('" + LblMsg.Text + "'); </script>");
            appErr.Err_Log_Write(ex.ToString() + " There seems to be an HttpException. Please inform the IT Team. ");
        }
        finally
        {
            Page.ClientScript.RegisterStartupScript(this.GetType(), "close", "<script language=javascript>alert('" + LblMsg.Text + "');  </script>");
        }
    }
    protected void btnotpVerify_Click(object sender, EventArgs e)
    {
        try
        {
            int maxAttempts = int.Parse(ConfigurationManager.AppSettings["MaxAttempts"]);
            string strResponse = string.Empty;
            HttpRequest currentRequest = HttpContext.Current.Request;
            string ipAddress = currentRequest.ServerVariables["HTTP_X_FORWARDED_FOR"];
            Grievance_OtpMatch_Request objLogin = new Grievance_OtpMatch_Request();
            objLogin.MobileNumber = txtMob.Text;
            objLogin.OTP = txtotp.Text;
            objLogin.IpAddress = "192.168.1.1";
            objLogin.SystemInfo = "PC";
            strResponse = objModel_BISLogin.Grievance_OtpDetails(objLogin);
            JObject objResponse = JObject.Parse(strResponse);
            string responseCode = objResponse["ResponseCode"].ToString();
            string responseMessage = objResponse["ResponseMessage"].ToString();
            string IsExist = objResponse["IsExist"].ToString();
            Int32? BeneficiaryType = null;
            int tempBeneficiaryType;
            if (Int32.TryParse(objResponse["BeneficiaryType"].ToString(), out tempBeneficiaryType))
            {
                LblMsg.Text = "OTP verified successfully. !!";
                btnEnable();
                BeneficiaryType = tempBeneficiaryType;
                divEnquiry.Visible = true;
                divFiles.Visible = true;
                divsavedetails.Visible = true;
                divuserdetail.Visible = true;
                divMUCHS.Visible = true;
                divOtp.Visible = false;
                divgender.Visible = true;
            }
            else
            {
                LblMsg.Text = responseMessage;
                BeneficiaryType = null;
            }
        }
        catch (Exception ex)
        {
            appErr.Err_Log_Write(ex.ToString() + " There seems to be an HttpException. Please inform the IT Team. ");
        }
        finally
        {
            Page.ClientScript.RegisterStartupScript(this.GetType(), "close", "<script language=javascript>alert('" + LblMsg.Text + "'); </script>");
        }
    }
    private void ClearFields()
    {
        txtURN_Number.Text = string.Empty;
        ddlHospname.SelectedIndex = 0;
        ddltreQuality.SelectedIndex = 0;
        txtWadh.Value = string.Empty;
        RadEligibility.ClearSelection();
        ddlmuchusfac.SelectedIndex = 0;
    }
    private int GetRating(string name)
    {
        try
        {
            var rating = Request.Form[name];
            return string.IsNullOrEmpty(rating) ? 0 : Convert.ToInt32(rating);
        }
        catch (Exception ex)
        {
            return 0;
        }
    }

    private void getAffHospitals()
    {
        DataTable hospDT = new DataTable();
        try
        {
            hospDT = objNewEntityBAL.GetALLHospitals();
            ddlHospname.DataSource = hospDT;
            ddlHospname.DataTextField = Convert.ToString(hospDT.Columns[1]);
            ddlHospname.DataValueField = Convert.ToString(hospDT.Columns[0]);
            ddlHospname.DataBind();
            ddlHospname.Items.Insert(0, "Select Hospital");
            ddlHospname.Items[0].Value = "0";
        }
        catch (Exception ex)
        {
            appErr.Err_Log_Write(ex.ToString() + " There seems to be an HttpException. Please inform the IT Team. ");
        }
    }

    private void AATFillZone()
    {
        DataTable getAffAATdT = null;
        try
        {
            DataTable Dt_LGD_Districts = new DataTable();
            objModel_Common.Common_FetchAllDistricts(15, out Dt_LGD_Districts);
            if (Dt_LGD_Districts != null && Dt_LGD_Districts.Rows.Count > 0)
            {
                var filteredRows = from row in Dt_LGD_Districts.AsEnumerable()
                                   where row.IsNull("isactive") == false && row.Field<string>("isactive") == "True"
                                   select row;
                DataTable filteredDataTable = filteredRows.CopyToDataTable();
                ddlfeedbackDist.DataSource = filteredDataTable;
                ddlfeedbackDist.DataTextField = "districtNameEnglish";
                ddlfeedbackDist.DataValueField = "districtCode";
                ddlfeedbackDist.DataBind();
                ddlfeedbackDist.Items.Insert(0, new ListItem("Select", "0"));
                ddlfeedbackDist.SelectedValue = "0";


                ViewState["BIS_DISTRICT"] = filteredDataTable;
            }
            else
            {
                ddlfeedbackDist.DataSource = null;//objTwoFields.Where(c => c.Type == "BIS_DISTRICT").ToList();
                ddlfeedbackDist.DataTextField = "Text";
                ddlfeedbackDist.DataValueField = "Value";
                ddlfeedbackDist.DataBind();

            }
        }
        catch (Exception ex)
        {
            appErr.Err_Log_Write(ex.ToString() + " There seems to be an HttpException. Please inform the IT Team. ");
        }
    }

    private string PostRequest(string url, string jsonData)
    {
        string result = string.Empty;
        HttpWebResponse response = null;
        HttpWebRequest request;
        try
        {
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            ServicePointManager.ServerCertificateValidationCallback = delegate { return true; };
            request = (HttpWebRequest)WebRequest.Create(url);
            request.Method = "POST";
            request.ContentType = "application/json"; // Set the content type to JSON
            request.UserAgent = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/81.0.4044.138 Safari/537.36";

            // Write the JSON data to the request stream
            using (var streamWriter = new StreamWriter(request.GetRequestStream()))
            {
                streamWriter.Write(jsonData);
                streamWriter.Flush();
            }

            // Send the request and get the response
            var task = Task.Run(() =>
            {
                response = (HttpWebResponse)request.GetResponse();
                using (Stream dataStream = response.GetResponseStream())
                {
                    if (dataStream != null)
                    {
                        using (StreamReader reader = new StreamReader(dataStream))
                        {
                            result = reader.ReadToEnd();
                        }
                    }
                }
            });

            if (!task.Wait(TimeSpan.FromSeconds(180)))
            {
                throw new Exception("Timeout");
            }
        }
        catch (Exception ex)
        {
            // Handle or log the exception
        }
        finally
        {
            if (response != null)
                response.Close();
        }
        return result;
    }

    private string GetRequest(string url)
    {
        string Result = string.Empty;
        HttpWebResponse response = null;
        HttpWebRequest request;
        try
        {
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            ServicePointManager.ServerCertificateValidationCallback = delegate { return true; };
            request = (HttpWebRequest)WebRequest.Create(url);
            request.UserAgent = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/81.0.4044.138 Safari/537.36";
            var task = Task.Run(() =>
            {
                response = (HttpWebResponse)request.GetResponse();
                Stream dataStream = response.GetResponseStream();
                StreamReader reader = new StreamReader(dataStream);
                Result = reader.ReadToEnd();
            });
            if (!task.Wait(TimeSpan.FromSeconds(180)))
            {
                throw new Exception("Timeout");
            }
        }
        catch (Exception ex)
        {
            appErr.Err_Log_Write(ex.ToString() + " There seems to be an HttpException. Please inform the IT Team. ");
        }
        finally
        {
            if (response != null)
                response.Close();
        }
        return Result;
    }
    public string GetSearchDetail(string URN_Number)
    {
        string responseJson = string.Empty;
        try
        {
            string uri = string.Format(WEBAPI + "/api/Feedback/GetSearchDetail?URN_Number={0}", URN_Number);
            responseJson = GetRequest(uri);
        }
        catch (Exception ex)
        {
            appErr.Err_Log_Write(ex.ToString() + " There seems to be an HttpException. Please inform the IT Team. ");
        }
        return responseJson;
    }

    protected void btnSubmit_Click1(object sender, EventArgs e)
    {

        string errmsg = "";
        string strResponse = string.Empty;
        List<FeedbackModel> objListComplaintDtls = new List<FeedbackModel>();
        FeedbackModel objFeedbackBO = new FeedbackModel();
        string refno = string.Empty;
        try
        {
            objFeedbackBO.UGN_Number = txtURN_Number.Text.Trim();
            objFeedbackBO.Mobile_Number = txtFeedback_mob.Text.Trim();
            objFeedbackBO.Name = txtfeedback_Name.Text.Trim();
            objFeedbackBO.HOSPCODE = "DEMOH01";
            objFeedbackBO.District = ddlfeedbackDist.SelectedValue;
            objFeedbackBO.Email = txtFeedback_Email.Text.Trim();
            objFeedbackBO.Treatment_Quality = Convert.ToInt32(ddltreQuality.SelectedValue);
            objFeedbackBO.Healthcare_Rating = GetRating("healthcareRating");
            objFeedbackBO.Muchs_Rating = GetRating("muchsRating");
            objFeedbackBO.Staff_Courteous = Convert.ToInt32(RadEligibility.SelectedValue);
            objFeedbackBO.Access_Ease = Convert.ToInt32(ddlmuchusfac.SelectedValue);
            objFeedbackBO.Additional_Comments = txtWadh.Value.ToString().Trim();
            objListComplaintDtls.Add(objFeedbackBO);
            errmsg = objModel_ComplaintDeatils.Grievance_Insert_FeedBack(objListComplaintDtls);
            refno = errmsg.Replace("[\"", "").Replace("\"]", "");
            ClearValues();
            LblMsg.Text = "Your grievance FeedBack has been successfully Save.";
        }
        catch (Exception ex)
        {
            Page.ClientScript.RegisterStartupScript(this.GetType(), "close", "<script language=javascript>alert('" + LblMsg.Text + "'); self.close(); </script>");
            appErr.Err_Log_Write(ex.ToString() + LblMsg.Text);
        }
        finally
        {
            Page.ClientScript.RegisterStartupScript(this.GetType(), "close", "<script language=javascript>alert('" + LblMsg.Text + "'); self.close(); </script>");
        }

    }

    protected void ddlGrievanceby_SelectedIndexChanged(object sender, EventArgs e)
    {
        divUser.Visible = true;
    }

    protected void ddlMuchspmjay_SelectedIndexChanged(object sender, EventArgs e)
    {
        divMuchid.Visible = true;
    }
}