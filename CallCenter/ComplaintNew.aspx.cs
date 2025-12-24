using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Configuration;
using System.Net;
using System.IO;
using RN.CLAIM_COMMON;
using RN.CLAIM_MODEL;
using Newtonsoft.Json.Linq;

public partial class CallCenter_ComplaintNew : System.Web.UI.Page
{
    Err_Log appErr = new Err_Log();
    HelperBAL objHelperBAL = null;
    CallCenterBAL cbal = new CallCenterBAL();
    MasterTypeBAL objMasterTypeBAL = null;
    string payercode = "T_18193";
    UnZipFile objUnZipFile = new UnZipFile();
    DownloadBAL fBAL = new DownloadBAL(); //added by Karthick on 15-12-2014 - file upload download
    int UploadFileMaxSize = Convert.ToInt32(ConfigurationManager.AppSettings["UploadFile_MaxSize"]); // Added by karthi 28/04/2014
    int Uploadinmb = 0;
    int upload_filelength = Convert.ToInt32(ConfigurationManager.AppSettings["upload_filelength"]); // Added by karthi 04/05/2016
    string entitytype = string.Empty;
    string entitycode = string.Empty;
    Grievance_ComplaintDeatils_Model objModel_ComplaintDeatils = new Grievance_ComplaintDeatils_Model();
    readonly Grievance_ComplaintDeatils_Model objModel_BISLogin = new Grievance_ComplaintDeatils_Model();
    protected void Page_Load(object sender, EventArgs e)
    {
       

        // Added by Karthi  on  28-04-2014
        ViewState["upload_size"] = UploadFileMaxSize.ToString();
        ViewState["upload_filelength"] = upload_filelength.ToString();
        Uploadinmb = ((UploadFileMaxSize / 1024) / 1024);
        lblupl_1.Text = "only in pdf, jpeg and jpg files, Size < " + Uploadinmb + " MB";
        if (Session["userid"] == null)
        {
            Response.Redirect("~/hConnect/LoginPPN.aspx");
        }
        else
        {
            
           
            entitytype = Convert.ToString(Session["entitytype"]);
            entitycode = Convert.ToString(Session["entitycode"]);
            //HidEntitytype.Value = entitytype.ToString();
            //HidEntitytype.Value = "T";
          //  Hidentitycode.Value = entitycode.ToString();
            //Hidentitycode.Value = payercode;

            //string AADHAARNo = Request.Form["txtAADHAARNo"];
            //txtAADHAARNo.Attributes.Add("value", AADHAARNo);

            if (IsPostBack)
            {
                if (!String.IsNullOrEmpty(Request.Form["txtAADHAARNo"]))
                {
                    LblMsg.Text = Request.Form["txtAADHAARNo"].ToString();
                   // txtAADHAARNo.Attributes.Add("value", Request.Form["txtAADHAARNo"].ToString());
                }
            }

            if (!IsPostBack)
            {
                //txtHospitalName.Attributes.Add("onkeyup", "javascript:ClearHospCode1(event);");
                //txtHospitalName.Attributes.Add("onfocus", "javascript:SetMasterContextKey();");
                txtMob.Attributes.Add("onkeypress", "javascript:return allownumbers(event);");
                //txtWorkstation.Attributes.Add("onkeypress", "javascript:return allownumbers(event);");
                //txtAADHAARNo.Attributes.Add("onkeypress", "javascript:return allownumbers(event);");
                //txtUrnNo.Attributes.Add("onkeypress", "javascript:return allownumbers(event);");
                //BtnSave.Attributes.Add("onkeypress", "javascript:return FinalValidation();");
                //lblUser.Text = "Welcome " + Session["userid"].ToString();
                ViewState["userrole"] = Session["userRole"].ToString();
                ViewState["userid"] = Session["userid"].ToString();
                ViewState["entitycode"] = Session["entitycode"].ToString();
                ViewState["CC_STATUS"] = "";
                FillZone();
                //ComplaintType();
               // rbtnCallRegarding.Items.Insert(0, new ListItem("Select Call Regarding", "0"));
                PriorityType();

                if (Request.QueryString["REFNO"] != null)
                {
                    display(Request.QueryString["REFNO"].ToString());
                    txtURN_Number.Visible = true;
                    txtURN_Number.Visible = true;
                }
                else
                {
                    txtURN_Number.Visible = false;
                    txtURN_Number.Visible = false;
                }
                if (!Session["userRole"].ToString().Contains("CallCenter Executive") && Request.QueryString["REFNO"] == null)
                {
                    Response.Redirect("~/CallCenter/ComplaintInbox.aspx");
                }
                 
            }
        }
    }
    protected void rbtnCallRegarding_SelectedIndexChanged(object sender, EventArgs e)
    {
        //ComplaintType();
        SourceComplaint();
    }

