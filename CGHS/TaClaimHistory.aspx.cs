using System;
using System.Data;
using System.Configuration;  // required
using System.Collections;    // required
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using System.IO;
using System.Text;
using System.ComponentModel;
using ICSharpCode.SharpZipLib;
using ICSharpCode.SharpZipLib.Zip;
using iTextSharp.text.pdf;
using iTextSharp.text;
using System.Data.OleDb;
using System.Threading;
using System.Globalization;

public partial class CGHS_TaClaimHistory : System.Web.UI.Page
{
    # region PRIVATE FIELDS
    string refno = "";
    ClaimsBAL objClaimsBAL = null;
    FieldDoctorBAL objFieldDoctorBAL = null;
    PreauthClaimsBAL objPreauthClaimsBAL = null;
    SMSEmailFooterMsgBAL objSMSEmailFooterMsgBAL = null;
    HelperBAL objHelperBAL = null;
    MemberBAL objMemberBAL = null;
    EnablePayerValidatorRoleBAL EnablePayerValidatorRoleBAL = null;
    WebFormMasterBAL objWebFormMasterBAL = null;
    LabelTextMasterBAL objLabelTextMasterBAL = null;
    PolicyBAL objPolicyBAL = null;
    PreAuthBAL objPreAuthBAL = null;
    MasterTypeBAL objMasterTypeBAL = null;
    EnablePayerClaimsHeadPaymentBAL objEnablePayerClaimsHeadPaymentBAL = null;
    EPaymentBAL ObjEPaymentBAL = null;
    ClaimProcessFeesBAL objClaimProcess = null;
    string cmchistnPolicyNo = "116935";
    String TNEntitycode = "T_18193";
    string DemocmchistnPolicyNo = "117670";
    String DemoTNEntitycode = "T_19671";
    // Added by Karthi download / upload on  23-04-2014
    UnZipFile objUnZipFile = new UnZipFile();
    DownloadBAL fBAL = new DownloadBAL(); //added by Karthick on 15-12-2014 - file upload download
    //Added by Karthick Hiding error log from user on 16/03/2016
    Err_Log appErr = new Err_Log();
    string Err_Text = ConfigurationManager.AppSettings["ERRORMSG"].ToString();
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    UserBAL objUserBAL = new UserBAL();
    string bsiStrDate = HelperBAL.bsiStrDate;
    double bsiPolicySum = HelperBAL.bsiPolicySum;
    #endregion

