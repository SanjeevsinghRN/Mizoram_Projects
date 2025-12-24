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
using System.Threading;
using System.Globalization;

public partial class OP_CGHS_OP_ClaimReRequest : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    OPClaimsBAL objClaimsBAL = null;
    MemberBAL objMemberBal = null;
    HelperBAL objHelperBAL = null;
    string[] FileArr = new string[4];
    //string[] FileVidArr = new string[4];
    int CacheExp = 10;    
    // Added by karthi 28/04/2014
    UnZipFile objUnZipFile = new UnZipFile(); 
    int UploadFileMaxSize = Convert.ToInt32(ConfigurationManager.AppSettings["UploadFile_MaxSize"]);
    int VideoUploadFileMaxSize = Convert.ToInt32(ConfigurationManager.AppSettings["VideoUploadFile_MaxSize"]);
    DownloadBAL fBAL = new DownloadBAL(); //added by Karthick on 15-12-2014 - file upload download
    int Uploadinmb = 0;
    int VidUploadinmb = 0;
    //Added by Karthick Hiding error log from user on 16/03/2016
    Err_Log appErr = new Err_Log();
    string Err_Text = ConfigurationManager.AppSettings["ERRORMSG"].ToString();
	int upload_filelength = Convert.ToInt32(ConfigurationManager.AppSettings["upload_filelength"]); // Added by karthi 04/05/2016
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    UserBAL objUserBAL = new UserBAL();
    #endregion

    #region EVENT METHODS
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            // Added by karthi 28/04/2014
            ViewState["upload_size"] = UploadFileMaxSize.ToString();
            ViewState["vid_upload_size"] = VideoUploadFileMaxSize.ToString();
			ViewState["upload_filelength"] = upload_filelength.ToString();
            // Added by Karthi  on  28-04-2014
            Uploadinmb = ((UploadFileMaxSize / 1024) / 1024);
            VidUploadinmb = ((VideoUploadFileMaxSize / 1024) / 1024);
            lblupl_1.Text = "only in pdf, jpeg and jpg files, Size < " + Uploadinmb + " MB";
            if (Session["userid"] == null || Session["AuthToken"] == null || Request.Cookies["AuthToken"] == null)
            {
                Response.Redirect(logoutUrlSession);
            }
            else if (Session["AuthToken"] != null && Request.Cookies["AuthToken"] != null && !Session["AuthToken"].ToString().Equals(Request.Cookies["AuthToken"].Value))
            {
                Response.Redirect(logoutUrlSession);
            }
            else if (!objUserBAL.isPageExits(Session["entitytype"].ToString(), Session["userrole"].ToString(), System.IO.Path.GetFileName(Request.Path)))
            {
                Response.Redirect(logoutUrl);
            }
            else
            {
                
                Lblmsg.Text = "";
                objHelperBAL = new HelperBAL();
                if (!IsPostBack)
                {
                    BTNsubmit.Attributes.Add("onclick", "javascript:return validate();");
                    TxtClaimBillAmt.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                    TxtClaimBillAmt.Attributes.Add("Onpaste", "javascript:return false;");
                    //TxtMin.Attributes.Add("OnChange", "javascript:return ValidateMinute();");            
                
                    //ViewState["redirectURL"] = string.Empty;
                    //if (Request.UrlReferrer != null)
                    //{
                    //    ViewState["redirectURL"] = Request.UrlReferrer.AbsoluteUri;
                        display();
                       
                 //   }
                }

                //Added by Nithya on 19/5/2015 - Freeze Buttons
                if (Request.QueryString["refno"] != null)
                {
                    string DP_refno = ViewState["DP_refno"] != null ? ViewState["DP_refno"].ToString() : string.Empty;
                    freezeButtons(DP_refno);
                }

            }
        }
        catch (ThreadAbortException ex)
        {
        } 
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("Page_Load ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("Page_Load ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
    }


    private void freezeButtons(string freeze_refno)
    {
        if (freeze_refno.Length > 0)
        {
            string freeze_setting = string.Empty;
            string mastertypeEntitycode = "HSPRINT";
            string mastertypecode = "FZREF";
            MasterTypeBAL objMasterTypeBAL = new MasterTypeBAL();
            DataTable dt = objMasterTypeBAL.GetMasterTypeData(mastertypecode, mastertypeEntitycode);
            if (dt.Rows.Count > 0)
            {
                freeze_setting = dt.Rows[0]["MASTER_DATA"].ToString(); //"h,eh,dh,3";

                string[] freeze = freeze_setting.Split(',');
                foreach (string s in freeze)
                {
                    if (freeze_refno.StartsWith(s))
                    {
                        BTNsubmit.Visible = false;
                        return;
                    }
                }
            }
        }
    }

    protected void BtnSaveYes_Click(object sender, EventArgs e)
    {
        try
        {
            saveReRequestData();
        }
        catch (ThreadAbortException ex)
        {
        } 
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("BtnSaveYes_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("BtnSaveYes_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
    }

    protected void BtnSaveNo_Click(object sender, EventArgs e)
    {
        try
        {
            Response.Redirect("~/OP_CGHS/OP_DraftInbox.aspx");
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("BtnSaveNo_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("BtnSaveNo_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
    }

    protected void saveReRequestData()
    {
        try
        {
            if (Validate())
            {
                //FillFileUploadLabel();
                //SaveData();

                string refno = ViewState["DP_refno"] != null ? ViewState["DP_refno"].ToString() : string.Empty;
                DataTable getDT = new DataTable();
                objClaimsBAL = new OPClaimsBAL();
                getDT = objClaimsBAL.GetTPADetails(refno);
                if (getDT.Rows.Count > 0)
                {
                    DataRow odrtpa = getDT.Rows[0];
                    if (odrtpa["CLAIMRESPSTATUS"].ToString().Length > 3)
                    {
                        FillFileUploadLabel();
                        SaveData();
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Request has already been processed !!');", true);
                    }
                }

            }
        }
        catch (ThreadAbortException ex)
        {
        } 
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("saveReRequestData ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("saveReRequestData ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
    }
    #endregion

    #region PRIVATE METHODS
 
    private bool Validate()
    {
        bool Validate = false;

        FileUpload[] fileControls = { File16, File17, File18, File19 };
        //Upload file validation
        Lblmsg.Text = "Please Upload atleast One File !!";
        for (int i = 0; i < 4; i++)
        {
            if ((fileControls[i].PostedFile != null) && (fileControls[i].PostedFile.ContentLength > 0))
            {
                if (fileControls[i].PostedFile.FileName.Length > upload_filelength)
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('The fileName " + fileControls[i].PostedFile.FileName + " length should be less than or equal to " + upload_filelength + ". Please rename and upload... !!!');", true);
                        return false;
                    }
                //added by Karthick on 25-06-2015 - file upload validation same file name
                for (int k = 0; k < 4; k++)
                {
                    if (i != k && fileControls[k].PostedFile != null)
                    {
                        if (fileControls[i].PostedFile.FileName.ToLower().Equals(fileControls[k].PostedFile.FileName.ToLower()))
                        {
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('The fileName " + fileControls[k].PostedFile.FileName + " contains dupliacte... !!!');", true);
                            return false;
                        }
                    }
                }
                Lblmsg.Text = "";
                Validate = true;
                //break;
                //string fileExt = System.IO.Path.GetExtension(fileControls[i].PostedFile.FileName);
                if (objUnZipFile.CheckFileExtension(fileControls[i]) == true)
                {
                    if ((fileControls[i].PostedFile.ContentLength > 0) && !(fileControls[i].PostedFile.ContentLength < UploadFileMaxSize))
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('File cannot be uploaded...Size should be less than " + Uploadinmb + " MB !!');", true);
                        Lblmsg.Text = "File cannot be uploaded...Size should be less than " + Uploadinmb + " MB !!";
                        Validate = false;
                    }
                    
                }
                else if (objUnZipFile.CheckVideoExtension(fileControls[i]) == true)
                {
                    if ((fileControls[i].PostedFile.ContentLength > 0) && !(fileControls[i].PostedFile.ContentLength < VideoUploadFileMaxSize))
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('File cannot be uploaded...Size should be less than " + VidUploadinmb + " MB !!');", true);
                        Lblmsg.Text = "File cannot be uploaded...Size should be less than " + VidUploadinmb + " MB !!";
                        Validate = false;
                    }
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Only pdf, jpg, and jpeg for normal file and for video file avi, flv, wmv, mp4, mkv, mpg and 3gp File Format is Allowed !!');", true);
                    Validate = false;
                }
                
            }
        }
        int intDisabledFile = 0;
        for (int i = 0; i < 4; i++)
        {
            if (fileControls[i].Enabled == false)
            {
                intDisabledFile++;
            }
        }
        if (intDisabledFile == 4)
        {
            Validate = true;
        }

        objHelperBAL = new HelperBAL();
        string specialCharError = objHelperBAL.SpecialCharacterErrorMsg();
        if (txtFromDate.Value.Trim().Length < 3)
        {
            Lblmsg.Text = "Please Enter Admission Date !!";
            Validate = false;
        }       
    
        if (TextFinalDiag.Text.Trim().Length < 3)
        {
            Lblmsg.Text = "Please Enter Final Diagnosis !!";
            Validate = false;
        }
        if (TextFinalDiag.Text.Trim().Length > 0)
        {
            if (!objHelperBAL.checkSpecialChar(TextFinalDiag.Text.Trim()))
            {
                Lblmsg.Text = specialCharError + " in Final Diagnosis.";
                return false;
            }
        }

         if (TxtClaimBillAmt.Text.Length < 1)
         {
             Lblmsg.Text = "Please Enter Claim Request Amount/Bill Amount !!!";
             return false;
         }
         if (objHelperBAL.checkNumeric(TxtClaimBillAmt.Text.Trim()) == false && TxtClaimBillAmt.Text.Length > 0)
         {
             Lblmsg.Text = "Please Enter Claim Request Amount/Bill Amount in Numbers !!!";
             return false;
         }

         HtmlInputText[] spRemarks = new HtmlInputText[] { txtremark16, txtremark17, txtremark18, txtremark19 };
         string[] spRemarksText = new string[] { "Upload Files Remarks1", "Upload Files Remarks2", "Upload Files Remarks3", "Upload Video Files Remarks" };
         for (int i = 0; i < spRemarks.Length; i++)
         {
             if (spRemarks[i].Value.Trim().Length > 0)
             {
                 if (!objHelperBAL.checkSpecialChar(spRemarks[i].Value.Trim()))
                 {
                     Lblmsg.Text = specialCharError + " in " + spRemarksText[i] + ".";
                     return false;
                 }
             }
         }
        return Validate;
    }

    private void display()
    {
        DataTable dtpatientinfo = null;
        objClaimsBAL = new OPClaimsBAL();
        objMemberBal = new MemberBAL();
        try
        {  
            dtpatientinfo = new DataTable();
            //refno = Convert.ToString(Request.QueryString["refno"]);
            ViewState["DP_refno"] = QueryStringModule.DecryptParam("refno", Request.QueryString["refno"].ToString());
            string refno = ViewState["DP_refno"] != null ? ViewState["DP_refno"].ToString() : string.Empty;
            string memberid = string.Empty;

            if ((refno.Length > 3) && (refno.Length < 31))
            {
                if ((refno.Contains("'")) || (refno.Contains("--")) || (refno.Contains(";")))
                {
                    Session["msg"] = "Invalid Ref No.";
                    Response.Redirect(ViewState["redirectURL"].ToString());
                }
                else
                {
                    string view = Session["getview"].ToString();
                    dtpatientinfo = objClaimsBAL.GetReRequestData(refno);
                    if (dtpatientinfo.Rows.Count > 0)
                    {
                        DataRow drpatientinfo = dtpatientinfo.Rows[0];
                        LBLRefId.Text = refno.ToString();
                        lblpname.Text = drpatientinfo["pr_name"].ToString();
                        lblage.Text = drpatientinfo["pr_age"].ToString();
                        lblsex.Text = drpatientinfo["pr_sex"].ToString();
                        //lblcorporate.Text = drpatientinfo["pr_corp"].ToString();
                        //lblcid.Text = drpatientinfo["pr_corpid"].ToString();
                        lbltpa.Text = drpatientinfo["pr_tpa"].ToString();
                        lbltpaid.Text = drpatientinfo["pr_tpaid"].ToString();
                        //if(drpatientinfo["pr_polno"].ToString().Length > 2)
                        //{
                            lblpolno.Text = drpatientinfo["pr_polno"].ToString();
                        //    Td_FamCardno.Visible = false;
                        //}
                            if (drpatientinfo["pr_poltype"].ToString().Length > 2)
                            {
                                lblpoltype.Text = drpatientinfo["pr_poltype"].ToString();
                                Td_cardType.Visible = false;
                                lblpoltype.Visible = false;
                            }
                            else
                            {
                                Td_cardType.Visible = false;
                                lblpoltype.Visible = false;
                            }
                            //Added by Nithya on 19/11/2014 - enrolmentType
                            if (!String.IsNullOrEmpty(drpatientinfo["EnrolmentType"].ToString()))
                            {
                                hidEnrolmentType.Value = drpatientinfo["EnrolmentType"].ToString();
                                lblEnrolmentTypeDesc.Text = drpatientinfo["EnrolementTypeDescDisp"].ToString();
                            }
                            else
                            {
                                hidEnrolmentType.Value = "0";
                                lblEnrolmentTypeDesc.Text = "None";
                            }

                        //Added by Karthick Aadhar Card No on 19/01/2015
                        //LblAadharCardNo.Text = drpatientinfo["AADHAR_CARD_NO"].ToString();
                        lbladdr.Text = drpatientinfo["pr_add"].ToString();
                        lblmobile.Text = drpatientinfo["pr_mobile"].ToString();
                        lblmail.Text = drpatientinfo["pr_mailid"].ToString();
                        txtFromDate.Value = drpatientinfo["ADATE1"].ToString();
                        TxtClaimBillAmt.Text = drpatientinfo["BILLTOT"].ToString();
                        ViewState["APPAMOUNT"] = drpatientinfo["APPAMOUNT"].ToString();
                        memberid = (drpatientinfo["PR_TPAID"] != null ? drpatientinfo["PR_TPAID"].ToString() : "");

                        string[] Relation = drpatientinfo["RELATION"].ToString().Split('|');

                        if (Relation.Length == 2)
                        {
                            lblrelation.Text = Relation[1];
                        }
                        else
                        {
                            lblrelation.Text = drpatientinfo["RELATION"].ToString();
                        }

                        lblpreqno.Text = drpatientinfo["REFNO"].ToString();
                        LBLIPNo.Text = drpatientinfo["PATIENT_IP_NO"].ToString();

                        //Added for pmjay
                        ViewState["TPACODE"] = drpatientinfo["TPACODE"].ToString();                       
                        ViewState["treatingDoctorRegNo"] = drpatientinfo["PATIENTID"].ToString();
                        ViewState["treatingDoctorName"] = drpatientinfo["TREATDOCTOR"].ToString();
                        ViewState["AadhaarSeeding"] = Convert.ToString(drpatientinfo["AadhaarSeeding"]).Trim();
                        if (drpatientinfo["PACKAGE_PRO"].ToString().Length > 2)
                        {
                            ViewState["PACKAGE_PRO"] = drpatientinfo["PACKAGE_PRO"].ToString();
                            ViewState["PACKAGE_RATE"] = drpatientinfo["PACKAGE_RATE"].ToString();
                        }
                        if (drpatientinfo["PACKAGE_PROC2"].ToString().Length > 2)
                        {
                            ViewState["PACKAGE_PROC2"] = drpatientinfo["PACKAGE_PROC2"].ToString();
                            ViewState["PACKAGE_RATE2"] = drpatientinfo["PACKAGE_RATE2"].ToString();
                        }
                        if (drpatientinfo["PACKAGE_PROC3"].ToString().Length > 2)
                        {
                            ViewState["PACKAGE_PROC3"] = drpatientinfo["PACKAGE_PROC3"].ToString();
                            ViewState["PACKAGE_RATE3"] = drpatientinfo["PACKAGE_RATE3"].ToString();
                        }
                        if (drpatientinfo["PACKAGE_PROC4"].ToString().Length > 2)
                        {
                            ViewState["PACKAGE_PROC4"] = drpatientinfo["PACKAGE_PROC4"].ToString();
                            ViewState["PACKAGE_RATE4"] = drpatientinfo["PACKAGE_RATE4"].ToString();
                        }
                        if (drpatientinfo["PACKAGE_PROC5"].ToString().Length > 2)
                        {
                            ViewState["PACKAGE_PROC5"] = drpatientinfo["PACKAGE_PROC5"].ToString();
                            ViewState["PACKAGE_RATE5"] = drpatientinfo["PACKAGE_RATE5"].ToString();
                        }
                        if (drpatientinfo["FirstPreAuthSubmit1"] != DBNull.Value)
                        {
                            lblFirstSubmitTime.Text = drpatientinfo["FirstPreAuthSubmit1"].ToString();
                        }

                        //Claim Status stuff
                        string claimstatus = string.Empty;

                        if (drpatientinfo["claimstatus"] != null)
                        {
                            claimstatus = drpatientinfo["claimstatus"].ToString();
                        }

                        if (claimstatus.Contains("DENIED"))
                        {
                            ViewState["status"] = "RECONSIDER";
                        }
                        else if (claimstatus.Contains("NEED MORE INFO"))
                        {
                            ViewState["status"] = "INFO SUBMITTED";
                        }
                        else if (claimstatus.Contains("SUBMITTED"))
                        {
                            ViewState["status"] = "SUBMITTED";
                        }
                        if (drpatientinfo["PROCEDUREDESC"].ToString().Length > 3)
                        {
                            TextProcedureDesc.Text = drpatientinfo["PROCEDUREDESC"].ToString();
                        }
                        if (drpatientinfo["FINALDIAG"].ToString().Length > 3)
                        {
                            TextFinalDiag.Text = drpatientinfo["FINALDIAG"].ToString();
                        }
                        string[] st1 = new string[2];
                        
                        ViewState["memberid"] = memberid;
                        if (memberid.Trim().Length > 2)
                        {
                            string strMemberId = objMemberBal.GetMemberName(memberid);
                            //TextPholder.Text = strMemberId;
                        }                 
                    }
                }
            }

            FillClaimsUploadGridView();
        }
        catch (ThreadAbortException Ex)
        {
        } 
        catch (Exception Ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("display ->  " + Ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
        finally
        {
            if (dtpatientinfo != null) dtpatientinfo.Dispose();
        }
    }

    private void FillFileUploadLabel()
    {
        string refNo = ViewState["DP_refno"] != null ? ViewState["DP_refno"].ToString() : string.Empty;

        # region File Upload
        string SaveLocationDir = fBAL.getUploadPath("OPCLAIMS"); //added by Karthick on 15-12-2014 - file upload download
        FileArr = (string[])ViewState["FileArr"];
		//added by Karthick on 25-06-2015 - file upload validation same file name
        OPClaimsBAL objClaimBAL = new OPClaimsBAL();
        int hid = objClaimBAL.GetOPClaimsMaxHID(refNo);
        hid = hid + 1;
        if (File16.Enabled)
        {
            if ((File16.PostedFile != null) && (File16.PostedFile.ContentLength > 0))
            {
                //LBLFile16.Text = File16.PostedFile.FileName;
                string message = System.IO.Path.GetFileName(File16.PostedFile.FileName);
                int last = message.LastIndexOf(@"\");
                int length = message.Length;
                string localPath = message.Substring(last + 1, (length - last) - 1);
                localPath = objUnZipFile.ReplaceSpecialCharacters(localPath);  // added by karthi 28/04/2014                 
                string SaveLocation = SaveLocationDir + refNo + "_" + hid + "_" + localPath;
                File16.PostedFile.SaveAs(SaveLocation);
                FileArr[0] = refNo + "_" + hid + "_" + localPath;
            }
        }

        if (File17.Enabled)
        {
            if ((File17.PostedFile != null) && (File17.PostedFile.ContentLength > 0))
            {
                //LBLFile17.Text = File17.PostedFile.FileName;
                string message = System.IO.Path.GetFileName(File17.PostedFile.FileName);
                int last = message.LastIndexOf(@"\");
                int length = message.Length;
                string localPath = message.Substring(last + 1, (length - last) - 1);
                localPath = objUnZipFile.ReplaceSpecialCharacters(localPath);  // added by karthi 28/04/2014 
                string SaveLocation = SaveLocationDir + refNo + "_" + hid + "_" + localPath;
                File17.PostedFile.SaveAs(SaveLocation);
                FileArr[1] = refNo + "_" + hid + "_" + localPath;
            }
        }

        if (File18.Enabled)
        {
            if ((File18.PostedFile != null) && (File18.PostedFile.ContentLength > 0))
            {
                //LBLFile18.Text = File18.PostedFile.FileName;
                string message = System.IO.Path.GetFileName(File18.PostedFile.FileName);
                int last = message.LastIndexOf(@"\");
                int length = message.Length;
                string localPath = message.Substring(last + 1, (length - last) - 1);
                localPath = objUnZipFile.ReplaceSpecialCharacters(localPath);  // added by karthi 28/04/2014 
                string SaveLocation = SaveLocationDir + refNo + "_" + hid + "_" + localPath;
                File18.PostedFile.SaveAs(SaveLocation);
                FileArr[2] = refNo + "_" + hid + "_" + localPath;
            }
        }

        if (File19.Enabled)
        {
            if ((File19.PostedFile != null) && (File19.PostedFile.ContentLength > 0))
            {
                //LBLFile19.Text = File19.PostedFile.FileName;
                string message = System.IO.Path.GetFileName(File19.PostedFile.FileName);
                int last = message.LastIndexOf(@"\");
                int length = message.Length;
                string localPath = message.Substring(last + 1, (length - last) - 1);
                localPath = objUnZipFile.ReplaceSpecialCharacters(localPath);  // added by karthi 28/04/2014 
                string SaveLocation = SaveLocationDir + refNo + "_" + hid + "_" + localPath;
                File19.PostedFile.SaveAs(SaveLocation);
                FileArr[3] = refNo + "_" + hid + "_" + localPath;
            }
        }

        //if (!File20.Disabled)
        //{
        //    if ((File20.PostedFile != null) && (File20.PostedFile.ContentLength > 0))
        //    {
        //        //LBLFile20.Text = File20.PostedFile.FileName;
        //        string message = System.IO.Path.GetFileName(File20.PostedFile.FileName);
        //        int last = message.LastIndexOf(@"\");
        //        int length = message.Length;
        //        string localPath = message.Substring(last + 1, (length - last) - 1);
        //        localPath = objUnZipFile.ReplaceSpecialCharacters(localPath);  // added by karthi 28/04/2014 
        //        string SaveLocation = SaveLocationDir + refNo + "_" + hid + "_" + localPath;
        //        File20.PostedFile.SaveAs(SaveLocation);
        //        FileArr[4] = refNo + "_" + hid + "_" + localPath;
        //    }
        //}
        ViewState["FileArr"] = FileArr;       
        #endregion
    }

    private void FillClaimsUploadGridView()
    {
        DataTable gridDt = null;        
        DataTable dt = null;
        objClaimsBAL = new OPClaimsBAL();
        try
        {

            string refno = ViewState["DP_refno"] != null ? ViewState["DP_refno"].ToString() : string.Empty;
            gridDt = new DataTable();           
            dt = new DataTable();
            gridDt.Columns.Add("uploadedfiles");
            gridDt.Columns.Add("remarks");      

            dt = objClaimsBAL.GetClaimUplodedFile(refno);

            if (dt.Rows.Count > 0)
            {
                DataRow Odr = dt.Rows[0];
                //}
                //else
                //{
                //DataTable dt1=new DataTable();
                //dt1 = dt.Clone();
                // DataRow Odr = dt1.Clone();
                //}

                if (Odr["FILE7"].ToString().Length > 3)
                {
                    FileArr[0] = Odr["FILE7"].ToString();
                    txtremark16.Value = Odr["REMARKS7"].ToString();
                    File16.Enabled = false;
                    //txtremark16.Disabled = true;
                    txtremark16.Visible = false;
                }
                else
                {
                    FileArr[0] = "";
                }
                if (Odr["FILE8"].ToString().Length > 3)
                {
                    FileArr[1] = Odr["FILE8"].ToString();
                    txtremark17.Value = Odr["REMARKS8"].ToString();
                    File17.Enabled = false;
                    //txtremark17.Disabled = true;
                    txtremark17.Visible = false;
                }
                else
                {
                    FileArr[1] = "";
                }
                if (Odr["FILE9"].ToString().Length > 3)
                {
                    FileArr[2] = Odr["FILE9"].ToString();
                    txtremark18.Value = Odr["REMARKS9"].ToString();
                    File18.Enabled = false;
                    //txtremark18.Disabled = true;
                    txtremark18.Visible = false;
                }
                else
                {
                    FileArr[2] = "";
                }
                if (Odr["FILE10"].ToString().Length > 3)
                {
                    FileArr[3] = Odr["FILE10"].ToString();
                    txtremark19.Value = Odr["REMARKS10"].ToString();
                    File19.Enabled = false;
                    //txtremark19.Disabled = true;
                    txtremark19.Visible = false;
                }
                else
                {
                    FileArr[3] = "";
                }
                //if (Odr["FILE20"].ToString().Length > 3)
                //{
                //    FileArr[4] = Odr["FILE20"].ToString();
                //    txtremark20.Value = Odr["REMARKS20"].ToString();
                //    File20.Disabled = true;
                //    //txtremark20.Disabled = true;
                //    txtremark20.Visible = false;
                //}
                //else
                //{
                //    FileArr[4] = "";
                //}

                ViewState["FileArr"] = FileArr;

                //string[] FileUpload = new string[45];
                //string[] remarksArr = new string[45];

                //for (int i = 36; i <= 40; i++)
                //{
                //    string buff = Odr[i].ToString();
                //    int last = buff.LastIndexOf(@"\");
                //    int length = buff.Length;
                //    FileUpload[i - 1] = buff.Substring(last + 1, (length - last) - 1);
                //}
                //for (int i = 31; i <= 35; i++)
                //{
                //    remarksArr[i + 4] = Odr[i].ToString();
                //}
                //for (int i = 0; i < 45; i++)
                //{
                //    if (!(((FileUpload[i] == null) || (FileUpload[i] == ""))))
                //    {
                //        string[] tempArr =  { FileUpload[i], remarksArr[i] };
                //        gridDt.LoadDataRow(tempArr, true);
                //    }
                //}
                
            }
            GridViewShowUploadedFiles1.DataSource = gridDt;
            GridViewShowUploadedFiles1.DataBind();
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("FillClaimsUploadGridView ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("FillClaimsUploadGridView ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
        finally
        {
            if (gridDt != null) gridDt.Dispose();         
            if (dt != null) dt.Dispose();
        }
    }

    private void SaveData()
    {
        string pmjayDateFormat = "yyyy-MM-dd HH:mm:ss";
        string trnDate = DateTime.Now.ToString(pmjayDateFormat);
        OPPatientInfoDetailsBO objPatientInfoDetailsBO = null;
        OP_ClaimsBrowserBO objClaimsBrowserBO = null;
        OP_TpaClaimInfoBO objTpaClaimInfoBO = null;
        OP_ExtendedClaimsBO objExtendedClaimsBO = null;
        OPHospitalDetailsBO objHospitalDetailsBO = null;

        try
        {
            objPatientInfoDetailsBO = new OPPatientInfoDetailsBO();
            objClaimsBrowserBO = new OP_ClaimsBrowserBO();
            objTpaClaimInfoBO = new OP_TpaClaimInfoBO();
            objExtendedClaimsBO = new OP_ExtendedClaimsBO();
            objHospitalDetailsBO = new OPHospitalDetailsBO();

            objClaimsBAL = new OPClaimsBAL();

            string refno = ViewState["DP_refno"] != null ? ViewState["DP_refno"].ToString() : string.Empty;
            string MemberID = ViewState["memberid"].ToString();
            string MemberName = lblpname.Text.Trim();
            string PolicyNo = lblpolno.Text.Trim();
            string AdmissionDate = txtFromDate.Value.Trim();            
            string TotalClaimedbillAmount = TxtClaimBillAmt.Text.Trim();
            string FinalDiagnosis = TextFinalDiag.Text.Trim();
            if (FinalDiagnosis.Length > 2000)
            {
                FinalDiagnosis = FinalDiagnosis.Substring(0, 2000);
            }
            string ProcDesc = TextProcedureDesc.Text.Trim();
            if (ProcDesc.Length > 1000)
            {
                ProcDesc = ProcDesc.Substring(0, 1000);
            }

            objPatientInfoDetailsBO.REFNO = refno;
            objPatientInfoDetailsBO.PR_NAME = MemberName;
            objPatientInfoDetailsBO.PR_POLNO = PolicyNo;
          
            objTpaClaimInfoBO.PROCEDUREDESC = ProcDesc;
            objExtendedClaimsBO.FINALDIAG = FinalDiagnosis;
            objExtendedClaimsBO.BILLTOT = TotalClaimedbillAmount;

            objClaimsBrowserBO.FILE7 = FileArr[0];
            objClaimsBrowserBO.FILE8 = FileArr[1];
            objClaimsBrowserBO.FILE9 = FileArr[2];
            objClaimsBrowserBO.FILE10 = FileArr[3];
            //objClaimsBrowserBO.FILE10 = FileArr[4];

            objClaimsBrowserBO.REMARKS7 = txtremark16.Value;
            objClaimsBrowserBO.REMARKS8 = txtremark17.Value;
            objClaimsBrowserBO.REMARKS9 = txtremark18.Value;
            objClaimsBrowserBO.REMARKS10 = txtremark19.Value;
            //objClaimsBrowserBO.REMARKS20 = txtremark20.Value;
            
            objHospitalDetailsBO.ADATE = AdmissionDate;
            objTpaClaimInfoBO.CLAIMSUBMITBY = Convert.ToString(Session["userid"]).ToString();
            string status = Convert.ToString(ViewState["status"]);

            #region PmJay Transaction
            string jsonPmjay = string.Empty;
            PmJayBAL ObjPmJayBAL = new PmJayBAL();
            PmJayTransactionBO PmJayTranBO = new PmJayTransactionBO();
            string[] strFirstSubmitDate = lblFirstSubmitTime.Text.Split(' ');
            DateTime fDate;
            string fPreauthDate = strFirstSubmitDate[0];
            if (DateTime.TryParseExact(fPreauthDate, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out fDate))
            {
            }
            if (PmJayBAL.PREAUTH_FIRSTSUBMIT_DATE_ENABLE.Equals("Y") && fDate >= PmJayBAL.PREAUTH_FIRSTSUBMIT_DATE)
            {
                PmJayTranBO.stateLgdCode = PmJayBAL.stateLgdCode;
                PmJayTranBO.stateTrnId = refno;
                PmJayTranBO.hospitalId = Convert.ToString(Session["entitycode"]);
                PmJayTranBO.nhpmBeneficiaryId = lbltpaid.Text;
                PmJayTranBO.nhpmBeneficiarySrcId = lblpolno.Text;
                PmJayTranBO.nhpmSchemeRenewalId = lbltpaid.Text;
                PmJayTranBO.nhpmBeneficiaryFamilyId = lbltpaid.Text;
                PmJayTranBO.nhpmPatientName = lblpname.Text;
                PmJayTranBO.nhpmPatientAge = lblage.Text.Trim().Length > 0 ? lblage.Text.Trim() : "0";
                PmJayTranBO.nhpmPatientGender = lblsex.Text.Trim().Length > 0 ? lblsex.Text.Trim() : string.Empty;
                PmJayTranBO.nhpmDiagnosisCode = string.Empty;
                PmJayTranBO.nhpmDiagnosisName = objExtendedClaimsBO.FINALDIAG;

                string format = "dd/MM/yyyy";
                DateTime aDate;
                string admdate = objHospitalDetailsBO.ADATE;
                if (DateTime.TryParseExact(admdate, format, CultureInfo.InvariantCulture, DateTimeStyles.None, out aDate))
                {
                }
                PmJayTranBO.admissionDate = aDate.ToString(pmjayDateFormat);
                PmJayTranBO.treatmentDate = aDate.ToString(pmjayDateFormat);
                PmJayTranBO.dischargeDate = aDate.ToString(pmjayDateFormat);               

                PmJayTranBO.treatingDoctorRegNo = ViewState["treatingDoctorRegNo"] != null ? ViewState["treatingDoctorRegNo"].ToString() : string.Empty;
                PmJayTranBO.treatingDoctorName = ViewState["treatingDoctorName"] != null ? ViewState["treatingDoctorName"].ToString() : string.Empty;
                PmJayTranBO.treatingDoctorQualification = string.Empty;
                PmJayTranBO.trnAmount = objExtendedClaimsBO.BILLTOT;
                PmJayTranBO.trnStatus = ObjPmJayBAL.getPmJayTransactionStatus("CLAIMS", status);
                PmJayTranBO.trnEventDate = trnDate;
                PmJayTranBO.trnDetails = "no";
                PmJayTranBO.aadharVerifiedYN = ViewState["AadhaarSeeding"] != null ? ViewState["AadhaarSeeding"].ToString() : "N";
                PmJayTranBO.enhancementFlag = "N";

                PmJayTranBO.PACKAGE_PRO = ViewState["PACKAGE_PRO"] != null ? ViewState["PACKAGE_PRO"].ToString() : string.Empty;
                PmJayTranBO.PACKAGE_RATE = ViewState["PACKAGE_RATE"] != null ? ViewState["PACKAGE_RATE"].ToString() : string.Empty;
                PmJayTranBO.PACKAGE_PROC2 = ViewState["PACKAGE_PROC2"] != null ? ViewState["PACKAGE_PROC2"].ToString() : string.Empty;
                PmJayTranBO.PACKAGE_RATE2 = ViewState["PACKAGE_RATE2"] != null ? ViewState["PACKAGE_RATE2"].ToString() : string.Empty;
                PmJayTranBO.PACKAGE_PROC3 = ViewState["PACKAGE_PROC3"] != null ? ViewState["PACKAGE_PROC3"].ToString() : string.Empty;
                PmJayTranBO.PACKAGE_RATE3 = ViewState["PACKAGE_RATE3"] != null ? ViewState["PACKAGE_RATE3"].ToString() : string.Empty;
                PmJayTranBO.PACKAGE_PROC4 = ViewState["PACKAGE_PROC4"] != null ? ViewState["PACKAGE_PROC4"].ToString() : string.Empty;
                PmJayTranBO.PACKAGE_RATE4 = ViewState["PACKAGE_RATE4"] != null ? ViewState["PACKAGE_RATE4"].ToString() : string.Empty;
                PmJayTranBO.PACKAGE_PROC5 = ViewState["PACKAGE_PROC5"] != null ? ViewState["PACKAGE_PROC5"].ToString() : string.Empty;
                PmJayTranBO.PACKAGE_RATE5 = ViewState["PACKAGE_RATE5"] != null ? ViewState["PACKAGE_RATE5"].ToString() : string.Empty;

                PmJayTranBO.tpaCode = ViewState["TPACODE"] != null ? ViewState["TPACODE"].ToString() : string.Empty;
                PmJayTranBO.userId = Convert.ToString(Session["userid"]);
                PmJayTranBO.cmchistnStatus = status;
                jsonPmjay = ObjPmJayBAL.getTransactionJson(PmJayTranBO);
            }
            #endregion
            objPatientInfoDetailsBO.TPACODE = ViewState["TPACODE"] != null ? ViewState["TPACODE"].ToString() : string.Empty;
            objPatientInfoDetailsBO.trnEventDate = trnDate;
            string pmjay_reff_no = objClaimsBAL.InsertClaimsRerequest(objPatientInfoDetailsBO, objClaimsBrowserBO, objTpaClaimInfoBO, objExtendedClaimsBO, objHospitalDetailsBO, MemberID, status, PmJayTranBO, jsonPmjay);
            if (pmjay_reff_no.Length > 0)
            {
                ObjPmJayBAL.testTransactionService("CLAIMS_DC", PmJayTranBO, pmjay_reff_no);
            }
            string packageall = string.Empty;
            if (!string.IsNullOrEmpty(Convert.ToString(ViewState["PACKAGE_PRO"])))
            {
                packageall = "'" + Convert.ToString(ViewState["PACKAGE_PRO"]) + "'";
            }
            if (!string.IsNullOrEmpty(Convert.ToString(ViewState["PACKAGE_PROC2"])))
            {
                packageall += ",'" + Convert.ToString(ViewState["PACKAGE_PROC2"]) + "'";
            }
            if (!string.IsNullOrEmpty(Convert.ToString(ViewState["PACKAGE_PROC3"])))
            {
                packageall += ",'" + Convert.ToString(ViewState["PACKAGE_PROC3"]) + "'";
            }
            if (!string.IsNullOrEmpty(Convert.ToString(ViewState["PACKAGE_PROC4"])))
            {
                packageall += ",'" + Convert.ToString(ViewState["PACKAGE_PROC4"]) + "'";
            }
            if (!string.IsNullOrEmpty(Convert.ToString(ViewState["PACKAGE_PROC5"])))
            {
                packageall += ",'" + Convert.ToString(ViewState["PACKAGE_PROC5"]) + "'";
            }
            OPPreAuthBAL objOPPreAuthBAL = new OPPreAuthBAL();
            //packageall = "'" + TxtPackage.Text + "','" + TxtPackage1.Text + "','" + TxtPackage2.Text + "','" + TxtPackage3.Text + "','" + TxtPackage4.Text + "'";
            int flag = objOPPreAuthBAL.GetPackageForAutoApproval(packageall);
            int hid = objClaimsBAL.GetOPClaimsMaxHID(refno);
            hid = hid + 1;
            DateTime fDate1;
            string fPreauthDate1 = ConfigurationManager.AppSettings["DCAUTOAPPROVEDDATE"].ToString();// "26/07/2021";
            if (DateTime.TryParseExact(fPreauthDate1, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out fDate1))
            {
            }
            if (flag > 0 && fDate >= fDate1)
            {
                objClaimsBAL.OPClaimUpdateInsertCGHSCLAIMVALID("No", "system", "Valideted", refno, hid);
                OPTPADetailsBO objTPADetailsBO = new OPTPADetailsBO();
                objTPADetailsBO.CLAIMRESPSTATUS = "APPROVED";
                objTPADetailsBO.CLAIMSTATUS = "APPROVED";
                objTPADetailsBO.CLAIMNO = refno;
                objTPADetailsBO.CLAIMAPPAMTINWORDS = string.Empty;
                objTPADetailsBO.CLAIMAPPROVER = "system";
                string claimrem = "APPROVED";
                objTPADetailsBO.CLAIM_REMARKS = claimrem;
                objTPADetailsBO.CLAIMAPPAMOUNT = Convert.ToString(ViewState["APPAMOUNT"]);
                string entitycode = Convert.ToString(ViewState["TPACODE"]);
                objClaimsBAL.OPClaimTPAInsert(objTPADetailsBO, "APPROVED", refno, "Y", lblpolno.Text, entitycode, "N", trnDate, PmJayTranBO, jsonPmjay);
            }
            Session["msg"] = "Re-Request for  " + lblpname.Text + " is Submitted to " + lbltpa.Text + "";
            Response.Redirect("../OP_PPN/OP_ClaimInbox.aspx");
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("SaveData ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("SaveData ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
        finally
        {
            objClaimsBAL = null;
        }
    }

    #endregion

}