    public void display(string complainNo)
    {
        DataSet CCenterData = null;
        CCenterData = new DataSet();
        DataTable CallCenterDt = null;
        DataTable CallHistoryDt = null;
        if (Request.QueryString["historyid"] != null)
        {
            CCenterData = cbal.GetCallcenterDisplay(complainNo, Request.QueryString["historyid"].ToString());           
        }
        else
        {
            CCenterData = cbal.GetCallcenterDisplay(complainNo, "0");
        }
        CallCenterDt = CCenterData.Tables[0];
        if (CallCenterDt.Rows.Count > 0)
        {
            DataRow CallCenterinfo = CallCenterDt.Rows[0];
            //txtComplainName.Text = CallCenterinfo["COMPLAINANT_NAME"].ToString();
            if (CallCenterinfo["CALL_REGARDING"].ToString().Contains("Enquiry"))
                {
                    rbtnCallRegarding.SelectedValue = "Enquiry";
                    rbtnCallRegarding.Enabled = false;
                }
                else
                {
                    rbtnCallRegarding.SelectedValue = "Complaint";
                    rbtnCallRegarding.Enabled = false;
                }
            //ComplaintType();
            SourceComplaint();
            txtURN_Number.Text = CallCenterinfo["REFNO"].ToString();
            txtMob.Text = CallCenterinfo["MOBILENO"].ToString();
            //txtLandline.Text = CallCenterinfo["LANDLINENO"].ToString();
            //txtComplaintDate.Text = CallCenterinfo["COMPLAINT_DATE"].ToString();
            if (ddlDistrict.Items.FindByText(CallCenterinfo["HOSPITAL_ZONE"].ToString()) != null)
            {
                ddlDistrict.Items.FindByText(CallCenterinfo["HOSPITAL_ZONE"].ToString()).Selected = true;
                if (ddlDistrict.SelectedItem.Text.ToString().ToUpper().Equals("OTHERS"))
                {
                   // txtHospDistrict.Text = CallCenterinfo["HOSP_ZONE_OTHERS"].ToString();
                    //txtHospDistrict.Visible = true;
                }
                else
                {
                    //txtHospDistrict.Text = "";
                    //txtHospDistrict.Visible = false;
                }
            }
            //if (ddlComplainType.Items.FindByText(CallCenterinfo["COMPLAINT_TYPE"].ToString()) != null)
            //{
            //    ddlComplainType.Items.FindByText(CallCenterinfo["COMPLAINT_TYPE"].ToString()).Selected = true;
            //}
            //if (ddlSourceComplaint.Items.FindByText(CallCenterinfo["SOURCECOMPLAINT"].ToString()) != null)
            //{
            //    ddlSourceComplaint.Items.FindByText(CallCenterinfo["SOURCECOMPLAINT"].ToString()).Selected = true;
            //}
            //if (CallCenterinfo["SOURCECOMPLAINT_REFNO"].ToString().Trim().Length > 3)
            //{
            //    txtSourceComplaint.Text = CallCenterinfo["SOURCECOMPLAINT_REFNO"].ToString();
            //    txtSourceComplaint.Enabled = true;
            //}
            //if (ddlTPA.Items.FindByText(CallCenterinfo["TPA"].ToString()) != null)
            //{
            //    ddlTPA.Items.FindByText(CallCenterinfo["TPA"].ToString()).Selected = true;
            //}
            ////txtTpa.Text = CallCenterinfo["TPA"].ToString();
            //txtIssuedetails.Text = CallCenterinfo["ISSUEDETAILS"].ToString();
            //if (ddlHospType.Items.FindByText(CallCenterinfo["HOSP_TYPE"].ToString()) != null)
            //{
            //    ddlHospType.Items.FindByText(CallCenterinfo["HOSP_TYPE"].ToString()).Selected = true;
            //}
            //txtAADHAARNo.Text = CallCenterinfo["AADHAARNO"].ToString();
            //if (!IsPostBack)
            //{
                //string AADHAARNo = CallCenterinfo["AADHAARNO"].ToString();
                //txtAADHAARNo.Attributes.Add("value", AADHAARNo);
                //txtAADHAARNo.Text = AADHAARNo;
            //}

            ViewState["AADHAARNO"] = CallCenterinfo["AADHAARNO"].ToString();
           // txtRationCard.Text = CallCenterinfo["RATIONCARD"].ToString();
           // txtUrnNo.Text = CallCenterinfo["URNNO"].ToString();
            //if (ddlOwnership.Items.FindByText(CallCenterinfo["OWNERSHIPTYPE"].ToString()) != null)
            //{
              //  ddlOwnership.Items.FindByText(CallCenterinfo["OWNERSHIPTYPE"].ToString()).Selected = true;
           // } 
            if (ddlPriority.Items.FindByText(CallCenterinfo["PRIORITY"].ToString()) != null)
            {
                ddlPriority.Items.FindByText(CallCenterinfo["PRIORITY"].ToString()).Selected = true;
            }
            //TxtHospCode1.Value = CallCenterinfo["HOSPCODE"].ToString();
            //txtHospitalName.Text = CallCenterinfo["HOSPNAME"].ToString();
            string findtext = "";
            ViewState["CC_HISTORYID"] = CallCenterinfo["HISTORYID"].ToString();
            ViewState["CC_STATUS"] = CallCenterinfo["COMPLAIN_STATUS"].ToString();
            
            if (ddlStatus.Items.FindByText(findtext) != null)
            {
                ddlStatus.Items.FindByText(findtext).Selected = true;
            }
            //txtPatientName.Text = CallCenterinfo["PATIENT_NAME"].ToString();
            //txtPatientRefno.Text = CallCenterinfo["PREAUTH_REFNO"].ToString();
            //if (ddlPatDistrict.Items.FindByText(CallCenterinfo["PATIENT_ZONE"].ToString()) != null)
            //{
            //    ddlPatDistrict.Items.FindByText(CallCenterinfo["PATIENT_ZONE"].ToString()).Selected = true;
            //    if (ddlPatDistrict.SelectedItem.Text.ToString().ToUpper().Equals("OTHERS"))
            //    {
            //        txtPatDistrict.Text = CallCenterinfo["PATIENT_ZONE_OTHERS"].ToString();
            //        txtPatDistrict.Visible = true;
            //    }
            //    else
            //    {
            //        txtPatDistrict.Text = "";
            //        txtPatDistrict.Visible = false;
            //    }
            //}
             
           
            txtActionTaken.Text = CallCenterinfo["ACTION_TAKEN"].ToString();
            //txtComments.Text = CallCenterinfo["COMMENTS"].ToString();
            //txtWorkstation.Text = CallCenterinfo["WORKSTATION_NO"].ToString();

            if (CallCenterinfo["UPLOAD_FILE1"].ToString().Length > 3)
            {
                LBFile1.Text = CallCenterinfo["UPLOAD_FILE1"].ToString();
                LBFile1.Visible = true;
            }
            if (CallCenterinfo["UPLOAD_FILE2"].ToString().Length > 3)
            {
                LBFile2.Text = CallCenterinfo["UPLOAD_FILE2"].ToString();
                LBFile2.Visible = true;
            }
            if (CallCenterinfo["UPLOAD_FILE3"].ToString().Length > 3)
            {
                LBFile3.Text = CallCenterinfo["UPLOAD_FILE3"].ToString();
                LBFile3.Visible = true;
            }

            CallHistoryDt = CCenterData.Tables[1];

            //HistoryGridView.DataSource = CallHistoryDt;
            //HistoryGridView.DataBind();

            BtnSave.Visible = false;
            BtnClear.Visible = false;
            btnDisable();
            string esclatedto = ViewState["userrole"].ToString();
            string dbuserrole = CallCenterinfo["USERROLE"].ToString();
            if (esclatedto.Equals(CallCenterinfo["ESCALATED_TO"].ToString()) || dbuserrole.ToLower().Equals("callcenter executive") && dbuserrole.ToLower().Equals(esclatedto.ToLower()) && CallCenterinfo["COMPLAIN_STATUS"].ToString().Equals("Open") || esclatedto.ToLower().Equals("callcenter auditor") && CallCenterinfo["COMPLAIN_STATUS"].ToString().Equals("PreClosed"))
            {
                BtnSave.Visible = true;
                BtnClear.Visible = true;
                btnEnable();
            }

            if (Request.QueryString["historyid"] != null)
            {
                if (ViewState["CC_STATUS"].ToString().Trim().Equals("ReOpen") || ViewState["CC_STATUS"].ToString().Trim().Equals("Open"))
                {
                    findtext = "Open";
                }
                if (ViewState["CC_STATUS"].ToString().Trim().Equals("PreClosed") || ViewState["CC_STATUS"].ToString().Trim().Equals("Closed"))
                {
                    findtext = "Closed";
                }
                if (ddlStatus.Items.FindByValue(findtext) != null)
                {
                    ddlStatus.Items.FindByValue(findtext).Selected = true;
                }
                //if (ddlEscalatedto.Items.FindByValue(CallCenterinfo["ESCALATED_TO"].ToString()) != null)
                //{
                //    ddlEscalatedto.Items.FindByValue(CallCenterinfo["ESCALATED_TO"].ToString()).Selected = true;
                //}
                //txtEmail.Text = CallCenterinfo["EMAIL"].ToString();
                BtnSave.Visible = false;
                BtnClear.Visible = false;
            }
                
             
        }
    }
    protected void btnEnable()
    {
        txtName.Enabled = true;
        txtEmailid.Enabled = true;
        ddlGrievanceAgainst.Enabled = true;
        ddlGender.Enabled = true;
        //txtAADHAARNo.Enabled = true;
        //txtRationCard.Enabled = true;
        //txtComplainant.Enabled = true;
        txtDOB.Enabled = true;
        ddlDistrict.Enabled = true;
        //txtBeneficiary.Enabled = true;
        ddlNature.Enabled = true;
        ddlHospital.Enabled = true;
        ddlMuchspmjay.Enabled = true;
        txtIssuedetails.Enabled = true;
        // txtActionTaken.Enabled = true;
        ftpUploadFiles1.Enabled = true;
        ftpUploadFiles2.Enabled = true;
        ftpUploadFiles3.Enabled = true;
    }
    protected void btnDisable()
    {
        txtName.Enabled = false;
        txtEmailid.Enabled = false;
        ddlGrievanceAgainst.Enabled = false;
        ddlGender.Enabled = false;
        //txtAADHAARNo.Enabled = false;
        //txtRationCard.Enabled = false;
        //txtComplainant.Enabled = false;
        txtDOB.Enabled = false;
        txtState.Enabled = false;
        ddlDistrict.Enabled = false;
        //txtBeneficiary.Enabled = false;
        ddlNature.Enabled = false;
        ddlEscalated.Enabled = false;
        ddlHospital.Enabled = false;
        ddlMuchspmjay.Enabled = false;
        txtIssuedetails.Enabled = false;
        //txtActionTaken.Enabled = false;
        ftpUploadFiles1.Enabled = false;
        ftpUploadFiles2.Enabled = false;
        ftpUploadFiles3.Enabled = false;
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
            objcCenterBO.HISTORY_ID = 1;
            objcCenterBO.REFNO = "UGN";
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
            objcCenterBO.COMPLAIN_STATUS = "SUBMITTED";
            objcCenterBO.ESCALATED_TO = "SSO";
            objcCenterBO.STATE = "MIZORAM";
            objcCenterBO.PRIORITY = ddlPriority.SelectedValue;
            if (!string.IsNullOrEmpty(ddlGrievanceby.SelectedValue))
            {
                objcCenterBO.GRIEVANCE_BY = ddlGrievanceby.SelectedValue;
            }
            else
            {
                objcCenterBO.GRIEVANCE_BY = "5";
            }
            objcCenterBO.GRIEVANCE_AGAINST = ddlGrievanceAgainst.SelectedItem.Text;
            objcCenterBO.GENDER = ddlGender.SelectedItem.Text;
            if (ddlDistrict != null && ddlDistrict.SelectedItem != null && !string.IsNullOrEmpty(ddlDistrict.SelectedItem.Text))
            {
                objcCenterBO.DISTRICT = ddlDistrict.SelectedItem.Text;
            }
            else
            {
                objcCenterBO.DISTRICT = "MIZORAM";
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
            objListComplaintDtls.Add(objcCenterBO);
            refid = objModel_ComplaintDeatils.Grievance_Insert_ComplaintDetails(objListComplaintDtls);
            string str = refid;
            str = str.Replace("[\"", "").Replace("\"]", "");
            if (!String.IsNullOrEmpty(str))
            {
                hidRefno.Value = str;
                FileUpload[] FileUploadDoc = new FileUpload[3] { ftpUploadFiles1, ftpUploadFiles2, ftpUploadFiles3 };
                ArrFileNames = UploadDocuement(FileUploadDoc, str);
                List<GrievanceFiles_Request> objListFiles = new List<GrievanceFiles_Request>();
                GrievanceFiles_Request objcFiles = new GrievanceFiles_Request();
                objcFiles.REFNO = str;
                if (Convert.ToString(ArrFileNames[0]) != null)
                {
                    objcFiles.UPLOADFILE1 = Convert.ToString(ArrFileNames[0]);
                }
                else if (LBFile1.Text.Length > 0)
                {
                    objcFiles.UPLOADFILE1 = LBFile1.Text.Trim();
                }
                else
                {
                    objcFiles.UPLOADFILE1 = "";
                }
                if (Convert.ToString(ArrFileNames[1]) != null)
                {
                    objcFiles.UPLOADFILE2 = Convert.ToString(ArrFileNames[1]);
                }
                else if (LBFile2.Text.Length > 0)
                {
                    objcFiles.UPLOADFILE2 = LBFile2.Text.Trim();
                }
                else
                {
                    objcFiles.UPLOADFILE2 = "";
                }
                if (Convert.ToString(ArrFileNames[2]) != null)
                {
                    objcFiles.UPLOADFILE3 = Convert.ToString(ArrFileNames[2]);
                }
                else if (LBFile2.Text.Length > 0)
                {
                    objcFiles.UPLOADFILE3 = LBFile3.Text.Trim();
                }
                else
                {
                    objcFiles.UPLOADFILE3 = "";
                }
                int hidfile = 1;
                if (ViewState["CC_HISTORYID"] != null)
                {
                    hidfile = Convert.ToInt32(ViewState["CC_HISTORYID"]) + 1;
                }
                objListFiles.Add(objcFiles);
                objModel_ComplaintDeatils.SaveGrievanceFiles(objListFiles);
                Session["msg"] = "Sucessfully Inserted Complaint No is " + refid + " !!!";
            }
            else
            {
                Session["msg"] = "Complaint not Saved Sucessfully, Please try after some time. !!!";
            }

            ////SMS integration On 28-May-2013 (Raj Sharma)
            //string mstpacode = string.Empty;
            //string userid = string.Empty;//Convert.ToString(Session["userid"]);
            //objMasterTypeBAL = new MasterTypeBAL();
            //DataTable smsContentDt = new DataTable();
            ////mstpacode = objMasterTypeBAL.GetMasterTypeDataSet("SMSCC", "HSPRINT");
            ////string msg = ""; //added by Nithya on 31/7/2014 - show exception
            //entitycode = Convert.ToString(Session["entitycode"]);

            //int smsLang = 0;
            //SMSEmailFooterMsgBAL objSMSEmailFooterMsgBAL = new SMSEmailFooterMsgBAL();
            //if (Request.QueryString["REFNO"] == null && rbtnCallRegarding.SelectedItem.Text.Trim().Equals("Complaint"))
            //{
            //    smsContentDt = objSMSEmailFooterMsgBAL.getSMSContent(entitycode, "CALLCENTER", "OPEN");
            //}
            //if (smsContentDt.Rows.Count > 0)
            //{
            //    if (smsContentDt.Rows[0][2] != null)
            //    {

            //        smsLang = Convert.ToInt16(smsContentDt.Rows[0][2]);
            //        switch (smsLang)
            //        {
            //            case 1:
            //                SendSMS(entitycode, userid, "OPEN", refid, objcCenterBO.COMPLAINANT_NAME, objcCenterBO.MOBILE_NO.ToString(), "CALLCENTER", Convert.ToString(smsContentDt.Rows[0][1]), "ENGLISH");
            //                break;
            //            case 2:
            //                SendSMS(entitycode, userid, "OPEN", refid, objcCenterBO.COMPLAINANT_NAME, objcCenterBO.MOBILE_NO.ToString(), "CALLCENTER", Convert.ToString(smsContentDt.Rows[0][0]), "OTHERS");
            //                break;
            //            case 3:
            //                SendSMS(entitycode, userid, "OPEN", refid, objcCenterBO.COMPLAINANT_NAME, objcCenterBO.MOBILE_NO.ToString(), "CALLCENTER", Convert.ToString(smsContentDt.Rows[0][1]), "ENGLISH");
            //                SendSMS(entitycode, userid, "OPEN", refid, objcCenterBO.COMPLAINANT_NAME, objcCenterBO.MOBILE_NO.ToString(), "CALLCENTER", Convert.ToString(smsContentDt.Rows[0][0]), "OTHERS");
            //                break;
            //            default:
            //                break;

            //        }
            //    }
            //}
            //string email = txtEmailid.Text.Trim();
            //try
            //{
            //    if (email.Length > 3)
            //    {
            //        string cc = "";
            //        string subject = "Call Center Complaint No: " + refid;
            //        string message = "Dear " + objcCenterBO.ESCALATED_TO + " Team,\n\t New Complaint has been Registered. Kindly check Your login inbox." +
            //         "\n\tComplainant Name: " + objcCenterBO.COMPLAINANT_NAME +
            //         "\n\tCall Regarding: " + objcCenterBO.CALL_REGARDING +
            //         "\n\tComplaint Type: " + objcCenterBO.COMPLAIN_TYPE +
            //         "\n\tSource of Complaint: " + objcCenterBO.SOURCECOMPLAINT +
            //         "\n\tCM cell/RTI/ACC Refno: " + objcCenterBO.SOURCECOMPLAINT_REFNO +
            //         "\n\tBeneficiary Name: " + objcCenterBO.PATIENT_NAME +
            //         "\n\tBeneficiary Refno: " + objcCenterBO.PREAUTH_REFNO +
            //         "\n\tIssue Details: " + objcCenterBO.ISSUEDETAILS +
            //         "\n\tAction Taken: " + objcCenterBO.ACTION_TAKEN +
            //         "\n\tComments: " + objcCenterBO.COMMENTS +
            //         "\n\n\n-------------------------------------------------------------------------------------------------------------------------------------------------------------------\n" +
            //         "POWERED BY  www.remedinet.com .\n\n\n" +
            //         "DISCLAIMER: The information in this message is confidential and may be legally privileged. It is intended solely for the addressee. Access to this message by anyone else is unauthorized. If you are not the intended recipient, any disclosure, copying, or distribution of the message, or any action or omission taken by you in reliance on it, is prohibited and may be unlawful. Please immediately contact the sender if you have received this message in error. The organization is not responsible for any damage caused by a virus or alteration of the e-mail by a third  party or otherwise .The contents of this message may not necessarily represent the views or policies of Remedinet Technologies Pvt. Ltd. Thank you: Remedinet Technologies Pvt. Ltd.";
            //        objHelperBAL = new HelperBAL();
            //        objHelperBAL.EmailGenerator(email, cc, subject, message);
            //    }
            //}
            //catch { }
            ClearValues();
            LblMsg.Text = "Sucessfully Inserted Complaint No is " + refid;
            Session["msg"] = "Sucessfully Inserted Complaint No is " + refid + " !!!";
        }
        catch (Exception ex)
        {
            LblMsg.Text = "Unsucessfully Inserted";
            //appErr.Err_Log_Write(ex.ToString() + LblMsg.Text);
        }
        finally
        {
            // ScriptManager.RegisterStartupScript(this, this.GetType(), "CloseTab", "closeCurrentTab();", true);
            Page.ClientScript.RegisterStartupScript(this.GetType(), "close", "<script language=javascript>alert('" + LblMsg.Text + "'); self.close(); </script>");
        }

    }