    #region EVENT METHODS
    protected void Page_Load(object sender, EventArgs e)
    {
        DataTable DocDt = null;
        DataTable gdt = null;

        try
        {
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
                if (!IsPostBack)
                {
                    // Karthick changed on flagging updation 21-04-2014
                    if (Session["READMSG"] != null)
                    {
                        Session["READMSG"] = null;
                    }
                    objClaimsBAL = new ClaimsBAL();
                    objFieldDoctorBAL = new FieldDoctorBAL();
                    objPreauthClaimsBAL = new PreauthClaimsBAL();

                    TxtAmount_CH.Attributes.Add("OnKeyPress", "javascript:return NumValidate(event);");
                    TxtAmount_CH.Attributes.Add("Onpaste", "javascript:return false;");

                    TxtAmount.Attributes.Add("OnKeyDown", "javascript:return DonotKeyDown(event);");
                    TxtAmount.Attributes.Add("OnKeyPress", "javascript:return DonotKeyPress(event);");
                    TxtAmount.Attributes.Add("Onpaste", "javascript:return false;");

                    lblAdditionalAmount.Attributes.Add("OnKeyDown", "javascript:return DonotKeyDown(event);");
                    lblAdditionalAmount.Attributes.Add("OnKeyPress", "javascript:return DonotKeyPress(event);");
                    lblAdditionalAmount.Attributes.Add("Onpaste", "javascript:return false;");

                    txtApprvedCommiteeAmnt.Attributes.Add("OnKeyPress", "javascript:return NumValidate(event);");
                    string redirectURL = "";
                    string entitytype = Session["entitytype"].ToString();
                    if (entitytype.Equals("H"))
                    {
                        redirectURL = "~/PPN/Hospital/UI/HospitalClaimInbox.aspx";
                        a_ppnhome.HRef = "../PPN/Hospital/UI/HospitalClaimInbox.aspx";
                        TR_PackageBuffer.Visible = false;
                        TR72.Visible = false;
                    }
                    else if (entitytype.Equals("T"))
                    {
                        redirectURL = "~/PPN/TPA/UI/TPAClaimInbox.aspx";
                        a_ppnhome.HRef = "../PPN/TPA/UI/TPAClaimInbox.aspx";
                    }
                    else if (entitytype.Equals("HS"))
                    {
                        redirectURL = "~/PPN/TPA/UI/HSClaimInbox.aspx";
                        a_ppnhome.HRef = "../PPN/TPA/UI/HSClaimInbox.aspx";
                    }
                    else if (entitytype.Equals("I"))
                    {
                        redirectURL = "~/Payer/InsClaimInbox.aspx";
                        a_ppnhome.HRef = "../Payer/InsClaimInbox.aspx";
                        BtnSubmit.Visible = false;
                    }
                    else
                    {
                        Response.Redirect("~/hConnect/LoginPPN.aspx");

                    }
                    if (Request.QueryString["refno"] != null)
                    {
                        refno = Request.QueryString["refno"].ToString();
                        ViewState["DP_refno"] = QueryStringModule.DecryptParam("refno", Request.QueryString["refno"].ToString());
                        string DP_refno = ViewState["DP_refno"] != null ? ViewState["DP_refno"].ToString() : string.Empty;
                        if ((DP_refno.Length > 3) && (DP_refno.Length < 31))
                        {
                            if ((DP_refno.Contains("'")) || (DP_refno.Contains("--")) || (DP_refno.Contains(";")))
                            {
                                Session["msg"] = "Invalid Ref No.";
                                Response.Redirect(redirectURL);
                            }
                            else
                            {
                                HyperLinkRefNo.Text = DP_refno;
                                if (entitytype == "H")
                                {
                                    HyperLinkRefNo.NavigateUrl = QueryStringModule.Encrypt("ClaimHistory.aspx?refno=" + DP_refno);
                                }
                                else if (entitytype == "T")
                                {
                                    HyperLinkRefNo.NavigateUrl = QueryStringModule.Encrypt("ClaimTPA.aspx?refno=" + DP_refno);
                                }

                                string historyid = "";
                                string entitycode = Convert.ToString(Session["entitycode"]);

                                if (Request.QueryString["historyid"] != null)
                                {

                                    historyid = Request.QueryString["historyid"].ToString();
                                    string DP_historyid = QueryStringModule.DecryptParam("historyid", Request.QueryString["historyid"].ToString());
                                    if ((DP_historyid.Contains("'")) || (DP_historyid.Contains("--")) || (DP_historyid.Contains(";")))
                                    {
                                        Session["msg"] = "Invalid History Id.";
                                        Response.Redirect(redirectURL);
                                    }
                                    LBLHistoryId.Text = "Claim History Id: " + DP_historyid + "";
                                    BtnSubmit.Visible = false;
                                }

                                if ((entitycode.Contains("CGHS")) || (entitycode.Contains("ECHS")))
                                {
                                    //TR_CGHS_ECHS.Visible = true; // New Row for Claims Validation 
                                    HyperLinkRefId.Text = "Referral/Intimation Information";
                                    if (entitycode.Contains("CGHS"))
                                    {
                                        LblPayerDispensary.Text = "CGHS Dispensary";
                                    }
                                    else if (entitycode.Contains("ECHS"))
                                    {
                                        LblPayerDispensary.Text = "ECHS Polyclinics";
                                    }
                                    lblemployer.Text = "Office in which Employed";
                                    lblcardholder.Text = "Card Holder";
                                    lblcardno.Text = "Card No.";
                                    lblcardtype.Text = "Card Type";
                                    LblcardHolder1.Text = "Card Holder";
                                }
                                else
                                {
                                    lblemployer.Text = "Employer";
                                    lblcardholder.Text = "Employee Name";
                                    lblcardno.Text = "Policy No./Family Card No.";
                                    lblcardtype.Text = "Policy Type";
                                    LblcardHolder1.Text = "Policy Holder/Main Member";
                                    CustomizeLabelHeader(entitycode); // Customized Labels 
                                }


                                if (Session["userrole"].ToString().ToLower().Equals("cmo") || Session["userrole"].ToString().ToLower().Equals("approver"))
                                {
                                    btnM_and_M.Visible = true;
                                }

                                displayclaiminfo();
                                displayEmergencyData(); //Added By Nithya on 01/12/2016
                                triggerValidation("pageload");//Added By Nithya on 17/05/2017
                                //refno = Convert.ToString(Request.QueryString["refno"]);                                

                                if (entitytype == "T")
                                {
                                    HyperLinkRefId.NavigateUrl = QueryStringModule.Encrypt("~/PPN/TPA/UI/TPADetails.aspx?refno=" + DP_refno);

                                    string cachekey = entitycode + "_ClaimsAdjudicationEnable";
                                    if (Cache[cachekey] == null)
                                    {
                                        objClaimsBAL.CreateClaimsAdjudicationEnableCache(entitycode);
                                    }
                                    if (Convert.ToString(Cache[cachekey]) == "Y")
                                    {
                                        a_scorecard.Visible = true;
                                    }

                                    cachekey = entitycode + "EnablePayerFieldDoctor";
                                    if (Cache[cachekey] == null)
                                    {
                                        objFieldDoctorBAL.GetEnablePayerFieldDoctor(entitycode);
                                    }
                                    if (Convert.ToString(Cache[cachekey]) == "Y")
                                    {
                                        if (LblReoprtTime.Text.Trim().Length < 5)
                                        {
                                            if (!LblStatus.Text.Contains("CANCELLED"))
                                            {
                                                BtnFieldVisit.Visible = true;
                                            }
                                        }

                                        string providercode = Convert.ToString(ViewState["hospcode"]);
                                        cachekey = entitycode + "_" + providercode + "_" + "FD";
                                        if (Cache[cachekey] == null)
                                        {
                                            objFieldDoctorBAL.GetFieldDoctorDetails(entitycode, providercode);
                                        }
                                        if (Cache[cachekey] != null)
                                        {
                                            DocDt = (DataTable)Cache[cachekey];
                                            if (DocDt.Rows.Count > 0)
                                            {
                                                DdlFieldDoc.DataSource = DocDt;
                                                DdlFieldDoc.DataTextField = Convert.ToString(DocDt.Columns[1]);
                                                DdlFieldDoc.DataValueField = Convert.ToString(DocDt.Columns[2]);
                                                DdlFieldDoc.DataBind();
                                            }
                                        }
                                        DdlFieldDoc.Items.Insert(0, "Select Field Doctor");
                                    }

                                    if (Request.QueryString["historyid"] == null)
                                    {
                                        double lockval = 0;
                                        string userrole = Convert.ToString(Session["userRole"]);

                                        if (!userrole.Contains("Viewer"))
                                        {
                                            string cachkey = entitycode + "PrauthClaimLock";
                                            if (Cache[cachkey] == null)
                                            {
                                                objPreauthClaimsBAL.PreauthClaimLockCache(entitycode);
                                            }
                                            gdt = (DataTable)Cache[cachkey];
                                            if (gdt.Rows.Count > 0)
                                            {
                                                lockval = Convert.ToDouble(gdt.Rows[0].ItemArray.GetValue(1));
                                            }
                                            cachkey = "CLAIM" + DP_refno + userrole;
                                            string userID = Convert.ToString(Session["userid"]);
                                            if (Cache[cachkey] == null)
                                            {
                                                Cache.Insert(cachkey, userID, null, DateTime.Now.AddMinutes(lockval), TimeSpan.Zero);
                                                BtnUnlock.Visible = true;
                                            }
                                            else
                                            {
                                                string lockedby = Convert.ToString(Cache[cachkey]);

                                                if (lockedby != userID)
                                                {
                                                    BtnPayerSubmit.Visible = false;
                                                    BtnClose.Visible = false;
                                                    BtnFieldVisit.Visible = false;
                                                    LblLockedBy.Text = "Locked By: " + lockedby;
                                                }
                                                else
                                                {
                                                    BtnUnlock.Visible = true;
                                                }
                                            }
                                        }
                                    }
                                }
                                else if (entitytype == "H")
                                {
                                    HyperLinkRefId.NavigateUrl = QueryStringModule.Encrypt("~/PPN/Hospital/UI/HospitalTPAResponse.aspx?refno=" + DP_refno);
                                }
                                else if (entitytype == "HS")
                                {
                                    HyperLinkRefId.NavigateUrl = QueryStringModule.Encrypt("~/PPN/TPA/UI/HShistoryView.aspx?refno=" + DP_refno + "&historyid=1");
                                }
                            }
                            /*-------------------Claims Head Lock (CMCHISTN)----------------------------*/
                            string ID = "";
                            string locked = "";
                            PreAuthBAL objpreAuth = new PreAuthBAL();
                            DataTable dtref = new DataTable();
                            dtref = objpreAuth.RefNoExists(DP_refno);
                            if (dtref.Rows.Count > 0)
                            {
                                ID = dtref.Rows[0]["REFNO"].ToString();
                                locked = dtref.Rows[0]["LOCKEDBY"].ToString();
                            }
                            if (ID.Length > 3)
                            {
                                BtnPayerSubmit.Visible = false;
                                BtnClose.Visible = false;
                                BtnFieldVisit.Visible = false;
                                BtnSubmit.Visible = false;
                                //btnCaseWithHeld.Visible = true;
                                LblLockedBy.Text = "Case Withheld ";//by " + locked;
                            }
                            string CaseRefno = "";
                            DataTable dtCaseHist = new DataTable();
                            dtCaseHist = objpreAuth.CaseWithHeldExists(DP_refno);
                            if (dtCaseHist.Rows.Count > 0)
                            {
                                CaseRefno = dtCaseHist.Rows[0]["REFNO"].ToString();
                            }
                            //if (CaseRefno.Length > 3)
                            //{
                            //    btnCaseWithHeld.Visible = true;
                            //}
                        }
                        else
                        {
                            Session["msg"] = "Invalid Ref No.";
                            Response.Redirect(redirectURL);
                        }

                        freezeButtons(refno); //Added by Nithya on 15/5/2015 - Freeze Buttons
                    }
                    else
                    {
                        Session["msg"] = "Invalid Ref No.";
                        Response.Redirect(redirectURL);
                    }
                    TR_PolicyProduct.Visible = false;
                    LblcardHolder1.Text = "Family Head Name";
                    TR_employee.Visible = false;
                    TR_PolicyProduct.Visible = false;
                }
                if (Convert.ToString(Session["userRole"]).Equals("PayerCoordinator"))
                {
                    BtnSubmit.Visible = false;
                }
            }
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            LblMsg.Text = Err_Text;
            appErr.Err_Log_Write("Page_Load ->  " + refno + "-" + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            LblMsg.Text = Err_Text;
            appErr.Err_Log_Write("Page_Load ->  " + refno + "-" + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
        finally
        {
            if (DocDt != null) DocDt.Dispose();
            if (gdt != null) gdt.Dispose();
        }
    }

    private void triggerValidation(string triggerType)
    {
        objPreAuthBAL = new PreAuthBAL();
        string userrole = Session["userrole"].ToString();
        string entitycode = Session["entitycode"].ToString();
        string refno = HyperLinkRefNo.Text.ToString();
        string package = ViewState["PKGNAME_CODE"].ToString();
        string urn = TextBox2.Text.Trim();
        string rationcard = TextBox4.Text.Trim();
        string hospCode = ViewState["hospcode"].ToString();

        string triggerMsg = string.Empty;
        triggerMsg = objPreAuthBAL.Trigger_Validation(triggerType, "claims", userrole, entitycode, refno, package, urn, rationcard, hospCode);


        if (!String.IsNullOrEmpty(triggerMsg))
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('" + triggerMsg + "');", true);
        }
    }

    private void freezeButtons(string freeze_refno)
    {
        if (freeze_refno.Length > 0)
        {
            string freeze_setting = string.Empty;
            string mastertypeEntitycode = "HSPRINT";
            string mastertypecode = "FZREF";
            objMasterTypeBAL = new MasterTypeBAL();
            DataTable dt = objMasterTypeBAL.GetMasterTypeData(mastertypecode, mastertypeEntitycode);
            if (dt.Rows.Count > 0)
            {
                freeze_setting = dt.Rows[0]["MASTER_DATA"].ToString(); //"h,eh,dh,3";

                string[] freeze = freeze_setting.Split(',');
                foreach (string s in freeze)
                {
                    if (freeze_refno.StartsWith(s))
                    {
                        BtnPayerSubmit.Visible = false;
                        BtnFieldVisit.Visible = false;
                        BtnSubmit.Visible = false;
                        return;
                    }
                }
            }
        }
    }

    protected void LbDownloadAll_OnClick(object sender, EventArgs e)
    {

        DataTable dt = null;
        refno = ViewState["DP_refno"] != null ? ViewState["DP_refno"].ToString() : string.Empty;
        string TempPath = ConfigurationManager.AppSettings["TempFolder"];
        string sessionID = Path.Combine(TempPath, Session.SessionID);
        //TempPath = Path.Combine(sessionID, refno);
        string folderName = refno + "_" + DateTime.Now.ToString("MMddyyyyHHmmssfff");
        TempPath = Path.Combine(sessionID, folderName);
        if (!Directory.Exists(TempPath))
        {
            Directory.CreateDirectory(TempPath);
        }
        try
        {
            objClaimsBAL = new ClaimsBAL();

            string[] fPath = new string[20];
            FileInfo filetotal, tempfile;
            string fext = "";
            bool flagcreate = false;
            bool isopen = true;
            string fixedpath = fBAL.getUploadPath("CLAIMS"); //added by Karthick on 15-12-2014 - file upload download
            refno = ViewState["DP_refno"] != null ? ViewState["DP_refno"].ToString() : string.Empty;

            string pdfFilePath = fixedpath + refno + "_" + LblHospital.Text.Trim() + ".pdf";
            string zipFilePath = fixedpath + refno + "_" + LblHospital.Text.Trim() + ".zip";
            // Modified by Karthi download / upload on  23-04-2014
            pdfFilePath = objUnZipFile.ReplaceSpecialCharacters(pdfFilePath);
            zipFilePath = objUnZipFile.ReplaceSpecialCharacters(zipFilePath);

            ////string[] Sp_char = new string[] { "&", " ", "'", "*", "," };
            ////for (int i = 0; i < Sp_char.Length; i++)
            ////{
            ////    if (pdfFilePath.Contains(Sp_char[i]))
            ////    {
            ////        pdfFilePath = pdfFilePath.Replace(Sp_char[i], "_");
            ////    }
            ////    if (zipFilePath.Contains(Sp_char[i]))
            ////    {
            ////        zipFilePath = zipFilePath.Replace(Sp_char[i], "_");
            ////    }
            ////}
            dt = new DataTable();
            dt = objClaimsBAL.GetAllClaimsBrowserFile(refno);

            for (int i = 0; i < 20; i++)
            {
                if (dt.Rows[0].ItemArray.GetValue(i) != DBNull.Value)
                {
                    if (Convert.ToString(dt.Rows[0].ItemArray.GetValue(i)).Length > 4)
                    {
                        //fPath[i] = fixedpath + Convert.ToString(dt.Rows[0].ItemArray.GetValue(i));

                        //Added by Nithya on 07/03/2014
                        // Modified by Karthi download / upload on  23-04-2014    

                        string outFile = fBAL.downloadConsolidatedFiles("CLAIMS", Convert.ToString(dt.Rows[0].ItemArray.GetValue(i)), TempPath);  //added by Karthick on 15-12-2014 - file upload download
                        fPath[i] = !(string.IsNullOrEmpty(outFile)) ? outFile.ToString() : null;
                        //END 
                        if (outFile.ToString().Equals("FileServerDown"))
                        {
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('The server is busy. Please download the file after sometime.');", true);
                            return;
                        }
                        //Commented by Nithya on 07/03/2014
                        /*
                        //If file doesn't exists... Check filename contains '&' then replace with '_'
                        if (!File.Exists(fPath[i]))
                        {
                            if (fPath[i].Contains("&"))
                            {
                                fPath[i] = fPath[i].Replace("&", "_");
                            }
                            if (fPath[i].Contains(" "))
                            {
                                fPath[i] = fPath[i].Replace(" ", "_");
                            }
                            if (fPath[i].Contains("'"))
                            {
                                fPath[i] = fPath[i].Replace("'", "_");
                            }
							//Added and commented By Raj Sharma on 30-dec-2013 : File download extension check
                            if (!File.Exists(fPath[i]))
                            {
                                string filepathtemp = string.Empty;
                                System.IO.FileInfo zipfile = new System.IO.FileInfo((fixedpath + Convert.ToString(dt.Rows[0].ItemArray.GetValue(i))));
                                UnZipFile objUnZipFile = new UnZipFile();
                                objUnZipFile.getZippedFile(zipfile, out filepathtemp);
                                fPath[i] = filepathtemp;
                            }
                            //End
                        }*/
                    }
                }
            }

            //Check for the newly uploaded files
            filetotal = new FileInfo(zipFilePath);
            if (filetotal.Exists)
            {
                for (int i = 0; i < 20; i++)
                {
                    if (fPath[i] != null)
                    {
                        if (!(fPath[i].ToString().Contains("http://")))
                        {
                            tempfile = new FileInfo(fPath[i]);
                            if (tempfile.Exists)
                            {
                                if (tempfile.LastWriteTime > filetotal.LastWriteTime)
                                {
                                    flagcreate = true;
                                    break;
                                }
                            }
                        }
                    }
                }
            }
            else
            {
                flagcreate = true;
            }

            if (flagcreate)
            {
                try
                {
                    Document newDocument = new Document();
                    PdfWriter pdfWriter = PdfWriter.GetInstance(newDocument, new FileStream(pdfFilePath, FileMode.Create));
                    newDocument.Open();
                    PdfContentByte pdfContentByte = pdfWriter.DirectContent;
                    //int currentPage = 1;
                    bool pdfNewPageFlag = true;
                    int pdfPageCount = 0;
                    PdfOutline root = pdfContentByte.RootOutline;

                    float ratio;
                    float w0;
                    float h0;
                    float w1;
                    float h1;

                    string fname;
                    bool flag = true;
                    bool fileexists = false;
                    int count = 0;

                    string disFile = string.Empty;
                    if (ViewState["DISCHARGE_FILE"] != null && ViewState["DISCHARGE_FILE"].ToString().Length > 0)
                    {
                        string outFile = fBAL.downloadConsolidatedFiles("CLAIMS", ViewState["DISCHARGE_FILE"].ToString(), TempPath);
                        disFile = !(string.IsNullOrEmpty(outFile)) ? outFile.ToString() : null;
                        if (outFile.ToString().Equals("FileServerDown"))
                        {
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('The server is busy. Please download the file after sometime.');", true);
                            return;
                        }
                    }

                    if (disFile.Length > 0)
                    {
                        w0 = newDocument.PageSize.Width - 50;
                        h0 = newDocument.PageSize.Height - 10;

                        PdfOutline oline_discharge = new PdfOutline(root, PdfAction.GotoLocalPage(1, new PdfDestination(PdfDestination.XYZ, -1, 10000, 0), pdfWriter), "Discharge Summary", true);
                        if (File.Exists(disFile))
                        {
                            filetotal = new FileInfo(disFile);
                            fname = (filetotal.FullName.Remove(0, fixedpath.Length + refno.Length));
                            fext = filetotal.Extension.ToLower();
                            if (fext == ".pdf")
                            {
                                PdfReader inputdoc = new PdfReader(disFile);
                                count = inputdoc.NumberOfPages;
                                for (int page = 1; page <= count; page++)
                                {
                                    newDocument.NewPage();
                                    newDocument.SetPageSize(new iTextSharp.text.Rectangle(PageSize.A3));
                                    pdfPageCount++;
                                    if (pdfNewPageFlag == true)
                                    {
                                        PdfOutline oline_discharge1 = new PdfOutline(oline_discharge, PdfAction.GotoLocalPage(pdfPageCount, new PdfDestination(PdfDestination.XYZ, -1, 10000, 0), pdfWriter), fname);
                                        pdfNewPageFlag = false;
                                    }

                                    PdfImportedPage importedPage = pdfWriter.GetImportedPage(inputdoc, page);
                                    pdfContentByte.AddTemplate(importedPage, 0, 0);
                                }
                                flag = true;
                                inputdoc.Close();
                            }
                            else if (fext == ".jpg" || fext == ".jpeg" || fext == ".gif" || fext == ".png" || fext == ".tif" || fext == ".tiff" || fext == ".bmp")
                            {
                                newDocument.NewPage();
                                pdfPageCount++;
                                iTextSharp.text.Image gif = iTextSharp.text.Image.GetInstance(disFile);
                                h1 = gif.Height;
                                w1 = gif.Width;
                                ratio = h1 / w1;

                                if (w1 > w0)
                                {
                                    w1 = w0;
                                    h1 = ratio * w0;
                                }
                                if (h1 > h0)
                                {
                                    h1 = h0;
                                    w1 = 1 / ratio * h0;
                                }

                                gif.ScaleToFit(w1, h1);
                                newDocument.Add(gif);
                                PdfOutline oline_discharge1 = new PdfOutline(oline_discharge, PdfAction.GotoLocalPage(pdfPageCount, new PdfDestination(PdfDestination.XYZ, -1, 10000, 0), pdfWriter), fname);
                                pdfNewPageFlag = false;
                            }
                        }
                        pdfNewPageFlag = true;
                    }


                    //////////////////////////////
                    for (int i = 0; i < 5; i++)
                    {
                        if (fPath[i] != null)
                        {
                            //if (File.Exists(fPath[i]))
                            //{
                            fileexists = true;
                            break;
                            //}
                        }
                    }

                    if (fileexists)
                    {
                        w0 = newDocument.PageSize.Width - 50;
                        h0 = newDocument.PageSize.Height - 10;

                        PdfOutline oline1 = new PdfOutline(root, PdfAction.GotoLocalPage(1, new PdfDestination(PdfDestination.XYZ, -1, 10000, 0), pdfWriter), "Discharge Summary and Reports", true);

                        for (int i = 0; i < 5; i++)
                        {
                            if (fPath[i] != null)
                            {
                                //if (File.Exists(fPath[i]))
                                //{
                                string filetotalext = fPath[i];
                                int len = filetotalext.LastIndexOf("\\") + refno.Length + 1;
                                fname = (filetotalext.Remove(0, len));
                                int pos = filetotalext.LastIndexOf(".");
                                fext = filetotalext.Substring(pos, filetotalext.Length - pos);
                                fext = fext.ToLower();
                                if (fext == ".pdf")
                                {
                                    PdfReader inputdoc = new PdfReader(fPath[i]);
                                    count = inputdoc.NumberOfPages;
                                    for (int page = 1; page <= count; page++)
                                    {
                                        newDocument.NewPage();
                                        newDocument.SetPageSize(new iTextSharp.text.Rectangle(PageSize.A3));
                                        pdfPageCount++;
                                        if (pdfNewPageFlag == true)
                                        {
                                            PdfOutline oline11 = new PdfOutline(oline1, PdfAction.GotoLocalPage(pdfPageCount, new PdfDestination(PdfDestination.XYZ, -1, 10000, 0), pdfWriter), fname);
                                            pdfNewPageFlag = false;
                                        }

                                        PdfImportedPage importedPage = pdfWriter.GetImportedPage(inputdoc, page);
                                        pdfContentByte.AddTemplate(importedPage, 0, 0);
                                    }
                                    flag = true;
                                    inputdoc.Close();
                                }
                                else if (fext == ".jpg" || fext == ".jpeg" || fext == ".gif" || fext == ".png" || fext == ".tif" || fext == ".tiff" || fext == ".bmp")
                                {
                                    newDocument.NewPage();
                                    pdfPageCount++;
                                    iTextSharp.text.Image gif = iTextSharp.text.Image.GetInstance(fPath[i]);
                                    h1 = gif.Height;
                                    w1 = gif.Width;
                                    ratio = h1 / w1;

                                    if (w1 > w0)
                                    {
                                        w1 = w0;
                                        h1 = ratio * w0;
                                    }
                                    if (h1 > h0)
                                    {
                                        h1 = h0;
                                        w1 = 1 / ratio * h0;
                                    }

                                    gif.ScaleToFit(w1, h1);
                                    newDocument.Add(gif);
                                    PdfOutline oline11 = new PdfOutline(oline1, PdfAction.GotoLocalPage(pdfPageCount, new PdfDestination(PdfDestination.XYZ, -1, 10000, 0), pdfWriter), fname);
                                    pdfNewPageFlag = false;
                                }
                                //}
                                pdfNewPageFlag = true;
                            }
                        }
                    }

                    fileexists = false;
                    for (int i = 5; i < 10; i++)
                    {
                        if (fPath[i] != null)
                        {
                            //if (File.Exists(fPath[i]))
                            //{
                            fileexists = true;
                            break;
                            //}
                        }
                    }

                    if (fileexists)
                    {

                        w0 = newDocument.PageSize.Width - 50;
                        h0 = newDocument.PageSize.Height - 10;
                        PdfOutline oline2 = new PdfOutline(root, PdfAction.GotoLocalPage(pdfPageCount + 1, new PdfDestination(PdfDestination.XYZ, -1, 10000, 0), pdfWriter), "Investigation Reports", true);

                        for (int i = 5; i < 10; i++)
                        {
                            if (fPath[i] != null)
                            {
                                //if (File.Exists(fPath[i]))
                                //{
                                string filetotalext = fPath[i];
                                //fname = (filetotalext.Remove(0, fixedpath.Length + refno.Length));

                                int len = filetotalext.LastIndexOf("\\") + refno.Length + 1;
                                fname = (filetotalext.Remove(0, len));

                                int pos = filetotalext.LastIndexOf(".");
                                fext = filetotalext.Substring(pos, filetotalext.Length - pos);
                                fext = fext.ToLower();
                                if (fext == ".pdf")
                                {
                                    PdfReader inputdoc = new PdfReader(fPath[i]);
                                    count = inputdoc.NumberOfPages;
                                    for (int page = 1; page <= count; page++)
                                    {
                                        newDocument.NewPage();
                                        newDocument.SetPageSize(new iTextSharp.text.Rectangle(PageSize.A3));
                                        pdfPageCount++;
                                        if (pdfNewPageFlag == true)
                                        {
                                            PdfOutline oline121 = new PdfOutline(oline2, PdfAction.GotoLocalPage(pdfPageCount, new PdfDestination(PdfDestination.XYZ, -1, 10000, 0), pdfWriter), fname);
                                            pdfNewPageFlag = false;

                                        }

                                        PdfImportedPage importedPage = pdfWriter.GetImportedPage(inputdoc, page);
                                        pdfContentByte.AddTemplate(importedPage, 0, 0);

                                    }
                                    flag = true;
                                    inputdoc.Close();
                                }
                                else if (fext == ".jpg" || fext == ".jpeg" || fext == ".gif" || fext == ".png" || fext == ".tif" || fext == ".tiff" || fext == ".bmp")
                                {
                                    newDocument.NewPage();
                                    pdfPageCount++;
                                    iTextSharp.text.Image gif = iTextSharp.text.Image.GetInstance(fPath[i]);
                                    h1 = gif.Height;
                                    w1 = gif.Width;
                                    ratio = h1 / w1;

                                    if (w1 > w0)
                                    {
                                        w1 = w0;
                                        h1 = ratio * w0;
                                    }
                                    if (h1 > h0)
                                    {
                                        h1 = h0;
                                        w1 = 1 / ratio * h0;
                                    }

                                    gif.ScaleToFit(w1, h1);
                                    newDocument.Add(gif);
                                    PdfOutline oline121 = new PdfOutline(oline2, PdfAction.GotoLocalPage(pdfPageCount, new PdfDestination(PdfDestination.XYZ, -1, 10000, 0), pdfWriter), fname);
                                    pdfNewPageFlag = false;
                                }
                                //}
                                pdfNewPageFlag = true;
                            }
                        }
                    }

                    fileexists = false;
                    for (int i = 10; i < 15; i++)
                    {
                        if (fPath[i] != null)
                        {
                            //if (File.Exists(fPath[i]))
                            //{
                            fileexists = true;
                            break;
                            //}
                        }
                    }

                    if (fileexists)
                    {
                        w0 = newDocument.PageSize.Width - 50;
                        h0 = newDocument.PageSize.Height - 10;
                        PdfOutline oline3 = new PdfOutline(root, PdfAction.GotoLocalPage(pdfPageCount + 1, new PdfDestination(PdfDestination.XYZ, -1, 10000, 0), pdfWriter), "Billing Information", true);

                        for (int i = 10; i < 15; i++)
                        {
                            if (fPath[i] != null)
                            {
                                //if (File.Exists(fPath[i]))
                                //{
                                string filetotalext = fPath[i];
                                //fname = (filetotalext.Remove(0, fixedpath.Length + refno.Length));
                                int len = filetotalext.LastIndexOf("\\") + refno.Length + 1;
                                fname = (filetotalext.Remove(0, len));
                                int pos = filetotalext.LastIndexOf(".");
                                fext = filetotalext.Substring(pos, filetotalext.Length - pos);
                                fext = fext.ToLower();
                                if (fext == ".pdf")
                                {
                                    PdfReader inputdoc = new PdfReader(fPath[i]);
                                    count = inputdoc.NumberOfPages;
                                    for (int page = 1; page <= count; page++)
                                    {
                                        newDocument.NewPage();
                                        newDocument.SetPageSize(new iTextSharp.text.Rectangle(PageSize.A3));
                                        pdfPageCount++;
                                        if (pdfNewPageFlag == true)
                                        {
                                            PdfOutline oline131 = new PdfOutline(oline3, PdfAction.GotoLocalPage(pdfPageCount, new PdfDestination(PdfDestination.XYZ, -1, 10000, 0), pdfWriter), fname);
                                            pdfNewPageFlag = false;

                                        }

                                        PdfImportedPage importedPage = pdfWriter.GetImportedPage(inputdoc, page);
                                        pdfContentByte.AddTemplate(importedPage, 0, 0);

                                    }
                                    flag = true;
                                    inputdoc.Close();
                                }
                                else if (fext == ".jpg" || fext == ".jpeg" || fext == ".gif" || fext == ".png" || fext == ".tif" || fext == ".tiff" || fext == ".bmp")
                                {
                                    newDocument.NewPage();
                                    pdfPageCount++;
                                    iTextSharp.text.Image gif = iTextSharp.text.Image.GetInstance(fPath[i]);
                                    h1 = gif.Height;
                                    w1 = gif.Width;
                                    ratio = h1 / w1;

                                    if (w1 > w0)
                                    {
                                        w1 = w0;
                                        h1 = ratio * w0;
                                    }
                                    if (h1 > h0)
                                    {
                                        h1 = h0;
                                        w1 = 1 / ratio * h0;
                                    }

                                    gif.ScaleToFit(w1, h1);
                                    newDocument.Add(gif);
                                    PdfOutline oline131 = new PdfOutline(oline3, PdfAction.GotoLocalPage(pdfPageCount, new PdfDestination(PdfDestination.XYZ, -1, 10000, 0), pdfWriter), fname);
                                    pdfNewPageFlag = false;
                                }
                                //}
                                pdfNewPageFlag = true;
                            }
                        }
                    }

                    fileexists = false;
                    for (int i = 15; i < 20; i++)
                    {
                        if (fPath[i] != null)
                        {
                            //if (File.Exists(fPath[i]))
                            //{
                            fileexists = true;
                            break;
                            //}
                        }
                    }

                    if (fileexists)
                    {
                        w0 = newDocument.PageSize.Width - 50;
                        h0 = newDocument.PageSize.Height - 10;
                        PdfOutline oline4 = new PdfOutline(root, PdfAction.GotoLocalPage(pdfPageCount + 1, new PdfDestination(PdfDestination.XYZ, -1, 10000, 0), pdfWriter), "More Information Files", true);

                        for (int i = 15; i < 20; i++)
                        {
                            if (fPath[i] != null)
                            {
                                //if (File.Exists(fPath[i]))
                                //{
                                string filetotalext = fPath[i];
                                //fname = (filetotalext.Remove(0, fixedpath.Length + refno.Length));
                                int len = filetotalext.LastIndexOf("\\") + refno.Length + 1;
                                fname = (filetotalext.Remove(0, len));
                                int pos = filetotalext.LastIndexOf(".");
                                fext = filetotalext.Substring(pos, filetotalext.Length - pos);
                                fext = fext.ToLower();
                                if (fext == ".pdf")
                                {
                                    PdfReader inputdoc = new PdfReader(fPath[i]);
                                    count = inputdoc.NumberOfPages;
                                    for (int page = 1; page <= count; page++)
                                    {
                                        newDocument.NewPage();
                                        newDocument.SetPageSize(new iTextSharp.text.Rectangle(PageSize.A3));
                                        pdfPageCount++;
                                        if (pdfNewPageFlag == true)
                                        {
                                            PdfOutline oline141 = new PdfOutline(oline4, PdfAction.GotoLocalPage(pdfPageCount, new PdfDestination(PdfDestination.XYZ, -1, 10000, 0), pdfWriter), fname);
                                            pdfNewPageFlag = false;

                                        }

                                        PdfImportedPage importedPage = pdfWriter.GetImportedPage(inputdoc, page);
                                        pdfContentByte.AddTemplate(importedPage, 0, 0);

                                    }
                                    flag = true;
                                    inputdoc.Close();
                                }
                                else if (fext == ".jpg" || fext == ".jpeg" || fext == ".gif" || fext == ".png" || fext == ".tif" || fext == ".tiff" || fext == ".bmp")
                                {
                                    newDocument.NewPage();
                                    pdfPageCount++;
                                    iTextSharp.text.Image gif = iTextSharp.text.Image.GetInstance(fPath[i]);
                                    h1 = gif.Height;
                                    w1 = gif.Width;
                                    ratio = h1 / w1;

                                    if (w1 > w0)
                                    {
                                        w1 = w0;
                                        h1 = ratio * w0;
                                    }
                                    if (h1 > h0)
                                    {
                                        h1 = h0;
                                        w1 = 1 / ratio * h0;
                                    }

                                    gif.ScaleToFit(w1, h1);
                                    newDocument.Add(gif);
                                    PdfOutline oline141 = new PdfOutline(oline4, PdfAction.GotoLocalPage(pdfPageCount, new PdfDestination(PdfDestination.XYZ, -1, 10000, 0), pdfWriter), fname);
                                    pdfNewPageFlag = false;
                                }
                                //}
                                pdfNewPageFlag = true;
                            }
                        }
                    }

                    newDocument.Close();

                    if (File.Exists(pdfFilePath))
                    {
                        //Zipping consolidated pdf file
                        ZipOutputStream zipOut = new ZipOutputStream(File.Create(zipFilePath));
                        ZipEntry entry;
                        FileStream sReader;
                        byte[] buff;

                        filetotal = new FileInfo(pdfFilePath);

                        entry = new ZipEntry(filetotal.Name);
                        sReader = File.OpenRead(pdfFilePath);
                        buff = new byte[Convert.ToInt32(sReader.Length)];
                        sReader.Read(buff, 0, (int)sReader.Length);
                        entry.DateTime = filetotal.LastWriteTime;
                        entry.Size = sReader.Length;
                        sReader.Close();
                        zipOut.PutNextEntry(entry);
                        zipOut.Write(buff, 0, buff.Length);

                        zipOut.Finish();
                        zipOut.Close();
                        //Remove consolidated pdf file
                        filetotal.Delete();
                    }
                }
                catch (ThreadAbortException ex)
                {
                }
                catch (Exception ex)
                {
                    isopen = false;
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Consolidated PDF file cannot be generated... Please download individual files .');", true);
                    //Added by Karthick Hiding error log from user on 16/03/2016
                    LblMsg.Text = Err_Text;
                    appErr.Err_Log_Write("LbDownloadAll_OnClick ->  " + refno + "-" + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
                }
            }

            if (isopen)
            {
                //Transmit consolidated zip file
                filetotal = new FileInfo(zipFilePath);
                if (filetotal.Exists)
                {
                    Response.Clear();
                    Response.AddHeader("Content-Disposition", "attachment; filename=" + filetotal.Name);
                    Response.AddHeader("Content-Length", filetotal.Length.ToString());
                    Response.ContentType = "application/octet-stream";
                    //  Response.ContentType = "application/pdf";
                    Response.TransmitFile(filetotal.FullName);
                    Response.End();
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Uploaded file(s) doesn\\'t exist .');", true);
                }
            }
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            LblMsg.Text = Err_Text;
            appErr.Err_Log_Write("LbDownloadAll_OnClick ->  " + refno + "-" + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            LblMsg.Text = Err_Text;
            appErr.Err_Log_Write("LbDownloadAll_OnClick ->  " + refno + "-" + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
        finally
        {
            if (dt != null) dt.Dispose();

            if (Directory.Exists(TempPath))
            {
                Directory.Delete(TempPath, true);
            }
        }
    }

    protected void GridViewShowUploadedFiles5_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            if (GridViewShowUploadedFiles5.SelectedRow != null)
            {
                string filename = GridViewShowUploadedFiles5.SelectedRow.Cells[0].Text;
                Download_Click(filename);
            }
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            LblMsg.Text = Err_Text;
            appErr.Err_Log_Write("GridViewShowUploadedFiles5_SelectedIndexChanged ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            LblMsg.Text = Err_Text;
            appErr.Err_Log_Write("GridViewShowUploadedFiles5_SelectedIndexChanged ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    protected void GridViewShowUploadedFiles_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            string filename = GridViewShowUploadedFiles1.SelectedRow.Cells[0].Text;
            Download_Click(filename);
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            LblMsg.Text = Err_Text;
            appErr.Err_Log_Write("GridViewShowUploadedFiles_SelectedIndexChanged ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            LblMsg.Text = Err_Text;
            appErr.Err_Log_Write("GridViewShowUploadedFiles_SelectedIndexChanged ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    protected void GridViewShowUploadedFiles2_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            string filename = GridViewShowUploadedFiles2.SelectedRow.Cells[0].Text;
            Download_Click(filename);
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            LblMsg.Text = Err_Text;
            appErr.Err_Log_Write("GridViewShowUploadedFiles2_SelectedIndexChanged ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            LblMsg.Text = Err_Text;
            appErr.Err_Log_Write("GridViewShowUploadedFiles2_SelectedIndexChanged ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }

    }

    protected void GridViewShowUploadedFiles3_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            string filename = GridViewShowUploadedFiles3.SelectedRow.Cells[0].Text;
            Download_Click(filename);
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            LblMsg.Text = Err_Text;
            appErr.Err_Log_Write("GridViewShowUploadedFiles3_SelectedIndexChanged ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            LblMsg.Text = Err_Text;
            appErr.Err_Log_Write("GridViewShowUploadedFiles3_SelectedIndexChanged ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    protected void GridViewShowUploadedFiles4_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            string filename = GridViewShowUploadedFiles4.SelectedRow.Cells[0].Text;
            Download_Click(filename);
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            LblMsg.Text = Err_Text;
            appErr.Err_Log_Write("GridViewShowUploadedFiles4_SelectedIndexChanged ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            LblMsg.Text = Err_Text;
            appErr.Err_Log_Write("GridViewShowUploadedFiles4_SelectedIndexChanged ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    protected void GridUploadVedio_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            string filename = GridUploadVedio.SelectedRow.Cells[0].Text;
            Downloadvedios_Click(filename);
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            LblMsg.Text = Err_Text;
            appErr.Err_Log_Write("GridUploadVedio_SelectedIndexChanged ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            LblMsg.Text = Err_Text;
            appErr.Err_Log_Write("GridUploadVedio_SelectedIndexChanged ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }


    protected bool ValidateFieldDoc()
    {
        objHelperBAL = new HelperBAL();
        string specialCharError = objHelperBAL.SpecialCharacterErrorMsg();

        string remarks = TxtFieldRemarks.Text.Trim();
        string userdata = DdlFieldDoc.SelectedValue.ToString();

        if (DdlFieldDoc.SelectedIndex == 0)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Select Assigned Doctor.');onUpdated();", true);
            return false;
        }
        if (remarks.Length < 3)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Enter Remarks.');onUpdated();", true);
            return false;
        }
        if (remarks.Length > 0)
        {
            if (!objHelperBAL.checkSpecialChar(remarks))
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('" + specialCharError + " in Remarks.');", true);
                return false;
            }
        }

        return true;
    }

    protected void BtnSubmitVisit_Click(object sender, EventArgs e)
    {
        try
        {
            objSMSEmailFooterMsgBAL = new SMSEmailFooterMsgBAL();
            objHelperBAL = new HelperBAL();
            refno = ViewState["DP_refno"] != null ? ViewState["DP_refno"].ToString() : string.Empty;
            string remarks = TxtFieldRemarks.Text.Trim();
            string userdata = DdlFieldDoc.SelectedValue.ToString();

            string DocId = "";
            string mobile = "";
            string email = "";
            string[] DocData = userdata.Split('|');
            if (DocData.Length == 3)
            {
                DocId = DocData[0].Trim();
                mobile = DocData[1].Trim();
                email = DocData[2].Trim();
            }

            if (ValidateFieldDoc())
            {
                bool emailsend = false;
                try
                {
                    objClaimsBAL.ClaimsAssignedDoctor(DocId, DdlFieldDoc.SelectedItem.Text, remarks, Convert.ToString(Session["userid"]), refno, Convert.ToString(ViewState["hid"]));

                    emailsend = true;
                    ModalPopupExtender2.Hide();
                }
                finally
                {
                    if (emailsend)
                    {
                        if (mobile.Length > 9)
                        {
                            string smsmessage = "Field Doctor Visit Required for the Claim with REF ID: " + refno +
                                "\nPATIENT NAME: " + TextBox1.Text +
                            "\nHOSPITAL: " + LblHospital.Text +
                            "\nPAYER: " + Convert.ToString(Session["entityname"]) +
                            "\nPOWERED BY www.remedinet.com";
                            string smssender = " ePreAuth";
                            objSMSEmailFooterMsgBAL.SMSGen(mobile, smsmessage, smssender);
                        }
                        if (email.Length > 3)
                        {
                            string cc = "";
                            string subject = "Field doctor visit Required for the Claim with REF ID: " + refno;
                            string message = "Dear " + DdlFieldDoc.SelectedItem.Text + ",\n\t Field doctor visit Required for the Claim with REF ID :" + refno +
                             "\n\tPATIENT NAME: " + TextBox1.Text +
                             "\n\tHOSPITAL: " + LblHospital.Text +
                             "\n\tPAYER: " + Convert.ToString(Session["entityname"]) +
                             "\n\tREMARKS: " + TxtFieldRemarks.Text.Trim() +
                             "\n\n\n-------------------------------------------------------------------------------------------------------------------------------------------------------------------\n" +
                             "POWERED BY  www.remedinet.com .\n\n\n" +
                             "DISCLAIMER: The information in this message is confidential and may be legally privileged. It is intended solely for the addressee. Access to this message by anyone else is unauthorized. If you are not the intended recipient, any disclosure, copying, or distribution of the message, or any action or omission taken by you in reliance on it, is prohibited and may be unlawful. Please immediately contact the sender if you have received this message in error. The organization is not responsible for any damage caused by a virus or alteration of the e-mail by a third  party or otherwise .The contents of this message may not necessarily represent the views or policies of Remedinet Technologies Private Limited. Thank you: Remedinet Technologies Private Limited.";

                            objHelperBAL.EmailGenerator(email, cc, subject, message);
                        }
                    }
                    if (emailsend)
                    {
                        Session["msg"] = "Request for Field Visit report for the Claim with refno:" + refno + " has been Assigned to " + DdlFieldDoc.SelectedItem.Text;
                        Response.Redirect("~/PPN/TPA/UI/TPAClaimInbox.aspx");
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
            LblMsg.Text = Err_Text;
            appErr.Err_Log_Write("BtnSubmitVisit_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            LblMsg.Text = Err_Text;
            appErr.Err_Log_Write("BtnSubmitVisit_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    protected void LBFieldReport_Click(object sender, EventArgs e)
    {
        try
        {
            string filename = Convert.ToString(ViewState["FIELD_REPORT"]);
            Download_Click(filename);
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            LblMsg.Text = Err_Text;
            appErr.Err_Log_Write("LBFieldReport_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            LblMsg.Text = Err_Text;
            appErr.Err_Log_Write("LBFieldReport_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    protected void BtnUnlock_Click(object sender, EventArgs e)
    {
        try
        {
            string userrole = Convert.ToString(Session["userRole"]);
            refno = ViewState["DP_refno"] != null ? ViewState["DP_refno"].ToString() : string.Empty;
            string cachkey = "CLAIM" + refno + userrole;
            Cache.Remove(cachkey);
            Session["msg"] = "Claim for Ref No: " + refno + " has been Unlocked.";
            Response.Redirect("~/PPN/TPA/UI/TPAClaimInbox.aspx");
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            LblMsg.Text = Err_Text;
            appErr.Err_Log_Write("BtnUnlock_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            LblMsg.Text = Err_Text;
            appErr.Err_Log_Write("BtnUnlock_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    protected void BtnSubmit_click(object sender, EventArgs e)
    {
        try
        {
            refno = ViewState["DP_refno"] != null ? ViewState["DP_refno"].ToString() : string.Empty;
            Response.Redirect(QueryStringModule.Encrypt("~/CGHS/ClaimReRequest.aspx?refno=" + refno));
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            LblMsg.Text = Err_Text;
            appErr.Err_Log_Write("BtnSubmit_click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            LblMsg.Text = Err_Text;
            appErr.Err_Log_Write("BtnSubmit_click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    protected void BtnSaveYes_Click(object sender, EventArgs e)
    {
        try
        {
            saveClaimsByClaimsHead();
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            LblMsg.Text = Err_Text;
            appErr.Err_Log_Write("BtnSaveYes_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            LblMsg.Text = Err_Text;
            appErr.Err_Log_Write("BtnSaveYes_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    protected void BtnSaveNo_Click(object sender, EventArgs e)
    {
        try
        {
            Response.Redirect("~/PPN/TPA/UI/TPAClaimInbox.aspx");
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            LblMsg.Text = Err_Text;
            appErr.Err_Log_Write("BtnSaveNo_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            LblMsg.Text = Err_Text;
            appErr.Err_Log_Write("BtnSaveNo_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }


    protected void BtnPayerSubmit_Click(object sender, EventArgs e)
    {



        bool isEnrolment = false;
        if (hidEnrolmentType.Value.ToString() == "0" || hidEnrolmentType.Value.ToString() == "6")
        {
            isEnrolment = true;
            ModalPopupSave.Show();
        }

        if (isEnrolment == false)
            saveClaimsByClaimsHead();
    }


    protected void saveClaimsByClaimsHead()
    {
        string pmjayDateFormat = "yyyy-MM-dd HH:mm:ss";
        string trnDate = DateTime.Now.ToString(pmjayDateFormat);
        ClaimHistoryTableBO objClaimHistoryTableBO = null;
        ExtendedClaimsBO objExtendedClaimsBO = null;
        TPADetailsBO objTPADetailsBO = null;
        NewEntityBAL entityBAL = new NewEntityBAL();
        try
        {
            if (validate())  // Karthick changed on flagging 15-04-2014
            {
                EnablePayerValidatorRoleBAL = new EnablePayerValidatorRoleBAL();
                objClaimsBAL = new ClaimsBAL();
                objExtendedClaimsBO = new ExtendedClaimsBO();
                objTPADetailsBO = new TPADetailsBO();

                bool ispackageAllowProcess = true;
                string cachekeyPCAC = "PCAC_MasterData";
                string strMasterTypeData = "";
                string entitycode = Convert.ToString(Session["entitycode"]);
                DataTable dtMasterType;
                double dblBalAmount = 0;
                double dblAppAmount = 0;
                dblAppAmount = Double.TryParse(TxtAmount.Text.Trim(), out dblAppAmount) ? Convert.ToDouble(TxtAmount.Text.Trim()) : 0;
                if (Cache[cachekeyPCAC] == null)
                {
                    objMasterTypeBAL = new MasterTypeBAL();
                    dtMasterType = objMasterTypeBAL.GetMasterTypeData("PCAC", entitycode);
                    strMasterTypeData = Convert.ToString(dtMasterType.Rows[0]["MASTER_DATA"]);
                    Cache.Insert(cachekeyPCAC, strMasterTypeData, null, DateTime.Now.AddDays(1), TimeSpan.Zero);
                }
                strMasterTypeData = (string)Cache[cachekeyPCAC];
                if (strMasterTypeData.Trim().ToLower().Equals("no"))
                {
                    if (Double.TryParse(lblPkgBuffer.Text.ToString(), out dblBalAmount))
                    {
                        if ((dblBalAmount + dblAppAmount) <= 0)
                        {
                            ispackageAllowProcess = false;
                        }
                        //else if (Double.TryParse(txtappamount.Text.ToString(), out dblAppAmount))
                        //{
                        //    if (dblBalAmount < dblAppAmount)
                        //    {
                        //        ispackageAllowProcess = false;
                        //    }
                        //}
                    }
                }
                string userrole = Convert.ToString(Session["userRole"]);


                if (DdlStatus.SelectedIndex > 0)
                {
                    string pisEnable_flag = "N";
                    bool execute = true;
                    string status = DdlStatus.SelectedItem.Text;
                    decimal appAmt = 0;
                    string appamtinwords = "";

                    decimal result2 = 0;




                    if ((status.Equals("APPROVED")) || (status.Equals("ENHANCED")))
                    {
                        if (TxtAmount.Text.Trim().Length < 1)
                        {
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Enter Approved Amount.');", true);
                            execute = false;
                        }
                        else
                        {

                            long result1 = 0;
                            decimal result = 0;
                            decimal preauthamt = 0; //Added by Nithya on 10/8/2015 - highend approved amount validation
                            long balamt = 0;//Added by Nithya on 21/09/2015 - Remaining Amount Validation

                            decimal ADDITIONAL_CLAIMPERCENTAGE_CH = 0;
                            if (Decimal.TryParse(lblAdditionalPercentage.Text.Trim(), out ADDITIONAL_CLAIMPERCENTAGE_CH))
                            {
                            }

                            if (Int64.TryParse(TxtAmount.Text.Trim(), out result1))
                            {
                                appAmt = result1;
                                appamtinwords = HidTxtAmtWords.Value.Trim();
                                if (appAmt <= 0)
                                {
                                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Approved Amount should be greater than 0.');", true);
                                    execute = false;
                                }
                                else if (Decimal.TryParse(TextBox163.Text.Trim(), out result))
                                {
                                    decimal billamt_new = 0;
                                    if (ADDITIONAL_CLAIMPERCENTAGE_CH > 0)
                                    {
                                        billamt_new = result + Math.Floor(result * (ADDITIONAL_CLAIMPERCENTAGE_CH / 100));
                                    }
                                    else
                                    {
                                        billamt_new = result;
                                    }

                                    if (appAmt > billamt_new)
                                    {
                                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Approved Amount cannot Exceed the Requested Amount.');", true);
                                        execute = false;
                                    }
                                }
                                if (long.TryParse(lblPkgBuffer.Text.Trim(), out balamt)) //Added by Nithya on 21/09/2015 - Remaining Amount Validation
                                {
                                    if (appAmt > balamt)
                                    {
                                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Approved Amount cannot Exceed the Remaining Amount.');", true);
                                        execute = false;
                                    }
                                }
                                if (Decimal.TryParse(lblpreauthamt.Text.Trim(), out preauthamt)) //Added by Nithya on 10/8/2015 - highend approved amount validation
                                {
                                    decimal preauthamt_new = 0;
                                    if (ADDITIONAL_CLAIMPERCENTAGE_CH > 0)
                                    {
                                        preauthamt_new = preauthamt + Math.Floor(preauthamt * (ADDITIONAL_CLAIMPERCENTAGE_CH / 100));
                                    }
                                    else
                                    {
                                        preauthamt_new = preauthamt;
                                    }

                                    //Added by Nithya on 3/6/2021 - covid package yes
                                    bool isStay = false;
                                    HtmlInputHidden[] hidStay = new HtmlInputHidden[] { hidPackage_NoofStay, hidPackage1_NoofStay, hidPackage2_NoofStay, hidPackage3_NoofStay, hidPackage4_NoofStay };
                                    for (int i = 0; i < hidStay.Length; i++)
                                    {
                                        if (hidStay[i].Value.ToLower().Trim().Equals("yes"))
                                        {
                                            isStay = true;
                                            break;
                                        }
                                    }

                                    if (preauthamt_new > 0 && appAmt > 0 && lnkCommteAppFile.Text.Length == 0 && appAmt > preauthamt_new && isStay == false)
                                    {
                                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Approved Amount Cannot Exceed The Preauth Amount...');", true);
                                        execute = false;
                                    }
                                }

                            }
                            else
                            {
                                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Enter Approved Amount in Numbers.');", true);
                                execute = false;
                            }
                        }
                    }
                    else if ((status.Equals("NEED MORE INFO")) || (status.Equals("DENIED")))
                    {
                        appAmt = 0;
                        appamtinwords = "Zero Only";
                    }
                    //sum assured calculation

                    string cachekey = "PISEnable_" + entitycode;
                    if (Cache[cachekey] == null)
                    {
                        EnablePayerValidatorRoleBAL.isPayerPlatformEnable(entitycode);
                    }
                    bool isPISEnable = (bool)Cache[cachekey];
                    if (isPISEnable)
                    {
                        pisEnable_flag = "Y";
                        if (appAmt > 0)
                        {
                            string remamt = TxtHidRemAmt.Value.Trim();
                            string validMember_policy = LblMember_PolicyValid.Text.Trim();
                            if (remamt.Length > 0)
                            {
                                decimal balanceamt = 0;
                                if (Decimal.TryParse(remamt, out balanceamt))
                                {
                                    if (appAmt > balanceamt)
                                    {
                                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Approved Amount cannot Exceed the Remaining Amount.');", true);
                                        execute = false;
                                    }
                                    else if ((validMember_policy.Contains("No")) || (validMember_policy.Contains("Expired")))
                                    {
                                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('You Cannot Approve This Case as Member is Invalid or Policy Expired.');", true);
                                        execute = false;
                                    }
                                }
                            }
                        }
                    }

                    if (status.Equals("NEED MORE INFO") || status.Equals("DENIED"))
                    {
                        ispackageAllowProcess = true;
                    }

                    if (ispackageAllowProcess)
                    {
                        if (execute)
                        {
                            refno = ViewState["DP_refno"] != null ? ViewState["DP_refno"].ToString() : string.Empty;
                            bool emailsend = false;
                            bool IsClaimsHeadValidated = true;
                            string claimstatus = "";
                            string msg = "";
                            if (userrole.Contains("CMO"))
                            {
                                claimstatus = status + "-CMO";
                                msg = "Claim for " + TextBox1.Text + " with refno " + refno + " has been Processed by CMO.";
                                IsClaimsHeadValidated = objClaimsBAL.IsClaimsHeadProcessed(refno);
                            }
                            else if (userrole.Contains("Head"))
                            {
                                claimstatus = status + "-CLAIMS HEAD";
                                msg = "Claim for " + TextBox1.Text + " with refno " + refno + " has been Processed by Claims Head.";
                            }
                            else
                            {
                                Response.Redirect("~/hConnect/LoginPPN.aspx");
                            }
                            string remarks = TxtRemarks.Text.Trim();
                            if (remarks.Length > 2000)
                            {
                                remarks = remarks.Substring(0, 2000);
                            }
                            objExtendedClaimsBO.REFNO = refno;
                            objExtendedClaimsBO.CMO_AMT = Convert.ToDouble(appAmt);
                            objExtendedClaimsBO.CMO_AMTWORDS = appamtinwords;
                            objTPADetailsBO.CLAIMRESPSTATUS = status;
                            objTPADetailsBO.CLAIMSTATUS = claimstatus;
                            objTPADetailsBO.CLAIMAPPROVER = Convert.ToString(Session["userid"]);
                            objTPADetailsBO.CLAIM_REMARKS = remarks;

                            TpaClaimInfoBO objTpaClaimInfoBO = new TpaClaimInfoBO();
                            objTpaClaimInfoBO.Verify_FirstPreAuthSubmit_CMO = chkFirstSubmitTime_CMO.Checked == true ? "Y" : "N";
                            objTpaClaimInfoBO.Verify_FirstPreAuthSubmit_CH = chkFirstSubmitTime_CH.Checked == true ? "Y" : "N";

                            //Added by Nithya on 12/6/2020 - Additional Percentage
                            double ACTUAL_CLAIMAPPAMOUNT_CH = 0;
                            if (double.TryParse(TxtAmount_CH.Text.Trim(), out ACTUAL_CLAIMAPPAMOUNT_CH))
                            {
                            }
                            objTpaClaimInfoBO.ACTUAL_CLAIMAPPAMOUNT_CH = ACTUAL_CLAIMAPPAMOUNT_CH;

                            double ADDITIONAL_CLAIMPERCENTAGE_CH = 0;
                            if (double.TryParse(lblAdditionalPercentage.Text.Trim(), out ADDITIONAL_CLAIMPERCENTAGE_CH))
                            {
                            }
                            objTpaClaimInfoBO.ADDITIONAL_CLAIMPERCENTAGE_CH = ADDITIONAL_CLAIMPERCENTAGE_CH;

                            double ADDITIONAL_CLAIMAMOUNT_CH = 0;
                            if (double.TryParse(lblAdditionalAmount.Text.Trim(), out ADDITIONAL_CLAIMAMOUNT_CH))
                            {
                            }
                            objTpaClaimInfoBO.ADDITIONAL_CLAIMAMOUNT_CH = ADDITIONAL_CLAIMAMOUNT_CH;

                            //Added by Raj on 7-Aug-13: Committee Approved Amount
                            //To check whether the case is high-end or not and committee remark has calculated. : start
                            double cmtApprAmt = 0;
                            string cmtApr = string.Empty;
                            string isvalidCmmtApr = "SUCCESS";
                            //Commented by Nithya on 26-12-2018
                            //if (claimstatus == "APPROVED-CLAIMS HEAD")
                            //{
                            //    objPreAuthBAL = new PreAuthBAL();
                            //    cmtApprAmt = Convert.ToDouble(txtApprvedCommiteeAmnt.Text.ToString());
                            //    cmtApr = objPreAuthBAL.getCommeteeApprvd(refno, entitycode);
                            //    if (cmtApr.Length > 0)
                            //    {
                            //        ViewState["BTN_CMTAPPR"] = "CLICK";
                            //        isvalidCmmtApr = ValidCommitteeAprAmnt();

                            //    }
                            //}
                            if (IsClaimsHeadValidated)
                            {
                                if (isvalidCmmtApr == "SUCCESS")
                                {
                                    #region PmJay Transaction
                                    string jsonPmjay = string.Empty;
                                    string jsonPmjayNew = string.Empty;
                                    string jsonPmjayFiles = string.Empty;
                                    PmJayBAL ObjPmJayBAL = new PmJayBAL();
                                    PmJayTransactionBO PmJayTranBO = new PmJayTransactionBO();
                                    if (userrole.Contains("Head"))
                                    {
                                        string[] strFirstSubmitDate = lblFirstSubmitTime.Text.Split(' ');
                                        DateTime fDate;
                                        string fPreauthDate = strFirstSubmitDate[0];
                                        if (DateTime.TryParseExact(fPreauthDate, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out fDate))
                                        {
                                        }
                                        if (PmJayBAL.PREAUTH_FIRSTSUBMIT_DATE_ENABLE.Equals("Y") && fDate >= PmJayBAL.PREAUTH_FIRSTSUBMIT_DATE)
                                        {
                                            PmJayTranBO.stateLgdCode = PmJayBAL.stateLgdCode;
                                            PmJayTranBO.stateTrnId = objExtendedClaimsBO.REFNO;
                                            PmJayTranBO.hospitalId = ViewState["hospcode"] != null ? ViewState["hospcode"].ToString() : string.Empty;
                                            PmJayTranBO.nhpmBeneficiaryId = TextBox2.Text;
                                            PmJayTranBO.nhpmBeneficiarySrcId = TextBox4.Text;
                                            PmJayTranBO.nhpmSchemeRenewalId = TextBox2.Text;
                                            PmJayTranBO.nhpmBeneficiaryFamilyId = TextBox2.Text;
                                            PmJayTranBO.nhpmPatientName = TextBox1.Text;
                                            PmJayTranBO.nhpmPatientAge = !String.IsNullOrEmpty(lblage.Text.Trim()) ? lblage.Text.Trim() : "0";
                                            PmJayTranBO.nhpmPatientGender = !String.IsNullOrEmpty(lblsex.Text.Trim()) ? lblsex.Text.Trim() : string.Empty;
                                            PmJayTranBO.nhpmDiagnosisCode = string.Empty;
                                            PmJayTranBO.nhpmDiagnosisName = TextBox10.Text;

                                            string format = "dd/MM/yyyy h:m tt";
                                            DateTime aDate;
                                            string admdate = lbladmittime.Text;
                                            if (DateTime.TryParseExact(admdate, format, CultureInfo.InvariantCulture, DateTimeStyles.None, out aDate))
                                            {
                                            }
                                            PmJayTranBO.admissionDate = aDate.ToString(pmjayDateFormat);

                                            if (lblSurgeryDate.Text.Length > 0)
                                            {
                                                DateTime tDate;
                                                string tddate = lblSurgeryDate.Text;
                                                if (DateTime.TryParseExact(tddate, format, CultureInfo.InvariantCulture, DateTimeStyles.None, out tDate))
                                                {
                                                }
                                                PmJayTranBO.treatmentDate = tDate.ToString(pmjayDateFormat);
                                            }
                                            else
                                            {
                                                PmJayTranBO.treatmentDate = aDate.ToString(pmjayDateFormat);
                                            }

                                            DateTime dDate;
                                            string dcdate = Label1.Text;
                                            if (DateTime.TryParseExact(dcdate, format, CultureInfo.InvariantCulture, DateTimeStyles.None, out dDate))
                                            {
                                            }
                                            PmJayTranBO.dischargeDate = dDate.ToString(pmjayDateFormat);

                                            PmJayTranBO.treatingDoctorRegNo = ViewState["treatingDoctorRegNo"] != null ? ViewState["treatingDoctorRegNo"].ToString() : string.Empty;
                                            PmJayTranBO.treatingDoctorName = ViewState["treatingDoctorName"] != null ? ViewState["treatingDoctorName"].ToString() : string.Empty;
                                            PmJayTranBO.treatingDoctorQualification = ViewState["treatingDoctorQualification"] != null ? ViewState["treatingDoctorQualification"].ToString() : string.Empty;
                                            PmJayTranBO.trnAmount = appAmt.ToString();
                                            PmJayTranBO.trnStatus = ObjPmJayBAL.getPmJayTransactionStatus("CLAIMS", objTPADetailsBO.CLAIMSTATUS);
                                            PmJayTranBO.trnEventDate = trnDate;
                                            PmJayTranBO.trnDetails = "no";
                                            PmJayTranBO.aadharVerifiedYN = hidAadhaarSeeding.Value;
                                            PmJayTranBO.enhancementFlag = "N";

                                            PmJayTranBO.PACKAGE_PRO = ViewState["PACKAGE_PRO"] != null ? ViewState["PACKAGE_PRO"].ToString() : string.Empty;
                                            PmJayTranBO.PACKAGE_RATE = ViewState["PACKAGE_RATE"] != null ? ViewState["PACKAGE_RATE"].ToString() : "0";
                                            PmJayTranBO.PACKAGE_PROC2 = ViewState["PACKAGE_PROC2"] != null ? ViewState["PACKAGE_PROC2"].ToString() : string.Empty;
                                            PmJayTranBO.PACKAGE_RATE2 = ViewState["PACKAGE_RATE2"] != null ? ViewState["PACKAGE_RATE2"].ToString() : "0";
                                            PmJayTranBO.PACKAGE_PROC3 = ViewState["PACKAGE_PROC3"] != null ? ViewState["PACKAGE_PROC3"].ToString() : string.Empty;
                                            PmJayTranBO.PACKAGE_RATE3 = ViewState["PACKAGE_RATE3"] != null ? ViewState["PACKAGE_RATE3"].ToString() : "0";
                                            PmJayTranBO.PACKAGE_PROC4 = ViewState["PACKAGE_PROC4"] != null ? ViewState["PACKAGE_PROC4"].ToString() : string.Empty;
                                            PmJayTranBO.PACKAGE_RATE4 = ViewState["PACKAGE_RATE4"] != null ? ViewState["PACKAGE_RATE4"].ToString() : "0";
                                            PmJayTranBO.PACKAGE_PROC5 = ViewState["PACKAGE_PROC5"] != null ? ViewState["PACKAGE_PROC5"].ToString() : string.Empty;
                                            PmJayTranBO.PACKAGE_RATE5 = ViewState["PACKAGE_RATE5"] != null ? ViewState["PACKAGE_RATE5"].ToString() : "0";

                                            PmJayTranBO.tpaCode = ViewState["TPACODE"] != null ? ViewState["TPACODE"].ToString() : Convert.ToString(Session["entitycode"]);
                                            PmJayTranBO.userId = Convert.ToString(Session["userid"]);
                                            PmJayTranBO.cmchistnStatus = objTPADetailsBO.CLAIMSTATUS;
                                            jsonPmjay = ObjPmJayBAL.getTransactionJson(PmJayTranBO);

                                            #region "PMJAY New API"
                                            PmJayTransactionNewBO PmJayTranNewBO = new PmJayTransactionNewBO();
                                            PmJayTranNewBO.stateTrnId = objExtendedClaimsBO.REFNO;
                                            PmJayTranNewBO.patientName = TextBox1.Text;

                                            string gender = string.Empty;
                                            if (!String.IsNullOrEmpty(lblsex.Text.Trim()))
                                            {
                                                if (lblsex.Text.Trim().ToLower().Equals("male"))
                                                {
                                                    gender = "M";
                                                }
                                                else if (lblsex.Text.Trim().ToLower().Equals("female"))
                                                {
                                                    gender = "F";
                                                }
                                                else if (lblsex.Text.Trim().ToLower().Equals("transgender"))
                                                {
                                                    gender = "O";
                                                }
                                            }
                                            PmJayTranNewBO.patientGender = gender;
                                            PmJayTranNewBO.patientAge = !String.IsNullOrEmpty(lblage.Text.Trim()) ? lblage.Text.Trim() : "0";

                                            if (!String.IsNullOrEmpty(lblDateOfBirth.Text.Trim()))
                                            {
                                                DateTime dobDate;
                                                if (DateTime.TryParseExact(lblDateOfBirth.Text.Trim(), "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out dobDate))
                                                {
                                                }
                                                PmJayTranNewBO.patientBirthYear = dobDate.Year.ToString();
                                            }
                                            else
                                            {
                                                PmJayTranNewBO.patientBirthYear = string.Empty;
                                            }

                                            PmJayTranNewBO.patientContact = !String.IsNullOrEmpty(lblmobile.Text.Trim()) ? lblmobile.Text.Trim() : string.Empty;
                                            PmJayTranNewBO.stateLgdCode = PmJayBAL.stateLgdCode;

                                            string TPAZONE = !String.IsNullOrEmpty(LblPayerZone.Text.Trim()) ? LblPayerZone.Text.Trim() : string.Empty;
                                            string districtLgdCode = string.Empty;
                                            if (!String.IsNullOrEmpty(TPAZONE))
                                            {
                                                DataTable dtLgd = entityBAL.getLgdDistrict(PmJayBAL.stateLgdCode, TPAZONE);
                                                if (dtLgd.Rows.Count > 0)
                                                {
                                                    districtLgdCode = dtLgd.Rows[0]["District_Code"].ToString();
                                                }
                                            }
                                            PmJayTranNewBO.districtLgdCode = districtLgdCode;

                                            PmJayTranNewBO.patientAddress = !String.IsNullOrEmpty(lbladdr.Text.Trim()) ? lbladdr.Text.Trim() : string.Empty;
                                            PmJayTranNewBO.patientBlock = String.Empty;
                                            PmJayTranNewBO.patientVillage = !String.IsNullOrEmpty(LblVillage.Text.Trim()) ? LblVillage.Text.Trim() : string.Empty;
                                            PmJayTranNewBO.patientBlockorULB = String.Empty;
                                            PmJayTranNewBO.patientCityortown = !String.IsNullOrEmpty(LblCity.Text.Trim()) ? LblCity.Text.Trim() : string.Empty;
                                            PmJayTranNewBO.memberType = String.Empty;
                                            PmJayTranNewBO.pincode = !String.IsNullOrEmpty(LblPostalCode.Text.Trim()) ? LblPostalCode.Text.Trim() : string.Empty;
                                            PmJayTranNewBO.dateOfRegistration = String.Empty;


                                            DateTime adDate;
                                            if (DateTime.TryParseExact(lbladmittime.Text, "dd/MM/yyyy h:m tt", CultureInfo.InvariantCulture, DateTimeStyles.None, out adDate))
                                            {
                                            }
                                            PmJayTranNewBO.admissionDate = adDate.ToString(pmjayDateFormat);

                                            if (lblSurgeryDate.Text.Trim().Length > 0)
                                            {
                                                DateTime tDate;
                                                string tddate = lblSurgeryDate.Text;
                                                if (DateTime.TryParseExact(tddate, "dd/MM/yyyy h:m tt", CultureInfo.InvariantCulture, DateTimeStyles.None, out tDate))
                                                {
                                                }
                                                PmJayTranNewBO.treatmentOrSurgeryDate = tDate.ToString(pmjayDateFormat);
                                            }
                                            else
                                            {
                                                PmJayTranNewBO.treatmentOrSurgeryDate = adDate.ToString(pmjayDateFormat);
                                            }

                                            PmJayTranNewBO.surgeryStartTime = String.Empty;
                                            PmJayTranNewBO.surgeryEndTime = String.Empty;

                                            PmJayTranNewBO.deathDate = String.Empty;
                                            PmJayTranNewBO.billAmount = TextBox163.Text.Trim();
                                            PmJayTranNewBO.billDate = String.Empty;
                                            PmJayTranNewBO.totalClaimAmount = hidTotalClaimAmount.Value.Trim();
                                            PmJayTranNewBO.insuranceApprovedAmount = lblpreauthamt.Text.Trim();
                                            PmJayTranNewBO.trustApprovedAmount = String.Empty;
                                            PmJayTranNewBO.penaltyAmount = String.Empty;
                                            PmJayTranNewBO.specialCase = String.Empty;
                                            PmJayTranNewBO.diagnosisSupportedEvidence = String.Empty;
                                            PmJayTranNewBO.casemanagementAtStandardtreatmentprotocols = String.Empty;
                                            PmJayTranNewBO.evidenceOfTherapy = String.Empty;
                                            PmJayTranNewBO.mandatoryReportsAttached = String.Empty;
                                            PmJayTranNewBO.doctorType = String.Empty;
                                            PmJayTranNewBO.docRegnNo = String.Empty;
                                            PmJayTranNewBO.docQualification = String.Empty;
                                            PmJayTranNewBO.docContact = String.Empty;
                                            PmJayTranNewBO.anesthetistName = String.Empty;
                                            PmJayTranNewBO.anesthetistRegNo = String.Empty;
                                            PmJayTranNewBO.anesthetistContact = String.Empty;
                                            PmJayTranNewBO.anesthesiaType = String.Empty;
                                            PmJayTranNewBO.paramedicName = String.Empty;
                                            PmJayTranNewBO.nurseName = String.Empty;
                                            PmJayTranNewBO.expectedHospStay = String.Empty;
                                            PmJayTranNewBO.incisionType = String.Empty;
                                            PmJayTranNewBO.opPhotosWebExTaken = String.Empty;
                                            PmJayTranNewBO.videoRecordingDone = String.Empty;
                                            PmJayTranNewBO.swabInstrumentsCount = String.Empty;
                                            PmJayTranNewBO.suturesLigatures = String.Empty;
                                            PmJayTranNewBO.specimenRemoved = String.Empty;
                                            PmJayTranNewBO.drainageCount = String.Empty;
                                            PmJayTranNewBO.bloodLoss = String.Empty;
                                            PmJayTranNewBO.postOperativeInstructions = String.Empty;
                                            PmJayTranNewBO.patientCondition = String.Empty;
                                            PmJayTranNewBO.complicationsRemarks = String.Empty;
                                            PmJayTranNewBO.treatmentGiven = String.Empty;
                                            PmJayTranNewBO.operativeFindings = String.Empty;
                                            PmJayTranNewBO.postOperativePeriod = String.Empty;
                                            PmJayTranNewBO.postSurgeryTherapySpecialInvestigationsGiven = String.Empty;
                                            PmJayTranNewBO.dischargeStatus = String.Empty;
                                            PmJayTranNewBO.dischargeReview = String.Empty;
                                            PmJayTranNewBO.dischargeAdvice = String.Empty;
                                            PmJayTranNewBO.causeOfDeath = String.Empty;
                                            PmJayTranNewBO.admissionType = String.Empty;
                                            PmJayTranNewBO.proposedSurgeryOrTreatmentDate = String.Empty;
                                            PmJayTranNewBO.remarks = String.Empty;
                                            PmJayTranNewBO.procedureConsent = String.Empty;
                                            PmJayTranNewBO.patientDiagnosedBy = String.Empty;
                                            PmJayTranNewBO.doctorName = String.Empty;
                                            PmJayTranNewBO.medcoLegalCase = String.Empty;

                                            Label[] dr_name = new Label[] { lbldoctor1, lbldoctor2, lbldoctor3 };
                                            Label[] dr_designation = new Label[] { lblDocDesign1, lblDocDesign2, lblDocDesign3 };
                                            Label[] dr_regno = new Label[] { lblregistrationno1, lblregistrationno2, lblregistrationno3 };
                                            Label[] dr_phone = new Label[] { lbldphone1, lbldphone2, lbldphone3 };

                                            int clinicalCnt = 0;
                                            for (int i = 0; i < dr_name.Length; i++)
                                            {
                                                if (dr_name[i].Text.Trim().Length > 0)
                                                {
                                                    clinicalCnt = clinicalCnt + 1;
                                                }
                                            }

                                            PmJayTransactionNewClinicalNotesBO[] arr_PmJayTranNewClinicalNotesBO = null;
                                            if (clinicalCnt > 0)
                                            {
                                                arr_PmJayTranNewClinicalNotesBO = new PmJayTransactionNewClinicalNotesBO[clinicalCnt];
                                                for (int i = 0; i < clinicalCnt; i++)
                                                {
                                                    if (dr_name[i].Text.Trim().Length > 0)
                                                    {
                                                        PmJayTransactionNewClinicalNotesBO PmJayTranNewClinicalNotesBO = new PmJayTransactionNewClinicalNotesBO();
                                                        PmJayTranNewClinicalNotesBO.clinicalDate = String.Empty;
                                                        PmJayTranNewClinicalNotesBO.height = String.Empty;
                                                        PmJayTranNewClinicalNotesBO.weight = String.Empty;
                                                        PmJayTranNewClinicalNotesBO.bmi = String.Empty;
                                                        PmJayTranNewClinicalNotesBO.pallor = String.Empty;
                                                        PmJayTranNewClinicalNotesBO.cyanosis = String.Empty;
                                                        PmJayTranNewClinicalNotesBO.clubbingOfFingersAndToes = String.Empty;
                                                        PmJayTranNewClinicalNotesBO.lymphadenopathy = String.Empty;
                                                        PmJayTranNewClinicalNotesBO.oedemaInFeet = String.Empty;
                                                        PmJayTranNewClinicalNotesBO.malnutrition = String.Empty;
                                                        PmJayTranNewClinicalNotesBO.dehydration = String.Empty;
                                                        PmJayTranNewClinicalNotesBO.bp77 = String.Empty;
                                                        PmJayTranNewClinicalNotesBO.pulseRate = String.Empty;
                                                        PmJayTranNewClinicalNotesBO.temperature = String.Empty;
                                                        PmJayTranNewClinicalNotesBO.wardType = String.Empty;
                                                        PmJayTranNewClinicalNotesBO.respiratoryRate = String.Empty;
                                                        PmJayTranNewClinicalNotesBO.heartSounds = String.Empty;
                                                        PmJayTranNewClinicalNotesBO.lungs = String.Empty;
                                                        PmJayTranNewClinicalNotesBO.fluidInput = String.Empty;
                                                        PmJayTranNewClinicalNotesBO.fluidOutput = String.Empty;
                                                        PmJayTranNewClinicalNotesBO.opNo = String.Empty;
                                                        PmJayTranNewClinicalNotesBO.ipNo = String.Empty;
                                                        PmJayTranNewClinicalNotesBO.remarks = String.Empty;
                                                        PmJayTranNewClinicalNotesBO.pulseRatePerMinute = String.Empty;
                                                        PmJayTranNewClinicalNotesBO.respirationRate = String.Empty;
                                                        PmJayTranNewClinicalNotesBO.bpltArm = String.Empty;
                                                        PmJayTranNewClinicalNotesBO.bprtArm = String.Empty;
                                                        PmJayTranNewClinicalNotesBO.appetite = String.Empty;
                                                        PmJayTranNewClinicalNotesBO.diet = String.Empty;
                                                        PmJayTranNewClinicalNotesBO.bowels = String.Empty;
                                                        PmJayTranNewClinicalNotesBO.nutrition = String.Empty;
                                                        PmJayTranNewClinicalNotesBO.knownAllergies = String.Empty;
                                                        PmJayTranNewClinicalNotesBO.habitsOrAddictions = String.Empty;
                                                        PmJayTranNewClinicalNotesBO.historyOfPastIllness = String.Empty;
                                                        PmJayTranNewClinicalNotesBO.familyHistory = String.Empty;
                                                        PmJayTranNewClinicalNotesBO.mainSymptomName = String.Empty;
                                                        PmJayTranNewClinicalNotesBO.subSymptomName = String.Empty;
                                                        PmJayTranNewClinicalNotesBO.symptomName = String.Empty;
                                                        PmJayTranNewClinicalNotesBO.investigationBlockName = String.Empty;
                                                        PmJayTranNewClinicalNotesBO.investigationName = String.Empty;
                                                        PmJayTranNewClinicalNotesBO.primaryDiagnosis = String.Empty;
                                                        PmJayTranNewClinicalNotesBO.category = String.Empty;
                                                        PmJayTranNewClinicalNotesBO.procedure = String.Empty;
                                                        PmJayTranNewClinicalNotesBO.treatingDoctor = dr_name[i].Text.Trim();
                                                        PmJayTranNewClinicalNotesBO.investigations = String.Empty;
                                                        PmJayTranNewClinicalNotesBO.inestigationDoctorName = String.Empty;
                                                        PmJayTranNewClinicalNotesBO.doctorDailyNotes = String.Empty;
                                                        PmJayTranNewClinicalNotesBO.bbf = String.Empty;
                                                        PmJayTranNewClinicalNotesBO.bl = String.Empty;
                                                        PmJayTranNewClinicalNotesBO.bd = String.Empty;
                                                        PmJayTranNewClinicalNotesBO.mn = String.Empty;
                                                        PmJayTranNewClinicalNotesBO.insulinDosage = String.Empty;
                                                        PmJayTranNewClinicalNotesBO.mainGroupName = String.Empty;
                                                        PmJayTranNewClinicalNotesBO.therapeuticMainGroupName = String.Empty;
                                                        PmJayTranNewClinicalNotesBO.pharmacologicalSubGrpName = String.Empty;
                                                        PmJayTranNewClinicalNotesBO.chemicalSubGroupName = String.Empty;
                                                        PmJayTranNewClinicalNotesBO.chemicalSubstanceName = String.Empty;
                                                        PmJayTranNewClinicalNotesBO.routeType = String.Empty;
                                                        PmJayTranNewClinicalNotesBO.routeName = String.Empty;
                                                        PmJayTranNewClinicalNotesBO.strengthType = String.Empty;
                                                        PmJayTranNewClinicalNotesBO.strengthName = String.Empty;
                                                        PmJayTranNewClinicalNotesBO.dosagePerday = String.Empty;
                                                        PmJayTranNewClinicalNotesBO.medicationPeriod = String.Empty;

                                                        arr_PmJayTranNewClinicalNotesBO[i] = PmJayTranNewClinicalNotesBO;
                                                    }
                                                }
                                            }
                                            PmJayTranNewBO.clinicalNotes = arr_PmJayTranNewClinicalNotesBO;
                                            jsonPmjayNew = ObjPmJayBAL.getTransactionNewJson(PmJayTranNewBO);
                                            #endregion

                                            #region "PMJAI Attachment API"
                                            PmJayAttachmentBO PmJayAttachBO = new PmJayAttachmentBO();
                                            PmJayAttachBO.stateTrnId = objExtendedClaimsBO.REFNO;
                                            PmJayAttachBO.stateLgdCode = PmJayBAL.stateLgdCode;

                                            string dischargeFile = string.Empty;
                                            foreach (GridViewRow row in GridViewShowUploadedFiles5.Rows)
                                            {
                                                dischargeFile = row.Cells[0].Text.Trim();
                                            }

                                            int fCnt = 0;
                                            string[] claimFileList = new string[5];
                                            foreach (GridViewRow row in GridViewShowUploadedFiles1.Rows)
                                            {
                                                if (fCnt < 5)
                                                {
                                                    claimFileList[fCnt] = row.Cells[0].Text.Trim();
                                                }
                                                fCnt++;
                                            }

                                            string doc6 = claimFileList[0] != null ? claimFileList[0].ToString() : string.Empty;
                                            string doc7 = claimFileList[1] != null ? claimFileList[1].ToString() : string.Empty;
                                            string doc8 = claimFileList[2] != null ? claimFileList[2].ToString() : string.Empty;
                                            string doc9 = claimFileList[3] != null ? claimFileList[3].ToString() : string.Empty;

                                            string[] attachmentType = new string[] { "DOC1", "DOC2", "DOC3", "DOC4", "DOC5", "DOC6", "DOC7", "DOC8", "DOC9", "DOC10", "DOC11", "DOC12", "DOC13", "DOC14", "DOC15", "DOC16", "DOC17", "DOC18", "DOC19" };
                                            string[] filename = new string[] { preauthFile1.Value.Trim(), preauthFile2.Value.Trim(), "", "", dischargeFile, doc6, doc7, doc8, doc9, "", "", "", "", "", "", "", "", "", "" };

                                            PmJayAttachmentDocBO[] arr_PmJayAttachmentDocBO = new PmJayAttachmentDocBO[attachmentType.Length];
                                            for (int j = 0; j < attachmentType.Length; j++)
                                            {
                                                if (filename[j].ToString().Trim().Length > 0)
                                                {
                                                    PmJayAttachmentDocBO PmJayAttachmentFileBO = new PmJayAttachmentDocBO();
                                                    PmJayAttachmentFileBO.attachment_type = attachmentType[j].ToString();
                                                    PmJayAttachmentFileBO.content_type = "application/octet-stream";
                                                    PmJayAttachmentFileBO.resource = "€" + attachmentType[j].ToString() + "€" + filename[j].ToString() + "€/" + attachmentType[j].ToString() + "€";

                                                    arr_PmJayAttachmentDocBO[j] = PmJayAttachmentFileBO;
                                                }
                                            }

                                            PmJayAttachBO.attachments = arr_PmJayAttachmentDocBO;
                                            jsonPmjayFiles = ObjPmJayBAL.getAttachmentJson(PmJayAttachBO);
                                            #endregion

                                        }
                                    }
                                    #endregion
                                    objClaimHistoryTableBO = new ClaimHistoryTableBO();
                                    objClaimHistoryTableBO.trnEventDate = trnDate;
                                    string pmjay_reff_no = objClaimsBAL.ClaimsCMOHeaderResponse(objExtendedClaimsBO, objTPADetailsBO, objTpaClaimInfoBO, userrole, pisEnable_flag, TextBox4.Text.Trim(), entitycode, cmtApprAmt, PmJayTranBO, jsonPmjay, objClaimHistoryTableBO, jsonPmjayNew, jsonPmjayFiles);
                                    if (pmjay_reff_no.Length > 0)
                                    {
                                        ObjPmJayBAL.testTransactionService("CLAIMS", PmJayTranBO, pmjay_reff_no);
                                    }

                                    Session["msg"] = msg;
                                    CheckSTTDSCalc(refno);



                                    Response.Redirect("~/PPN/TPA/UI/TPAClaimInbox.aspx");
                                }
                            }
                            //END
                            else
                            {
                                BtnPayerSubmit.Visible = false;
                                TR_ClaimsHead.Visible = true;
                                TR_CMO_HEAD.Visible = false;
                                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Claim For " + refno + " Already Processed From Claims Head .');", true);
                                DataTable dtCH = new DataTable();
                                decimal ch_appamt;
                                decimal apvrappamt;
                                dtCH = objClaimsBAL.GetCalimsHeadProcessedData(refno);
                                if (dtCH.Rows.Count > 0)
                                {
                                    TxtClaimHeadAmt.Text = Convert.ToString(dtCH.Rows[0]["CLAIMHEAD_AMT"]);
                                    TxtClaimHeadWords.Text = Convert.ToString(dtCH.Rows[0]["CLAIMHEAD_AMTWORDS"]);
                                    LBLClaimHeadStatus.Text = Convert.ToString(dtCH.Rows[0]["CLAIMHEAD_STATUS"]);
                                    TxtClaimHeadRem.Text = Convert.ToString(dtCH.Rows[0]["CLAIMHEAD_REMARKS"]);
                                }
                                if (decimal.TryParse(TxtClaimHeadAmt.Text, out ch_appamt))
                                {
                                }
                                if (decimal.TryParse(txtappamount.Text, out apvrappamt))
                                {
                                }
                                LblCHDifference.Text = Convert.ToString(ch_appamt - apvrappamt);
                            }
                        }
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Approved Amount Cannot Exceed The Remaining Amount .');", true);
                    }
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Select a Status .');", true);
                }
            }
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            LblMsg.Text = Err_Text;
            appErr.Err_Log_Write("saveClaimsByClaimsHead ->  " + refno + "-" + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            LblMsg.Text = Err_Text;
            appErr.Err_Log_Write("saveClaimsByClaimsHead ->  " + refno + "-" + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
        finally
        {
            entityBAL = null;
        }
    }

    protected void btnCaseWithHeld_Click(object sender, EventArgs e)
    {
        try
        {
            if (Request.QueryString["refno"] != null)
            {
                refno = ViewState["DP_refno"] != null ? ViewState["DP_refno"].ToString() : string.Empty;
                //string path = Server.MapPath("../PPN/TPA/UI/CaseWithHeldHistory.aspx");
                string pathUrl = QueryStringModule.Encrypt("../PPN/TPA/UI/CaseWithHeldHistory.aspx?REFNO=" + refno);
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.open('" + pathUrl + "'); ", true);
            }
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            LblMsg.Text = Err_Text;
            appErr.Err_Log_Write("btnCaseWithHeld_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            LblMsg.Text = Err_Text;
            appErr.Err_Log_Write("btnCaseWithHeld_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    protected void lnkCommteAppFile_Click(object sender, EventArgs e)
    {
        try
        {
            string filename = lnkCommteAppFile.Text.Trim();
            DownloadPreauth_Click(filename);
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            LblMsg.Text = Err_Text;
            appErr.Err_Log_Write("lnkCommteAppFile_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            LblMsg.Text = Err_Text;
            appErr.Err_Log_Write("lnkCommteAppFile_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }
    //Added by Raj on 7-Aug-13: Committee Approved Amount
    //To check whether the case is high-end or not and committee remark has calculated. : start
    protected void DdlStatus_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            //Commented by Nithya on 26-12-2018
            //string cmtApr = string.Empty;
            //string entitycode = Convert.ToString(Session["entitycode"]);
            //string refno = ViewState["DP_refno"] != null ? ViewState["DP_refno"].ToString() : string.Empty;
            //objPreAuthBAL = new PreAuthBAL();           
            //cmtApr = objPreAuthBAL.getCommeteeApprvd(refno, entitycode);
            //if (cmtApr.Length > 0)
            //{
            //    ValidCommitteeAprAmnt();
            //}
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            LblMsg.Text = Err_Text;
            appErr.Err_Log_Write("DdlStatus_SelectedIndexChanged ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            LblMsg.Text = Err_Text;
            appErr.Err_Log_Write("DdlStatus_SelectedIndexChanged ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }
    //End
    #endregion

    #region PRIVATE METHODS
    //Added by Raj on 7-Aug-13: Committee Approved Amount
    //To check whether the case is high-end or not and committee remark has calculated. : start
    private string ValidCommitteeAprAmnt()
    {
        string isvalid = "Fail";
        try
        {
            double aprmt = 0;
            double cmmtiapramnt = 0;
            double diff = 0;
            double bsa = 0;
            TxtRemarks.Enabled = true;

            if (double.TryParse(lblPkgBuffer.Text.ToString(), out bsa))
            {
                bsa = bsa;
            }
            if (double.TryParse(txtApprvedCommiteeAmnt.Text.ToString(), out cmmtiapramnt))
            {
                cmmtiapramnt = cmmtiapramnt;
            }
            if (double.TryParse(TxtAmount.Text.ToString(), out aprmt))
            {
                aprmt = aprmt;
            }


            if (cmmtiapramnt > 0)
            {
                if (DdlStatus.SelectedItem.Text == "APPROVED")
                {

                    if (cmmtiapramnt > bsa)
                    {
                        //if (bsa.Equals(aprmt))
                        //{
                        string entitycode = Convert.ToString(Session["entitycode"]);
                        string highendProc = string.Empty;
                        refno = ViewState["DP_refno"] != null ? ViewState["DP_refno"].ToString() : string.Empty;
                        objPreAuthBAL = new PreAuthBAL();
                        //Added by Nithya on 05/02/2014
                        cmchistnPolicyNo = entitycode == DemoTNEntitycode ? DemocmchistnPolicyNo : cmchistnPolicyNo;
                        highendProc = objPreAuthBAL.getHighEndPackage(entitycode, cmchistnPolicyNo, refno);

                        string highendProcWithCode = string.Empty;

                        if (ViewState["PKGNAME_CODE"] != null)
                        {
                            highendProcWithCode = Convert.ToString(ViewState["PKGNAME_CODE"]);
                            if (highendProcWithCode.Contains(highendProc))
                            {
                                highendProc = highendProcWithCode;
                            }
                        }
                        if (ViewState["PACKAGE_PROC2"] != null)
                        {
                            highendProcWithCode = Convert.ToString(ViewState["PACKAGE_PROC2"]);
                            if (highendProcWithCode.Contains(highendProc))
                            {
                                highendProc = highendProcWithCode;
                            }
                        }
                        if (ViewState["PACKAGE_PROC3"] != null)
                        {
                            highendProcWithCode = Convert.ToString(ViewState["PACKAGE_PROC3"]);
                            if (highendProcWithCode.Contains(highendProc))
                            {
                                highendProc = highendProcWithCode;
                            }
                        }
                        if (ViewState["PACKAGE_PROC4"] != null)
                        {
                            highendProcWithCode = Convert.ToString(ViewState["PACKAGE_PROC4"]);
                            if (highendProcWithCode.Contains(highendProc))
                            {
                                highendProc = highendProcWithCode;
                            }
                        }
                        if (ViewState["PACKAGE_PROC5"] != null)
                        {
                            highendProcWithCode = Convert.ToString(ViewState["PACKAGE_PROC5"]);
                            if (highendProcWithCode.Contains(highendProc))
                            {
                                highendProc = highendProcWithCode;
                            }
                        }

                        diff = cmmtiapramnt - aprmt;
                        TxtRemarks.Text = "Total amount approved by expert committee for the high end procedure " + highendProc.Replace("<", "Less Than").Replace("--", "-")
                                            + " is Rs. " + cmmtiapramnt.ToString() + ". Out of this"
                                            + " Rs. " + aprmt.ToString() + " will be released by UIIC/Insurer"
                                            + " and  the Balance of Rs. " + diff.ToString() + " will be released by TNHSP.";


                        isvalid = "SUCCESS";
                        if (ViewState["BTN_CMTAPPR"] == "CLICK" && TxtAmount.ReadOnly == false && TxtRemarks.ReadOnly == false)
                        {
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.alert('Please verify auto remarks.');", true);
                            ViewState.Remove("BTN_CMTAPPR");
                            isvalid = "Fail";
                        }
                        TxtRemarks.Enabled = false;
                        txtApprvedCommiteeAmnt.ReadOnly = true;
                        TxtAmount.ReadOnly = true;
                        TxtAmtWords.Disabled = true;

                        //}
                        //else
                        //{
                        //    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.alert('Approved amount should be equal to balance sum amount.');", true);
                        //}
                    }
                    else
                    {
                        TxtRemarks.Text = "";
                        TxtRemarks.Enabled = true;

                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.alert('Commetee Approved amount should be greater than balance sum amount.');", true);

                    }
                }
                else
                {
                    TxtRemarks.Text = "";
                    TxtRemarks.Enabled = true;
                    txtApprvedCommiteeAmnt.ReadOnly = false;
                    TxtAmount.ReadOnly = false;
                    TxtAmtWords.Disabled = false;
                    isvalid = "SUCCESS";
                }
            }
            else
            {
                TxtRemarks.Text = "";
                TxtRemarks.Enabled = true;

                txtApprvedCommiteeAmnt.ReadOnly = false;
                TxtAmount.ReadOnly = false;
                TxtAmtWords.Disabled = false;
                isvalid = "SUCCESS";
            }
        }
        catch (Exception ex)
        {

            throw ex;
        }
        return isvalid;

    }
    //End


    protected void Download_Click(string filename)
    {
        try
        {
            byte[] returnFile = fBAL.downloadFiles("CLAIMS", filename);   //added by Karthick on 15-12-2014 - file upload download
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
                    Response.AddHeader("Content-Disposition", "attachment; filename=" + filename + "");
                    Response.AddHeader("Content-Length", returnFile.Length.ToString());
                    Response.ContentType = "application/octet-stream";
                    Response.BinaryWrite(returnFile);
                    Response.End();
                    //HttpContext.Current.ApplicationInstance.CompleteRequest();
                }
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('This file does not exist in the Server.');", true);
            }
        }
        catch (ThreadAbortException ex)
        {
            //appErr.Err_Log_Write("Download_Click ->  " + filename + " - " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (HttpException ex)
        {
            LblMsg.Text = Err_Text;
            appErr.Err_Log_Write("Download_Click ->  " + filename + " - " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            LblMsg.Text = Err_Text;
            appErr.Err_Log_Write("Download_Click ->  " + filename + " - " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    protected void Downloadvedios_Click(string filename)
    {
        byte[] returnFile = fBAL.downloadFiles("CLAIMS", filename);   //added by Karthick on 15-12-2014 - file upload download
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
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('This file does not exist in the Server.');", true);
        }
    }

    protected void FillClaimsUploadGridView()
    {
        DataTable gridDt = null;
        DataTable dt = null;
        try
        {
            objClaimsBAL = new ClaimsBAL();
            gridDt = new DataTable();
            dt = new DataTable();

            gridDt.Columns.Add("uploadedfiles");
            gridDt.Columns.Add("remarks");

            refno = ViewState["DP_refno"] != null ? ViewState["DP_refno"].ToString() : string.Empty;
            dt = objClaimsBAL.GetClaimUplodedFile(refno);
            DataRow Odr = dt.NewRow();
            if (dt.Rows.Count > 0)
                Odr = dt.Rows[0];

            string[] FileUpload = new string[20];
            string[] remarksArr = new string[20];

            for (int i = 1; i <= 15; i++)
            {
                string buff = Odr[i].ToString();
                int last = buff.LastIndexOf(@"\");
                int length = buff.Length;
                FileUpload[i - 1] = buff.Substring(last + 1, (length - last) - 1);
            }
            for (int i = 36; i <= 40; i++)
            {
                string buff = Odr[i].ToString();
                int last = buff.LastIndexOf(@"\");
                int length = buff.Length;
                FileUpload[i - 21] = buff.Substring(last + 1, (length - last) - 1);
            }
            for (int i = 16; i <= 35; i++)
            {
                remarksArr[i - 16] = Odr[i].ToString();
            }

            LbDownloadAll.Visible = false;
            string disFile = ViewState["DISCHARGE_FILE"].ToString();
            string disRemarks = ViewState["DISCHARGE_REMARKS"].ToString();
            if (!((disFile == null) || (disFile == "")))
            {
                string[] tempArr = { disFile, disRemarks };
                gridDt.LoadDataRow(tempArr, true);
                LbDownloadAll.Visible = true;
            }
            GridViewShowUploadedFiles5.DataSource = gridDt;
            GridViewShowUploadedFiles5.DataBind();
            gridDt.Clear();

            for (int i = 0; i < 5; i++)
            {
                if (!((FileUpload[i] == null) || (FileUpload[i] == "")))
                {
                    string[] tempArr = { FileUpload[i], remarksArr[i] };
                    gridDt.LoadDataRow(tempArr, true);
                    LbDownloadAll.Visible = true;
                }
            }
            GridViewShowUploadedFiles1.DataSource = gridDt;
            GridViewShowUploadedFiles1.DataBind();
            gridDt.Clear();

            for (int i = 5; i < 10; i++)
            {
                if (!((FileUpload[i] == null) || (FileUpload[i] == "")))
                {
                    string[] tempArr = { FileUpload[i], remarksArr[i] };
                    gridDt.LoadDataRow(tempArr, true);
                    LbDownloadAll.Visible = true;
                }
            }
            GridViewShowUploadedFiles2.DataSource = gridDt;
            GridViewShowUploadedFiles2.DataBind();
            gridDt.Clear();

            for (int i = 10; i < 15; i++)
            {
                if (!((FileUpload[i] == null) || (FileUpload[i] == "")))
                {
                    string[] tempArr = { FileUpload[i], remarksArr[i] };
                    gridDt.LoadDataRow(tempArr, true);
                    LbDownloadAll.Visible = true;
                }
            }
            GridViewShowUploadedFiles3.DataSource = gridDt;
            GridViewShowUploadedFiles3.DataBind();
            gridDt.Clear();

            for (int i = 15; i < 20; i++)
            {
                if (!((FileUpload[i] == null) || (FileUpload[i] == "")))
                {
                    string[] tempArr = { FileUpload[i], remarksArr[i] };
                    gridDt.LoadDataRow(tempArr, true);
                }
            }

            GridViewShowUploadedFiles4.DataSource = gridDt;
            GridViewShowUploadedFiles4.DataBind();

        }
        finally
        {
            if (gridDt != null) gridDt.Dispose();
            if (dt != null) dt.Dispose();
        }
    }

    protected void FillClaimsUploadVediosGridView()
    {
        DataTable gridDt = null;
        DataTable dt = null;
        try
        {
            objClaimsBAL = new ClaimsBAL();
            gridDt = new DataTable();
            dt = new DataTable();

            gridDt.Columns.Add("uploadedvediosfiles");
            gridDt.Columns.Add("remarks");

            dt = objClaimsBAL.GetClaimUplodedFile(refno);
            DataRow Odr = dt.NewRow();
            if (dt.Rows.Count > 0)
                Odr = dt.Rows[0];

            string[] FileUpload = new string[5];
            string[] remarksArr = new string[5];
            int k = 0;
            int j = 0;

            for (int i = 41; i <= 45; i++)
            {
                string buff = Odr[i].ToString();
                int last = buff.LastIndexOf(@"\");
                int length = buff.Length;
                FileUpload[k] = buff.Substring(last + 1, (length - last) - 1);
                k++;
            }
            for (int i = 46; i <= 50; i++)
            {
                remarksArr[j] = Odr[i].ToString();
                j++;
            }

            for (int i = 0; i < 5; i++)
            {
                if (!((FileUpload[i] == null) || (FileUpload[i] == "")))
                {
                    string[] tempArr = { FileUpload[i], remarksArr[i] };
                    gridDt.LoadDataRow(tempArr, true);
                }
            }
            GridUploadVedio.DataSource = gridDt;
            GridUploadVedio.DataBind();
        }
        finally
        {
            if (gridDt != null) gridDt.Dispose();
            if (dt != null) dt.Dispose();
        }
    }

    public void displayEmergencyData()
    {
        string refno = ViewState["DP_refno"] != null ? ViewState["DP_refno"].ToString() : string.Empty;
        DataTable dt = objPreAuthBAL.GetEmergencyData(refno);

        if (dt.Rows.Count > 0)
        {
            lblEmergencySubmit_Text.Visible = true;
            lblEmergencySubmit_Time.Visible = true;
            lblEmergencySubmit_Text.Text = "Emergency Submit Time: ";
            lblEmergencySubmit_Time.Text = dt.Rows[0]["EMERGENCY_SUBMIT_DATE"].ToString();
        }
    }

    private void displayclaiminfo()
    {
        DataTable TPAhistoryDataTable = null;
        ClaimHistoryTableBO objClaimHistoryTableBO = null;
        TpaClaimInfoBO objTpaClaimInfoBO = null;
        DataTable dt = null;
        DataTable dt1 = null;
        string cachekey = "";
        string cardno = "";
        string tpaid = "";
        string claimsresponse = "";
        DataRow odr = null;
        string DP_refno = ViewState["DP_refno"] != null ? ViewState["DP_refno"].ToString() : string.Empty;
        try
        {
            objClaimsBAL = new ClaimsBAL();
            objHelperBAL = new HelperBAL();
            objMemberBAL = new MemberBAL();
            EnablePayerValidatorRoleBAL = new EnablePayerValidatorRoleBAL();
            objPolicyBAL = new PolicyBAL();

            string historyid = "";
            string entitycode = Convert.ToString(Session["entitycode"]);
            string userid = Session["userid"].ToString();
            string userrole = Convert.ToString(Session["userRole"]);
            System.Web.UI.WebControls.ListItem[] Tpastatus;
            refno = Request.QueryString["refno"].ToString();

            TPAhistoryDataTable = new DataTable();
            TPAhistoryDataTable = objClaimsBAL.GetClaimHistoryData(DP_refno);
            HistoryGridView.DataSource = TPAhistoryDataTable;
            HistoryGridView.DataBind();

            int his = HistoryGridView.Rows.Count;
            //string QS_history = string.Empty;
            if (Request.QueryString["historyid"] == null)
            {
                historyid = Convert.ToString(his);
                //QS_history = historyid;              
            }
            else
            {
                historyid = Convert.ToString(Request.QueryString["historyid"]).Trim();
                //QS_history = historyid;
                historyid = QueryStringModule.DecryptParam("historyid", historyid);
            }
            ViewState["hid"] = historyid;

            dt = new DataTable();
            dt = objClaimsBAL.GetCommonViewData(DP_refno);
            double approved_amount = 0;
            double cmoapproved_amount = 0;
            decimal claimshead_appamt = 0;
            double claimappAmount = 0;
            double claimRespAppAmt = 0;
            if (dt.Rows.Count > 0)
            {
                DataRow drpatientinfo = dt.Rows[0];
                //Fill status
                bool isProcessed = false;
                Tpastatus = objHelperBAL.GetTpastatus();
                string statusString = drpatientinfo["CLAIMSTATUS"].ToString();
                claimsresponse = drpatientinfo["CLAIMRESPSTATUS"].ToString();
                if (double.TryParse(drpatientinfo["CLAIMAPPAMOUNT"].ToString(), out claimRespAppAmt))
                { }

                //Added by Raj Sharma on 1-Aug-2013 : Start
                //TNHSP Commetee Approved Amount 
                string cmtApr = string.Empty;
                objPreAuthBAL = new PreAuthBAL();
                string entitytype1 = Session["entitytype"].ToString();
                if (entitytype1 == "T")
                {
                    cmtApr = objPreAuthBAL.getCommeteeApprvd(DP_refno, Convert.ToString(entitycode));
                    if (cmtApr.Length > 0)
                    {
                        lblApprvedCommiteeAmnt.Visible = true;
                        txtApprvedCommiteeAmnt.Visible = true;
                        lblCmmtAprAmnt.Visible = true;
                        lblCmmtAprAmntvalue.Visible = true;

                    }
                    else
                    {
                        lblApprvedCommiteeAmnt.Visible = false;
                        txtApprvedCommiteeAmnt.Visible = false;
                        lblCmmtAprAmnt.Visible = false;
                        lblCmmtAprAmntvalue.Visible = false;
                    }
                }
                else if (entitytype1 == "H")
                {
                    cmtApr = objPreAuthBAL.getCommeteeApprvd(DP_refno, Convert.ToString(drpatientinfo["TPACODE"]));
                    if (cmtApr.Length > 0)
                    {
                        lblCmmtAprAmtHosp.Visible = true;
                        lblCmmtAprAmtHospvalue.Visible = true;


                    }
                    else
                    {
                        lblCmmtAprAmtHosp.Visible = false;
                        lblCmmtAprAmtHospvalue.Visible = false;
                    }
                }


                //End
                LblStatus.Visible = true;
                if (statusString == "WAIT FOR PAYER APPROVAL")
                {
                    txtaremarks.Text = "Validator Response: WAIT FOR PAYER APPROVAL and Remarks: " + drpatientinfo["CLAIM_REMARKS"].ToString();
                    llblappname.Text = drpatientinfo["CLAIMAPPROVER"].ToString();
                }
                if (statusString.Contains("APPROVED") || statusString.Contains("NEED MORE INFO") || statusString.Contains("DENIED"))
                {
                    HyperLinkRefNo.NavigateUrl = QueryStringModule.Encrypt("ClaimHistory.aspx?refno=" + DP_refno);
                }
                if (statusString.Contains("APPROVED") || statusString.Contains("NEED MORE INFO") || statusString.Contains("DENIED"))
                {
                    //string userRole = Session["userRole"].ToString();
                    if (userrole.Contains("CMO") || userrole.Contains("Head"))
                    {
                        BtnPayerSubmit.Visible = true;
                    }
                }

                if (statusString.Contains("CLAIMS HEAD"))
                {
                    BtnPayerSubmit.Visible = false;
                }

                ViewState["TPACODE"] = drpatientinfo["TPACODE"].ToString();
                ViewState["treatingDoctorRegNo"] = drpatientinfo["PATIENTID"].ToString();
                ViewState["treatingDoctorName"] = drpatientinfo["TREATDOCTOR"].ToString();
                ViewState["treatingDoctorQualification"] = drpatientinfo["TREATDOCTOR_DESIGN"].ToString();

                lblage.Text = drpatientinfo["pr_age"].ToString();
                lblsex.Text = drpatientinfo["pr_sex"].ToString();
                lbladdr.Text = drpatientinfo["pr_add"].ToString();
                lblmobile.Text = drpatientinfo["PR_MOBILE"].ToString();
                hidTotalClaimAmount.Value = drpatientinfo["CLAIMAPPAMOUNT"].ToString();

                preauthFile1.Value = drpatientinfo["FILE1"].ToString();
                preauthFile2.Value = drpatientinfo["FILE2"].ToString();

                //status Filled            
                TextBox1.Text = drpatientinfo["PR_Name"].ToString();
                TextBox2.Text = drpatientinfo["PR_TPAID"].ToString();
                TextBox3.Text = drpatientinfo["EMPLOYEENAME"].ToString();
                TextBox4.Text = drpatientinfo["pr_polno"].ToString();
                TextBox5.Text = drpatientinfo["IP_OPNO"].ToString();
                LblHospital.Text = drpatientinfo["HOSPNAME"].ToString();
                //Added by Karthick Aadhar Card No on 19/01/2015
                //LblAadharCardNo.Text = drpatientinfo["AADHAR_CARD_NO"].ToString();
                TextBox7.Text = drpatientinfo["pr_corp"].ToString();
                TextBox8.Text = drpatientinfo["pr_corpid"].ToString();
                lblempname.Text = drpatientinfo["employeename"].ToString();
                string hospcode = drpatientinfo["HOSPCODE"].ToString();
                ViewState["hospcode"] = hospcode;
                lblpoltype.Text = drpatientinfo["pr_poltype"].ToString();
                Label9.Text = drpatientinfo["AUTHRIZATIONNO"].ToString();
                lblpreauth.Text = drpatientinfo["preauthstatus"].ToString();
                double totalapp_amount = 0;
                if (double.TryParse(drpatientinfo["TOTALAPPAMOUNT"].ToString(), out totalapp_amount))
                { }
                lblpreauthamt.Text = Convert.ToString(totalapp_amount);
                lbladmittime.Text = drpatientinfo["ADATE"].ToString();

                //Added by Nithya on 24/11/2014 - enrolment type
                if (!String.IsNullOrEmpty(drpatientinfo["EnrolmentType"].ToString()))
                {
                    lblEnrolmentTypeDesc.Text = Convert.ToString(drpatientinfo["EnrolementTypeDescDisp"]).Trim();
                    hidEnrolmentType.Value = Convert.ToString(drpatientinfo["EnrolmentType"]).Trim();
                }
                else
                {
                    lblEnrolmentTypeDesc.Text = "None";
                    hidEnrolmentType.Value = "0";
                }
                //Added by Nithya on 10/01/2018 - Aadhaar Seeding
                lblAadhaarSeeding.Text = drpatientinfo["AADHAARSEEDING"].ToString() == "Y" ? "Yes" : "No";
                hidAadhaarSeeding.Value = Convert.ToString(drpatientinfo["AadhaarSeeding"]).Trim();
                tpaid = drpatientinfo["pr_tpaid"].ToString();
                cardno = drpatientinfo["pr_polno"].ToString();

                LblPayerZone.Text = drpatientinfo["TPAZONE"].ToString();

                //lblhighendrefid.Text = drpatientinfo["highend_refno"].ToString();

                lnkCommteAppFile.Text = drpatientinfo["CommiteAppFile"].ToString();
                if (lnkCommteAppFile.Text.Length > 3)
                {
                    TR_CommteAppFile.Visible = true;
                    hidCommteAppFile.Value = "0";
                }
                cachekey = "PISEnable_" + entitycode;
                if (Cache[cachekey] == null)
                {
                    EnablePayerValidatorRoleBAL.isPayerPlatformEnable(entitycode);
                }
                bool isPISEnable = (bool)Cache[cachekey];
                if (isPISEnable)
                {
                    GridCardDatafill();
                    TR_BalanceSumAssured.Visible = true;
                    TR_BalanceSumAssured1.Visible = true;
                    // string submission_time = drpatientinfo["DATETIME1"].ToString();
                    string submission_time = lbladmittime.Text.ToString();
                    string[] Balance_SumAssured = objMemberBAL.CalculateSumAssured(cardno, tpaid, entitycode, submission_time);

                    LblMember_PolicyValid.Text = Balance_SumAssured[0];

                    LblPreAuthCount.Text = Balance_SumAssured[4];
                    LblClaim.Text = Balance_SumAssured[5];

                    //lblRemAmt.Text = Convert.ToString(Balance_SumAssured[3]);
                    //TxtHidRemAmt.Value = Convert.ToString(Balance_SumAssured[3]);

                    double preauthAmount = 0;
                    double balanceAmount = 0;
                    if (double.TryParse(drpatientinfo["TOTALAPPAMOUNT"].ToString(), out preauthAmount))
                    { }
                    if (double.TryParse(drpatientinfo["CLAIMAPPAMOUNT"].ToString(), out claimappAmount))
                    { }
                    if (double.TryParse(Balance_SumAssured[3], out balanceAmount))
                    { }
                    if (claimappAmount > 0)
                    {
                        lblRemAmt.Text = Convert.ToString(balanceAmount + " + " + claimappAmount);
                        TxtHidRemAmt.Value = Convert.ToString(balanceAmount + claimappAmount);
                    }
                    else
                    {
                        lblRemAmt.Text = Convert.ToString(balanceAmount + " + " + preauthAmount);
                        TxtHidRemAmt.Value = Convert.ToString(balanceAmount + preauthAmount);
                    }


                    if (cardno.Length < 3)
                    {
                        LBFindCardData.Visible = false;
                    }
                    if (tpaid.Length < 3)
                    {
                        HLFindIdData.Visible = false;
                    }
                    else
                    {
                        if ((objHelperBAL.CheckBlackList(tpaid)) || tpaid.Contains(":"))
                        {
                            HLFindIdData.Visible = false;
                        }
                        else
                        {
                            HLFindIdData.NavigateUrl = QueryStringModule.Encrypt("~/Payer/PayerMemberInfo.aspx?memberid=" + tpaid + "&sid=000&POLICYNO=" + cardno);
                        }
                    }
                }
                else
                {
                    LBFindCardData.Visible = false;
                    HLFindIdData.Visible = false;
                    if (double.TryParse(drpatientinfo["CLAIMAPPAMOUNT"].ToString(), out claimappAmount))
                    { }
                    claimappAmount = claimappAmount;
                }

                objClaimHistoryTableBO = new ClaimHistoryTableBO();
                objClaimHistoryTableBO = objClaimsBAL.GetSelectedClaimHistoryData(DP_refno, historyid);
                if (objClaimHistoryTableBO != null)
                {
                    txtappinwords.Text = objClaimHistoryTableBO.CLAIMAPPAMTINWORDS.ToString();
                    txtappamount.Text = objClaimHistoryTableBO.CLAIMAPPAMOUNT.ToString();
                    LBLauthNo.Text = objClaimHistoryTableBO.CLAIMNUM.ToString();
                    txtothercaps.Text = objClaimHistoryTableBO.CLAIM_OTHERS.ToString();
                    txtaremarks.Text = objClaimHistoryTableBO.CLAIM_REMARKS.ToString();
                    txtrrent.Text = objClaimHistoryTableBO.CLAIM_ROOMRENT.ToString();
                    LblStatus.Text = objClaimHistoryTableBO.CLAIMSTATUS.ToString();
                    txtdfee.Text = objClaimHistoryTableBO.CLAIM_CAPDOCFEE.ToString();
                    llblappname.Text = objClaimHistoryTableBO.CLAIMAPPROVER.ToString();
                    //Added by Raj Sharma: Discharge date issue 
                    Label1.Text = objClaimHistoryTableBO.DISCHARGEDATE.ToString();
                    //End
                    lblFollowupDate.Text = objClaimHistoryTableBO.FOLLOWUPDATE.ToString();
                    lblTreatmentType.Text = objClaimHistoryTableBO.TREATMENT_TYPE.ToString();
                    lblSurgeryDate.Text = objClaimHistoryTableBO.SURGERYDATE.ToString();

                    chkFirstSubmitTime_APVR.Checked = objClaimHistoryTableBO.Verify_FirstPreAuthSubmit_APVR.ToString().Equals("Y") ? true : false;
                    chkFirstSubmitTime_CMO.Checked = objClaimHistoryTableBO.Verify_FirstPreAuthSubmit_CMO.ToString().Equals("Y") ? true : false;
                    chkFirstSubmitTime_CH.Checked = objClaimHistoryTableBO.Verify_FirstPreAuthSubmit_CH.ToString().Equals("Y") ? true : false;
                    lbldoctor1.Text = objClaimHistoryTableBO.TREATDOCTOR1;
                    lblDocDesign1.Text = objClaimHistoryTableBO.TREATDOCTOR_DESIGN1;
                    lblregistrationno1.Text = objClaimHistoryTableBO.DOCREGNO1;
                    lbldphone1.Text = objClaimHistoryTableBO.DOCPHNNO1;
                    lbldoctor2.Text = objClaimHistoryTableBO.TREATDOCTOR2;
                    lblDocDesign2.Text = objClaimHistoryTableBO.TREATDOCTOR_DESIGN2;
                    lblregistrationno2.Text = objClaimHistoryTableBO.DOCREGNO2;
                    lbldphone2.Text = objClaimHistoryTableBO.DOCPHNNO2;
                    lbldoctor3.Text = objClaimHistoryTableBO.TREATDOCTOR3;
                    lblDocDesign3.Text = objClaimHistoryTableBO.TREATDOCTOR_DESIGN3;
                    lblregistrationno3.Text = objClaimHistoryTableBO.DOCREGNO3;
                    lbldphone3.Text = objClaimHistoryTableBO.DOCPHNNO3;
                    lblHighendDrug.Text = objClaimHistoryTableBO.HIGHENDDRUG;
                    lblInvestigation.Text = objClaimHistoryTableBO.INVESTIGATION;
                    lblAppHighenddrugApprovalAmt.Text = objClaimHistoryTableBO.HIGHENDDRUG_APPROVAL_AMOUNT;
                    lblAppInvestigationApprovalAmt.Text = objClaimHistoryTableBO.INVESTIGATION_APPROVAL_AMOUNT;
                    lblAppTotalClaimPackage.Text = objClaimHistoryTableBO.TOTAL_CLAIM_PACKAGE_COST_AP;


                    if (entitytype1 == "T")
                    {
                        //string pkgrate = "";
                        if (objClaimHistoryTableBO.PACKAGE_PROC1_AP.Length > 2)
                        {
                            TR_PackageApprove.Visible = true;

                            TxtPackageAP.Text = objClaimHistoryTableBO.PACKAGE_PROC1_AP;
                            TxtSelrateAP.Text = objClaimHistoryTableBO.PACKAGE_PROC1_RATE_AP;
                            txtPackage_CountAP.Text = objClaimHistoryTableBO.PACKAGE_PROC1_NOOFSTAY_AP;
                            lblPackage_SubTotalAP.Text = objClaimHistoryTableBO.PACKAGE_PROC1_SUB_TOTAL_AP;
                            hidPackage_NoofStayAP.Value = objClaimHistoryTableBO.PACKAGE_PROC1_NOOFSTAY_FLAG_AP;
                        }
                        if (objClaimHistoryTableBO.PACKAGE_PROC2_AP.Length > 2)
                        {
                            TR_Package1AP.Visible = true;
                            TxtPackage1AP.Text = objClaimHistoryTableBO.PACKAGE_PROC2_AP;
                            TxtSelrate1AP.Text = objClaimHistoryTableBO.PACKAGE_PROC2_RATE_AP;
                            txtPackage1_CountAP.Text = objClaimHistoryTableBO.PACKAGE_PROC2_NOOFSTAY_AP;
                            lblPackage1_SubTotalAP.Text = objClaimHistoryTableBO.PACKAGE_PROC2_SUB_TOTAL_AP;
                            hidPackage1_NoofStayAP.Value = objClaimHistoryTableBO.PACKAGE_PROC2_NOOFSTAY_FLAG_AP;
                        }
                        if (objClaimHistoryTableBO.PACKAGE_PROC3_AP.Length > 2)
                        {
                            TR_Package2AP.Visible = true;
                            TxtPackage2AP.Text = objClaimHistoryTableBO.PACKAGE_PROC3_AP;
                            TxtSelrate2AP.Text = objClaimHistoryTableBO.PACKAGE_PROC3_RATE_AP;
                            txtPackage2_CountAP.Text = objClaimHistoryTableBO.PACKAGE_PROC3_NOOFSTAY_AP;
                            lblPackage2_SubTotalAP.Text = objClaimHistoryTableBO.PACKAGE_PROC3_SUB_TOTAL_AP;
                            hidPackage3_NoofStayAP.Value = objClaimHistoryTableBO.PACKAGE_PROC2_NOOFSTAY_FLAG_AP;
                        }
                        if (objClaimHistoryTableBO.PACKAGE_PROC4_AP.ToString().Length > 2)
                        {
                            TR_Package3AP.Visible = true;
                            TxtPackage3AP.Text = objClaimHistoryTableBO.PACKAGE_PROC4_AP;
                            TxtSelrate3AP.Text = objClaimHistoryTableBO.PACKAGE_PROC4_RATE_AP;
                            txtPackage3_CountAP.Text = objClaimHistoryTableBO.PACKAGE_PROC4_NOOFSTAY_AP;
                            lblPackage3_SubTotalAP.Text = objClaimHistoryTableBO.PACKAGE_PROC4_SUB_TOTAL_AP;
                            hidPackage4_NoofStayAP.Value = objClaimHistoryTableBO.PACKAGE_PROC4_NOOFSTAY_FLAG_AP;
                        }
                        if (objClaimHistoryTableBO.PACKAGE_PROC4_AP.Length > 2)
                        {
                            TR_Package4AP.Visible = true;
                            TxtPackage4AP.Text = objClaimHistoryTableBO.PACKAGE_PROC5_AP;
                            TxtSelrate4AP.Text = objClaimHistoryTableBO.PACKAGE_PROC5_RATE_AP;
                            txtPackage4_CountAP.Text = objClaimHistoryTableBO.PACKAGE_PROC5_NOOFSTAY_AP;
                            lblPackage4_SubTotalAP.Text = objClaimHistoryTableBO.PACKAGE_PROC5_SUB_TOTAL_AP;
                            hidPackage4_NoofStayAP.Value = objClaimHistoryTableBO.PACKAGE_PROC4_NOOFSTAY_FLAG_AP;
                        }
                    }
                }

                string entitytype = Session["entitytype"].ToString();
                string userRole = Session["userRole"].ToString();

                if (entitytype == "H")
                {
                    TR_PackageApprove.Visible = false;
                }

                if ((LblStatus.Text.Contains("DENIED") || LblStatus.Text.Contains("NEED MORE INFO")) && entitytype == "H")
                {
                    //if ((LblStatus.Text.Contains("NEED MORE INFO")) && entitytype == "H")
                    //{
                    if (Request.QueryString["historyid"] == null)
                    {
                        BtnSubmit.Visible = true;
                    }
                }
                else if ((LblStatus.Text.Contains("DENIED") || LblStatus.Text.Contains("NEED MORE INFO")) && entitytype == "T" && userRole.Contains("Payer Viewer"))
                {
                    if (Request.QueryString["historyid"] == null)
                    {
                        BtnSubmit.Visible = true;
                    }
                }

                string principal_diag = "";
                string differ_diag = "";

                objTpaClaimInfoBO = new TpaClaimInfoBO();
                objTpaClaimInfoBO = objClaimsBAL.GetTpaClaimDetails(DP_refno);
                if (objTpaClaimInfoBO != null)
                {
                    FODateTB.Text = objTpaClaimInfoBO.FO_DATE.ToString();
                    TextBox9.Text = objTpaClaimInfoBO.PATIENTSTATUS.ToString();
                    principal_diag = objTpaClaimInfoBO.PR_DIAGNOSIS.ToString();
                    differ_diag = objTpaClaimInfoBO.OTHER_DIAGNOSIS.ToString();

                    TextBox13.Text = objTpaClaimInfoBO.PROCEDURECODE.ToString();
                    TextBox15.Text = objTpaClaimInfoBO.PROCEDUREDESC.ToString();
                    TextBox14.Text = objTpaClaimInfoBO.PR_PAIDAMOUNT.ToString();
                    //Commented by Raj Sharma : Discharge Date
                    //Label1.Text = objTpaClaimInfoBO.DISCHARGEDATE.ToString();
                    //End
                }

                //extended Claims

                double result;
                double[] sum = new double[7];
                double[] sumPay = new double[7];
                double[] sumNPay = new double[7];
                Label[] Details = new Label[] { TextBox16, TextBox18, TextBox20, TextBox22, TextBox24, TextBox26, TextBox28, TextBox30, TextBox32, TextBox34, TextBox36, TextBox38, TextBox40, TextBox42, TextBox44, TextBox46, TextBox48, TextBox50, TextBox52, TextBox54, TextBox56, TextBox58, TextBox60, TextBox62, TextBox64, TextBox66, TextBox68, TextBox70, TextBox72, TextBox74, TextBox76, TextBox78, TextBox80, TextBox82, TextBox84, TextBox86, TextBox88, TextBox90, TextBox92, TextBox94, TextBox96, TextBox98, TextBox100, TextBox102, TextBox104, TextBox106, TextBox108, TextBox110, TextBox112, TextBox114, TextBox116, TextBox118, TextBox120, TextBox122, TextBox124, TextBox126, TextBox128, TextBox130, TextBox132, TextBox134, TextBox136, TextBox138, TextBox140, TextBox142, TextBox144, TextBox146 };
                Label[] BillAmnt = new Label[] { TextBox17, TextBox19, TextBox21, TextBox23, TextBox25, TextBox27, TextBox29, TextBox31, TextBox33, TextBox35, TextBox37, TextBox39, TextBox41, TextBox43, TextBox45, TextBox47, TextBox49, TextBox51, TextBox53, TextBox55, TextBox57, TextBox59, TextBox61, TextBox63, TextBox65, TextBox67, TextBox69, TextBox71, TextBox73, TextBox75, TextBox77, TextBox79, TextBox81, TextBox83, TextBox85, TextBox87, TextBox89, TextBox91, TextBox93, TextBox95, TextBox97, TextBox99, TextBox101, TextBox103, TextBox105, TextBox107, TextBox109, TextBox111, TextBox113, TextBox115, TextBox117, TextBox119, TextBox121, TextBox123, TextBox125, TextBox127, TextBox129, TextBox131, TextBox133, TextBox135, TextBox137, TextBox139, TextBox141, TextBox143, TextBox145, TextBox147, TextBox149, TextBox151, TextBox153, TextBox155, TextBox157 };
                Label[] iSPackage = new Label[] { RadioButtonList1, RadioButtonList2, RadioButtonList3, RadioButtonList4, RadioButtonList5, RadioButtonList6, RadioButtonList7, RadioButtonList8, RadioButtonList9, RadioButtonList10, RadioButtonList11, RadioButtonList12, RadioButtonList13, RadioButtonList14, RadioButtonList15, RadioButtonList16, RadioButtonList17, RadioButtonList18, RadioButtonList19, RadioButtonList20, RadioButtonList21, RadioButtonList22, RadioButtonList23, RadioButtonList24, RadioButtonList25, RadioButtonList26, RadioButtonList27, RadioButtonList28, RadioButtonList29, RadioButtonList30, RadioButtonList31, RadioButtonList32, RadioButtonList33, RadioButtonList34, RadioButtonList35, RadioButtonList36, RadioButtonList37, RadioButtonList38, RadioButtonList39, RadioButtonList40, RadioButtonList41, RadioButtonList42, RadioButtonList43, RadioButtonList44, RadioButtonList45, RadioButtonList46, RadioButtonList47, RadioButtonList48, RadioButtonList49, RadioButtonList50, RadioButtonList51, RadioButtonList52, RadioButtonList53, RadioButtonList54, RadioButtonList55, RadioButtonList56, RadioButtonList57, RadioButtonList58, RadioButtonList59, RadioButtonList60, RadioButtonList61, RadioButtonList62, RadioButtonList63, RadioButtonList64, RadioButtonList65, RadioButtonList66 };
                Label[] PkgConf = new Label[] { RadioButtonList72, RadioButtonList73, RadioButtonList74, RadioButtonList75, RadioButtonList76, RadioButtonList77, RadioButtonList78, RadioButtonList79, RadioButtonList80, RadioButtonList81, RadioButtonList82, RadioButtonList83, RadioButtonList84, RadioButtonList85, RadioButtonList86, RadioButtonList87, RadioButtonList88, RadioButtonList89, RadioButtonList90, RadioButtonList91, RadioButtonList92, RadioButtonList93, RadioButtonList94, RadioButtonList95, RadioButtonList96, RadioButtonList97, RadioButtonList98, RadioButtonList99, RadioButtonList100, RadioButtonList101, RadioButtonList102, RadioButtonList103, RadioButtonList104, RadioButtonList105, RadioButtonList106, RadioButtonList107, RadioButtonList108, RadioButtonList109, RadioButtonList110, RadioButtonList111, RadioButtonList112, RadioButtonList113, RadioButtonList114, RadioButtonList115, RadioButtonList116, RadioButtonList117, RadioButtonList118, RadioButtonList119, RadioButtonList120, RadioButtonList121, RadioButtonList122, RadioButtonList123, RadioButtonList124, RadioButtonList125, RadioButtonList126, RadioButtonList127, RadioButtonList128, RadioButtonList129, RadioButtonList130, RadioButtonList131, RadioButtonList132, RadioButtonList133, RadioButtonList134, RadioButtonList135, RadioButtonList136, RadioButtonList137 };
                Label[] Payable = new Label[] { TextBox166, TextBox169, TextBox172, TextBox175, TextBox178, TextBox181, TextBox184, TextBox187, TextBox190, TextBox193, TextBox196, TextBox199, TextBox202, TextBox205, TextBox208, TextBox211, TextBox214, TextBox217, TextBox220, TextBox223, TextBox226, TextBox229, TextBox232, TextBox235, TextBox238, TextBox241, TextBox244, TextBox247, TextBox250, TextBox253, TextBox256, TextBox259, TextBox262, TextBox265, TextBox268, TextBox271, TextBox274, TextBox277, TextBox280, TextBox283, TextBox286, TextBox289, TextBox292, TextBox295, TextBox298, TextBox301, TextBox304, TextBox307, TextBox310, TextBox313, TextBox316, TextBox319, TextBox322, TextBox325, TextBox328, TextBox331, TextBox334, TextBox337, TextBox340, TextBox343, TextBox346, TextBox349, TextBox352, TextBox355, TextBox358, TextBox361, TextBox364, TextBox367, TextBox370, TextBox373, TextBox376 };
                Label[] NPayable = new Label[] { TextBox167, TextBox170, TextBox173, TextBox176, TextBox179, TextBox182, TextBox185, TextBox188, TextBox191, TextBox194, TextBox197, TextBox200, TextBox203, TextBox206, TextBox209, TextBox212, TextBox215, TextBox218, TextBox221, TextBox224, TextBox227, TextBox230, TextBox233, TextBox236, TextBox239, TextBox242, TextBox245, TextBox248, TextBox251, TextBox254, TextBox257, TextBox260, TextBox263, TextBox266, TextBox269, TextBox272, TextBox275, TextBox278, TextBox281, TextBox284, TextBox287, TextBox290, TextBox293, TextBox296, TextBox299, TextBox302, TextBox305, TextBox308, TextBox311, TextBox314, TextBox317, TextBox320, TextBox323, TextBox326, TextBox329, TextBox332, TextBox335, TextBox338, TextBox341, TextBox344, TextBox347, TextBox350, TextBox353, TextBox356, TextBox359, TextBox362, TextBox365, TextBox368, TextBox371, TextBox374, TextBox377 };
                Label[] PRemarks = new Label[] { TextBox168, TextBox171, TextBox174, TextBox177, TextBox180, TextBox183, TextBox186, TextBox189, TextBox192, TextBox195, TextBox198, TextBox201, TextBox204, TextBox207, TextBox210, TextBox213, TextBox216, TextBox219, TextBox222, TextBox225, TextBox228, TextBox231, TextBox234, TextBox237, TextBox240, TextBox243, TextBox246, TextBox249, TextBox252, TextBox255, TextBox258, TextBox261, TextBox264, TextBox267, TextBox270, TextBox273, TextBox276, TextBox279, TextBox282, TextBox285, TextBox288, TextBox291, TextBox294, TextBox297, TextBox300, TextBox303, TextBox306, TextBox309, TextBox312, TextBox315, TextBox318, TextBox321, TextBox324, TextBox327, TextBox330, TextBox333, TextBox336, TextBox339, TextBox342, TextBox345, TextBox348, TextBox351, TextBox354, TextBox357, TextBox360, TextBox363 };
                HtmlTableRow[] trow = new HtmlTableRow[] { TR1, TR2, TR3, TR4, TR5, TR6, TR7, TR8, TR9, TR10, TR11, TR12, TR13, TR14, TR15, TR16, TR17, TR18, TR19, TR20, TR21, TR22, TR23, TR24, TR25, TR26, TR27, TR28, TR29, TR30, TR31, TR32, TR33, TR34, TR35, TR36, TR37, TR38, TR39, TR40, TR41, TR42, TR43, TR44, TR45, TR46, TR47, TR48, TR49, TR50, TR51, TR52, TR53, TR54, TR55, TR56, TR57, TR58, TR59, TR60, TR61, TR62, TR63, TR64, TR65, TR66, TR67, TR68, TR69, TR70, TR71 };
                Label[] BillTot = new Label[] { Label2, Label3, Label4, Label5, Label6, Label7, Label8 };
                Label[] BillPayable = new Label[] { TextBox384, TextBox385, TextBox386, TextBox387, TextBox388, TextBox389, TextBox390 };

                Label[] BillNPayable = new Label[] { LblNonPay1, LblNonPay2, LblNonPay3, LblNonPay4, LblNonPay5, LblNonPay6, LblNonPay7 };

                HtmlTableRow[] totrow = new HtmlTableRow[] { TRow1, TRow2, TRow3, TRow4, TRow5, TRow6, TRow7 };
                HtmlTableRow[] headerrow = new HtmlTableRow[] { header1, header2, header3, header4, header5, header6, header7 };

                string sql = "";
                string QueryStringHistoryid = "";
                if (Request.QueryString["historyid"] != null)
                {
                    QueryStringHistoryid = QueryStringModule.DecryptParam("historyid", Convert.ToString(Request.QueryString["historyid"]).Trim());
                }
                else
                {
                    QueryStringHistoryid = null;
                }

                dt1 = objClaimsBAL.GetAllExtendedClaims_RTA(DP_refno, historyid, QueryStringHistoryid);
                odr = dt1.NewRow();
                if (dt1.Rows.Count > 0)
                {
                    odr = dt1.Rows[0];
                    principal_diag += Convert.ToString(odr["PRINCIPAL_DIAG"]);
                    differ_diag += Convert.ToString(odr["DIFFERENTIAL_DIAG"]);

                    TextBox12.Text = Convert.ToString(odr["Finaldiag"]);
                    // TextBox381.Text = Convert.ToString(odr["pkgname_code"]);
                    PrRemarks.Text = Convert.ToString(odr["provider_remrks"]);
                    LblDischargeType.Text = Convert.ToString(odr["DISCHARGE_TYPE"]);
                    TextBox164.Text = Convert.ToString(odr["TOTALPKG"]);
                    TextBox148.Text = Convert.ToString(odr["ADDITIONAL1_DETAIL"]);
                    TextBox150.Text = Convert.ToString(odr["ADDITIONAL2_DETAIL"]);
                    TextBox152.Text = Convert.ToString(odr["ADDITIONAL3_DETAIL"]);
                    TextBox154.Text = Convert.ToString(odr["ADDITIONAL4_DETAIL"]);
                    TextBox156.Text = Convert.ToString(odr["ADDITIONAL5_DETAIL"]);

                    double add_billamt1 = 0;
                    double add_billamt2 = 0;
                    double add_billamt3 = 0;
                    double add_billamt4 = 0;
                    double add_billamt5 = 0;
                    double CmmtApprclaimAmount = 0;
                    if (double.TryParse(odr["COMMTAPPAMOUNT"].ToString(), out CmmtApprclaimAmount))
                    { }
                    lblCmmtAprAmntvalue.Text = CmmtApprclaimAmount.ToString();

                    if (entitytype == "H")
                    {
                        lblCmmtAprAmtHospvalue.Text = CmmtApprclaimAmount.ToString();
                    }

                    if (double.TryParse(odr["ADDITIONAL1_BILLAMNT"].ToString(), out add_billamt1))
                    {

                    }
                    if (double.TryParse(odr["ADDITIONAL2_BILLAMNT"].ToString(), out add_billamt2))
                    {

                    }
                    if (double.TryParse(odr["ADDITIONAL3_BILLAMNT"].ToString(), out add_billamt3))
                    {

                    }
                    if (double.TryParse(odr["ADDITIONAL4_BILLAMNT"].ToString(), out add_billamt4))
                    {

                    }
                    if (double.TryParse(odr["ADDITIONAL5_BILLAMNT"].ToString(), out add_billamt5))
                    {

                    }
                    TextBox149.Text = Convert.ToString(add_billamt1);
                    TextBox151.Text = Convert.ToString(add_billamt2);
                    TextBox153.Text = Convert.ToString(add_billamt3);
                    TextBox155.Text = Convert.ToString(add_billamt4);
                    TextBox157.Text = Convert.ToString(add_billamt5);
                    if (Convert.ToString(odr["ADDITIONAL1_ISPKG"]) == "Y")
                    {
                        RadioButtonList67.Text = "YES";
                    }
                    else if (Convert.ToString(odr["ADDITIONAL1_ISPKG"]) == "N")
                    {
                        RadioButtonList67.Text = "NO";
                    }

                    if (Convert.ToString(odr["ADDITIONAL2_ISPKG"]) == "Y")
                    {
                        RadioButtonList68.Text = "YES";
                    }
                    else if (Convert.ToString(odr["ADDITIONAL2_ISPKG"]) == "N")
                    {
                        RadioButtonList68.Text = "NO";
                    }

                    if (Convert.ToString(odr["ADDITIONAL3_ISPKG"]) == "Y")
                    {
                        RadioButtonList69.Text = "YES";
                    }
                    else if (Convert.ToString(odr["ADDITIONAL3_ISPKG"]) == "N")
                    {
                        RadioButtonList69.Text = "NO";
                    }

                    if (Convert.ToString(odr["ADDITIONAL4_ISPKG"]) == "Y")
                    {
                        RadioButtonList70.Text = "YES";
                    }
                    else if (Convert.ToString(odr["ADDITIONAL4_ISPKG"]) == "N")
                    {
                        RadioButtonList70.Text = "NO";
                    }

                    if (Convert.ToString(odr["ADDITIONAL5_ISPKG"]) == "Y")
                    {
                        RadioButtonList71.Text = "YES";
                    }
                    else if (Convert.ToString(odr["ADDITIONAL5_ISPKG"]) == "N")
                    {
                        RadioButtonList71.Text = "NO";
                    }

                    //Confirmation
                    if (Convert.ToString(odr["ADDITIONAL1_PKGCONF"]) == "Y")
                    {
                        RadioButtonList138.Text = "YES";
                    }
                    else if (Convert.ToString(odr["ADDITIONAL1_PKGCONF"]) == "N")
                    {
                        RadioButtonList138.Text = "NO";
                    }

                    if (Convert.ToString(odr["ADDITIONAL2_PKGCONF"]) == "Y")
                    {
                        RadioButtonList139.Text = "YES";
                    }
                    else if (Convert.ToString(odr["ADDITIONAL2_PKGCONF"]) == "N")
                    {
                        RadioButtonList139.Text = "NO";
                    }

                    if (Convert.ToString(odr["ADDITIONAL3_PKGCONF"]) == "Y")
                    {
                        RadioButtonList140.Text = "YES";
                    }
                    else if (Convert.ToString(odr["ADDITIONAL3_PKGCONF"]) == "N")
                    {
                        RadioButtonList140.Text = "NO";
                    }

                    if (Convert.ToString(odr["ADDITIONAL4_PKGCONF"]) == "Y")
                    {
                        RadioButtonList141.Text = "YES";
                    }
                    else if (Convert.ToString(odr["ADDITIONAL4_PKGCONF"]) == "N")
                    {
                        RadioButtonList141.Text = "NO";
                    }

                    if (Convert.ToString(odr["ADDITIONAL5_PKGCONF"]) == "Y")
                    {
                        RadioButtonList142.Text = "YES";
                    }
                    else if (Convert.ToString(odr["ADDITIONAL5_PKGCONF"]) == "N")
                    {
                        RadioButtonList142.Text = "NO";
                    }
                    //Amount Payable
                    double add_PAYABLE1 = 0;
                    double add_PAYABLE2 = 0;
                    double add_PAYABLE3 = 0;
                    double add_PAYABLE4 = 0;
                    double add_PAYABLE5 = 0;

                    if (double.TryParse(odr["ADDITIONAL1_PAYABLE"].ToString(), out add_PAYABLE1))
                    {

                    }
                    if (double.TryParse(odr["ADDITIONAL2_PAYABLE"].ToString(), out add_PAYABLE2))
                    {

                    }
                    if (double.TryParse(odr["ADDITIONAL3_PAYABLE"].ToString(), out add_PAYABLE3))
                    {

                    }
                    if (double.TryParse(odr["ADDITIONAL4_PAYABLE"].ToString(), out add_PAYABLE4))
                    {

                    }
                    if (double.TryParse(odr["ADDITIONAL5_PAYABLE"].ToString(), out add_PAYABLE5))
                    {

                    }
                    TextBox364.Text = Convert.ToString(add_PAYABLE1);
                    TextBox367.Text = Convert.ToString(add_PAYABLE2);
                    TextBox370.Text = Convert.ToString(add_PAYABLE3);
                    TextBox373.Text = Convert.ToString(add_PAYABLE4);
                    TextBox376.Text = Convert.ToString(add_PAYABLE5);
                    //Amount Not Payable
                    double add_NPAYABLE1 = 0;
                    double add_NPAYABLE2 = 0;
                    double add_NPAYABLE3 = 0;
                    double add_NPAYABLE4 = 0;
                    double add_NPAYABLE5 = 0;

                    if (double.TryParse(odr["ADDITIONAL1_NPAYABLE"].ToString(), out add_NPAYABLE1))
                    {

                    }
                    if (double.TryParse(odr["ADDITIONAL2_NPAYABLE"].ToString(), out add_NPAYABLE2))
                    {

                    }
                    if (double.TryParse(odr["ADDITIONAL3_NPAYABLE"].ToString(), out add_NPAYABLE3))
                    {

                    }
                    if (double.TryParse(odr["ADDITIONAL4_NPAYABLE"].ToString(), out add_NPAYABLE4))
                    {

                    }
                    if (double.TryParse(odr["ADDITIONAL5_NPAYABLE"].ToString(), out add_NPAYABLE5))
                    {

                    }
                    TextBox365.Text = Convert.ToString(add_NPAYABLE1);
                    TextBox368.Text = Convert.ToString(add_NPAYABLE2);
                    TextBox371.Text = Convert.ToString(add_NPAYABLE3);
                    TextBox374.Text = Convert.ToString(add_NPAYABLE4);
                    TextBox377.Text = Convert.ToString(add_NPAYABLE5);

                    TextBox366.Text = Convert.ToString(odr["ADDITIONAL1_PREMARKS"]);
                    TextBox369.Text = Convert.ToString(odr["ADDITIONAL2_PREMARKS"]);
                    TextBox372.Text = Convert.ToString(odr["ADDITIONAL3_PREMARKS"]);
                    TextBox375.Text = Convert.ToString(odr["ADDITIONAL4_PREMARKS"]);
                    TextBox378.Text = Convert.ToString(odr["ADDITIONAL5_PREMARKS"]);

                    TextBox158.Text = Convert.ToString(odr["ADDITIONAL1_DESC"]);
                    TextBox159.Text = Convert.ToString(odr["ADDITIONAL2_DESC"]);
                    TextBox160.Text = Convert.ToString(odr["ADDITIONAL3_DESC"]);
                    TextBox161.Text = Convert.ToString(odr["ADDITIONAL4_DESC"]);
                    TextBox162.Text = Convert.ToString(odr["ADDITIONAL5_DESC"]);

                    TextBox163.Text = Convert.ToString(odr["BILLTOT"]);
                    TextBox164.Text = Convert.ToString(odr["TOTALPKG"]);
                    //TextBox165.Text = Convert.ToString(odr["PKGNAME_CODE"]);
                    string pkgrate = "";
                    if (odr["PKGNAME_CODE"].ToString().Length > 2)
                    {
                        //Added By Raj Sharma on 25-10-2013 : High end 
                        ViewState["PKGNAME_CODE"] = odr["PKGNAME_CODE"].ToString();
                        ViewState["PACKAGE_PRO"] = odr["pkgname_code"].ToString();
                        ViewState["PACKAGE_RATE"] = odr["PACKAGE_RATE1"].ToString();
                        //End
                        pkgrate += odr["PKGNAME_CODE"].ToString() + " : " + odr["PACKAGE_RATE1"].ToString() + " : " + odr["PACKAGE_PRO_NOOFSTAY"].ToString() + " : " + odr["PACKAGE_PRO_SUB_TOTAL"].ToString();

                        TxtPackage.Text = odr["PKGNAME_CODE"].ToString();
                        TxtSelrate.Text = odr["PACKAGE_RATE1"].ToString();
                        txtPackage_Count.Text = odr["PACKAGE_PRO_NOOFSTAY"].ToString();
                        lblPackage_SubTotal.Text = odr["PACKAGE_PRO_SUB_TOTAL"].ToString();
                        hidPackage_NoofStay.Value = odr["PACKAGE_PRO_NOOFSTAY_FLAG"].ToString();
                    }
                    if (odr["PACKAGE_PROC2"].ToString().Length > 2)
                    {
                        //Added By Raj Sharma on 25-10-2013 : High end 
                        ViewState["PACKAGE_PROC2"] = odr["PACKAGE_PROC2"].ToString();
                        ViewState["PACKAGE_RATE2"] = odr["PACKAGE_RATE2"].ToString();
                        //End
                        pkgrate += "<br />" + odr["PACKAGE_PROC2"].ToString() + " : " + odr["PACKAGE_RATE2"].ToString() + " : " + odr["PACKAGE_PROC2_NOOFSTAY"].ToString() + " : " + odr["PACKAGE_PROC2_SUB_TOTAL"].ToString(); ;

                        TR_Package2.Visible = true;
                        TxtPackage1.Text = odr["PACKAGE_PROC2"].ToString();
                        TxtSelrate1.Text = odr["PACKAGE_RATE2"].ToString();
                        txtPackage1_Count.Text = odr["PACKAGE_PROC2_NOOFSTAY"].ToString();
                        lblPackage1_SubTotal.Text = odr["PACKAGE_PROC2_SUB_TOTAL"].ToString();
                        hidPackage1_NoofStay.Value = odr["PACKAGE_PROC2_NOOFSTAY_FLAG"].ToString();
                    }
                    if (odr["PACKAGE_PROC3"].ToString().Length > 2)
                    {
                        //Added By Raj Sharma on 25-10-2013 : High end 
                        ViewState["PACKAGE_PROC3"] = odr["PACKAGE_PROC3"].ToString();
                        ViewState["PACKAGE_RATE3"] = odr["PACKAGE_RATE3"].ToString();
                        //End
                        pkgrate += "<br />" + odr["PACKAGE_PROC3"].ToString() + " : " + odr["PACKAGE_RATE3"].ToString() + " : " + odr["PACKAGE_PROC3_NOOFSTAY"].ToString() + " : " + odr["PACKAGE_PROC3_SUB_TOTAL"].ToString(); ;

                        TR_Package3.Visible = true;
                        TxtPackage2.Text = odr["PACKAGE_PROC3"].ToString();
                        TxtSelrate2.Text = odr["PACKAGE_RATE3"].ToString();
                        txtPackage2_Count.Text = odr["PACKAGE_PROC3_NOOFSTAY"].ToString();
                        lblPackage2_SubTotal.Text = odr["PACKAGE_PROC3_SUB_TOTAL"].ToString();
                        hidPackage2_NoofStay.Value = odr["PACKAGE_PROC3_NOOFSTAY_FLAG"].ToString();
                    }
                    if (odr["PACKAGE_PROC4"].ToString().Length > 2)
                    {
                        //Added By Raj Sharma on 25-10-2013 : High end 
                        ViewState["PACKAGE_PROC4"] = odr["PACKAGE_PROC4"].ToString();
                        ViewState["PACKAGE_RATE4"] = odr["PACKAGE_RATE4"].ToString();
                        //End
                        pkgrate += "<br />" + odr["PACKAGE_PROC4"].ToString() + " : " + odr["PACKAGE_RATE4"].ToString() + " : " + odr["PACKAGE_PROC4_NOOFSTAY"].ToString() + " : " + odr["PACKAGE_PROC4_SUB_TOTAL"].ToString(); ;

                        TR_Package4.Visible = true;
                        TxtPackage3.Text = odr["PACKAGE_PROC4"].ToString();
                        TxtSelrate3.Text = odr["PACKAGE_RATE4"].ToString();
                        txtPackage3_Count.Text = odr["PACKAGE_PROC4_NOOFSTAY"].ToString();
                        lblPackage3_SubTotal.Text = odr["PACKAGE_PROC4_SUB_TOTAL"].ToString();
                        hidPackage3_NoofStay.Value = odr["PACKAGE_PROC4_NOOFSTAY_FLAG"].ToString();
                    }
                    if (odr["PACKAGE_PROC5"].ToString().Length > 2)
                    {
                        //Added By Raj Sharma on 25-10-2013 : High end 
                        ViewState["PACKAGE_PROC5"] = odr["PACKAGE_PROC5"].ToString();
                        ViewState["PACKAGE_RATE5"] = odr["PACKAGE_RATE5"].ToString();
                        //End
                        pkgrate += "<br />" + odr["PACKAGE_PROC5"].ToString() + " : " + odr["PACKAGE_RATE5"].ToString() + " : " + odr["PACKAGE_PROC5_NOOFSTAY"].ToString() + " : " + odr["PACKAGE_PROC5_SUB_TOTAL"].ToString(); ;

                        TR_Package5.Visible = true;
                        TxtPackage4.Text = odr["PACKAGE_PROC5"].ToString();
                        TxtSelrate4.Text = odr["PACKAGE_RATE5"].ToString();
                        txtPackage4_Count.Text = odr["PACKAGE_PROC5_NOOFSTAY"].ToString();
                        lblPackage4_SubTotal.Text = odr["PACKAGE_PROC5_SUB_TOTAL"].ToString();
                        hidPackage4_NoofStay.Value = odr["PACKAGE_PROC5_NOOFSTAY_FLAG"].ToString();
                    }
                    if (odr["PACKAGE_PROC6"].ToString().Length > 5)
                    {
                        //Added: High end 
                        ViewState["PACKAGE_PROC6"] = odr["PACKAGE_PROC6"].ToString();
                        ViewState["PACKAGE_RATE6"] = odr["PACKAGE_RATE6"].ToString();
                        //End
                        pkgrate += "<br />" + odr["PACKAGE_PROC6"].ToString() + " : " + odr["PACKAGE_RATE6"].ToString() + " : " + odr["PACKAGE_PROC6_NOOFSTAY"].ToString() + " : " + odr["PACKAGE_PROC6_SUB_TOTAL"].ToString(); ;

                        TR_Package6.Visible = true;
                        TxtPackage5.Text = odr["PACKAGE_PROC6"].ToString();
                        TxtSelrate5.Text = odr["PACKAGE_RATE6"].ToString();
                        txtPackage5_Count.Text = odr["PACKAGE_PROC6_NOOFSTAY"].ToString();
                        lblPackage5_SubTotal.Text = odr["PACKAGE_PROC6_SUB_TOTAL"].ToString();
                        hidPackage5_NoofStay.Value = odr["PACKAGE_PROC6_NOOFSTAY_FLAG"].ToString();
                    }
                    if (odr["PACKAGE_PROC7"].ToString().Length > 6)
                    {
                        //Added: High end 			
                        ViewState["PACKAGE_PROC7"] = odr["PACKAGE_PROC7"].ToString();
                        ViewState["PACKAGE_RATE7"] = odr["PACKAGE_RATE7"].ToString();
                        //End
                        pkgrate += "<br />" + odr["PACKAGE_PROC7"].ToString() + " : " + odr["PACKAGE_RATE7"].ToString() + " : " + odr["PACKAGE_PROC7_NOOFSTAY"].ToString() + " : " + odr["PACKAGE_PROC7_SUB_TOTAL"].ToString(); ;

                        TR_Package7.Visible = true;
                        TxtPackage6.Text = odr["PACKAGE_PROC7"].ToString();
                        TxtSelrate6.Text = odr["PACKAGE_RATE7"].ToString();
                        txtPackage6_Count.Text = odr["PACKAGE_PROC7_NOOFSTAY"].ToString();
                        lblPackage6_SubTotal.Text = odr["PACKAGE_PROC7_SUB_TOTAL"].ToString();
                        hidPackage6_NoofStay.Value = odr["PACKAGE_PROC7_NOOFSTAY_FLAG"].ToString();
                    }
                    if (odr["PACKAGE_PROC8"].ToString().Length > 7)
                    {
                        //Added: High end 			
                        ViewState["PACKAGE_PROC8"] = odr["PACKAGE_PROC8"].ToString();
                        ViewState["PACKAGE_RATE8"] = odr["PACKAGE_RATE8"].ToString();
                        //End
                        pkgrate += "<br />" + odr["PACKAGE_PROC8"].ToString() + " : " + odr["PACKAGE_RATE8"].ToString() + " : " + odr["PACKAGE_PROC8_NOOFSTAY"].ToString() + " : " + odr["PACKAGE_PROC8_SUB_TOTAL"].ToString(); ;

                        TR_Package8.Visible = true;
                        TxtPackage7.Text = odr["PACKAGE_PROC8"].ToString();
                        TxtSelrate7.Text = odr["PACKAGE_RATE8"].ToString();
                        txtPackage7_Count.Text = odr["PACKAGE_PROC8_NOOFSTAY"].ToString();
                        lblPackage7_SubTotal.Text = odr["PACKAGE_PROC8_SUB_TOTAL"].ToString();
                        hidPackage7_NoofStay.Value = odr["PACKAGE_PROC8_NOOFSTAY_FLAG"].ToString();
                    }
                    if (odr["PACKAGE_PROC9"].ToString().Length > 8)
                    {
                        //Added: High end 			
                        ViewState["PACKAGE_PROC9"] = odr["PACKAGE_PROC9"].ToString();
                        ViewState["PACKAGE_RATE9"] = odr["PACKAGE_RATE9"].ToString();
                        //End
                        pkgrate += "<br />" + odr["PACKAGE_PROC9"].ToString() + " : " + odr["PACKAGE_RATE9"].ToString() + " : " + odr["PACKAGE_PROC9_NOOFSTAY"].ToString() + " : " + odr["PACKAGE_PROC9_SUB_TOTAL"].ToString(); ;

                        TR_Package9.Visible = true;
                        TxtPackage8.Text = odr["PACKAGE_PROC9"].ToString();
                        TxtSelrate8.Text = odr["PACKAGE_RATE9"].ToString();
                        txtPackage8_Count.Text = odr["PACKAGE_PROC9_NOOFSTAY"].ToString();
                        lblPackage8_SubTotal.Text = odr["PACKAGE_PROC9_SUB_TOTAL"].ToString();
                        hidPackage8_NoofStay.Value = odr["PACKAGE_PROC9_NOOFSTAY_FLAG"].ToString();
                    }
                    if (odr["PACKAGE_PROC10"].ToString().Length > 9)
                    {
                        //Added: High end 			
                        ViewState["PACKAGE_PROC10"] = odr["PACKAGE_PROC10"].ToString();
                        ViewState["PACKAGE_RATE10"] = odr["PACKAGE_RATE10"].ToString();
                        //End
                        pkgrate += "<br />" + odr["PACKAGE_PROC10"].ToString() + " : " + odr["PACKAGE_RATE10"].ToString() + " : " + odr["PACKAGE_PROC10_NOOFSTAY"].ToString() + " : " + odr["PACKAGE_PROC10_SUB_TOTAL"].ToString(); ;

                        TR_Package10.Visible = true;
                        TxtPackage9.Text = odr["PACKAGE_PROC10"].ToString();
                        TxtSelrate9.Text = odr["PACKAGE_RATE10"].ToString();
                        txtPackage9_Count.Text = odr["PACKAGE_PROC10_NOOFSTAY"].ToString();
                        lblPackage9_SubTotal.Text = odr["PACKAGE_PROC10_SUB_TOTAL"].ToString();
                        hidPackage9_NoofStay.Value = odr["PACKAGE_PROC10_NOOFSTAY_FLAG"].ToString();
                    }
                    if (odr["PACKAGE_PROC11"].ToString().Length > 10)
                    {
                        //Added: High end 			
                        ViewState["PACKAGE_PROC11"] = odr["PACKAGE_PROC11"].ToString();
                        ViewState["PACKAGE_RATE11"] = odr["PACKAGE_RATE11"].ToString();
                        //End
                        pkgrate += "<br />" + odr["PACKAGE_PROC11"].ToString() + " : " + odr["PACKAGE_RATE11"].ToString() + " : " + odr["PACKAGE_PROC11_NOOFSTAY"].ToString() + " : " + odr["PACKAGE_PROC11_SUB_TOTAL"].ToString(); ;

                        TR_Package11.Visible = true;
                        TxtPackage10.Text = odr["PACKAGE_PROC11"].ToString();
                        TxtSelrate10.Text = odr["PACKAGE_RATE11"].ToString();
                        txtPackage10_Count.Text = odr["PACKAGE_PROC11_NOOFSTAY"].ToString();
                        lblPackage10_SubTotal.Text = odr["PACKAGE_PROC11_SUB_TOTAL"].ToString();
                        hidPackage10_NoofStay.Value = odr["PACKAGE_PROC11_NOOFSTAY_FLAG"].ToString();
                    }
                    if (odr["PACKAGE_PROC12"].ToString().Length > 11)
                    {
                        //Added: High end 			
                        ViewState["PACKAGE_PROC12"] = odr["PACKAGE_PROC12"].ToString();
                        ViewState["PACKAGE_RATE12"] = odr["PACKAGE_RATE12"].ToString();
                        //End
                        pkgrate += "<br />" + odr["PACKAGE_PROC12"].ToString() + " : " + odr["PACKAGE_RATE12"].ToString() + " : " + odr["PACKAGE_PROC12_NOOFSTAY"].ToString() + " : " + odr["PACKAGE_PROC12_SUB_TOTAL"].ToString(); ;

                        TR_Package12.Visible = true;
                        TxtPackage11.Text = odr["PACKAGE_PROC12"].ToString();
                        TxtSelrate11.Text = odr["PACKAGE_RATE12"].ToString();
                        txtPackage11_Count.Text = odr["PACKAGE_PROC12_NOOFSTAY"].ToString();
                        lblPackage11_SubTotal.Text = odr["PACKAGE_PROC12_SUB_TOTAL"].ToString();
                        hidPackage11_NoofStay.Value = odr["PACKAGE_PROC12_NOOFSTAY_FLAG"].ToString();
                    }
                    if (odr["PACKAGE_PROC13"].ToString().Length > 12)
                    {
                        //Added: High end 			
                        ViewState["PACKAGE_PROC13"] = odr["PACKAGE_PROC13"].ToString();
                        ViewState["PACKAGE_RATE13"] = odr["PACKAGE_RATE13"].ToString();
                        //End
                        pkgrate += "<br />" + odr["PACKAGE_PROC13"].ToString() + " : " + odr["PACKAGE_RATE13"].ToString() + " : " + odr["PACKAGE_PROC13_NOOFSTAY"].ToString() + " : " + odr["PACKAGE_PROC13_SUB_TOTAL"].ToString(); ;

                        TR_Package13.Visible = true;
                        TxtPackage12.Text = odr["PACKAGE_PROC13"].ToString();
                        TxtSelrate12.Text = odr["PACKAGE_RATE13"].ToString();
                        txtPackage12_Count.Text = odr["PACKAGE_PROC13_NOOFSTAY"].ToString();
                        lblPackage12_SubTotal.Text = odr["PACKAGE_PROC13_SUB_TOTAL"].ToString();
                        hidPackage12_NoofStay.Value = odr["PACKAGE_PROC13_NOOFSTAY_FLAG"].ToString();
                    }
                    if (odr["PACKAGE_PROC14"].ToString().Length > 13)
                    {
                        //Added: High end 			
                        ViewState["PACKAGE_PROC14"] = odr["PACKAGE_PROC14"].ToString();
                        ViewState["PACKAGE_RATE14"] = odr["PACKAGE_RATE14"].ToString();
                        //End
                        pkgrate += "<br />" + odr["PACKAGE_PROC14"].ToString() + " : " + odr["PACKAGE_RATE14"].ToString() + " : " + odr["PACKAGE_PROC14_NOOFSTAY"].ToString() + " : " + odr["PACKAGE_PROC14_SUB_TOTAL"].ToString(); ;

                        TR_Package14.Visible = true;
                        TxtPackage13.Text = odr["PACKAGE_PROC14"].ToString();
                        TxtSelrate13.Text = odr["PACKAGE_RATE14"].ToString();
                        txtPackage13_Count.Text = odr["PACKAGE_PROC14_NOOFSTAY"].ToString();
                        lblPackage13_SubTotal.Text = odr["PACKAGE_PROC14_SUB_TOTAL"].ToString();
                        hidPackage13_NoofStay.Value = odr["PACKAGE_PROC14_NOOFSTAY_FLAG"].ToString();
                    }
                    if (odr["PACKAGE_PROC15"].ToString().Length > 14)
                    {
                        //Added: High end 			
                        ViewState["PACKAGE_PROC15"] = odr["PACKAGE_PROC15"].ToString();
                        ViewState["PACKAGE_RATE15"] = odr["PACKAGE_RATE15"].ToString();
                        //End
                        pkgrate += "<br />" + odr["PACKAGE_PROC15"].ToString() + " : " + odr["PACKAGE_RATE15"].ToString() + " : " + odr["PACKAGE_PROC15_NOOFSTAY"].ToString() + " : " + odr["PACKAGE_PROC15_SUB_TOTAL"].ToString(); ;

                        TR_Package15.Visible = true;
                        TxtPackage14.Text = odr["PACKAGE_PROC15"].ToString();
                        TxtSelrate14.Text = odr["PACKAGE_RATE15"].ToString();
                        txtPackage14_Count.Text = odr["PACKAGE_PROC15_NOOFSTAY"].ToString();
                        lblPackage14_SubTotal.Text = odr["PACKAGE_PROC15_SUB_TOTAL"].ToString();
                        hidPackage14_NoofStay.Value = odr["PACKAGE_PROC15_NOOFSTAY_FLAG"].ToString();
                    }
                    if (odr["PACKAGE_PROC16"].ToString().Length > 15)
                    {
                        //Added: High end 			
                        ViewState["PACKAGE_PROC16"] = odr["PACKAGE_PROC16"].ToString();
                        ViewState["PACKAGE_RATE16"] = odr["PACKAGE_RATE16"].ToString();
                        //End
                        pkgrate += "<br />" + odr["PACKAGE_PROC16"].ToString() + " : " + odr["PACKAGE_RATE16"].ToString() + " : " + odr["PACKAGE_PROC16_NOOFSTAY"].ToString() + " : " + odr["PACKAGE_PROC16_SUB_TOTAL"].ToString(); ;

                        TR_Package16.Visible = true;
                        TxtPackage15.Text = odr["PACKAGE_PROC16"].ToString();
                        TxtSelrate15.Text = odr["PACKAGE_RATE16"].ToString();
                        txtPackage15_Count.Text = odr["PACKAGE_PROC16_NOOFSTAY"].ToString();
                        lblPackage15_SubTotal.Text = odr["PACKAGE_PROC16_SUB_TOTAL"].ToString();
                        hidPackage15_NoofStay.Value = odr["PACKAGE_PROC16_NOOFSTAY_FLAG"].ToString();
                    }
                    if (odr["PACKAGE_PROC17"].ToString().Length > 16)
                    {
                        //Added: High end 			
                        ViewState["PACKAGE_PROC17"] = odr["PACKAGE_PROC17"].ToString();
                        ViewState["PACKAGE_RATE17"] = odr["PACKAGE_RATE17"].ToString();
                        //End
                        pkgrate += "<br />" + odr["PACKAGE_PROC17"].ToString() + " : " + odr["PACKAGE_RATE17"].ToString() + " : " + odr["PACKAGE_PROC17_NOOFSTAY"].ToString() + " : " + odr["PACKAGE_PROC17_SUB_TOTAL"].ToString(); ;

                        TR_Package17.Visible = true;
                        TxtPackage16.Text = odr["PACKAGE_PROC17"].ToString();
                        TxtSelrate16.Text = odr["PACKAGE_RATE17"].ToString();
                        txtPackage16_Count.Text = odr["PACKAGE_PROC17_NOOFSTAY"].ToString();
                        lblPackage16_SubTotal.Text = odr["PACKAGE_PROC17_SUB_TOTAL"].ToString();
                        hidPackage16_NoofStay.Value = odr["PACKAGE_PROC17_NOOFSTAY_FLAG"].ToString();
                    }
                    if (odr["PACKAGE_PROC18"].ToString().Length > 17)
                    {
                        //Added: High end 			
                        ViewState["PACKAGE_PROC18"] = odr["PACKAGE_PROC18"].ToString();
                        ViewState["PACKAGE_RATE18"] = odr["PACKAGE_RATE18"].ToString();
                        //End
                        pkgrate += "<br />" + odr["PACKAGE_PROC18"].ToString() + " : " + odr["PACKAGE_RATE18"].ToString() + " : " + odr["PACKAGE_PROC18_NOOFSTAY"].ToString() + " : " + odr["PACKAGE_PROC18_SUB_TOTAL"].ToString(); ;

                        TR_Package18.Visible = true;
                        TxtPackage17.Text = odr["PACKAGE_PROC18"].ToString();
                        TxtSelrate17.Text = odr["PACKAGE_RATE18"].ToString();
                        txtPackage17_Count.Text = odr["PACKAGE_PROC18_NOOFSTAY"].ToString();
                        lblPackage17_SubTotal.Text = odr["PACKAGE_PROC18_SUB_TOTAL"].ToString();
                        hidPackage17_NoofStay.Value = odr["PACKAGE_PROC18_NOOFSTAY_FLAG"].ToString();
                    }
                    if (odr["PACKAGE_PROC19"].ToString().Length > 18)
                    {
                        //Added: High end 			
                        ViewState["PACKAGE_PROC19"] = odr["PACKAGE_PROC19"].ToString();
                        ViewState["PACKAGE_RATE19"] = odr["PACKAGE_RATE19"].ToString();
                        //End
                        pkgrate += "<br />" + odr["PACKAGE_PROC19"].ToString() + " : " + odr["PACKAGE_RATE19"].ToString() + " : " + odr["PACKAGE_PROC19_NOOFSTAY"].ToString() + " : " + odr["PACKAGE_PROC19_SUB_TOTAL"].ToString(); ;

                        TR_Package19.Visible = true;
                        TxtPackage18.Text = odr["PACKAGE_PROC19"].ToString();
                        TxtSelrate18.Text = odr["PACKAGE_RATE19"].ToString();
                        txtPackage18_Count.Text = odr["PACKAGE_PROC19_NOOFSTAY"].ToString();
                        lblPackage18_SubTotal.Text = odr["PACKAGE_PROC19_SUB_TOTAL"].ToString();
                        hidPackage18_NoofStay.Value = odr["PACKAGE_PROC19_NOOFSTAY_FLAG"].ToString();
                    }
                    if (odr["PACKAGE_PROC20"].ToString().Length > 19)
                    {
                        //Added: High end 			
                        ViewState["PACKAGE_PROC20"] = odr["PACKAGE_PROC20"].ToString();
                        ViewState["PACKAGE_RATE20"] = odr["PACKAGE_RATE20"].ToString();
                        //End
                        pkgrate += "<br />" + odr["PACKAGE_PROC20"].ToString() + " : " + odr["PACKAGE_RATE20"].ToString() + " : " + odr["PACKAGE_PROC20_NOOFSTAY"].ToString() + " : " + odr["PACKAGE_PROC20_SUB_TOTAL"].ToString(); ;

                        TR_Package20.Visible = true;
                        TxtPackage19.Text = odr["PACKAGE_PROC20"].ToString();
                        TxtSelrate19.Text = odr["PACKAGE_RATE20"].ToString();
                        txtPackage19_Count.Text = odr["PACKAGE_PROC20_NOOFSTAY"].ToString();
                        lblPackage19_SubTotal.Text = odr["PACKAGE_PROC20_SUB_TOTAL"].ToString();
                        hidPackage19_NoofStay.Value = odr["PACKAGE_PROC20_NOOFSTAY_FLAG"].ToString();
                    }
                    TextBox165.Text = pkgrate;


                    double totalPackageRate = 0;
                    Label[] lblSubTotalCtrl = new Label[] { lblPackage_SubTotal, lblPackage1_SubTotal, lblPackage2_SubTotal, lblPackage3_SubTotal, lblPackage4_SubTotal, lblPackage5_SubTotal,
                    lblPackage6_SubTotal,lblPackage7_SubTotal,lblPackage8_SubTotal,lblPackage9_SubTotal,lblPackage10_SubTotal,
                    lblPackage11_SubTotal,lblPackage12_SubTotal,lblPackage13_SubTotal,lblPackage14_SubTotal,lblPackage15_SubTotal,
                    lblPackage16_SubTotal,lblPackage17_SubTotal,lblPackage18_SubTotal,lblPackage19_SubTotal};
                    for (int i = 0; i < lblSubTotalCtrl.Length; i++)
                    {
                        totalPackageRate += !String.IsNullOrEmpty(lblSubTotalCtrl[i].Text) ? Convert.ToDouble(lblSubTotalCtrl[i].Text) : 0;
                    }
                    txttcost.Text = Convert.ToString(totalPackageRate);

                    string pkgrateAppl = "";

                    if (odr["PACKAGEAPL_PROC1"].ToString().Length > 2)
                    {
                        pkgrateAppl += "<br />" + odr["PACKAGEAPL_PROC1"].ToString();

                    }
                    if (odr["PACKAGEAPL_PROC2"].ToString().Length > 2)
                    {
                        pkgrateAppl += "<br />" + odr["PACKAGEAPL_PROC2"].ToString();

                    }
                    if (odr["PACKAGEAPL_PROC3"].ToString().Length > 2)
                    {
                        pkgrateAppl += "<br />" + odr["PACKAGEAPL_PROC3"].ToString();

                    }
                    if (odr["PACKAGEAPL_PROC4"].ToString().Length > 2)
                    {
                        pkgrateAppl += "<br />" + odr["PACKAGEAPL_PROC4"].ToString();

                    }
                    if (odr["PACKAGEAPL_PROC5"].ToString().Length > 2)
                    {
                        pkgrateAppl += "<br />" + odr["PACKAGEAPL_PROC5"].ToString();
                    }
                    /*if (odr["PACKAGEAPL_PROC6"].ToString().Length > 2)
                    {
                        pkgrateAppl += "<br />" + odr["PACKAGEAPL_PROC6"].ToString();
                    }
                    if (odr["PACKAGEAPL_PROC7"].ToString().Length > 2)
                    {
                        pkgrateAppl += "<br />" + odr["PACKAGEAPL_PROC7"].ToString();
                    }
                    if (odr["PACKAGEAPL_PROC8"].ToString().Length > 2)
                    {
                        pkgrateAppl += "<br />" + odr["PACKAGEAPL_PROC8"].ToString();
                    }
                    if (odr["PACKAGEAPL_PROC9"].ToString().Length > 2)
                    {
                        pkgrateAppl += "<br />" + odr["PACKAGEAPL_PROC9"].ToString();
                    }
                    if (odr["PACKAGEAPL_PROC10"].ToString().Length > 2)
                    {
                        pkgrateAppl += "<br />" + odr["PACKAGEAPL_PROC10"].ToString();
                    }
                    if (odr["PACKAGEAPL_PROC11"].ToString().Length > 2)
                    {
                        pkgrateAppl += "<br />" + odr["PACKAGEAPL_PROC11"].ToString();
                    }
                    if (odr["PACKAGEAPL_PROC12"].ToString().Length > 2)
                    {
                        pkgrateAppl += "<br />" + odr["PACKAGEAPL_PROC12"].ToString();
                    }
                    if (odr["PACKAGEAPL_PROC13"].ToString().Length > 2)
                    {
                        pkgrateAppl += "<br />" + odr["PACKAGEAPL_PROC13"].ToString();
                    }
                    if (odr["PACKAGEAPL_PROC14"].ToString().Length > 2)
                    {
                        pkgrateAppl += "<br />" + odr["PACKAGEAPL_PROC14"].ToString();
                    }
                    if (odr["PACKAGEAPL_PROC15"].ToString().Length > 2)
                    {
                        pkgrateAppl += "<br />" + odr["PACKAGEAPL_PROC15"].ToString();
                    }
                    if (odr["PACKAGEAPL_PROC16"].ToString().Length > 2)
                    {
                        pkgrateAppl += "<br />" + odr["PACKAGEAPL_PROC16"].ToString();
                    }
                    if (odr["PACKAGEAPL_PROC17"].ToString().Length > 2)
                    {
                        pkgrateAppl += "<br />" + odr["PACKAGEAPL_PROC17"].ToString();
                    }
                    if (odr["PACKAGEAPL_PROC18"].ToString().Length > 2)
                    {
                        pkgrateAppl += "<br />" + odr["PACKAGEAPL_PROC18"].ToString();
                    }
                    if (odr["PACKAGEAPL_PROC19"].ToString().Length > 2)
                    {
                        pkgrateAppl += "<br />" + odr["PACKAGEAPL_PROC19"].ToString();
                    }
                    if (odr["PACKAGEAPL_PROC20"].ToString().Length > 2)
                    {
                        pkgrateAppl += "<br />" + odr["PACKAGEAPL_PROC20"].ToString();
                    }*/

                    TextBox381.Text = pkgrateAppl;
                    TextBox383.Text = Convert.ToString(odr["COPAYMNET"]);
                    TextBox382.Text = Convert.ToString(odr["PACKAGE_APL"]);

                    for (int i = 0; i < 71; i++)
                    {
                        if (i < 66)
                        {
                            Details[i].Text = Convert.ToString(odr[8 + (7 * i)]);
                            BillAmnt[i].Text = Convert.ToString(odr[9 + (7 * i)]);
                            if (Convert.ToString(odr[10 + (7 * i)]) == "Y")
                            {
                                iSPackage[i].Text = "YES";
                            }
                            if (Convert.ToString(odr[10 + (7 * i)]) == "N")
                            {
                                iSPackage[i].Text = "NO";
                            }
                            if (Convert.ToString(odr[11 + (7 * i)]) == "Y")
                            {
                                PkgConf[i].Text = "YES";
                            }
                            if (Convert.ToString(odr[11 + (7 * i)]) == "N")
                            {
                                PkgConf[i].Text = "NO";
                            }
                            Payable[i].Text = Convert.ToString(odr[12 + (7 * i)]);
                            NPayable[i].Text = Convert.ToString(odr[13 + (7 * i)]);
                            PRemarks[i].Text = Convert.ToString(odr[14 + (7 * i)]);
                        }

                        if (i >= 0 && i < 6)
                        {
                            if (double.TryParse(BillAmnt[i].Text.Trim(), out result))
                            {
                                if (BillAmnt[i].Text.Length > 0)
                                {
                                    sum[0] += Convert.ToDouble(BillAmnt[i].Text);
                                }
                            }
                            if (double.TryParse(Payable[i].Text.Trim(), out result))
                            {
                                if (Payable[i].Text.Length > 0)
                                {
                                    sumPay[0] += Convert.ToDouble(Payable[i].Text);
                                }
                            }
                            if (NPayable[i].Text.Length > 0)
                            {
                                if (double.TryParse(NPayable[i].Text.Trim(), out result))
                                {
                                    sumNPay[0] += Convert.ToDouble(NPayable[i].Text);
                                }
                            }
                        }
                        if (i >= 6 && i < 15)
                        {
                            if (double.TryParse(BillAmnt[i].Text.Trim(), out result))
                            {
                                if (BillAmnt[i].Text.Length > 0)
                                {
                                    sum[1] += Convert.ToDouble(BillAmnt[i].Text);
                                }
                            }
                            if (double.TryParse(Payable[i].Text.Trim(), out result))
                            {
                                if (Payable[i].Text.Length > 0)
                                {
                                    sumPay[1] += Convert.ToDouble(Payable[i].Text);
                                }
                            }

                            if (NPayable[i].Text.Length > 0)
                            {
                                if (double.TryParse(NPayable[i].Text.Trim(), out result))
                                {
                                    sumNPay[1] += Convert.ToDouble(NPayable[i].Text);
                                }
                            }
                        }

                        if (i >= 15 && i < 25)
                        {
                            if (double.TryParse(BillAmnt[i].Text.Trim(), out result))
                            {
                                if (BillAmnt[i].Text.Length > 0)
                                {
                                    sum[2] += Convert.ToDouble(BillAmnt[i].Text);
                                }
                            }
                            if (double.TryParse(Payable[i].Text.Trim(), out result))
                            {
                                if (Payable[i].Text.Length > 0)
                                {
                                    sumPay[2] += Convert.ToDouble(Payable[i].Text);
                                }
                            }
                            if (NPayable[i].Text.Length > 0)
                            {
                                if (double.TryParse(NPayable[i].Text.Trim(), out result))
                                {
                                    sumNPay[2] += Convert.ToDouble(NPayable[i].Text);
                                }
                            }
                        }
                        if (i >= 25 && i < 34)
                        {
                            if (double.TryParse(BillAmnt[i].Text.Trim(), out result))
                            {
                                if (BillAmnt[i].Text.Length > 0)
                                {
                                    sum[3] += Convert.ToDouble(BillAmnt[i].Text);
                                }
                            }
                            if (double.TryParse(Payable[i].Text.Trim(), out result))
                            {
                                if (Payable[i].Text.Length > 0)
                                {
                                    sumPay[3] += Convert.ToDouble(Payable[i].Text);
                                }
                            }
                            if (NPayable[i].Text.Length > 0)
                            {
                                if (double.TryParse(NPayable[i].Text.Trim(), out result))
                                {
                                    sumNPay[3] += Convert.ToDouble(NPayable[i].Text);
                                }
                            }
                        }
                        if (i >= 34 && i < 39)
                        {
                            if (double.TryParse(BillAmnt[i].Text.Trim(), out result))
                            {
                                if (BillAmnt[i].Text.Length > 0)
                                {
                                    sum[4] += Convert.ToDouble(BillAmnt[i].Text);
                                }
                            }
                            if (double.TryParse(Payable[i].Text.Trim(), out result))
                            {
                                if (Payable[i].Text.Length > 0)
                                {
                                    sumPay[4] += Convert.ToDouble(Payable[i].Text);
                                }
                            }

                            if (NPayable[i].Text.Length > 0)
                            {
                                if (double.TryParse(NPayable[i].Text.Trim(), out result))
                                {
                                    sumNPay[4] += Convert.ToDouble(NPayable[i].Text);
                                }
                            }
                        }
                        if (i >= 39 && i < 66)
                        {
                            if (double.TryParse(BillAmnt[i].Text.Trim(), out result))
                            {
                                if (BillAmnt[i].Text.Length > 0)
                                {
                                    sum[5] += Convert.ToDouble(BillAmnt[i].Text);
                                }
                            }
                            if (double.TryParse(Payable[i].Text.Trim(), out result))
                            {
                                if (Payable[i].Text.Length > 0)
                                {
                                    sumPay[5] += Convert.ToDouble(Payable[i].Text);
                                }
                            }
                            if (NPayable[i].Text.Length > 0)
                            {
                                if (double.TryParse(NPayable[i].Text.Trim(), out result))
                                {
                                    sumNPay[5] += Convert.ToDouble(NPayable[i].Text);
                                }
                            }
                        }

                        if (i >= 66 && i < 71)
                        {
                            if (double.TryParse(BillAmnt[i].Text.Trim(), out result))
                            {
                                if (BillAmnt[i].Text.Length > 0)
                                {
                                    sum[6] += Convert.ToDouble(BillAmnt[i].Text);
                                }
                            }
                            if (double.TryParse(Payable[i].Text.Trim(), out result))
                            {
                                if (Payable[i].Text.Length > 0)
                                {
                                    sumPay[6] += Convert.ToDouble(Payable[i].Text);
                                }
                            }
                            if (NPayable[i].Text.Length > 0)
                            {
                                if (double.TryParse(NPayable[i].Text.Trim(), out result))
                                {
                                    sumNPay[6] += Convert.ToDouble(NPayable[i].Text);
                                }
                            }
                        }

                        if (BillAmnt[i].Text.Length > 0)
                        {
                            if (double.TryParse(BillAmnt[i].Text.Trim(), out result))
                            {
                                if (result < 1)
                                {
                                    trow[i].Visible = false;
                                }
                            }
                            else
                            {
                                trow[i].Visible = false;
                            }
                        }
                        else
                        {
                            trow[i].Visible = false;
                        }


                    }

                    double totclaimed = 0;
                    double totpayble = 0;
                    for (int i = 0; i < 7; i++)
                    {
                        totclaimed += sum[i];
                        totpayble += sumPay[i];

                        BillTot[i].Text = Convert.ToString(sum[i]);
                        if (sumPay[i] != 0)
                        {
                            BillPayable[i].Text = Convert.ToString(sumPay[i]);
                        }
                        if (sum[i] == 0)
                        {
                            totrow[i].Visible = false;
                            headerrow[i].Visible = false;
                        }

                        if (BillPayable[i].Text.Length > 0)
                        {
                            BillNPayable[i].Text = Convert.ToString(sumNPay[i]);
                        }
                    }
                    TextBox379.Text = Convert.ToString(totclaimed);
                    TextBox380.Text = Convert.ToString(totpayble);

                    //Added by Nithya on 19/3/2014 - Implants Used
                    lblImplantsOption.Text = string.Empty;
                    lblNoOfStendUsed.Text = string.Empty;
                    lblImplantsType.Text = string.Empty;
                    lblImplantsName.Text = string.Empty;
                    lblImplantsBarCodeNo.Text = string.Empty;
                    lblImplantsExpiryDate.Text = string.Empty;
                    lblImplantsBarCodeNo.Text = string.Empty;
                    lblImplantsType2.Text = string.Empty;
                    lblImplantsName2.Text = string.Empty;
                    lblImplantsBarCodeNo2.Text = string.Empty;
                    lblImplantsExpiryDate2.Text = string.Empty;
                    lblImplantsBarCodeNo2.Text = string.Empty;
                    lblImplantsType3.Text = string.Empty;
                    lblImplantsName3.Text = string.Empty;
                    lblImplantsBarCodeNo3.Text = string.Empty;
                    lblImplantsExpiryDate3.Text = string.Empty;
                    lblImplantsBarCodeNo3.Text = string.Empty;
                    lblImplantsType4.Text = string.Empty;
                    lblImplantsName4.Text = string.Empty;
                    lblImplantsBarCodeNo4.Text = string.Empty;
                    lblImplantsExpiryDate4.Text = string.Empty;
                    lblImplantsBarCodeNo4.Text = string.Empty;
                    lblImplantsType5.Text = string.Empty;
                    lblImplantsName5.Text = string.Empty;
                    lblImplantsBarCodeNo5.Text = string.Empty;
                    lblImplantsExpiryDate5.Text = string.Empty;
                    lblImplantsBarCodeNo5.Text = string.Empty;

                    tr_Implants.Visible = false;
                    lblImplantsOption_hdr.Visible = false;
                    lblImplantsOption.Visible = false;
                    lblNoOfStendUsed_hdr.Visible = false;
                    lblNoOfStendUsed.Visible = false;
                    tr_ImplantsDetails.Visible = false;
                    tr_implants1.Visible = false;
                    tr_implants2.Visible = false;
                    tr_implants3.Visible = false;
                    tr_implants4.Visible = false;
                    tr_implants5.Visible = false;

                    if (odr["IMPLANTSUSED"].ToString() == "Y")
                    {
                        lblImplantsUsed.Text = "Yes";
                        tr_Implants.Visible = true;
                        lblImplantsOption_hdr.Visible = true;
                        lblImplantsOption.Visible = true;

                        lblImplantsOption.Text = Convert.ToString(odr["IMPLANTSOPTION"]);
                        lblNoOfStendUsed.Text = Convert.ToString(odr["IMPLANTSCOUNT"]);

                        lblImplantsType.Text = Convert.ToString(odr["IMPLANTSTYPE"]);
                        lblImplantsName.Text = Convert.ToString(odr["IMPLANTSNAME"]);
                        lblImplantsBarCodeNo.Text = Convert.ToString(odr["IMPLANTSBARCODE"]);
                        lblImplantsExpiryDate.Text = odr["IMPLANTSEXPIRYDATE"].ToString().Length > 10 ? Convert.ToDateTime(odr["IMPLANTSEXPIRYDATE"]).ToString("dd/MM/yyyy") : string.Empty;
                        lnkUploadFileImplants.Text = Convert.ToString(odr["IMPLANTSBARCODEFILE"]);

                        lblImplantsType2.Text = Convert.ToString(odr["IMPLANTSTYPE2"]);
                        lblImplantsName2.Text = Convert.ToString(odr["IMPLANTSNAME2"]);
                        lblImplantsBarCodeNo2.Text = Convert.ToString(odr["IMPLANTSBARCODE2"]);
                        lblImplantsExpiryDate2.Text = odr["IMPLANTSEXPIRYDATE2"].ToString().Length > 10 ? Convert.ToDateTime(odr["IMPLANTSEXPIRYDATE2"]).ToString("dd/MM/yyyy") : string.Empty;
                        lnkUploadFileImplants2.Text = Convert.ToString(odr["IMPLANTSBARCODEFILE2"]);

                        lblImplantsType3.Text = Convert.ToString(odr["IMPLANTSTYPE3"]);
                        lblImplantsName3.Text = Convert.ToString(odr["IMPLANTSNAME3"]);
                        lblImplantsBarCodeNo3.Text = Convert.ToString(odr["IMPLANTSBARCODE3"]);
                        lblImplantsExpiryDate3.Text = odr["IMPLANTSEXPIRYDATE3"].ToString().Length > 10 ? Convert.ToDateTime(odr["IMPLANTSEXPIRYDATE3"]).ToString("dd/MM/yyyy") : string.Empty;
                        lnkUploadFileImplants3.Text = Convert.ToString(odr["IMPLANTSBARCODEFILE3"]);

                        lblImplantsType4.Text = Convert.ToString(odr["IMPLANTSTYPE4"]);
                        lblImplantsName4.Text = Convert.ToString(odr["IMPLANTSNAME4"]);
                        lblImplantsBarCodeNo4.Text = Convert.ToString(odr["IMPLANTSBARCODE4"]);
                        lblImplantsExpiryDate4.Text = odr["IMPLANTSEXPIRYDATE4"].ToString().Length > 10 ? Convert.ToDateTime(odr["IMPLANTSEXPIRYDATE4"]).ToString("dd/MM/yyyy") : string.Empty;
                        lnkUploadFileImplants4.Text = Convert.ToString(odr["IMPLANTSBARCODEFILE4"]);

                        lblImplantsType5.Text = Convert.ToString(odr["IMPLANTSTYPE5"]);
                        lblImplantsName5.Text = Convert.ToString(odr["IMPLANTSNAME5"]);
                        lblImplantsBarCodeNo5.Text = Convert.ToString(odr["IMPLANTSBARCODE5"]);
                        lblImplantsExpiryDate5.Text = odr["IMPLANTSEXPIRYDATE5"].ToString().Length > 10 ? Convert.ToDateTime(odr["IMPLANTSEXPIRYDATE5"]).ToString("dd/MM/yyyy") : string.Empty;
                        lnkUploadFileImplants5.Text = Convert.ToString(odr["IMPLANTSBARCODEFILE5"]);

                        if (odr["IMPLANTSOPTION"].ToString().ToLower() == "stent")
                        {
                            lblNoOfStendUsed_hdr.Visible = true;
                            lblNoOfStendUsed.Visible = true;

                            if (odr["IMPLANTSCOUNT"].ToString() == "1" || odr["IMPLANTSCOUNT"].ToString() == "2" || odr["IMPLANTSCOUNT"].ToString() == "3" || odr["IMPLANTSCOUNT"].ToString() == "4" || odr["IMPLANTSCOUNT"].ToString() == "5")
                            {
                                tr_ImplantsDetails.Visible = true;
                                tr_implants1.Visible = true;
                            }
                            if (odr["IMPLANTSCOUNT"].ToString() == "2" || odr["IMPLANTSCOUNT"].ToString() == "3" || odr["IMPLANTSCOUNT"].ToString() == "4" || odr["IMPLANTSCOUNT"].ToString() == "5")
                            {
                                tr_implants2.Visible = true;
                            }
                            if (odr["IMPLANTSCOUNT"].ToString() == "3" || odr["IMPLANTSCOUNT"].ToString() == "4" || odr["IMPLANTSCOUNT"].ToString() == "5")
                            {
                                tr_implants3.Visible = true;
                            }
                            if (odr["IMPLANTSCOUNT"].ToString() == "4" || odr["IMPLANTSCOUNT"].ToString() == "5")
                            {
                                tr_implants4.Visible = true;
                            }
                            if (odr["IMPLANTSCOUNT"].ToString() == "5")
                            {
                                tr_implants5.Visible = true;
                            }
                        }
                        else if (odr["IMPLANTSOPTION"].ToString().ToLower() == "other implant")
                        {
                            lblNoOfStendUsed_hdr.Visible = false;
                            lblNoOfStendUsed.Visible = false;
                            tr_ImplantsDetails.Visible = true;
                            tr_implants1.Visible = true;
                            tr_implants2.Visible = true;
                            tr_implants3.Visible = true;
                            tr_implants4.Visible = true;
                            tr_implants5.Visible = true;
                        }
                    }
                    else if (odr["IMPLANTSUSED"].ToString() == "N")
                    {
                        lblImplantsUsed.Text = "No";
                        lblImplantsType.Text = string.Empty;
                        lblImplantsName.Text = string.Empty;
                        tr_Implants.Visible = false;
                    }
                    else
                    {
                        lblImplantsUsed.Text = "";
                        lblImplantsType.Text = string.Empty;
                        lblImplantsName.Text = string.Empty;
                        tr_Implants.Visible = false;
                    }
                    //END
                }
                else
                {
                    Detailedserv.Visible = false;
                    Servicemain.Visible = false;
                    for (int i = 0; i < 71; i++)
                    {

                        trow[i].Visible = false;

                        if (i < 7)
                        {
                            totrow[i].Visible = false;
                            headerrow[i].Visible = false;
                        }
                    }
                }

                TextBox10.Text = principal_diag;
                TextBox11.Text = differ_diag;

                //-------------
                double medicine_cap = 0;
                double investigation_cap = 0;
                double surgeon_cap = 0;
                double asstsurgeon_cap = 0;

                double anesthesia_cap = 0;
                double ot_cap = 0;
                double dur_stay_cap = 0;
                double ot_packagecap = 0;
                double icucharges_cap = 0;


                if (double.TryParse(odr["CLAIM_MEDICINE_CAP"].ToString(), out medicine_cap))
                {

                }
                if (double.TryParse(odr["CLAIM_INVESTIGATION_CAP"].ToString(), out investigation_cap))
                {

                }
                if (double.TryParse(odr["CLAIM_SURGEON_CAP"].ToString(), out surgeon_cap))
                {

                }
                if (double.TryParse(odr["CLAIM_ASSTSURGEON_CAP"].ToString(), out asstsurgeon_cap))
                {

                }
                //

                if (double.TryParse(odr["CLAIM_ANESTHESIA_CAP"].ToString(), out anesthesia_cap))
                {

                }
                if (double.TryParse(odr["CLAIM_OT_CAP"].ToString(), out ot_cap))
                {

                }
                if (double.TryParse(odr["CLAIM_DUR_STAY_CAP"].ToString(), out dur_stay_cap))
                {

                }
                if (double.TryParse(odr["CLAIM_OT_PACKAGECAP"].ToString(), out ot_packagecap))
                {

                }
                if (double.TryParse(odr["CLAIM_ICUCHARGES_CAP"].ToString(), out icucharges_cap))
                {

                }
                LblmedicineCAP.Text = Convert.ToString(medicine_cap);
                LblInvestigationCAP.Text = Convert.ToString(investigation_cap);
                LblsurgeonCAP.Text = Convert.ToString(surgeon_cap);
                LblAsstSurgeonCAP.Text = Convert.ToString(asstsurgeon_cap);

                LblAnesthesiaCAP.Text = Convert.ToString(anesthesia_cap);
                LblOTCAP.Text = Convert.ToString(ot_cap);
                lblDurationCAP.Text = Convert.ToString(dur_stay_cap);
                lblOTPackageCAP.Text = Convert.ToString(ot_packagecap);
                LblICUCap.Text = Convert.ToString(icucharges_cap);

                LblCopayment.Text = odr["CLAIM_COPAYMENT"].ToString();
                lblCopayType.Text = odr["CLAIM_COPAYMENT_TYPE"].ToString();
                lblCopayPercent.Text = odr["CLAIM_COPAYMENT_PERC"].ToString();
                LblAbsValue.Text = odr["CLAIM_COPAYMENT_AMT"].ToString();
                lblCoPayRemarks.Text = odr["CLAIM_COPAYMENT_REMARKS"].ToString();

                if (entitytype.Equals("T"))
                {
                    string assinedtime = odr["ASSIGNEDTIME1"].ToString();
                    if (assinedtime.Length > 3)
                    {
                        TR_fieldDoc2.Visible = true;
                        TR_fieldDoc3.Visible = true;
                        LblAssignDocRem.Text = odr["ASSIGNED_REMARKS"].ToString();
                        LblAssignedDoc.Text = odr["ASSIGNED_DOCTOR"].ToString();
                        LblAssignedBy.Text = odr["ASSIGNEDBY"].ToString();
                        LblAssignedOn.Text = assinedtime;
                    }
                    string reporttime = odr["REPORTTIME1"].ToString();
                    if (reporttime.Length > 3)
                    {
                        string buff = Convert.ToString(odr["FIELD_REPORT"]);
                        ViewState["FIELD_REPORT"] = buff;
                        LBFieldReport.Text = buff;

                        LblFieldRem.Text = odr["Field_REMARKS"].ToString();
                        LblFieldDoctor.Text = odr["FIELD_DOCTOR"].ToString();
                        LblReoprtTime.Text = reporttime;
                        BtnFieldVisit.Visible = false;

                        TR_fieldDoc.Visible = true;
                        TR_fieldDoc1.Visible = true;
                    }


                    if (cardno.Length > 3 || tpaid.Length > 3)
                    {
                        a_ViewClaims.Visible = true;
                        string[] charArr = new string[] { "~", "!", "@", "#", "$", "%", "^", "&", "*", "(", ")", "_", "+", "}", "{", ":", "?", ">", "<", "`", "-", "=", "]", "[", "'", ";", "/", ".", ",", " " };
                        for (int i = 0; i < charArr.Length; i++)
                        {
                            if (cardno.Contains(charArr[i]))
                            {
                                cardno = cardno.Replace(charArr[i], "");
                            }
                            if (tpaid.Contains(charArr[i]))
                            {
                                tpaid = tpaid.Replace(charArr[i], "");
                            }
                        }
                        a_ViewClaims.HRef = QueryStringModule.Encrypt("~/Payer/PayerMemberPreauthClaimData.aspx?cardno=" + cardno + "&membid=" + tpaid);
                    }


                    string Approverstatus = odr["APVR_STATUS"].ToString();
                    string cmostatus = odr["CMO_STATUS"].ToString();
                    string ClaimHeadstatus = odr["CLAIMHEAD_STATUS"].ToString();
                    decimal apvrappamt = 0;
                    decimal cmo_appamt = 0;
                    //decimal claimshead_appamt = 0;
                    if (decimal.TryParse(Convert.ToString(odr["APVR_AMT"]), out apvrappamt))
                    {
                    }
                    //double approved_amount = 0;
                    //double cmoapproved_amount = 0;
                    if (double.TryParse(Convert.ToString(odr["APVR_AMT"]), out approved_amount))
                    {

                    }
                    if (double.TryParse(Convert.ToString(odr["CMO_AMT"]), out cmoapproved_amount))
                    {

                    }
                    if (Approverstatus.Length > 3)
                    {
                        //txtappamount.Text = odr["APVR_AMT"].ToString();
                        txtappamount.Text = Convert.ToString(approved_amount);
                        txtappinwords.Text = odr["APVR_AMTWORDS"].ToString();
                        txtaremarks.Text = odr["APVR_REMARKS"].ToString();
                        LblStatus.Text = Approverstatus + "<br />Processed By: " + odr["APVR_BY"].ToString() + " at Time: " + odr["APVR_TIME"].ToString();
                    }
                    if (cmostatus.Length > 3)
                    {
                        TR_CMO.Visible = true;
                        //TxtCMOAmt.Text = odr["CMO_AMT"].ToString();
                        TxtCMOAmt.Text = Convert.ToString(cmoapproved_amount);
                        TxtCMOWords.Text = odr["CMO_AMTWORDS"].ToString();
                        TxtCMORem.Text = odr["CMO_REMARKS"].ToString();
                        lblstatuscmo.Text = cmostatus + "<br />Processed By: " + odr["CMO_BY"].ToString() + "<br /> at Time: " + odr["CMO_TIME"].ToString();


                        if (decimal.TryParse(Convert.ToString(odr["CMO_AMT"]), out cmo_appamt))
                        {
                        }
                        LBLCMODifference.Text = Convert.ToString(cmo_appamt - apvrappamt);

                    }
                    else
                    {
                        if (userrole.Contains("CMO"))
                        {
                            if (ClaimHeadstatus.Length < 3)
                            {
                                TR_CMO_HEAD.Visible = true;
                                if ((Request.QueryString["historyid"] == null) && (claimsresponse.Length > 3))
                                {
                                    BtnPayerSubmit.Visible = true;
                                }
                                LblcmoheadH.Text = "Payer CMO Details";
                                LblCMOHeadStaus.Text = "CMO Status";
                                LblCMOHeadRemarks.Text = "CMO Remarks";
                                ViewState["userrole"] = "CMO";
                                LabeLblCHCMODiffAmount_H.Text = "CMO Difference Amount";
                                foreach (System.Web.UI.WebControls.ListItem item in Tpastatus)
                                {
                                    if ((item.Value.Equals("1")) || (item.Value.Equals("2")) || (item.Value.Equals("3")))
                                    {
                                        DdlStatus.Items.Add(item);
                                    }
                                }
                                DdlStatus.Items.Insert(0, "Select Status");
                            }

                        }
                    }
                    if (ClaimHeadstatus.Length > 3)
                    {
                        TR_ClaimsHead.Visible = true;
                        TxtClaimHeadAmt.Text = odr["CLAIMHEAD_AMT"].ToString();
                        TxtClaimHeadWords.Text = odr["CLAIMHEAD_AMTWORDS"].ToString();
                        TxtClaimHeadRem.Text = odr["CLAIMHEAD_REMARKS"].ToString();
                        LBLClaimHeadStatus.Text = ClaimHeadstatus + "<br />Processed By: " + odr["CLAIMHEAD_BY"].ToString() + "<br /> at Time: " + odr["CLAIMHEAD_TIME"].ToString();
                        if (decimal.TryParse(Convert.ToString(odr["CLAIMHEAD_AMT"]), out claimshead_appamt))
                        {
                        }
                        LblCHDifference.Text = Convert.ToString(claimshead_appamt - apvrappamt);
                    }
                    else
                    {
                        if (userrole.Contains("Claims Head"))
                        {
                            cachekey = "CLAIMSHEADEnable_" + entitycode;
                            if (Cache[cachekey] == null)
                            {
                                objClaimsBAL.ClaimsHeadRoleEnable_Entity(entitycode);
                            }
                            bool isClaimsHeadEnable = (bool)Cache[cachekey];
                            if (isClaimsHeadEnable)
                            {
                                TR_CMO_HEAD.Visible = true;
                                if ((Request.QueryString["historyid"] == null) && (claimsresponse.Length > 3))
                                {
                                    BtnPayerSubmit.Visible = true;
                                }
                                LblcmoheadH.Text = "Payer Claims Head Details";
                                LblCMOHeadStaus.Text = "Claims Head Status";
                                LblCMOHeadRemarks.Text = "Claims Head Remarks";
                                ViewState["userrole"] = "Claims Head";
                                LabeLblCHCMODiffAmount_H.Text = "Claims Head Difference Amount";
                                DdlStatus.Items.Clear();
                                foreach (System.Web.UI.WebControls.ListItem item in Tpastatus)
                                {
                                    if ((item.Value.Equals("1")) || (item.Value.Equals("2")) || (item.Value.Equals("3")))
                                    {
                                        DdlStatus.Items.Add(item);
                                    }
                                }
                                DdlStatus.Items.Insert(0, "Select Status");
                            }
                        }
                    }

                }

                if (odr["DISCHARGE_TYPE"].ToString().ToLower().Equals("death"))
                {
                    btnM_and_M.Visible = false;
                }
                if (odr["MOVETO_MM"].ToString().ToLower().Equals("yes"))
                {
                    btnM_and_M.Visible = false;
                }
                ViewState["DISCHARGE_FILE"] = objClaimHistoryTableBO.DISCHARGE_FILE;
                ViewState["DISCHARGE_REMARKS"] = objClaimHistoryTableBO.DISCHARGE_REMARKS;
                if (objClaimHistoryTableBO.DISCHARGE_CONFIRM.Equals("Y"))
                {
                    chkDischargeConfirm.Checked = true;
                    chkDischargeConfirm.Enabled = false;
                }
                FillClaimsUploadGridView();
                FillClaimsUploadVediosGridView();

            } //end drpatientinfo
            cachekey = "VRoleEnable_" + entitycode;
            if (Cache[cachekey] == null)
            {
                EnablePayerValidatorRoleBAL.isvroleEnable_Entity(entitycode);
            }
            bool isvalREnable = (bool)Cache[cachekey];
            // Code to be generalized on the basis of Enable payer Validated role
            if (isvalREnable)
            {
                TR_CGHS_ECHS.Visible = true; // New Row for Claims Validation 
                // aValidation.HRef = "~/CGHS/ClaimAudit.aspx?refno=" + refno + "&hid=" + historyid + "&history=yes";

                string size = Convert.ToString(HistoryGridView.Rows.Count);
                if (historyid == size)
                {
                    aValidation.HRef = QueryStringModule.Encrypt("~/CGHS/ClaimAudit.aspx?refno=" + DP_refno + "&hid=" + historyid);
                }
                else
                {
                    aValidation.HRef = QueryStringModule.Encrypt("~/CGHS/ClaimAudit.aspx?refno=" + DP_refno + "&hid=" + historyid + "&history=yes");
                }

                string[] ClaimValid = null;
                ClaimValid = objClaimsBAL.GetClaimValidation(DP_refno, historyid);
                if (ClaimValid != null)
                {
                    if (ClaimValid[1].ToString().Length > 5)
                    {
                        LblValidatorTime.Text = "Validated By " + ClaimValid[0].ToString() + " On Time: " + ClaimValid[1].ToString();
                    }
                    if (ClaimValid[2].ToString().Length > 5)
                    {
                        TxtValidation.Text = ClaimValid[2].ToString();
                    }
                }
            }
            string strRcardno = cardno;
            string strURN = tpaid;
            string PolicyId = "";
            if (entitycode == TNEntitycode || entitycode == DemoTNEntitycode)
            {
                if (entitycode == DemoTNEntitycode)
                {
                    cmchistnPolicyNo = DemocmchistnPolicyNo;
                    //----Live TN Scheme Balance Sum Testing-----
                }
                displayPolicyPackageBuffer(entitycode, DP_refno, strRcardno, strURN, cmchistnPolicyNo, "N");

                Double dblBalAmount = Double.TryParse(lblPkgBuffer.Text.Trim(), out dblBalAmount) ? Convert.ToDouble(lblPkgBuffer.Text.Trim()) : 0;
                DataTable dtAppAmt = new DataTable();

                dtAppAmt = objClaimsBAL.getClaimApprovedAmount(DP_refno);
                if (Double.TryParse(Convert.ToString(dtAppAmt.Rows[0]["CMO_AMT"]), out cmoapproved_amount))
                {
                }
                if (Decimal.TryParse(Convert.ToString(dtAppAmt.Rows[0]["CLAIMHEAD_AMT"]), out claimshead_appamt))
                {
                }
                //BalanceAmount = (PolicySum + PackageBuffer) - TotalAppAmount;

                if (claimRespAppAmt > 0)
                {
                    if (approved_amount > 0)
                    {
                        if (userrole.Contains("Claims Head"))
                        {
                            String[] strArrTotalClaimd = lblTotalClaimed.Text.Split('/');

                            //Double dblTotalClaimd = Convert.ToDouble(strArrTotalClaimd[0]) - Convert.ToDouble(strArrTotalClaimd[1]);
                            Double dblTotalClaimd = 0;

                            if (claimshead_appamt == 0)
                            {
                                dblTotalClaimd = Convert.ToDouble(strArrTotalClaimd[0]) - Convert.ToDouble(txtappamount.Text);
                                //lblPkgBuffer.Text = Convert.ToString(approved_amount + dblBalAmount);
                                lblPkgBuffer.Text = Convert.ToString(claimRespAppAmt + dblBalAmount);

                            }
                            else
                            {
                                dblTotalClaimd = Convert.ToDouble(strArrTotalClaimd[0]);
                            }

                            lblTotalClaimed.Text = dblTotalClaimd.ToString() + " / " + strArrTotalClaimd[1].ToString();
                        }
                        else if (userrole.Contains("CMO"))
                        {
                            String[] strArrTotalClaimd = lblTotalClaimed.Text.Split('/');
                            //Double dblTotalClaimd = Convert.ToDouble(strArrTotalClaimd[0]) - Convert.ToDouble(strArrTotalClaimd[1]);
                            Double dblTotalClaimd = 0;

                            if (cmoapproved_amount == 0 & claimshead_appamt == 0)
                            {
                                dblTotalClaimd = Convert.ToDouble(strArrTotalClaimd[0]) - Convert.ToDouble(txtappamount.Text);
                                //lblPkgBuffer.Text = Convert.ToString(approved_amount + dblBalAmount);
                                lblPkgBuffer.Text = Convert.ToString(claimRespAppAmt + dblBalAmount);
                            }
                            else
                            {
                                dblTotalClaimd = Convert.ToDouble(strArrTotalClaimd[0]);
                            }
                            lblTotalClaimed.Text = dblTotalClaimd.ToString() + " / " + strArrTotalClaimd[1].ToString();
                        }
                    }
                }
                //LblStatus.Text
            }
            else
            {

                cachekey = "PISEnable_" + entitycode;
                if (Cache[cachekey] == null)
                {
                    EnablePayerValidatorRoleBAL.isPayerPlatformEnable(entitycode);
                }

                bool isPISEnable = (bool)Cache[cachekey];
                if (isPISEnable)
                {
                    PolicyId = objPolicyBAL.GetMemberPolicyProductId(strRcardno, strURN, entitycode);
                    strURN = TextBox4.Text;
                    displayPolicyPackageBuffer(entitycode, DP_refno, strRcardno, strURN, PolicyId, "Y");
                }
                //displayPolicyPackageBuffer(entitycode, refno, strRcardno, strURN, cmchistnPolicyNo);
            }
            if (userrole.Equals("Viewer"))
            {
                if (lnkCommteAppFile.Text.Length > 3)
                {
                    a_ppnhome.HRef = "../PPN/TPA/UI/TpaHighEndClaimInbox.aspx";
                }
                preDocument.Visible = true;
                claimDocument.Visible = true;
            }
            // Karthick changed on flagging start 15-04-2014
            DataSet preauthDatas = null;
            DataTable patDts = null;
            objPreAuthBAL = new PreAuthBAL();
            string intmsg_lastpostedby = "";
            string intmsg_status = "";
            string hids = "";
            string patient_name = "";
            string userID = "";
            //Check Payer Platform Enabled
            cachekey = "PISEnable_" + entitycode;
            EnablePayerValidatorRoleBAL objEnablePayerValidatorRoleBAL = new EnablePayerValidatorRoleBAL();
            if (Cache[cachekey] == null)
            {
                objEnablePayerValidatorRoleBAL.isPayerPlatformEnable(entitycode);
            }
            bool isPISEnable1 = (bool)Cache[cachekey];
            preauthDatas = new DataSet();
            string tpa_entitycode = ViewState["TPACODE"] != null ? ViewState["TPACODE"].ToString() : Convert.ToString(entitycode);
            preauthDatas = objPreAuthBAL.GetPreAuthData(DP_refno, tpa_entitycode, isPISEnable1.ToString());
            patDts = preauthDatas.Tables[0];
            if (patDts.Rows.Count > 0)
            {
                DataRow drpatientinfos = patDts.Rows[0];
                // Internal Message Box Image  
                intmsg_lastpostedby = drpatientinfos["INT_MSG_LASTPOSTEDBY"].ToString();
                intmsg_status = drpatientinfos["INT_MSG_STATUS"].ToString();
                hids = drpatientinfos["HIST_TABLE_SIZE"].ToString();
                patient_name = drpatientinfos["pr_name"].ToString();
                userID = Convert.ToString(Session["userid"]);

                lblHospOwnerType.Value = drpatientinfos["OWNERTYPE"].ToString();

                //Added By Pmjay - 16/11/2020
                lblDateOfBirth.Text = drpatientinfos["date_of_birth1"].ToString();
                LblVillage.Text = drpatientinfos["VILLAGE"].ToString();
                LblDistrict.Text = drpatientinfos["DISTRICT"].ToString();
                LblCity.Text = drpatientinfos["CITY"].ToString();
                LblPostalCode.Text = drpatientinfos["POSTCODE"].ToString();

                //Payer sum 100000
                chkFirstSubmitTime_APVR.Visible = false;
                chkFirstSubmitTime_CMO.Visible = false;
                chkFirstSubmitTime_CH.Visible = false;
                chkFirstSubmitTime_APVR.Enabled = false;
                chkFirstSubmitTime_CMO.Enabled = false;
                chkFirstSubmitTime_CH.Enabled = false;
                if (drpatientinfos["FirstPreAuthSubmit1"] != DBNull.Value)
                {
                    lblFirstSubmitTime.Text = drpatientinfos["FirstPreAuthSubmit1"].ToString();
                    string[] strFirstSubmitDate = lblFirstSubmitTime.Text.Split(' ');

                    string format = "dd/MM/yyyy";
                    DateTime fDate;
                    string fPreauthDate = strFirstSubmitDate[0];
                    if (DateTime.TryParseExact(fPreauthDate, format, CultureInfo.InvariantCulture, DateTimeStyles.None, out fDate))
                    {
                    }

                    DateTime bsiDate;
                    if (DateTime.TryParseExact(bsiStrDate, format, CultureInfo.InvariantCulture, DateTimeStyles.None, out bsiDate))
                    {
                    }

                    if (fDate < bsiDate)
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Case submitted before " + bsiStrDate + "');", true);
                        lblFirstSubmitTime.ForeColor = System.Drawing.Color.Red;
                        lblFirstSubmitTime.Font.Bold = true;

                        chkFirstSubmitTime_APVR.Enabled = userrole.ToLower().Equals("approver") ? true : false;
                        chkFirstSubmitTime_CMO.Enabled = userrole.ToLower().Equals("cmo") ? true : false;
                        chkFirstSubmitTime_CH.Enabled = userrole.Contains("Claims Head") ? true : false;

                        chkFirstSubmitTime_APVR.Enabled = LblStatus.Text.Trim().Length > 0 ? false : chkFirstSubmitTime_APVR.Enabled;
                        chkFirstSubmitTime_CMO.Enabled = lblstatuscmo.Text.Trim().Length > 0 || LBLClaimHeadStatus.Text.Trim().Length > 0 ? false : chkFirstSubmitTime_CMO.Enabled;
                        chkFirstSubmitTime_CH.Enabled = LBLClaimHeadStatus.Text.Trim().Length > 0 ? false : chkFirstSubmitTime_CH.Enabled;

                        chkFirstSubmitTime_APVR.Visible = true;
                        chkFirstSubmitTime_CMO.Visible = true;
                        chkFirstSubmitTime_CH.Visible = true;
                    }
                }
            }


            //Added by Nithya on 11/6/2020 - Additional Percentage
            if (!String.IsNullOrEmpty(lblHospOwnerType.Value) && lblHospOwnerType.Value.ToLower().Equals("private limited"))
            {
                double additionalPercentage = 0;
                objMasterTypeBAL = new MasterTypeBAL();
                string percentageFlag = objMasterTypeBAL.GetMasterTypeDataSet("C19_P", tpa_entitycode);

                if (percentageFlag.ToUpper().Equals("YES"))
                {
                    if (lblFirstSubmitTime.Text.Length > 0)
                    {
                        string format = "dd/MM/yyyy";
                        DateTime fDate;
                        string[] strFirstSubmitDate = lblFirstSubmitTime.Text.Split(' ');
                        string fPreauthDate = strFirstSubmitDate[0];

                        if (DateTime.TryParseExact(fPreauthDate, format, CultureInfo.InvariantCulture, DateTimeStyles.None, out fDate))
                        {
                        }


                        DataTable dtPercentage = objMasterTypeBAL.GetAdditionalPercentage(tpa_entitycode, lblHospOwnerType.Value, fDate.ToString("dd/MM/yyyy"));
                        if (dtPercentage.Rows.Count > 0)
                        {

                            if (!String.IsNullOrEmpty(dtPercentage.Rows[0]["PERCENTAGE"].ToString()))
                            {
                                if (double.TryParse(dtPercentage.Rows[0]["PERCENTAGE"].ToString(), out additionalPercentage))
                                { }
                            }

                            if (additionalPercentage > 0)
                            {
                                DataTable dtPackage = objMasterTypeBAL.GetTriggerPackages("NON_COVID_PVT", tpa_entitycode);
                                string covidPackage1 = "yes";
                                string covidPackage2 = "yes";
                                string covidPackage3 = "yes";
                                string covidPackage4 = "yes";
                                string covidPackage5 = "yes";

                                //appErr.Err_Log_Write(tpa_entitycode.ToString() + "-" + lblHospOwnerType.Value + "-" + fDate.ToString("dd/MM/yyyy") + "-" + additionalPercentage.ToString());

                                if (ViewState["PKGNAME_CODE"] != null)
                                {
                                    covidPackage1 = "no";
                                    for (int i = 0; i < dtPackage.Rows.Count; i++)
                                    {
                                        if (dtPackage.Rows[i]["PACKAGENAME"].ToString().ToLower().Equals(ViewState["PKGNAME_CODE"].ToString().ToLower()))
                                        {
                                            covidPackage1 = "yes";
                                            break;
                                        }
                                    }
                                }

                                if (ViewState["PACKAGE_PROC2"] != null)
                                {
                                    covidPackage2 = "no";
                                    for (int i = 0; i < dtPackage.Rows.Count; i++)
                                    {
                                        if (dtPackage.Rows[i]["PACKAGENAME"].ToString().ToLower().Equals(ViewState["PACKAGE_PROC2"].ToString().ToLower()))
                                        {
                                            covidPackage2 = "yes";
                                            break;
                                        }
                                    }
                                }

                                if (ViewState["PACKAGE_PROC3"] != null)
                                {
                                    covidPackage3 = "no";
                                    for (int i = 0; i < dtPackage.Rows.Count; i++)
                                    {
                                        if (dtPackage.Rows[i]["PACKAGENAME"].ToString().ToLower().Equals(ViewState["PACKAGE_PROC3"].ToString().ToLower()))
                                        {
                                            covidPackage3 = "yes";
                                            break;
                                        }
                                    }
                                }

                                if (ViewState["PACKAGE_PROC4"] != null)
                                {
                                    covidPackage4 = "no";
                                    for (int i = 0; i < dtPackage.Rows.Count; i++)
                                    {
                                        if (dtPackage.Rows[i]["PACKAGENAME"].ToString().ToLower().Equals(ViewState["PACKAGE_PROC4"].ToString().ToLower()))
                                        {
                                            covidPackage4 = "yes";
                                            break;
                                        }
                                    }
                                }

                                if (ViewState["PACKAGE_PROC5"] != null)
                                {
                                    covidPackage5 = "no";
                                    for (int i = 0; i < dtPackage.Rows.Count; i++)
                                    {
                                        if (dtPackage.Rows[i]["PACKAGENAME"].ToString().ToLower().Equals(ViewState["PACKAGE_PROC5"].ToString().ToLower()))
                                        {
                                            covidPackage5 = "yes";
                                            break;
                                        }
                                    }
                                }

                                string covidPackage = "no";
                                if (covidPackage1 == "yes" && covidPackage2 == "yes" && covidPackage3 == "yes" && covidPackage4 == "yes" && covidPackage5 == "yes")
                                {
                                    covidPackage = "yes";
                                }

                                if (covidPackage == "yes")
                                {
                                    lblAdditionalPercentageHead.Text = "Additional Percentage : ";
                                    lblAdditionalPercentage.Text = additionalPercentage.ToString();
                                    lblAdditionalAmount.Visible = true;
                                }
                            }
                        }
                    }
                }
            }
            //end Additional Package

            //a_intMessages.HRef = QueryStringModule.Encrypt("TPAInternalMail.aspx?refno=" + DP_refno + "&patientname=" + patient_name + "&hid=" + hids + "&type=CLAIMS");
            a_intMessages.HRef = "TPAInternalMail.aspx?refno=" + QueryStringModule.EncryptParam("refno", DP_refno) + "&patientname=" + QueryStringModule.EncryptParam("patientname", patient_name) + "&hid=" + QueryStringModule.EncryptParam("hid", hids) + "&type=" + QueryStringModule.EncryptParam("type", "CLAIMS");


            if (intmsg_lastpostedby.Length > 2)
            {
                if (intmsg_lastpostedby == userID)
                {
                    ImgInternalmsg.Src = "~/images/RepliedMail.gif";
                }
                else
                {
                    if (intmsg_status.Equals("Y"))
                    {
                        ImgInternalmsg.Src = "~/images/UnreadMail.gif";
                    }
                    else
                    {
                        ImgInternalmsg.Src = "~/images/ReadMail.gif";
                    }
                }
                ViewState["NOMSG"] = "N";
            }
            else
            {
                ViewState["NOMSG"] = "Y";
                ImgInternalmsg.Src = "~/images/ReadMail.gif";
            }
            intmsg_lastpostedby = null;
            intmsg_status = null;
            if (userrole.Trim().Equals("Viewer") || userrole.Trim().Equals("PreAuthorizer")) // Karthick changed on flagging 15-04-2014
            {
                a_intMessages.Visible = false; // Karthick changed on flagging 15-04-2014
                ImgInternalmsg.Visible = false;
            }
        }
        catch (Exception Ex)
        {
            appErr.Err_Log_Write("displayclaiminfo() ->  " + DP_refno + "-" + Ex.ToString() + " There seems to be an HttpException. Please inform the IT.");
            throw Ex;
        }
        finally
        {
            if (dt != null) dt.Dispose();
            if (dt1 != null) dt1.Dispose();
        }
    }

    protected void lnkUploadFileImplants_Command(object sender, CommandEventArgs e)
    {
        try
        {
            string filename = string.Empty;
            string cmd = e.CommandArgument.ToString();
            if (cmd == "lnkUploadFileImplants")
            {
                filename = lnkUploadFileImplants.Text.Trim();
                Download_Click(filename);
            }
            else if (cmd == "lnkUploadFileImplants2")
            {
                filename = lnkUploadFileImplants2.Text.Trim();
                Download_Click(filename);
            }
            else if (cmd == "lnkUploadFileImplants3")
            {
                filename = lnkUploadFileImplants3.Text.Trim();
                Download_Click(filename);
            }
            else if (cmd == "lnkUploadFileImplants4")
            {
                filename = lnkUploadFileImplants4.Text.Trim();
                Download_Click(filename);
            }
            else if (cmd == "lnkUploadFileImplants5")
            {
                filename = lnkUploadFileImplants5.Text.Trim();
                Download_Click(filename);
            }
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            LblMsg.Text = Err_Text;
            appErr.Err_Log_Write("lnkUploadFileImplants_Command ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            LblMsg.Text = Err_Text;
            appErr.Err_Log_Write("lnkUploadFileImplants_Command ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    private Boolean validate()     // Karthick changed on flagging start 15-04-2014
    {
        refno = ViewState["DP_refno"] != null ? ViewState["DP_refno"].ToString() : string.Empty;

        objHelperBAL = new HelperBAL();
        string specialCharError = objHelperBAL.SpecialCharacterErrorMsg();


        //Added by Nithya on 11/6/2020 - Additional Percentage
        if (!String.IsNullOrEmpty(lblHospOwnerType.Value) && lblHospOwnerType.Value.ToLower().Equals("private limited"))
        {
            string entitycode = Convert.ToString(Session["entitycode"]);
            string tpa_entitycode = ViewState["TPACODE"] != null ? ViewState["TPACODE"].ToString() : Convert.ToString(entitycode);
            double additionalPercentage = 0;
            objMasterTypeBAL = new MasterTypeBAL();
            string percentageFlag = objMasterTypeBAL.GetMasterTypeDataSet("C19_P", tpa_entitycode);

            if (percentageFlag.ToUpper().Equals("YES"))
            {
                if (lblFirstSubmitTime.Text.Length > 0)
                {
                    string format_adln = "dd/MM/yyyy";
                    DateTime fDate_adln;
                    string[] strFirstSubmitDate_adln = lblFirstSubmitTime.Text.Split(' ');
                    string fPreauthDate_adln = strFirstSubmitDate_adln[0];

                    if (DateTime.TryParseExact(fPreauthDate_adln, format_adln, CultureInfo.InvariantCulture, DateTimeStyles.None, out fDate_adln))
                    {
                    }


                    DataTable dtPercentage = objMasterTypeBAL.GetAdditionalPercentage(tpa_entitycode, lblHospOwnerType.Value, fDate_adln.ToString("dd/MM/yyyy"));
                    if (dtPercentage.Rows.Count > 0)
                    {

                        if (!String.IsNullOrEmpty(dtPercentage.Rows[0]["PERCENTAGE"].ToString()))
                        {
                            if (double.TryParse(dtPercentage.Rows[0]["PERCENTAGE"].ToString(), out additionalPercentage))
                            { }
                        }

                        if (additionalPercentage > 0)
                        {
                            DataTable dtPackage = objMasterTypeBAL.GetTriggerPackages("NON_COVID_PVT", tpa_entitycode);
                            string covidPackage1 = "yes";
                            string covidPackage2 = "yes";
                            string covidPackage3 = "yes";
                            string covidPackage4 = "yes";
                            string covidPackage5 = "yes";

                            if (ViewState["PKGNAME_CODE"] != null)
                            {
                                covidPackage1 = "no";
                                for (int i = 0; i < dtPackage.Rows.Count; i++)
                                {
                                    if (dtPackage.Rows[i]["PACKAGENAME"].ToString().ToLower().Equals(ViewState["PKGNAME_CODE"].ToString().ToLower()))
                                    {
                                        covidPackage1 = "yes";
                                        break;
                                    }
                                }
                            }

                            if (ViewState["PACKAGE_PROC2"] != null)
                            {
                                covidPackage2 = "no";
                                for (int i = 0; i < dtPackage.Rows.Count; i++)
                                {
                                    if (dtPackage.Rows[i]["PACKAGENAME"].ToString().ToLower().Equals(ViewState["PACKAGE_PROC2"].ToString().ToLower()))
                                    {
                                        covidPackage2 = "yes";
                                        break;
                                    }
                                }
                            }

                            if (ViewState["PACKAGE_PROC3"] != null)
                            {
                                covidPackage3 = "no";
                                for (int i = 0; i < dtPackage.Rows.Count; i++)
                                {
                                    if (dtPackage.Rows[i]["PACKAGENAME"].ToString().ToLower().Equals(ViewState["PACKAGE_PROC3"].ToString().ToLower()))
                                    {
                                        covidPackage3 = "yes";
                                        break;
                                    }
                                }
                            }

                            if (ViewState["PACKAGE_PROC4"] != null)
                            {
                                covidPackage4 = "no";
                                for (int i = 0; i < dtPackage.Rows.Count; i++)
                                {
                                    if (dtPackage.Rows[i]["PACKAGENAME"].ToString().ToLower().Equals(ViewState["PACKAGE_PROC4"].ToString().ToLower()))
                                    {
                                        covidPackage4 = "yes";
                                        break;
                                    }
                                }
                            }

                            if (ViewState["PACKAGE_PROC5"] != null)
                            {
                                covidPackage5 = "no";
                                for (int i = 0; i < dtPackage.Rows.Count; i++)
                                {
                                    if (dtPackage.Rows[i]["PACKAGENAME"].ToString().ToLower().Equals(ViewState["PACKAGE_PROC5"].ToString().ToLower()))
                                    {
                                        covidPackage5 = "yes";
                                        break;
                                    }
                                }
                            }

                            string covidPackage = "no";
                            if (covidPackage1 == "yes" && covidPackage2 == "yes" && covidPackage3 == "yes" && covidPackage4 == "yes" && covidPackage5 == "yes")
                            {
                                covidPackage = "yes";
                            }

                            if (covidPackage == "yes" && lblAdditionalPercentage.Text != additionalPercentage.ToString())
                            {
                                lblAdditionalPercentageHead.Text = "Additional Percentage : ";
                                lblAdditionalPercentage.Text = additionalPercentage.ToString();
                                lblAdditionalAmount.Visible = true;
                                TxtAmount_CH.Text = "";
                                TxtAmount.Text = "";
                                lblAdditionalAmount.Text = "";
                                TxtAmtWords.Value = "";
                                HidTxtAmtWords.Value = "";
                                LabeLblCHCMODiffAmount.Text = "";
                                TxtRemarks.Text = "";
                                DdlStatus.ClearSelection();
                                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Additioanl Percentage alloted.Please recheck and submit');", true);
                                return false;
                            }
                        }
                    }
                }
            }
        }
        //end Additional Package

        if (TxtAmount_CH.Text.Trim().Length > 0)
        {
            if (!objHelperBAL.checkNumeric(TxtAmount_CH.Text.Trim()))
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Enter Approved Amount in numbers.');", true);
                return false;
            }
        }

        if (TxtAmount.Text.Trim().Length > 0)
        {
            if (!objHelperBAL.checkNumeric(TxtAmount.Text.Trim()))
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Enter Approved Amount in numbers.');", true);
                return false;
            }
        }

        if ((DdlStatus.SelectedItem.Text == "NEED MORE INFO" && TxtRemarks.Text.Trim().Length < 5) || (DdlStatus.SelectedItem.Text == "DENIED" && TxtRemarks.Text.Trim().Length < 5))
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please enter the remarks minimum 5 characters.');", true);
            return false;
        }
        if (TxtRemarks.Text.Trim().Length > 0)
        {
            if (!objHelperBAL.checkSpecialChar(TxtRemarks.Text.Trim()))
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('" + specialCharError + " in Claims Head Remarks.');", true);
                return false;
            }
        }


        //Payer sum 100000
        string format = "dd/MM/yyyy";
        DateTime fDate;
        string[] strFirstSubmitDate = lblFirstSubmitTime.Text.Split(' ');
        string fPreauthDate = strFirstSubmitDate[0];

        if (DateTime.TryParseExact(fPreauthDate, format, CultureInfo.InvariantCulture, DateTimeStyles.None, out fDate))
        {
        }
        DateTime bsiDate;
        if (DateTime.TryParseExact(bsiStrDate, format, CultureInfo.InvariantCulture, DateTimeStyles.None, out bsiDate))
        {
        }

        if (fDate < bsiDate)
        {
            double dblTotalClaimed = 0;
            double dblAppAmount = 0;
            double PackageBuffer = 0;
            double BalanceAmount = 0;

            if (Double.TryParse(hidPackageRateBuffer.Value.Trim().ToString(), out PackageBuffer))
            {
                PackageBuffer = Convert.ToDouble(hidPackageRateBuffer.Value.Trim().ToString());
            }
            if (Double.TryParse(hidTotalClaimed.Value.Trim().ToString(), out dblTotalClaimed))
            {
            }
            if (Double.TryParse(txtappamount.Text.ToString(), out dblAppAmount))
            {
            }

            if ((bsiPolicySum + PackageBuffer) < (dblTotalClaimed + dblAppAmount))
            {
                bool boolChkFirstSubmit = false;
                if (Session["userrole"].ToString().ToLower().Equals("approver"))
                {
                    boolChkFirstSubmit = chkFirstSubmitTime_APVR.Checked;
                }
                else if (Session["userrole"].ToString().ToLower().Equals("cmo"))
                {
                    boolChkFirstSubmit = chkFirstSubmitTime_CMO.Checked;
                }
                else if (Session["userrole"].ToString().Contains("Claims Head"))
                {
                    boolChkFirstSubmit = chkFirstSubmitTime_CH.Checked;
                }

                if (boolChkFirstSubmit == false)
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Total Approved Amount is exceeding the basic sum assured " + bsiPolicySum + " . Kindly verify the preauth first submission date.');", true);
                    return false;
                }
            }
        }
        ///////////////////

        if (Session["READMSG"] != null)
        {
            if (!Session["READMSG"].ToString().Trim().Equals(refno.Trim()))
            {
                Session["READMSG"] = null;
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please read the intenal message then try to submit .');", true);
                return false;
            }
        }
        else if (ViewState["NOMSG"].Equals("N"))
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please read the intenal message then try to submit .');", true);
            return false;
        }
        Session["READMSG"] = null;
        string userrole = Session["userrole"].ToString();
        objClaimsBAL = new ClaimsBAL();
        bool isProcessed = false;
        DataTable getDT = new DataTable();
        getDT = objClaimsBAL.GetTPADetails(refno);
        if (getDT.Rows.Count > 0)
        {
            DataRow odrtpa = getDT.Rows[0];
            if (odrtpa["CLAIMSTATUS"].ToString().Length > 3)
            {
                if (odrtpa["CLAIMSTATUS"].ToString().Contains("CLAIMS HEAD") && userrole.Contains("Claims Head"))
                {
                    isProcessed = true;
                }
                else if (odrtpa["CLAIMSTATUS"].ToString().Contains("CMO") && userrole.Contains("CMO"))
                {
                    isProcessed = true;
                }
            }
            else
            {
                isProcessed = false;
            }
        }
        if (isProcessed)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Request has already been processed .');", true);
            return false;
        }

        if (userrole.Contains("Claims Head") && !objClaimsBAL.isZoneGroupUser(Convert.ToString(Session["entitycode"]), LblPayerZone.Text.Trim(), Convert.ToString(Session["userid"])))
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Zone Group User Affiliation is not done. Please check with IT Team.');", true);
            return false;
        }

        return true;
    }    // Karthick changed on flagging end 15-04-2014

    private void CustomizeLabelHeader(string TPACodeY)
    {
        try
        {
            objHelperBAL = new HelperBAL();
            if (objHelperBAL.GetYeshswiniTPACode(TPACodeY))
            {
                lblemployer.Text = "Cooperative Society Name";

                // LblEmployee.Text = "Main Member Name";
                lblcardholder.Text = "Main Member Name";
                LblcardHolder1.Text = "Main Member Name";
                lblcardno.Text = "Family Card No./Membership ID#";
                TR_Diff1.Visible = false;
                Lblempid.Visible = false;
                TR_PolicyProduct.Visible = false;

                TR_copayment1.Visible = false;
                TR_copayment2.Visible = false;

                LblTPAIdH.Visible = false;
                TextBox2.Visible = false;
                HLFindIdData.Visible = false;
                //TR_Surgery_MiscCharges.Visible = false;
            }

        }
        catch (Exception Ex)
        {

            throw Ex;
        }
    }

    private void GridCardDatafill()
    {
        DataTable newdt = null;
        string policy = TextBox4.Text.Trim();
        string entitycode = Session["entitycode"].ToString();
        try
        {
            newdt = new DataTable();
            objMemberBAL = new MemberBAL();

            string memmberids = objMemberBAL.PolicyMemberCardData(policy, entitycode);
            if (memmberids.Trim().Length > 0)
            {
                string[] memebridsArr = memmberids.Split('|');
                newdt.Columns.Add("MEMBERID");
                newdt.Columns.Add("POLICYNO");

                for (int i = 0; i < memebridsArr.Length; i++)
                {
                    string[] tempArr = { memebridsArr[i], policy };
                    newdt.LoadDataRow(tempArr, true);
                }
                GridCardData.DataSource = newdt;
                GridCardData.DataBind();
            }
            else
            {
                LblMsg.Text = "There is no Item to Show.";
            }
        }
        finally
        {
            if (newdt != null) newdt.Dispose();
        }
    }

    private void CustomizeLabelText(string TPACodeY)
    {
        objWebFormMasterBAL = new WebFormMasterBAL();
        objLabelTextMasterBAL = new LabelTextMasterBAL();

        string formid = objWebFormMasterBAL.GetFormID("ClaimHistory.aspx", "CGHS");
        if (formid.Length > 3)
        {
            string cachkey = "LabelText_" + formid + "_" + TPACodeY;
            if (HttpRuntime.Cache[cachkey] == null)
            {
                objLabelTextMasterBAL.GetLabelTextCache(formid, TPACodeY);
            }
            DataTable dt = (DataTable)HttpRuntime.Cache[cachkey];
            if (dt.Rows.Count > 0)
            {

                foreach (Control ctrl in this.Page.Controls)
                {
                    if (ctrl is HtmlForm)
                    {
                        foreach (Control ctrl1 in ctrl.Controls)
                        {
                            if (ctrl1 is Label)
                            {
                                DataRow[] dr = dt.Select(" WEBCONTROLID = '" + ctrl1.ID + "'");
                                if (dr.Length > 0)
                                {
                                    DataRow row = dr[0];
                                    ((Label)(ctrl1)).Text = Convert.ToString(row["CONTROLIDTEXT"]);
                                }
                            }
                            else if (ctrl1 is HtmlTableRow)
                            {
                                foreach (Control ctrl2 in ctrl1.Controls)
                                {
                                    if (ctrl2 is HtmlTableCell)
                                    {
                                        foreach (Control ctrl3 in ctrl2.Controls)
                                        {
                                            if (ctrl3 is Label)
                                            {
                                                DataRow[] dr = dt.Select(" WEBCONTROLID = '" + ctrl3.ID + "'");
                                                if (dr.Length > 0)
                                                {
                                                    DataRow row = dr[0];
                                                    ((Label)(ctrl3)).Text = Convert.ToString(row["CONTROLIDTEXT"]);
                                                }
                                            }
                                        }
                                    }
                                }

                            }
                            else if (ctrl1 is UpdatePanel)
                            {
                                foreach (Control ctrl2 in ctrl1.Controls)
                                {
                                    if (ctrl2 is Control)
                                    {
                                        foreach (Control ctrl3 in ctrl2.Controls)
                                        {
                                            if (ctrl3 is HtmlTableRow)
                                            {
                                                foreach (Control ctrl4 in ctrl3.Controls)
                                                {
                                                    if (ctrl4 is HtmlTableCell)
                                                    {
                                                        foreach (Control ctrl5 in ctrl4.Controls)
                                                        {
                                                            if (ctrl5 is Label)
                                                            {
                                                                DataRow[] dr = dt.Select(" WEBCONTROLID = '" + ctrl5.ID + "'");
                                                                if (dr.Length > 0)
                                                                {
                                                                    DataRow row = dr[0];
                                                                    ((Label)(ctrl5)).Text = Convert.ToString(row["CONTROLIDTEXT"]);
                                                                }
                                                            }
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }

                            }
                        }

                    }
                }
            }
        }

    }

    private void displayPolicyPackageBuffer(string entitycode, string refno, string strRcardno, string strURN, string PolicyId, string isMemberEnabled)
    {
        try
        {
            objPreAuthBAL = new PreAuthBAL();
            DataTable dt = new DataTable();
            double TotalAppAmount = 0;
            double PolicySum = 0;
            double BalanceAmount = 0;
            double PackageBuffer = 0;
            string userrole = Session["userrole"].ToString();
            dt = objPreAuthBAL.BalanceSumInsuredWithBuffer(entitycode, refno, strRcardno, strURN, PolicyId, "C", isMemberEnabled, userrole);
            if (dt.Rows.Count > 0)
            {
                lblIsPkgBuffer.Text = dt.Rows[0]["isPackageBuffer"].ToString();
                lblPolicySum.Text = dt.Rows[0]["PolicySumAssured"].ToString() + " / " + dt.Rows[0]["PackageRateBuffer"].ToString();
                lblTotalClaimed.Text = dt.Rows[0]["TotalClaimedAmount"].ToString() + " / " + TextBox163.Text;

                if (Double.TryParse(dt.Rows[0]["PolicySumAssured"].ToString(), out PolicySum))
                {
                    PolicySum = Convert.ToDouble(dt.Rows[0]["PolicySumAssured"].ToString());
                }
                if (Double.TryParse(dt.Rows[0]["TotalClaimedAmount"].ToString(), out TotalAppAmount))
                {
                    TotalAppAmount = Convert.ToDouble(dt.Rows[0]["TotalClaimedAmount"].ToString());
                }
                if (Double.TryParse(dt.Rows[0]["PackageRateBuffer"].ToString(), out PackageBuffer))
                {
                    PackageBuffer = Convert.ToDouble(dt.Rows[0]["PackageRateBuffer"].ToString());
                }

                hidTotalClaimed.Value = TotalAppAmount.ToString();
                hidPackageRateBuffer.Value = PackageBuffer.ToString();

                BalanceAmount = (PolicySum + PackageBuffer) - TotalAppAmount;
                lblPkgBuffer.Text = BalanceAmount.ToString();

                if (dt.Rows[0]["isCmoBuffer"].ToString().Equals("Yes"))
                {
                    lblCmoBuffer.Text = " / CMO Approval";
                    lblIsCmoBuffer.Text = " / " + dt.Rows[0]["isCmoBuffer"].ToString();
                }
                if (dt.Rows[0]["isCHBuffer"].ToString().Equals("Yes"))
                {
                    lblCHBuffer.Text = " / CH Approval";
                    lblIsCHBuffer.Text = " / " + dt.Rows[0]["isCHBuffer"].ToString();
                }
            }
            else
            {
                TR_PackageBuffer.Visible = false;
                TR2.Visible = false;
            }
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
    }
    private void DownloadPreauth_Click(string filename)
    {
        byte[] returnFile = fBAL.downloadFiles("PREAUTH", filename);   //added by Karthick on 15-12-2014 - file upload download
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
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('This file does not exist in the Server.');", true);
        }

    }


    private void CheckSTTDSCalc(string refno)
    {
        objEnablePayerClaimsHeadPaymentBAL = new EnablePayerClaimsHeadPaymentBAL();
        ObjEPaymentBAL = new EPaymentBAL();
        string entitycode = Session["entitycode"].ToString();
        string cachkey1 = "PaymentClaimFeesType_" + entitycode;
        string cachkey2 = "PaymentClaimFeeValue_" + entitycode;
        string cachkey3 = "PaymentSTEnable_" + entitycode;
        string userid = Convert.ToString(Session["userid"]);
        LblMsg.Text = "";
        bool flag = false;
        if (Cache[cachkey1] == null || Cache[cachkey2] == null || Cache[cachkey3] == null)
        {
            ClaimProcessFeesMaster(entitycode);
        }
        string feetype = (string)Cache[cachkey1];
        string feevalue = (string)Cache[cachkey2];
        double feevalue1 = Convert.ToDouble(feevalue);
        string STEnable = (string)Cache[cachkey3];
        string claimcachekey = "CLAIMSHEADEnable_" + entitycode;

        if (Cache[claimcachekey] == null)
        {
            objEnablePayerClaimsHeadPaymentBAL.ClaimsheadroleEnable_Entity(entitycode);
        }
        bool isClaimsHeadEnable = (bool)Cache[claimcachekey];
        if (isClaimsHeadEnable)
        {
            flag = ObjEPaymentBAL.CheckSTTDSCalcClaimsHeadEnableRefno(entitycode, feetype, feevalue, feevalue1, STEnable, refno, userid); //userid by Nithya on 14/1/2015
        }
        else
        {
            //flag = ObjEPaymentBAL.CheckSTTDSCalc(entitycode, feetype, feevalue, feevalue1, STEnable); //commented by Nithya on 29/01/2014
        }
        // return flag;
    }

    public void ClaimProcessFeesMaster(string entitycode)
    {
        DataTable dt = null;
        string feetype = "N";
        string feevalue = "0";
        string STEnable = "N";
        string cachkey1 = "PaymentClaimFeesType_" + entitycode;
        string cachkey2 = "PaymentClaimFeeValue_" + entitycode;
        string cachkey3 = "PaymentSTEnable_" + entitycode;
        try
        {
            objClaimProcess = new ClaimProcessFeesBAL();
            dt = objClaimProcess.display(entitycode);
            if (dt.Rows.Count > 0)
            {
                DataRow dr = dt.Rows[0];
                feetype = Convert.ToString(dr["FEETYPE"]);
                feevalue = Convert.ToString(dr["FEEVALUE"]);
                STEnable = Convert.ToString(dr["SERVICETAXENABLE"]);
            }
            Cache.Insert(cachkey1, feetype, null, DateTime.MaxValue, TimeSpan.FromDays(1));
            Cache.Insert(cachkey2, feevalue, null, DateTime.MaxValue, TimeSpan.FromDays(1));
            Cache.Insert(cachkey3, STEnable, null, DateTime.MaxValue, TimeSpan.FromDays(1));
        }
        finally
        {
            if (dt != null) dt.Dispose();
        }
    }

    protected void btnMM_Submit_Click(object sender, EventArgs e)
    {
        objClaimsBAL = new ClaimsBAL();
        try
        {
            string refno = ViewState["DP_refno"] != null ? ViewState["DP_refno"].ToString() : string.Empty;
            string hid = Convert.ToString(ViewState["hid"]);
            string submitted_by = Convert.ToString(Session["userid"]);
            string remarks = txtM_and_M_Remarks.Text.Trim();

            if (remarks.Length > 3)
            {
                if (remarks.Length > 1000)
                {
                    remarks = remarks.Substring(0, 2000);
                }

                objClaimsBAL.Update_MoveTo_M_and_M(refno, hid, "Yes", remarks, submitted_by);

                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Moved to M & M Successfully !.');", true);
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Enter M & M Remarks !.');", true);
            }
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            LblMsg.Text = Err_Text;
            appErr.Err_Log_Write("btnMM_Submit_Click ->  " + ex.ToString() + " There seems to be an Network Exception. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            LblMsg.Text = Err_Text;
            appErr.Err_Log_Write("btnMM_Submit_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
    }
    #endregion
    protected void preDocument_Click(object sender, EventArgs e)
    {
        DataTable dt = new DataTable();
        objPreAuthBAL = new PreAuthBAL();
        refno = ViewState["DP_refno"] != null ? ViewState["DP_refno"].ToString() : string.Empty;
        dt = objPreAuthBAL.GetPreauth_Documents(refno.Trim());
        if (dt.Rows.Count > 0)
        {
            DownloadCosolidatedFiles(dt, "PREAUTH", refno);
        }
    }
    protected void claimDocument_Click(object sender, EventArgs e)
    {
        DataTable dt = new DataTable();
        objClaimsBAL = new ClaimsBAL();
        refno = ViewState["DP_refno"] != null ? ViewState["DP_refno"].ToString() : string.Empty;
        dt = objClaimsBAL.GetClaims_Documents(refno.Trim());
        if (dt.Rows.Count > 0)
        {
            DownloadCosolidatedFiles(dt, "CLAIMS", refno);
        }
    }
    protected void DownloadCosolidatedFiles(DataTable dt, string filetype, string refno)
    {
        bool filesfind = true;
        string TempPath = ConfigurationManager.AppSettings["TempFolder"];
        string sessionID = Path.Combine(TempPath, Session.SessionID);
        //TempPath = Path.Combine(sessionID, refno);
        string folderName = refno + "_" + DateTime.Now.ToString("MMddyyyyHHmmssfff");
        TempPath = Path.Combine(sessionID, folderName);
        if (!Directory.Exists(TempPath))
        {
            Directory.CreateDirectory(TempPath);
        }
        try
        {
            objClaimsBAL = new ClaimsBAL();
            string[] fPath = new string[50];
            FileInfo filetotal, tempfile;
            string fext = "";
            bool flagcreate = false;
            bool isopen = true;
            string fixedpath = fBAL.getUploadPath(filetype); //added by Karthick on 15-12-2014 - file upload download

            //string refno = LBLRefId.Text.Trim();
            string pdfFilePath = fixedpath + refno + "_" + filetype + "_Document.pdf";
            string zipFilePath = fixedpath + refno + "_" + filetype + "_Document.zip";
            // Modified by Karthi download / upload on  23-04-2014
            pdfFilePath = objUnZipFile.ReplaceSpecialCharacters(pdfFilePath);
            zipFilePath = objUnZipFile.ReplaceSpecialCharacters(zipFilePath);
            int filesz = dt.Rows.Count;
            for (int i = 0; i < filesz; i++)
            {
                String getfiles = dt.Rows[i]["Files"].ToString();
                if (getfiles.Trim().Length > 7)
                {
                    // Modified by Karthi download / upload on  23-04-2014
                    string outFile = fBAL.downloadConsolidatedFiles(filetype, getfiles, TempPath);
                    fPath[i] = !(string.IsNullOrEmpty(outFile)) ? outFile.ToString() : null;
                    if (outFile == null && filesfind == true)
                    {
                        filesfind = false;
                    }
                    if (outFile.ToString().Equals("FileServerDown"))
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('The server is busy. Please download the file after sometime.');", true);
                        LblMsg.Text = "The server is busy. Please download the file after sometime.";
                        return;
                    }
                }
            }

            if (filesfind == false)
            {
                LblMsg.Text = "Files Not Found to Download.";
                return;
            }

            //Check for the newly uploaded files
            filetotal = new FileInfo(zipFilePath);
            if (filetotal.Exists)
            {
                for (int i = 0; i < filesz; i++)
                {
                    if (fPath[i] != null)
                    {
                        if (!(fPath[i].ToString().Contains("http://")))
                        {
                            tempfile = new FileInfo(fPath[i]);
                            if (tempfile.Exists)
                            {
                                if (tempfile.LastWriteTime > filetotal.LastWriteTime)
                                {
                                    flagcreate = true;
                                    break;
                                }
                            }
                        }
                    }
                }
            }
            else
            {
                flagcreate = true;
            }

            if (flagcreate)
            {
                try
                {
                    Document newDocument = new Document();
                    PdfWriter pdfWriter = PdfWriter.GetInstance(newDocument, new FileStream(pdfFilePath, FileMode.Create));
                    newDocument.Open();
                    PdfContentByte pdfContentByte = pdfWriter.DirectContent;
                    int currentPage = 1;
                    bool pdfNewPageFlag = true;
                    int pdfPageCount = 0;
                    PdfOutline root = pdfContentByte.RootOutline;

                    float ratio;
                    float w0;
                    float h0;
                    float w1;
                    float h1;

                    string fname;
                    bool flag = true;
                    bool fileexists = false;
                    int count = 0;

                    string disFile = string.Empty;
                    if (ViewState["DISCHARGE_FILE"] != null && ViewState["DISCHARGE_FILE"].ToString().Length > 0)
                    {
                        string outFile = fBAL.downloadConsolidatedFiles("CLAIMS", ViewState["DISCHARGE_FILE"].ToString(), TempPath);
                        disFile = !(string.IsNullOrEmpty(outFile)) ? outFile.ToString() : null;
                        if (outFile.ToString().Equals("FileServerDown"))
                        {
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('The server is busy. Please download the file after sometime.');", true);
                            return;
                        }
                    }

                    if (disFile.Length > 0)
                    {
                        w0 = newDocument.PageSize.Width - 50;
                        h0 = newDocument.PageSize.Height - 10;
                        PdfOutline oline_discharge = new PdfOutline(root, PdfAction.GotoLocalPage(1, new PdfDestination(PdfDestination.XYZ, -1, 10000, 0), pdfWriter), "Discharge Summary", true);

                        if (File.Exists(disFile))
                        {
                            filetotal = new FileInfo(disFile);
                            fname = (filetotal.FullName.Remove(0, fixedpath.Length + refno.Length));
                            fext = filetotal.Extension.ToLower();
                            if (fext == ".pdf")
                            {
                                PdfReader inputdoc = new PdfReader(disFile);
                                count = inputdoc.NumberOfPages;
                                for (int page = 1; page <= count; page++)
                                {
                                    newDocument.NewPage();
                                    newDocument.SetPageSize(new iTextSharp.text.Rectangle(PageSize.A3));
                                    pdfPageCount++;
                                    if (pdfNewPageFlag == true)
                                    {
                                        PdfOutline oline_discharge1 = new PdfOutline(oline_discharge, PdfAction.GotoLocalPage(pdfPageCount, new PdfDestination(PdfDestination.XYZ, -1, 10000, 0), pdfWriter), fname);
                                        pdfNewPageFlag = false;
                                    }

                                    PdfImportedPage importedPage = pdfWriter.GetImportedPage(inputdoc, page);
                                    pdfContentByte.AddTemplate(importedPage, 0, 0);
                                }
                                flag = true;
                                inputdoc.Close();
                            }
                            else if (fext == ".jpg" || fext == ".jpeg" || fext == ".gif" || fext == ".png" || fext == ".tif" || fext == ".tiff" || fext == ".bmp")
                            {
                                newDocument.NewPage();
                                pdfPageCount++;
                                iTextSharp.text.Image gif = iTextSharp.text.Image.GetInstance(disFile);
                                h1 = gif.Height;
                                w1 = gif.Width;
                                ratio = h1 / w1;

                                if (w1 > w0)
                                {
                                    w1 = w0;
                                    h1 = ratio * w0;
                                }
                                if (h1 > h0)
                                {
                                    h1 = h0;
                                    w1 = 1 / ratio * h0;
                                }

                                gif.ScaleToFit(w1, h1);
                                newDocument.Add(gif);
                                PdfOutline oline_discharge1 = new PdfOutline(oline_discharge, PdfAction.GotoLocalPage(pdfPageCount, new PdfDestination(PdfDestination.XYZ, -1, 10000, 0), pdfWriter), fname);
                                pdfNewPageFlag = false;
                            }
                        }
                        pdfNewPageFlag = true;
                    }


                    //////////////////////////////
                    for (int i = 0; i < filesz; i++)
                    {
                        if (fPath[i] != null)
                        {
                            //if (File.Exists(fPath[i]))
                            //{
                            fileexists = true;
                            break;
                            //}
                        }
                    }

                    if (fileexists)
                    {
                        w0 = newDocument.PageSize.Width - 50;
                        h0 = newDocument.PageSize.Height - 10;

                        PdfOutline oline1 = new PdfOutline(root, PdfAction.GotoLocalPage(1, new PdfDestination(PdfDestination.XYZ, -1, 10000, 0), pdfWriter), "Discharge Summary and Reports", true);

                        for (int i = 0; i < filesz; i++)
                        {
                            if (fPath[i] != null)
                            {
                                //if (File.Exists(fPath[i]))
                                //{
                                string filetotalext = fPath[i];
                                int len = filetotalext.LastIndexOf("\\") + refno.Length + 1;
                                fname = (filetotalext.Remove(0, len));
                                int pos = filetotalext.LastIndexOf(".");
                                fext = filetotalext.Substring(pos, filetotalext.Length - pos);
                                fext = fext.ToLower();
                                if (fext == ".pdf")
                                {
                                    PdfReader inputdoc = new PdfReader(fPath[i]);
                                    count = inputdoc.NumberOfPages;
                                    for (int page = 1; page <= count; page++)
                                    {
                                        newDocument.NewPage();
                                        newDocument.SetPageSize(new iTextSharp.text.Rectangle(PageSize.A3));
                                        pdfPageCount++;
                                        if (pdfNewPageFlag == true)
                                        {
                                            PdfOutline oline11 = new PdfOutline(oline1, PdfAction.GotoLocalPage(pdfPageCount, new PdfDestination(PdfDestination.XYZ, -1, 10000, 0), pdfWriter), fname);
                                            pdfNewPageFlag = false;
                                        }

                                        PdfImportedPage importedPage = pdfWriter.GetImportedPage(inputdoc, page);
                                        pdfContentByte.AddTemplate(importedPage, 0, 0);
                                    }
                                    flag = true;
                                    inputdoc.Close();
                                }
                                else if (fext == ".jpg" || fext == ".jpeg" || fext == ".gif" || fext == ".png" || fext == ".tif" || fext == ".tiff" || fext == ".bmp")
                                {
                                    newDocument.NewPage();
                                    pdfPageCount++;
                                    iTextSharp.text.Image gif = iTextSharp.text.Image.GetInstance(fPath[i]);
                                    h1 = gif.Height;
                                    w1 = gif.Width;
                                    ratio = h1 / w1;

                                    if (w1 > w0)
                                    {
                                        w1 = w0;
                                        h1 = ratio * w0;
                                    }
                                    if (h1 > h0)
                                    {
                                        h1 = h0;
                                        w1 = 1 / ratio * h0;
                                    }

                                    gif.ScaleToFit(w1, h1);
                                    newDocument.Add(gif);
                                    PdfOutline oline11 = new PdfOutline(oline1, PdfAction.GotoLocalPage(pdfPageCount, new PdfDestination(PdfDestination.XYZ, -1, 10000, 0), pdfWriter), fname);
                                    pdfNewPageFlag = false;
                                }
                                //}
                                pdfNewPageFlag = true;
                            }
                        }
                    }



                    newDocument.Close();

                    if (File.Exists(pdfFilePath))
                    {
                        //Zipping consolidated pdf file
                        ZipOutputStream zipOut = new ZipOutputStream(File.Create(zipFilePath));
                        ZipEntry entry;
                        FileStream sReader;
                        byte[] buff;

                        filetotal = new FileInfo(pdfFilePath);

                        entry = new ZipEntry(filetotal.Name);
                        sReader = File.OpenRead(pdfFilePath);
                        buff = new byte[Convert.ToInt32(sReader.Length)];
                        sReader.Read(buff, 0, (int)sReader.Length);
                        entry.DateTime = filetotal.LastWriteTime;
                        entry.Size = sReader.Length;
                        sReader.Close();
                        zipOut.PutNextEntry(entry);
                        zipOut.Write(buff, 0, buff.Length);

                        zipOut.Finish();
                        zipOut.Close();
                        //Remove consolidated pdf file
                        filetotal.Delete();
                    }
                }
                catch (ThreadAbortException ex)
                {
                }
                catch (Exception ex)
                {
                    isopen = false;
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Consolidated PDF file cannot be generated... Please download individual files .');", true);
                    //Added by Karthick Hiding error log from user on 16/03/2016
                    //LblMsg.Text = Err_Text;
                    //appErr.Err_Log_Write("LbDownloadAll_OnClick ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
                }
            }

            if (isopen)
            {
                //Transmit consolidated zip file
                filetotal = new FileInfo(zipFilePath);
                if (filetotal.Exists)
                {
                    Response.Clear();
                    Response.AddHeader("Content-Disposition", "attachment; filename=" + filetotal.Name);
                    Response.AddHeader("Content-Length", filetotal.Length.ToString());
                    Response.ContentType = "application/octet-stream";
                    //  Response.ContentType = "application/pdf";
                    Response.TransmitFile(filetotal.FullName);
                    Response.End();
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Uploaded file(s) doesn\\'t exist .');", true);
                }
            }
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            //LblMsg.Text = Err_Text;
            //appErr.Err_Log_Write("LbDownloadAll_OnClick ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            //LblMsg.Text = Err_Text;
            //appErr.Err_Log_Write("LbDownloadAll_OnClick ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
        finally
        {
            if (dt != null) dt.Dispose();
            if (Directory.Exists(TempPath))
            {
                Directory.Delete(TempPath, true);
            }
        }

    }

    protected void HistoryGridView_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (!IsCallback)
        {
            try
            {
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    HyperLink hyper = (HyperLink)e.Row.Cells[0].Controls[0];
                    string url = hyper.NavigateUrl.ToString();
                    hyper.NavigateUrl = QueryStringModule.Encrypt(url);
                }

                if (e.Row.DataItem != null)
                {
                    string buff = (string)DataBinder.Eval(e.Row.DataItem, "historyid");
                    ((LinkButton)e.Row.FindControl("lblRemarks")).CommandArgument = buff;
                }

            }
            catch (HttpException ex)
            {
                LblMsg.Text = Err_Text;
                appErr.Err_Log_Write("HistoryGridView_RowDataBound ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team. ");
            }
            catch (Exception ex)
            {
                LblMsg.Text = Err_Text;
                appErr.Err_Log_Write("HistoryGridView_RowDataBound ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team. ");
            }
            finally
            {
            }
        }
    }

    protected void lblRemarks_Click(object sender, EventArgs e)
    {
        try
        {
            string historyId = ((LinkButton)sender).CommandArgument;
            historyId = QueryStringModule.EncryptParam("historyid", historyId.Trim());
            //refno = Convert.ToString(Request.QueryString["refno"]).Trim();
            //hyper1.NavigateUrl = "javascript:loadPreauthDischargdate('" + HttpUtility.UrlEncode(QueryStringModule.EncryptParam("refno", refno1)) + "','" + HttpUtility.UrlEncode(QueryStringModule.EncryptParam("historyid", historyid1)) + "')";
            //hyper1.NavigateUrl = QueryStringModule.Encrypt(url1);
            //ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.open('ClaimRemarks.aspx?refno=" + Request.QueryString["refno"].ToString() + "&historyid=" + historyId + "','Form','menubar=1,scrollbars=1,resizable=1,height=400,width=600');", true);
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.open('ClaimRemarks.aspx?refno=" + HttpUtility.UrlEncode(Request.QueryString["refno"].ToString()) + "&historyid=" + historyId + "','Form','menubar=1,scrollbars=1,resizable=1,height=400,width=600');", true);
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            LblMsg.Text = Err_Text;
            appErr.Err_Log_Write("LBApprovalLetter_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            LblMsg.Text = Err_Text;
            appErr.Err_Log_Write("LBApprovalLetter_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
    }
    protected void btnSaveYes_AadhaarSeeding_Click(object sender, EventArgs e)
    {
        try
        {
            saveClaimsByClaimsHead();
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            LblMsg.Text = Err_Text;
            appErr.Err_Log_Write("btnSaveYes_AadhaarSeeding_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            LblMsg.Text = Err_Text;
            appErr.Err_Log_Write("BtnSaveYes_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    protected void btnSaveNo_AadhaarSeeding_Click(object sender, EventArgs e)
    {
        try
        {
            Response.Redirect("~/PPN/TPA/UI/TPAClaimInbox.aspx");
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            LblMsg.Text = Err_Text;
            appErr.Err_Log_Write("btnSaveNo_AadhaarSeeding_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            LblMsg.Text = Err_Text;
            appErr.Err_Log_Write("BtnSaveNo_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }
}