    private void SendMail(string entitycode, string userid, string ResTPAStatus, string refno, string pname, string pMobile, string hospcode, string trantype,string Content)
    {
        try
        {
            string enableStatus = "N";
            string tpacode = objMasterTypeBAL.GetMasterTypeDataSet("MAILCC", "HSPRINT");
            if (Convert.ToString(tpacode).Equals(entitycode))
            {
                enableStatus = "Y";
            }
            DataTable dt = new DataTable();
            NewUserBAL objNewUserBAL = new NewUserBAL();
            System.Text.StringBuilder sb = new System.Text.StringBuilder(Content);

            //sb.Replace("<APPAMT>", totalappamnt);
            //sb.Replace("<PATNAME>", pname);
            //sb.Replace("<REFNO>", refno);
            //sb.Replace("<SCCARD>", smrtCardNo);
            //sb.Replace("<HOSPNAME>", hospname);
            //sb.Replace(@"\n", "");
            //Added by Nithya on 16/11/2015 - sms audit trail
            new HelperBAL().InsertEmailAuditTrail(entitycode, userid, hospcode, Convert.ToString(sb), refno, ResTPAStatus, trantype, enableStatus);
            //send mail to payer coordinator, preauthorizer
            //dt = objNewUserBAL.getHospitalMobileNo(Convert.ToString(hospcode));
            //if (dt.Rows.Count > 0)
            //{
            //    foreach (DataRow dr in dt.Select())
            //    {
            //        string to = Convert.ToString(dr["EMAIL"]);
            //        string cc = string.Empty;
            //        string subject = refno + " - " + ResTPAStatus;
            //        new HelperBAL().EmailGenerator(to, cc, subject, Convert.ToString(sb));
            //    }
            //}
        }
        catch (Exception ex)
        {
            throw ex;
        }

    }

    private void SendSMS(string entitycode, string userid, string ResTPAStatus, string refno, string pname, string pMobile, string trantype, string smsContent, string msgLang)
    {
        try
        {
            string enableStatus = "N";
            string tpacode = objMasterTypeBAL.GetMasterTypeDataSet("SMSCC", "HSPRINT");
            if (Convert.ToString(tpacode).Equals(entitycode))
            {
                enableStatus = "Y";
            }
            DataTable dt = new DataTable();  
            SMSEmailFooterMsgBAL objSMSEmailFooterMsgBAL = new SMSEmailFooterMsgBAL();
            string stauts = string.Empty;
            System.Text.StringBuilder sb = new System.Text.StringBuilder(smsContent);
            sb.Replace("<Complaintname>", pname);
            sb.Replace("<Complaintno>", refno);
            //Added by Nithya on 16/11/2015 - sms audit trail
            string seqNo = objSMSEmailFooterMsgBAL.InsertSMSAuditTrail(entitycode, userid, pMobile, Convert.ToString(sb), refno, ResTPAStatus, trantype, enableStatus, msgLang);
            //string smsStatus = sendSMSNew(pMobile, Convert.ToString(sb));
            //objSMSEmailFooterMsgBAL.UpdateSMSResponse(smsStatus, seqNo);
            //SMS to Beneficiary
            //objSMSEmailFooterMsgBAL.SMSGen(entitycode, userid, pMobile, Convert.ToString(sb), refno, ResTPAStatus, trantype, out stauts);
        }
        catch (Exception ex)
        {
            throw ex;
        }

    }
    private void ClearValues()
    {
        //lblComplaintNo.Text = cbal.GetAutoGenerate_Cno();
        txtMob.Text = string.Empty;
        txtName.Text = string.Empty;
        //txtAADHAARNo.Text = string.Empty;
        //txtRationCard.Text = string.Empty;
        txtEmailid.Text = string.Empty;
        txtActionTaken.Text = string.Empty;
        //txtComplainant.Text = string.Empty;
        //ddlDistrict.SelectedIndex = 0;
       // txtBeneficiary.Text = string.Empty;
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
                string SaveLocation = fBAL.getUploadPath("CALLCENTER"); //added by Karthick on 15-12-2014 - file upload download
                strFilename = "";
                ext = System.IO.Path.GetExtension(FileUploadDoc[i].PostedFile.FileName);
                strFilename = System.IO.Path.GetFileName(FileUploadDoc[i].PostedFile.FileName);
                strFilename = objUnZipFile.ReplaceSpecialCharacters(strFilename);
                if (reffno.Length < 3)
                {
                    reffno = hidRefno.Value;
                }

                //hidRefno.Value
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

    //private bool FinalValidation()
    //{
    //    FileUpload[] upfileControls = { ftpUploadFiles1, ftpUploadFiles2, ftpUploadFiles3 };
    //    string chkname = "";
    //    string refno = string.Empty;
    //    if (Request.QueryString["refno"] != null)
    //    {
    //        refno = Request.QueryString["refno"].ToString().Trim();
    //    }
    //    for (int i = 0; i < 3; i++)
    //    {
    //        if (upfileControls[i].PostedFile != null)
    //        {
    //            chkname = System.IO.Path.GetFileName(upfileControls[i].PostedFile.FileName);
    //            if (chkname != "")
    //            {
    //                //added by Karthick on 25-06-2015 - file upload validation same file name
    //                for (int k = 0; k < 3; k++)
    //                {
    //                    if (i != k && upfileControls[k].PostedFile != null)
    //                    {
    //                        if (upfileControls[i].PostedFile.FileName.ToLower().Equals(upfileControls[k].PostedFile.FileName.ToLower()))
    //                        {
    //                            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('The fileName " + upfileControls[k].PostedFile.FileName + " contains dupliacte... !!!');", true);
    //                            return false;
    //                        }
    //                    }
    //                }
    //                if (upfileControls[i].PostedFile.FileName.Length > upload_filelength)
    //                {
    //                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('The fileName " + upfileControls[i].PostedFile.FileName + " length should be less than or equal to " + upload_filelength + ". Please rename and upload... !!!');", true);
    //                    return false;
    //                }
    //                // preauth draft
    //                int hid = 1;
    //                if (ViewState["CC_HISTORYID"] != null)
    //                {
    //                    hid = Convert.ToInt32(ViewState["CC_HISTORYID"]) + 1;
    //                }
    //                if (Request.QueryString["reqtype"] == null && (LBFile1.Text.ToLower().Equals(refno.ToLower() + "_" + hid + "_" + upfileControls[i].PostedFile.FileName.ToLower()) || LBFile2.Text.ToLower().Equals(refno.ToLower() + "_" + hid + "_" + upfileControls[i].PostedFile.FileName.ToLower()) || LBFile3.Text.ToLower().Equals(refno.ToLower() + "_" + hid + "_" + upfileControls[i].PostedFile.FileName.ToLower())))
    //                {
    //                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('The fileName already uploaded... !!!');", true);
    //                    return false;
    //                }
    //                if ((upfileControls[i].PostedFile.ContentLength > 0) && (upfileControls[i].PostedFile.ContentLength < UploadFileMaxSize))
    //                {
    //                    //string fileExt = System.IO.Path.GetExtension(upfileControls[i].PostedFile.FileName);
    //                    if (objUnZipFile.CheckFileExtension(upfileControls[i]) == false)
    //                    {
    //                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Only pdf, jpg and jpeg File Format is Allowed. Please check file " + upfileControls[i].PostedFile.FileName + ".!!!');", true);
    //                        return false;
    //                    }
    //                }
    //                else
    //                {
    //                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('File cannot be uploaded...Size should be less than " + Uploadinmb + " MB !!!');", true);
    //                    return false;
    //                }
    //            }
    //        }

    //    }
    //    //END
    //    //string drpValidation  ;
    //    //if (rbtnCallRegarding.SelectedItem.Text.Equals("Enquiry"))
    //    //{
    //    //    if (ddlComplainType.SelectedItem.Text.ToString().Equals("SMART CARD"))
    //    //    {
    //    //        drpValidation = "SMARTCARD";
    //    //    }
    //    //    else if (ddlComplainType.SelectedItem.Text.ToString().Equals("OTHERS") || ddlComplainType.SelectedItem.Text.ToString().Equals("SOFTWARE") || ddlComplainType.SelectedItem.Text.ToString().Equals("ABOUT SCHEME") || ddlComplainType.SelectedItem.Text.ToString().Equals("CALL DROP") || ddlComplainType.SelectedItem.Text.ToString().Equals("CLAIMS QUERY") || ddlComplainType.SelectedItem.Text.ToString().Equals("DEATH INTIMATION") || ddlComplainType.SelectedItem.Text.ToString().Equals("DIAGNOSIS QUERY") || ddlComplainType.SelectedItem.Text.ToString().Equals("DIAGNOSIS QUERY") || ddlComplainType.SelectedItem.Text.ToString().Equals("ENROLMENT QUERY") || ddlComplainType.SelectedItem.Text.ToString().Equals("EMPANELMENT QUERY") || ddlComplainType.SelectedItem.Text.ToString().Equals("PREAUTH QUERY") || ddlComplainType.SelectedItem.Text.ToString().Equals("WRONG CALL") || ddlComplainType.SelectedItem.Text.ToString().Equals("PMJAY") || ddlComplainType.SelectedItem.Text.ToString().Equals("HOSPITAL LIST"))
    //    //    {
    //    //        drpValidation = "OTHERS";
    //    //    }
    //    //    else
    //    //    {
    //    //        drpValidation = "ALLCOMPLAINTS";
    //    //    }
    //    //}
    //    //else
    //    //{
    //    //    if (ddlComplainType.SelectedItem.Text.ToString().Equals("SMART CARD"))
    //    //    {
    //    //        drpValidation = "SMARTCARD";
    //    //    }
    //    //    else if (ddlComplainType.SelectedItem.Text.ToString().Equals("OTHERS") || ddlComplainType.SelectedItem.Text.ToString().Equals("SOFTWARE"))
    //    //    {
    //    //        drpValidation = "OTHERS";
    //    //    }
    //    //    else
    //    //    {
    //    //        drpValidation = "ALLCOMPLAINTS";
    //    //    }
    //    //}
    //    //if (ddlSourceComplaint.SelectedItem.Text.ToString().Equals("CM Cell") || ddlSourceComplaint.SelectedItem.Text.ToString().Equals("RTI") || ddlSourceComplaint.SelectedItem.Text.ToString().Equals("Amma Call Centre"))
    //    //{
    //    //    if (txtSourceComplaint.Text.Trim().Length < 3)
    //    //    {
    //    //        LblMsg.Text = "Please Enter Source of Complaint Refno !!!";
    //    //        return false;
    //    //    }
    //    //}
    //    //txtAADHAARNo.Text = String.IsNullOrEmpty(Request.Form["txtAADHAARNo"]) ? txtAADHAARNo.Text.Trim() : Request.Form["txtAADHAARNo"];
    //    //if (txtComplainName.Text.Trim().Length < 3)
    //    //{
    //    //    LblMsg.Text = "Please Enter Complaint Name !!!";
    //    //    return false;
    //    //}
    //    else if (rbtnCallRegarding.SelectedItem.Text == null)
    //    {
    //        LblMsg.Text = "Please Select Call Regarding !!!";
    //        return false;
    //    }
    //    else if (txtMob.Text.Length != 10)
    //    {
    //        LblMsg.Text = "Please Enter 10 digit Mobile No !!!";
    //        return false;
    //    }
    //    else if (IsNumeric(txtMob.Text.Trim()) == false && txtMob.Text.Length > 0)
    //    {
    //        LblMsg.Text = "Please Enter Mobile No in Numbers !!!";
    //        return false;
    //    }
    //    //else if (ddlComplainType.SelectedIndex < 1)
    //    //{
    //    //    LblMsg.Text = "Please Select Complaint Type !!!";
    //    //    return false;
    //    //}
    //    //else if (ddlSourceComplaint.SelectedIndex < 1)
    //    //{
    //    //    LblMsg.Text = "Please Select Source of Complaint !!!";
    //    //    return false;
    //    //}
    //    //else if (ddlDistrict.SelectedIndex < 1 && drpValidation.Equals("ALLCOMPLAINTS"))
    //    //{
    //    //    LblMsg.Text = "Please Select Hospital District !!!";
    //    //    return false;
    //    //}        
    //    else if (txtIssuedetails.Text.Trim().Length < 3)
    //    {
    //        LblMsg.Text = "Please Enter Issue Details !!!";
    //        return false;
    //    }
    //    //else if (ddlHospType.SelectedIndex < 1 && drpValidation.Equals("ALLCOMPLAINTS"))
    //    //{
    //    //    LblMsg.Text = "Please Select Hospital / DC !!!";
    //    //    return false;
    //    //}
    //    //else if (ddlOwnership.SelectedIndex < 1 && drpValidation.Equals("ALLCOMPLAINTS"))
    //    //{
    //    //    LblMsg.Text = "Please Select Ownership Type !!!";
    //    //    return false;
    //    //}
    //    else if (ddlPriority.SelectedIndex < 1)
    //    {
    //        LblMsg.Text = "Please Select Priority !!!";
    //        return false;
    //    }
    //    //else if (txtHospitalName.Text.Trim().Length < 3 && drpValidation.Equals("ALLCOMPLAINTS"))
    //    //{
    //    //    LblMsg.Text = "Please Enter Hospital Name !!!";
    //    //    return false;
    //    //}
    //    else if (ddlStatus.SelectedIndex < 1)
    //    {
    //        LblMsg.Text = "Please Select Status !!!";
    //        return false;
    //    }
    //    //else if (!(txtPatientName.Text.Trim().Length < 3 && drpValidation.Equals("OTHERS") || txtPatientName.Text.Trim().Length < 3 && drpValidation.Equals("SOFTWARE")))
    //    //else if (txtPatientName.Text.Trim().Length < 3 && !(drpValidation.Equals("OTHERS")))
    //    //{
    //    //    if (ddlComplainType.SelectedItem.Text.Trim().Equals("EMERGENCY INTIMATION NUMBER"))
    //    //    { }
    //    //    else
    //    //    {
    //    //        LblMsg.Text = "Please Enter Beneficiary  Name !!!";
    //    //        return false;
    //    //    }
    //    //}
    //    //else if( !(ddlPatDistrict.SelectedIndex < 1 && drpValidation.Equals("OTHERS") || ddlPatDistrict.SelectedIndex < 1 && drpValidation.Equals("SOFTWARE")))
    //    //else if (ddlPatDistrict.SelectedIndex < 1 && !(drpValidation.Equals("OTHERS"))) 0n 12-12-2018
    //    //if (ddlPatDistrict.SelectedIndex < 1)
    //    //{
    //    //    LblMsg.Text = "Please Select Beneficiary District !!!";
    //    //    return false;
    //    //}
    //    else if (txtActionTaken.Text.Trim().Length < 3 && rbtnCallRegarding.SelectedItem.Text.Trim().Equals("Complaint"))
    //    {
    //        LblMsg.Text = "Please Enter Action Taken !!!";
    //        return false;
    //    }
    //    //else if (txtComments.Text.Trim().Length < 3 && rbtnCallRegarding.SelectedItem.Text.Trim().Equals("Complaint"))
    //    //{
    //    //    LblMsg.Text = "Please Enter Comments !!!";
    //    //    return false;
    //    //}
    //    //else if (IsNumeric(txtAADHAARNo.Text.Trim()) == false && txtAADHAARNo.Text.Length > 0)
    //    //{
    //    //    LblMsg.Text = "Please Enter Aadhar CardNo in Numbers !!!";
    //    //    return false;
    //    //}
    //    //else if (txtAADHAARNo.Text.Length != 12 && txtAADHAARNo.Text.Length > 0)
    //    //{
    //    //    LblMsg.Text = "Please Enter 12 digit Aadhar CardNo !!!";
    //    //    return false;
    //    //}
    //    else if (IsNumeric(txtAADHAARNo.Text.Trim()) == false && txtAADHAARNo.Text.Length > 0)
    //    {
    //        LblMsg.Text = "Please Enter Aadhar CardNo in Numbers !!";
    //        return false;
    //    }
    //    else if (Convert.ToInt32(txtAADHAARNo.Text.Length) != 12 && txtAADHAARNo.Text.Length > 0)
    //    {
    //        LblMsg.Text = "Please Enter 12 digit Aadhar CardNo !!";
    //        return false;
    //    }
    //    //else if (IsNumeric(txtUrnNo.Text.Trim()) == false && txtUrnNo.Text.Length > 0)
    //    //{
    //    //    LblMsg.Text = "Please Enter URN No in Numbers !!!";
    //    //    return false;
    //    //}
    //    //else if (Convert.ToInt32(txtUrnNo.Text.Length) != 22 && txtUrnNo.Text.Length > 0)
    //    //{
    //    //    LblMsg.Text = "Please Enter 22 digit URN No !!!";
    //    //    return false;
    //    //}
    //    //else if (ddlDistrict.SelectedIndex != 0 && ddlDistrict.SelectedItem.Text.ToString().ToUpper().Equals("OTHERS") && txtHospDistrict.Text.Trim().Length < 3)
    //    //{
    //    //    LblMsg.Text = "Please Enter the Hospital District Others !!!";
    //    //    return false;
    //    //}
    //    //else if (ddlPatDistrict.SelectedIndex != 0 && ddlPatDistrict.SelectedItem.Text.ToString().ToUpper().Equals("OTHERS") && txtPatDistrict.Text.Trim().Length < 3)
    //    //{
    //    //    LblMsg.Text = "Please Enter the Beneficiary District Others !!!";
    //    //    return false;
    //    //}
    //    //else if (ddlEscalatedto.SelectedIndex < 1)
    //    //{
    //    //    if (ddlStatus.SelectedItem.Text.ToString().Equals("Closed"))
    //    //    {
    //    //        return true;
    //    //    }
    //    //    else
    //    //    {
    //    //        LblMsg.Text = "Please Select Escalatedto !!!";
    //    //        return false;
    //    //    }
    //    //}
    //    else
    //    {
    //        return true;
    //    }
    //}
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
    private void FillZone()
    {
        ZoneBAL objZoneBAL = new ZoneBAL();
        DataTable zonedt = null;
        try
        {
            ddlDistrict.Items.Clear();
            //ddlPatDistrict.Items.Clear();
            if (Cache["AffZone"] == null)
            {
                objZoneBAL.GetAffZone();
            }
            zonedt = new DataTable();
            zonedt = (DataTable)Cache["AffZone"];
            int i = 0;
            if (zonedt.Rows.Count > 0)
            {                
                ddlDistrict.Items.Insert(i, "Select District");
                ddlDistrict.Items[i].Value = "0";
                //ddlPatDistrict.Items.Insert(i, "Select District");
                //ddlPatDistrict.Items[i].Value = "0";
                
                string[] Zonename = null;
                foreach (DataRow row in zonedt.Rows)
                {
                    if (row["PAYERCODE"].ToString().Equals(payercode))
                    {
                        string addDist = row["ZONENAME"].ToString().Trim() + "|CHITTOOR|PONDICHERRY|BENGALURU|WAYANAD|THIRUVANANTHAPURAM|OTHERS";
                        Zonename = addDist.ToString().Split('|');
                        Array.Sort(Zonename);
                        for (i = 0; i < Zonename.Length; i++)
                        {
                            ddlDistrict.Items.Insert(i + 1, Zonename[i]);
                            ddlDistrict.Items[i + 1].Value = Zonename[i];
                           // ddlPatDistrict.Items.Insert(i + 1, Zonename[i]);
                            //ddlPatDistrict.Items[i + 1].Value = Zonename[i];
                        }
                        break;
                    }
                }
               
            }

        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    private void PriorityType()
    {
        //ZoneBAL objZoneBAL = new ZoneBAL();
        DataTable dt = new DataTable();
        try
        {
            ddlPriority.Items.Clear();
            objHelperBAL = new HelperBAL();
            dt = objHelperBAL.getMasterTypeDate(entitycode,"H", "CPT");
            ddlPriority.DataSource = dt;
            ddlPriority.DataTextField = Convert.ToString(dt.Columns["MASTER_TYPE_DATA"]);
            ddlPriority.DataValueField = Convert.ToString(dt.Columns["MASTER_TYPE_DATA"]);
            ddlPriority.DataBind();
            ddlPriority.ClearSelection();
            ddlPriority.Items.Insert(0, new ListItem("Select Priority", "0"));

            ddlPriority.SelectedValue = "High";
            ddlPriority.Enabled = false;

        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    private void SourceComplaint()
    {
        if (rbtnCallRegarding.SelectedItem.Text.Equals("Enquiry"))
        {
            //if (ddlSourceComplaint.Items.Count >= 1)
            //{
            //    ddlSourceComplaint.DataSource = null;
            //    ddlSourceComplaint.Items.Clear();
            //}
            //ddlSourceComplaint.Items.AddRange(cbal.GetSourceComplaint("Enquiry"));
        }
        else
        {
            //if (ddlSourceComplaint.Items.Count >= 1)
            //{
            //    ddlSourceComplaint.DataSource = null;
            //    ddlSourceComplaint.Items.Clear();
            //}
            //ddlSourceComplaint.Items.AddRange(cbal.GetSourceComplaint("Complaint"));
        }
    }

    //private void ComplaintType()
    //{
    //    //ZoneBAL objZoneBAL = new ZoneBAL();
    //    DataTable dt = new DataTable();
    //    try
    //    {
    //        if (rbtnCallRegarding.SelectedItem.Text.Equals("Enquiry"))
    //        {
    //            //lblComplainType.Value="Enquiry Type";
    //            //ddlComplainType.Items.Clear();
    //            objHelperBAL = new HelperBAL();
    //            dt = objHelperBAL.getMasterTypeDate(entitycode, "H", "CET");
    //            DataView dv = new DataView(dt);
    //            dv.Sort = "MASTER_TYPE_DATA";
    //            dt = null;
    //            dt = dv.ToTable();

    //            ddlComplainType.DataSource = dt;
    //            ddlComplainType.DataTextField = Convert.ToString(dt.Columns["MASTER_TYPE_DATA"]);
    //            ddlComplainType.DataValueField = Convert.ToString(dt.Columns["MASTER_TYPE_DATA"]);
    //            ddlComplainType.DataBind();
    //            ddlComplainType.ClearSelection();
    //            ddlComplainType.Items.Insert(0, new ListItem("Select Complaint Type", "0"));
    //            lblActionTaken.Visible = false;
    //            lblComments.Visible = false;
    //        }
    //        else
    //        {
    //            //lblComplainType.Value="Complaint Type";
    //            ddlComplainType.Items.Clear();
    //            objHelperBAL = new HelperBAL();
    //            dt = objHelperBAL.getMasterTypeDate(entitycode, "H", "CCT");
    //            DataView dv = new DataView(dt);
    //            dv.Sort = "MASTER_TYPE_DATA";
    //            dt = null;
    //            dt = dv.ToTable();

    //            ddlComplainType.DataSource = dt;
    //            ddlComplainType.DataTextField = Convert.ToString(dt.Columns["MASTER_TYPE_DATA"]);
    //            ddlComplainType.DataValueField = Convert.ToString(dt.Columns["MASTER_TYPE_DATA"]);
    //            ddlComplainType.DataBind();
    //            ddlComplainType.ClearSelection();
    //            ddlComplainType.Items.Insert(0, new ListItem("Select Complaint Type", "0"));
    //            lblActionTaken.Visible = true;
    //            lblComments.Visible = true;
    //        }

    //    }
    //    catch (Exception ex)
    //    {
    //        throw ex;
    //    }
    //}

    


    protected void BtnClear_Click(object sender, EventArgs e)
    {
        ClearValues();
    }
    protected void ddlStatus_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (ddlStatus.SelectedItem.Text.ToString().Equals("Closed"))
        {
            //lblEscalated1.Visible = false;
            //ddlEscalatedto.Enabled = false;
            //ddlEscalatedto.SelectedIndex = 0;
            //txtEmail.Enabled = false;
        }
        else
        {
            //lblEscalated1.Visible = true;
            //ddlEscalatedto.Enabled = true;
            //txtEmail.Enabled = true;
        }
    }

    protected void LBFile1_Click(object sender, EventArgs e)
    {
        try
        {
            string filename = LBFile1.Text.Trim();
            Download_Click(filename);
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            //LblMsg.Text = Err_Text;
            //appErr.Err_Log_Write("LBFile1_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            //LblMsg.Text = Err_Text;
            //appErr.Err_Log_Write("LBFile1_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
    }
    protected void LBFile2_Click(object sender, EventArgs e)
    {
        try
        {
            string filename = LBFile2.Text.Trim();
            Download_Click(filename);
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            //LblMsg.Text = Err_Text;
            //appErr.Err_Log_Write("LBFile1_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            //LblMsg.Text = Err_Text;
            //appErr.Err_Log_Write("LBFile1_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
    }
    protected void LBFile3_Click(object sender, EventArgs e)
    {
        try
        {
            string filename = LBFile3.Text.Trim();
            Download_Click(filename);
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            //LblMsg.Text = Err_Text;
            //appErr.Err_Log_Write("LBFile1_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            //LblMsg.Text = Err_Text;
            //appErr.Err_Log_Write("LBFile1_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
    }
    protected void Download_Click(string filename)
    {
        byte[] returnFile = fBAL.downloadFiles("CALLCENTER", filename);   //added by Karthick on 15-12-2014 - file upload download        
        if (returnFile != null)
        {
            string result = System.Text.Encoding.ASCII.GetString(returnFile);
            if (result.Equals("FileServerDown"))
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('The server is busy. Please download the file after sometime.');", true);
            }
            else
            {
                Response.Clear();
                Response.AddHeader("Content-Disposition", "attachment; filename=" + filename);
                Response.AddHeader("Content-Length", returnFile.Length.ToString());
                Response.ContentType = "application/octet-stream";
                Response.BinaryWrite(returnFile);
                Response.End();
            }
        }
        else
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('This file does not exist in the Server!!');", true);
        }
    }
    
    //protected void ddlComplainType_SelectedIndexChanged(object sender, EventArgs e)
    //{
    //    if (rbtnCallRegarding.SelectedItem.Text.Equals("Enquiry"))
    //    {
    //        if (ddlComplainType.SelectedItem.Text.ToString().Equals("SMART CARD"))
    //        {
    //            lblHospDistrict.Visible = false;
    //            lblHospType.Visible = false;
    //            lblOwnership.Visible = false;
    //            lblHospName.Visible = false;
    //            lblPatientname.Visible = true;
    //            //lblPatientDistrict.Visible = true;
    //        }
    //        else if (ddlComplainType.SelectedItem.Text.ToString().Equals("OTHERS") || ddlComplainType.SelectedItem.Text.ToString().Equals("SOFTWARE") || ddlComplainType.SelectedItem.Text.ToString().Equals("ABOUT SCHEME") || ddlComplainType.SelectedItem.Text.ToString().Equals("CALL DROP") || ddlComplainType.SelectedItem.Text.ToString().Equals("CLAIMS QUERY") || ddlComplainType.SelectedItem.Text.ToString().Equals("DEATH INTIMATION") || ddlComplainType.SelectedItem.Text.ToString().Equals("DIAGNOSIS QUERY") || ddlComplainType.SelectedItem.Text.ToString().Equals("DIAGNOSIS QUERY") || ddlComplainType.SelectedItem.Text.ToString().Equals("ENROLMENT QUERY") || ddlComplainType.SelectedItem.Text.ToString().Equals("EMPANELMENT QUERY") || ddlComplainType.SelectedItem.Text.ToString().Equals("PREAUTH QUERY") || ddlComplainType.SelectedItem.Text.ToString().Equals("WRONG CALL") || ddlComplainType.SelectedItem.Text.ToString().Equals("PMJAY") || ddlComplainType.SelectedItem.Text.ToString().Equals("HOSPITAL LIST"))
    //        {
    //            lblHospDistrict.Visible = false;
    //            lblHospType.Visible = false;
    //            lblOwnership.Visible = false;
    //            lblHospName.Visible = false;
    //            lblPatientname.Visible = false;
    //            //lblPatientDistrict.Visible = false;
    //        }
    //        else if (ddlComplainType.SelectedItem.Text.ToString().Equals("EMERGENCY INTIMATION NUMBER"))
    //        {
    //            lblHospDistrict.Visible = true;
    //            lblHospType.Visible = true;
    //            lblOwnership.Visible = true;
    //            lblHospName.Visible = true;
    //            lblPatientname.Visible = false;
    //            //lblPatientDistrict.Visible = false;
    //        }
    //        else
    //        {
    //            lblHospDistrict.Visible = true;
    //            lblHospType.Visible = true;
    //            lblOwnership.Visible = true;
    //            lblHospName.Visible = true;
    //            lblPatientname.Visible = true;
    //            //lblPatientDistrict.Visible = true;
    //        }
    //    }
    //    else
    //    {
    //        if (ddlComplainType.SelectedItem.Text.ToString().Equals("SMART CARD"))
    //        {
    //            lblHospDistrict.Visible = false;
    //            lblHospType.Visible = false;
    //            lblOwnership.Visible = false;
    //            lblHospName.Visible = false;
    //            lblPatientname.Visible = true;
    //            //lblPatientDistrict.Visible = true;
    //        }
    //        else if (ddlComplainType.SelectedItem.Text.ToString().Equals("OTHERS") || ddlComplainType.SelectedItem.Text.ToString().Equals("SOFTWARE"))
    //        {
    //            lblHospDistrict.Visible = false;
    //            lblHospType.Visible = false;
    //            lblOwnership.Visible = false;
    //            lblHospName.Visible = false;
    //            lblPatientname.Visible = false;
    //            //lblPatientDistrict.Visible = false;
    //        }
    //        else
    //        {
    //            lblHospDistrict.Visible = true;
    //            lblHospType.Visible = true;
    //            lblOwnership.Visible = true;
    //            lblHospName.Visible = true;
    //            lblPatientname.Visible = true;
    //            //lblPatientDistrict.Visible = true;
    //        }
    //    }

    //}
    //protected void ddlSourceComplaint_SelectedIndexChanged(object sender, EventArgs e)
    //{
    //    if (ddlSourceComplaint.SelectedItem.Text.ToString().Equals("CM Cell") || ddlSourceComplaint.SelectedItem.Text.ToString().Equals("RTI") || ddlSourceComplaint.SelectedItem.Text.ToString().Equals("Amma Call Centre"))
    //    {
    //        lblSourceComplaint1.Visible = true;
    //        txtSourceComplaint.Enabled = true;
    //    }
    //    else
    //    {
    //        lblSourceComplaint1.Visible = false;
    //        txtSourceComplaint.Enabled = false;
    //        txtSourceComplaint.Text = string.Empty;
    //    }
    //}

    protected string sendSMSNew(string mobileno, string message)
    {
        string sLine = "";
        try
        {
            string sURL;
            sURL = ("https://alerts.solutionsinfini.com/api/v4/?method=sms&api_key=Abb907981202a9aa29f6a3055f1b6f4a8&to=" + mobileno + "&sender=CMCHIS" +
            "&message=" + HttpUtility.UrlEncode(message) + "&unicode=1");
            WebRequest wrGETURL;
            wrGETURL = WebRequest.Create(sURL);
            Stream objStream;
            objStream = wrGETURL.GetResponse().GetResponseStream();// .GetResponseStream();
            StreamReader objReader = new StreamReader(objStream);
            //int i = 0;
            sLine = objReader.ReadLine();
            //if (!(sLine == null))
            //{
            //    MsgBox(sLine);
            //}
        }
        catch (Exception ex)
        {
            sLine = ex.ToString();
        }
        return sLine;
    }

    //protected void ddlDistrict_SelectedIndexChanged(object sender, EventArgs e)
    //{
    //    if (ddlDistrict.SelectedIndex > 0)
    //    {
    //        if (ddlDistrict.SelectedItem.Text.ToString().ToUpper().Equals("OTHERS"))
    //        {
    //            txtHospDistrict.Visible = true;
    //        }
    //        else
    //        {
    //            txtHospDistrict.Visible = false;
    //            txtHospDistrict.Text = "";
    //        }
    //    }
    //}

    //protected void ddlPatDistrict_SelectedIndexChanged(object sender, EventArgs e)
    //{
    //    if (ddlPatDistrict.SelectedIndex > 0)
    //    {
    //        if (ddlPatDistrict.SelectedItem.Text.ToString().ToUpper().Equals("OTHERS"))
    //        {
    //            txtPatDistrict.Visible = true;
    //        }
    //        else
    //        {
    //            txtPatDistrict.Visible = false;
    //            txtPatDistrict.Text = "";
    //        }
    //    }
    //}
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
                    //ScriptManager.RegisterStartupScript(this, this.GetType(), "ViewPopupScript", script, true);
                    ScriptManager.RegisterStartupScript(this, GetType(), "startTimer", "startTimer();", true);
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
            appErr.Err_Log_Write(ex.ToString() + " There seems to be an HttpException. Please inform the IT Team. ");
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
                LblMsg.Text = " Successfullyotp veryfied !!";
                btnEnable();
                BeneficiaryType = tempBeneficiaryType;
            }
            else
            {
                LblMsg.Text = responseMessage;
                BeneficiaryType = null;
            }
        }
        catch (Exception ex)
        {
            //appErr.Err_Log_Write(ex.ToString() + " There seems to be an HttpException. Please inform the IT Team. ");
        }
    }
}
