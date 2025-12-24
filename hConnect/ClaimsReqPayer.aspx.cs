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
using System.IO;
using PdfSharp;
using PdfSharp.Pdf;
using PdfSharp.Pdf.IO;
using PdfSharp.Drawing;
using ICSharpCode.SharpZipLib;
using ICSharpCode.SharpZipLib.Zip;
using System.Data.OleDb;
public partial class CGHS_CGHS_AuthorizationReq : System.Web.UI.Page
{
  
    HelperBAL objHelperBAL = null;
    EntityInvoicesBAL objEntityInvoicesBAL = null;
    ReImbursementClaimsBAL objReImbursementClaimsBAL = null;
    MemberBAL objMemberBAL = null;
    PackageBAL objPackageBAL = null;
    NewEntityBAL objNewEntityBAL = null;
    SMSEmailFooterMsgBAL objSMSEmailFooterMsgBAL = null;



    #region EVENT METHODS

    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (Session["userid"] == null)
            {
                Server.Transfer("SessionExpiredhCon.htm");
            }
            else
            {
                if (!IsPostBack)
                {
                    objHelperBAL = new HelperBAL();
                    objEntityInvoicesBAL = new EntityInvoicesBAL();

                    BtnSubmit.Attributes.Add("onclick", "return FinalValidation();");
                    HtmlInputText[] BillAmnt = new HtmlInputText[] { txtroomrent, TxtICUCap, Text2, Text3, TxtSurgeonChargesCAP, TxtAnesthesiaCAP, txtexpenCAP, txtdocfee, TxtOthercaps, TxtDurationCAP, TxtOTPackageCAP, TxtAsstSurgeonCAP };
                    for (int i = 0; i < BillAmnt.Length; i++)
                    {
                        BillAmnt[i].Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                        BillAmnt[i].Attributes.Add("onpaste", "JavaScript:return false;");
                    }
                    CBLIllnessReasons.Items.AddRange(objHelperBAL.GetPresentIllnessCause());
                    CBLAnesthesiaType.Items.AddRange(objHelperBAL.GetTypeofAnesthesia());
                    txtappamount.Attributes.Add("OnKeyPress", "javascript:return NumValidate(event);");
                    TextBox2.Attributes.Add("OnKeyPress", "javascript:return NumValidate(event);");
                    string claimtype = Convert.ToString(Request.QueryString["ctype"]);
                    HidClaimType.Value = claimtype;
                    if (claimtype.Equals("OP"))
                    {
                        TR_provdiag.Visible = false;
                        TR_provdiag1.Visible = false;
                        TR_provdiag2.Visible = false;
                        TR_provdiag3.Visible = false;
                        TR_TreatmentLine.Visible = false;
                        TR_TreatmentLine1.Visible = false;
                        TR_TreatmentLine2.Visible = false;
                        TR_TreatmentLine3.Visible = false;
                        TR_TreatmentLine4.Visible = false;
                        TR_TreatmentLine5.Visible = false;
                        TR_ClinicalFind.Visible = false;
                        TR_BP.Visible = false;
                        TR_Pre.Visible = false;
                        TR_Pre1.Visible = false;
                        TR_Pre2.Visible = false;
                        TR_Pre3.Visible = false;
                        TR_Pre4.Visible = false;
                        TR_Pre5.Visible = false;
                        TR_Pre6.Visible = false;
                        TR_Pre7.Visible = false;
                        TR_Roomtype.Visible = false;
                        TR_Implant.Visible = false;
                        TR_Roomrent.Visible = false;
                        TRVisitType.Visible = true;
                        TR_OTCharge.Visible = false;
                        TR_SurgeonFee.Visible = false;

                        TR_SurgeonCap.Visible = false;
                        TR_ICUCharge.Visible = false;

                        Tr_typeAnesthesia.Visible = false;
                        TR_Pulse.Visible = false;
                        TR_Pre8.Visible = false;
                        TR_Pre9.Visible = false;
                        TR_Pre10.Visible = false;
                        TR_Pre11.Visible = false;
                        TR_SurgeonFee1.Visible = false;
                        TR_CAP1.Visible = false;
                        TR_Stay_OT.Visible = false;
                        TR_AnesthesiaCap.Visible = false;
                    }
                    string userrole = Convert.ToString(Session["userRole"]);
                    if (userrole.ToLower().Contains("validator"))
                    {
                        BtnSubmit.Visible = false;
                        BtnClaimRem.Visible = true;
                        TxtValidation.ReadOnly = false;
                        txtaremarks.Disabled = true;
                        ddlstatus.Enabled = false;
                    }
                    else if (userrole.ToLower().Contains("viewer"))
                    {
                        BtnSubmit.Visible = false;
                    }
                    else if (userrole.ToLower().Contains("data"))
                    {
                        BtnSubmit.Visible = false;
                    }

                    if (Request.QueryString["refno"] != null)
                    {
                        string refno = Convert.ToString(Request.QueryString["refno"]);
                        string entitycode = Convert.ToString(Session["entitycode"]);
                        string cachekey1 = "PISEnable_" + entitycode;
                        if (Cache[cachekey1] == null)
                        {
                            objEntityInvoicesBAL.isPayerPlatformEnable(entitycode);
                        }
                        bool isPISEnable = (bool)Cache[cachekey1];
                        if (isPISEnable)
                        {
                            LBLauthNo.Text = refno;
                        }


                        MessageLBL.Text = claimtype + " Claim: " + refno;
                        FillPatientDetails(refno);
                    }
                    else
                    {
                        //Message or alert that Select Proper Claim Ref Id... 
                    }
                }
            }
        }
        catch (HttpException ex)
        {
            MessageLBL.Text = "There seems to be an HttpException. Please inform the IT Team!!" + ex.ToString();
        }
        catch (Exception ex)
        {
            MessageLBL.Text = "There seems to be an Exception. Please inform the IT Team!!" + ex.ToString();
        }
    }

    protected void HistoryGridView_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (!IsCallback)
            {
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    Object ob = DataBinder.Eval(e.Row.DataItem, "HID");
                    string hid = Convert.ToString(ob);
                    ((LinkButton)e.Row.FindControl("LBApprovalLetter")).CommandArgument = hid;
                }
            }
        }
        catch (HttpException ex)
        {
            MessageLBL.Text = "There seems to be an HttpException. Please inform the IT Team!!" + ex.ToString();
        }
        catch (Exception ex)
        {
            MessageLBL.Text = "There seems to be an Exception. Please inform the IT Team!!" + ex.ToString();
        }
    }

    protected void TxtSpecialCap_OnLoad(object sender, EventArgs e)
    {
        try
        {
            ((System.Web.UI.WebControls.TextBox)sender).Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
            ((System.Web.UI.WebControls.TextBox)sender).Attributes.Add("OnPaste", "javascript:return false");
        }
        catch (HttpException ex)
        {
            MessageLBL.Text = "There seems to be an HttpException. Please inform the IT Team!!" + ex.ToString();
        }
        catch (Exception ex)
        {
            MessageLBL.Text = "There seems to be an Exception. Please inform the IT Team!!" + ex.ToString();
        }
    }

    protected void GridViewFiles_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            string fixedpath = ConfigurationManager.AppSettings["ClaimReImbFiles"] + "\\";
            string buff = GVUploadedFiles.SelectedRow.Cells[0].Text;
            int buff1 = GVUploadedFiles.SelectedIndex;
            string path = fixedpath + buff;
            System.IO.FileInfo file = new System.IO.FileInfo(path);

            if (file.Exists)
            {
                Response.Clear();
                Response.AddHeader("Content-Disposition", "attachment; filename=" + file.Name);
                Response.AddHeader("Content-Length", file.Length.ToString());
                Response.ContentType = "application/octet-stream";
                Response.TransmitFile(file.FullName);
                Response.End();
            }
            else
            {
                MessageLBL.Text = "This file does not exist.";
            }
        }
        catch (HttpException ex)
        {
            MessageLBL.Text = "There seems to be an HttpException. Please inform the IT Team!!" + ex.ToString();
        }
        catch (Exception ex)
        {
            MessageLBL.Text = "There seems to be an Exception. Please inform the IT Team!!" + ex.ToString();
        }
    }

    protected void View_PackageRate_Click(object sender, EventArgs e)
    {
        // string payercode = Session["entitycode"].ToString();
        //// string providercode = LblProvider.SelectedText;
        // string providername = LblProvider.Text;
        // if (Check_PackageRateAvailable(payercode, providercode))
        // {
        //     // Response.Write("<script language=\"JavaScript\">popup_window=window.open(\"TPAViewPackageRate.aspx?Providercode=" + providercode + "&Providername=" + providername + "\",'popup_window','width=1100,height=700,scrollbars=yes,resizable=yes','popup_window.focus()');</script>");
        //     ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.open(\"TPAViewPackageRate.aspx?Providercode=" + providercode + "&Providername=" + providername + "\",'popup_window','width=1100,height=600,scrollbars=yes,resizable=yes','popup_window.focus()');", true);

        // }
        // else
        // {
        //     //Response.Write("<script language=\"JavaScript\">alert('Package Rate for " + providername + " is Not Available !');</script>");
        //     ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Package Rate for " + providername + " is Not Available !');", true);

        // }
    }

    protected void BtnSubmit_Click(object sender, EventArgs e)
    {
        try
        {
            if (FinalValidation())
            {
                UpdateToDataBase();
            }
        }
        catch (HttpException ex)
        {
            MessageLBL.Text = "There seems to be an HttpException. Please inform the IT Team!!" + ex.ToString();
        }
        catch (Exception ex)
        {
            MessageLBL.Text = "There seems to be an Exception. Please inform the IT Team!!" + ex.ToString();
        }
    }

    protected void LbDownloadAll_OnClick(object sender, EventArgs e)
    {
        int filecount = GVUploadedFiles.Rows.Count;
        string[] fPath = new string[filecount];
        FileInfo filetotal, tempfile;
        string fext = "";
        bool flagcreate = false;
        bool isopen = true;
        string fixedpath = ConfigurationManager.AppSettings["ClaimReImbFiles"] + "\\";

        string refno = Convert.ToString(Request.QueryString["refno"]);
        string payer = Convert.ToString(Session["entityname"]);

        string pdfFilePath = fixedpath + refno + "_" + txtpname.Text.Trim() + "_" + payer + ".pdf";
        string zipFilePath = fixedpath + refno + "_" + txtpname.Text.Trim() + "_" + payer + ".zip";


        GridViewRow row = null;
        string filename = "";
        for (int i = 0; i < filecount; i++)
        {
            filename = GVUploadedFiles.Rows[i].Cells[0].Text;
            if (filename.Length > 3)
            {
                fPath[i] = fixedpath + filename;

                //If file doesn't exists... Check filename contains '&' then replace with '_'
                if (!File.Exists(fPath[i]))
                {
                    if (fPath[i].Contains("&"))
                    {
                        fPath[i] = fPath[i].Replace("&", "_");
                    }
                }
            }
        }

        //Check for the newly uploaded files
        filetotal = new FileInfo(zipFilePath);
        if (filetotal.Exists)
        {
            for (int i = 0; i < filecount; i++)
            {
                if (fPath[i] != null)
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
        else
        {
            flagcreate = true;
        }

        if (flagcreate)
        {
            try
            {
                //Create consolidated pdf file
                PdfDocument outputdoc = new PdfDocument();
                XFont font = new XFont("Verdana", 24);
                XRect rect = new XRect(100, 100, 400, 400);
                PdfDocument inputdoc;
                PdfOutline outline;
                PdfPage docpage;
                XGraphics gfx;
                XImage image;

                double ratio;
                double w0;
                double h0;
                double w1;
                double h1;

                string fname;
                bool flag = true;
                bool fileexists = false;
                int count = 0;

                for (int i = 0; i < filecount; i++)
                {
                    if (fPath[i] != null)
                    {
                        if (File.Exists(fPath[i]))
                        {
                            fileexists = true;
                            break;
                        }
                    }
                }

                if (fileexists)
                {
                    docpage = outputdoc.AddPage();
                    gfx = XGraphics.FromPdfPage(docpage);
                    gfx.DrawString("Uploaded Reports/Files", font, XBrushes.Blue, rect, XStringFormats.Center);
                    outline = outputdoc.Outlines.Add("Uploaded Reports/Files", docpage, true, PdfOutlineStyle.Bold, XColors.Blue);

                    w0 = docpage.Width - 10;
                    h0 = docpage.Height - 10;

                    for (int i = 0; i < filecount; i++)
                    {
                        if (fPath[i] != null)
                        {
                            if (File.Exists(fPath[i]))
                            {
                                filetotal = new FileInfo(fPath[i]);
                                fname = (filetotal.FullName.Remove(0, fixedpath.Length + refno.Length));
                                fext = filetotal.Extension.ToLower();
                                if (fext == ".pdf")
                                {
                                    inputdoc = PdfReader.Open(fPath[i], PdfDocumentOpenMode.Import);

                                    count = inputdoc.PageCount;
                                    for (int idx = 0; idx < count; idx++)
                                    {
                                        docpage = inputdoc.Pages[idx];

                                        if (flag)
                                        {
                                            docpage = outputdoc.AddPage(docpage);
                                            outline.Outlines.Add(fname, docpage, true);

                                            flag = false;
                                        }
                                        else
                                        {
                                            outputdoc.AddPage(docpage);
                                        }
                                    }
                                    flag = true;
                                    inputdoc.Close();
                                }
                                else if (fext == ".jpg" || fext == ".jpeg" || fext == ".gif" || fext == ".png" || fext == ".tif" || fext == ".tiff" || fext == ".bmp")
                                {
                                    docpage = outputdoc.AddPage();
                                    outline.Outlines.Add(fname, docpage, true);

                                    gfx = XGraphics.FromPdfPage(docpage);
                                    image = XImage.FromFile(fPath[i]);

                                    h1 = image.Height;
                                    w1 = image.Width;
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

                                    gfx.DrawImage(image, 5, 5, w1, h1);

                                    image.Dispose();
                                }
                            }
                        }
                    }
                }

                if (outputdoc.PageCount > 0)
                {
                    outputdoc.Save(pdfFilePath);
                }

                outputdoc.Dispose();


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
            catch (Exception ex)
            {
                isopen = false;
                //ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('" + ex.Message+ "');", true);

                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Consolidated PDF file cannot be generated... Please download individual files !!');", true);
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
                Response.TransmitFile(filetotal.FullName);
                Response.End();
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Uploaded file(s) doesn\\'t exist !!');", true);
            }
        }
    }

    protected void LBApprovalLetter_Click(object sender, EventArgs e)
    {
        objReImbursementClaimsBAL = new ReImbursementClaimsBAL();
        string tpacode = Convert.ToString(Session["entitycode"]);
        string historyId = ((LinkButton)sender).CommandArgument;
        string refno = Convert.ToString(Request.QueryString["refno"]).Trim();
        string tparesponse = "";

        try
        {
            objHelperBAL = new HelperBAL();
            tparesponse = objReImbursementClaimsBAL.GetClaimReimbursementTparesponse(refno, historyId);
            if (tparesponse.Length < 3)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('TPA has not responded yet !!')", true);
            }
            else
            {
                string TPAResponseLetter = objHelperBAL.GetApprovalForm(tpacode, tparesponse);
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.open('../PPN/Hospital/UI/" + TPAResponseLetter + "?refno=" + refno + "&historyid=" + historyId + "&claimtype=R','Form','menubar=1,scrollbars=1,resizable=1,height=800,width=900');", true);
            }
        }
        catch (HttpException ex)
        {
            MessageLBL.Text = "There seems to be an HttpException. Please inform the IT Team!!" + ex.ToString();
        }
        catch (Exception ex)
        {
            MessageLBL.Text = "There seems to be an Exception. Please inform the IT Team!!" + ex.ToString();
        }
    }

    protected void BtnClaimRem_Click(object sender, EventArgs e)
    {
        bool emailSend = false;
        try
        {
            string validationrem = TxtValidation.Text.Trim();

            if (validationrem.Length > 5)
            {
                if (validationrem.Length > 1000)
                {
                    validationrem = validationrem.Substring(0, 1000);
                }

                string userid = Convert.ToString(Session["userid"]);
                string refno = Convert.ToString(Request.QueryString["refno"]);
                string hid = Convert.ToString(ViewState["HID"]);
                objReImbursementClaimsBAL = new ReImbursementClaimsBAL();
                objReImbursementClaimsBAL.ClaimsReimbursementValidation(refno, hid, userid, validationrem);

                emailSend = true;
                Session["msg"] = "Validation Remarks for " + txtpname.Text + " is Updated !!";

            }
            else
            {
                MessageLBL.Text = "Please Enter Validation Remarks !!";
            }
        }
        catch (HttpException ex)
        {
            MessageLBL.Text = "There seems to be an HttpException. Please inform the IT Team!!" + ex.ToString();
        }
        catch (Exception ex)
        {
            MessageLBL.Text = "There seems to be an Exception. Please inform the IT Team!!" + ex.ToString();
        }
        finally
        {
            if (emailSend)
            {
                Response.Redirect("Claims.aspx");
            }
        }
    }

    #endregion

    #region PRIVATE METHODS
    private void UpdateToDataBase()
    {
        objReImbursementClaimsBAL = new ReImbursementClaimsBAL();
        objEntityInvoicesBAL = new EntityInvoicesBAL();
        ClaimReimburseBO objClaimReimburseBO = new ClaimReimburseBO();
        objHelperBAL = new HelperBAL();
        objSMSEmailFooterMsgBAL = new SMSEmailFooterMsgBAL();

        string message;
        string subject = "";
        string refno = Convert.ToString(Request.QueryString["refno"]);
        string claimtype = Convert.ToString(Request.QueryString["ctype"]).Trim();
        string userID = Convert.ToString(Session["userid"]);

        DataTable dt = new DataTable();
        dt = objReImbursementClaimsBAL.FillRerequestDetails(refno);
        string tparesponse = "";
        string edstatus = "";
        string APPstatus = "";
        string totalAppAmt = "0";
        if (dt.Rows.Count > 0)
        {
            DataRow row = dt.Rows[0];
            if (row["totalappamount"].ToString().Length > 0)
            {
                totalAppAmt = row["totalappamount"].ToString();
            }
            tparesponse = row["tparesponse"].ToString();
            APPstatus = row["APVR_STATUS"].ToString();
            edstatus = row["EDC_STATUS"].ToString();
        }
        dt.Dispose();
        if ((edstatus.Length > 3) && (APPstatus.Length > 3))
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Request has already been processed !!');", true);
        }
        else
        {
            string entitycode = Convert.ToString(Session["entitycode"]);
            string pisEnable_flag = "N";
            bool execute = true;
            decimal appamt = 0;
            string userrole = Convert.ToString(Session["userRole"]);
            string role = "";
            if (userrole.Contains("Executive Director"))
            {
                role = "EDC";
                if (DropDownList1.SelectedIndex == 0)
                {
                    MessageLBL.Text = "Please select a status type";
                    execute = false;
                }
                if (DropDownList1.SelectedItem.Text.Trim() == "APPROVED")
                {
                    if (TextBox2.Text.Trim().Length < 1)
                    {
                        MessageLBL.Text = "Please enter approved amount";
                        execute = false;
                    }
                    else
                    {
                        appamt = Convert.ToDecimal(TextBox2.Text.Trim());
                        decimal appvr_appamount = 0;
                        if (Decimal.TryParse(txtappamount.Text.Trim(), out appvr_appamount))
                        {
                        }
                        if (appamt <= 0)
                        {
                            MessageLBL.Text = "Approved Amount should be greater than 0";
                            execute = false;
                        }
                        else if (appamt > Convert.ToDecimal(txttcost.Text.Trim()))
                        {
                            MessageLBL.Text = "Approved Amount cannot Exceed the Requested Amount !!";
                            execute = false;
                        }
                        string cachekey = "PISEnable_" + entitycode;
                        if (Cache[cachekey] == null)
                        {
                            objEntityInvoicesBAL.isPayerPlatformEnable(entitycode);
                        }
                        bool isPISEnable = (bool)Cache[cachekey];
                        decimal result = 0;
                        if (isPISEnable)
                        {
                            if (claimtype != "SP")
                            {
                                pisEnable_flag = "Y";
                                string remamt = TxtHidRemAmt.Value.Trim();
                                string validMember_policy = LblMember_PolicyValid.Text.Trim();
                                if (remamt.Length > 0)
                                {
                                    if (Decimal.TryParse(remamt, out result))
                                    {
                                        result = result + appvr_appamount;
                                        if (appamt > result)
                                        {
                                            MessageLBL.Text = "Approved/Enhanced Amount cannot Exceed the Remaining Sum Assured !!";
                                            execute = false;
                                        }
                                        else if ((validMember_policy.Contains("No")) || (validMember_policy.Contains("Expired")))
                                        {
                                            MessageLBL.Text = "You Cannot Approve This Case as Member is Invalid or Policy Expired !!";
                                            execute = false;
                                        }
                                    }
                                }
                            }
                        }


                    }
                }
                if ((DropDownList1.SelectedItem.Text.Trim() == "NEED MORE INFO") || (DropDownList1.SelectedItem.Text.Trim() == "DENIED") || (DropDownList1.SelectedItem.Text.Trim() == "CANCELLED"))
                {
                    appamt = 0;
                    TextBox2.Text = null;
                    Text1.Value = "Zero Only";
                }
            }
            else
            {
                if (ddlstatus.SelectedIndex == 0)
                {
                    MessageLBL.Text = "Please select a status type";
                    execute = false;
                }
                if (ddlstatus.SelectedItem.Text.Trim() == "APPROVED")
                {
                    if (txtappamount.Text.Trim().Length < 1)
                    {
                        MessageLBL.Text = "Please enter approved amount";
                        execute = false;
                    }
                    else
                    {
                        appamt = Convert.ToDecimal(txtappamount.Text);
                        if (appamt <= 0)
                        {
                            MessageLBL.Text = "Approved Amount should be greater than 0";
                            execute = false;
                        }
                        else if (appamt > Convert.ToDecimal(txttcost.Text.Trim()))
                        {
                            MessageLBL.Text = "Approved Amount cannot Exceed the Requested Amount !!";
                            execute = false;
                        }

                        decimal req_billAmt = 0;
                        if (Decimal.TryParse(txttcost.Text.Trim(), out req_billAmt))
                        {
                        }

                        string cachekey = "PISEnable_" + entitycode;
                        if (Cache[cachekey] == null)
                        {
                            objEntityInvoicesBAL.isPayerPlatformEnable(entitycode);
                        }
                        bool isPISEnable = (bool)Cache[cachekey];
                        decimal result = 0;
                        if (isPISEnable)
                        {
                            if (claimtype != "SP")
                            {
                                pisEnable_flag = "Y";
                                string remamt = TxtHidRemAmt.Value.Trim();
                                string validMember_policy = LblMember_PolicyValid.Text.Trim();
                                if (remamt.Length > 0)
                                {
                                    if (Decimal.TryParse(remamt, out result))
                                    {
                                        result = result + req_billAmt;
                                        if (appamt > result)
                                        {
                                            MessageLBL.Text = "Approved/Enhanced Amount cannot Exceed the Remaining Sum Assured !!";
                                            execute = false;
                                        }
                                        else if ((validMember_policy.Contains("No")) || (validMember_policy.Contains("Expired")))
                                        {
                                            MessageLBL.Text = "You Cannot Approve This Case as Member is Invalid or Policy Expired !!";
                                            execute = false;
                                        }

                                    }
                                }
                            }
                        }
                    }
                }
                if ((ddlstatus.SelectedItem.Text.Trim() == "NEED MORE INFO") || (ddlstatus.SelectedItem.Text.Trim() == "DENIED") || (ddlstatus.SelectedItem.Text.Trim() == "CANCELLED"))
                {
                    appamt = 0;
                    txtappamount.Text = null;
                    txtappinwords.Value = "Zero Only";
                }
            }
            if (execute)
            {
                bool emailSend = false;
                try
                {
                    string ddl = "";
                    string ddl1 = "";
                    Decimal appAmt = 0;
                    string remarks = "";
                    string appamtinwords = "";
                    if (userrole.Contains("Executive Director"))
                    {
                        ddl1 = DropDownList1.SelectedItem.Text;
                        ddl = ddl1 + "-ED";
                        appamtinwords = Text1.Value.Trim();
                        remarks = TextBox1.Text.Trim();
                        if (remarks.Length > 1000)
                        {
                            remarks = remarks.Substring(0, 1000);
                        }
                    }
                    else
                    {
                        ddl1 = ddlstatus.SelectedItem.Text;
                        ddl = ddl1;
                        remarks = txtaremarks.Value.Trim();
                        if (remarks.Length > 1000)
                        {
                            remarks = remarks.Substring(0, 1000);
                        }
                        appamtinwords = txtappinwords.Value.Trim();
                    }


                    string timeNow = DateTime.Now.ToString();

                    objClaimReimburseBO.REFNO = refno;
                    objClaimReimburseBO.CLAIMNO = LBLauthNo.Text.Trim();
                    objClaimReimburseBO.TPARESPONSE = ddl1;
                    objClaimReimburseBO.CLAIMSTATUS = ddl;

                    objClaimReimburseBO.APPAMOUNT = appamt;
                    objClaimReimburseBO.APPAMOUNTWORDS = appamtinwords;
                    objClaimReimburseBO.APPROVEDBY = userID;
                    objClaimReimburseBO.REMARKS = remarks;

                    objClaimReimburseBO.ROOMRENT = txtroomrent.Value.Trim();
                    objClaimReimburseBO.TPAOTHERCAPS = txtdocfee.Value.Trim();
                    objClaimReimburseBO.TPAOTHERCAPS = TxtOthercaps.Value.Trim();
                    objClaimReimburseBO.TOTALAPPAMOUNT = appamt;

                    objClaimReimburseBO.DISP_CLINICS = "";
                    objClaimReimburseBO.ADVISEDBY = "";
                    objClaimReimburseBO.TPA_FILENO = "";
                    objClaimReimburseBO.ICUCAP = TxtICUCap.Value.Trim();

                    decimal decMedical, decInvestigatn, decSurgeon, decAsstsurgeon, decAnethesia, decOtcap, decOtpakcap;
                    Decimal.TryParse(Text2.Value.Trim(), out decMedical);
                    Decimal.TryParse(Text3.Value.Trim(), out decInvestigatn);
                    Decimal.TryParse(TxtSurgeonChargesCAP.Value.Trim(), out decSurgeon);
                    Decimal.TryParse(TxtAsstSurgeonCAP.Value.Trim(), out decAsstsurgeon);
                    Decimal.TryParse(TxtAnesthesiaCAP.Value.Trim(), out decAnethesia);
                    Decimal.TryParse(txtexpenCAP.Value.Trim(), out decOtcap);
                    Decimal.TryParse(TxtOTPackageCAP.Value.Trim(), out decOtpakcap);

                    objClaimReimburseBO.MEDICINE_CAP = decMedical;
                    objClaimReimburseBO.INVESTIGATION_CAP = decInvestigatn;
                    objClaimReimburseBO.SURGEON_CAP = decSurgeon;
                    objClaimReimburseBO.ASSTSURGEON_CAP = decAsstsurgeon;

                    objClaimReimburseBO.ANESTHESIA_CAP = decAnethesia;
                    objClaimReimburseBO.OT_CAP = decOtcap;
                    objClaimReimburseBO.DURSTAY = TxtDurationCAP.Value.Trim();
                    objClaimReimburseBO.OTPACKAGE_CAP = decOtpakcap;

                    //updateCommand.Parameters.AddWithValue("vuserole", role);

                    int cnt = GridSpecialClaim.Rows.Count;
                    string sptype = "";
                    string txtcost = "";
                    for (int j = 0; j < cnt; j++)
                    {
                        sptype = sptype + "|" + GridSpecialClaim.Rows[j].Cells[0].Text.Trim();
                        txtcost = txtcost + "|" + ((TextBox)GridSpecialClaim.Rows[j].Cells[1].FindControl("TxtSpecialCap")).Text.Replace("&nbsp;", "");
                    }
                    if (sptype.Length > 2)
                    {
                        sptype = sptype.Remove(0, 1);
                        txtcost = txtcost.Remove(0, 1);
                    }

                    objClaimReimburseBO.SP_APPCLAIMTYPE = sptype;
                    objClaimReimburseBO.SP_CLAIMTYPECAP = txtcost;

                    string patient_name = txtpname.Text.Trim();
                    string hosp_name = TxtHospName.Text.Trim();
                    string patient_TPA = Session["entityname"].ToString();





                    try
                    {
                        subject = "Claim ReImbursment Request Status";
                        objReImbursementClaimsBAL.InsertClaimsReimburseResponse(objClaimReimburseBO, role);
                        string msg = "Response For  " + patient_name + " Is Submitted..";
                        Session.Add("msg", msg);
                        emailSend = true;
                    }
                    catch (Exception ex)
                    {
                        emailSend = false;
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "CounterStart=2;enablebutton();", true);
                        MessageLBL.Text = "Response cannot be submitted. Please check the  Data & Re-submit !!";
                        // MessageLBL.Text = ex.Message;
                    }
                    finally
                    {
                        if (emailSend)
                        {
                            string to = txtmail.Text.Trim();
                            string tomobile = txtmobile.Text.Trim();
                            if (tomobile.Length > 9)
                            {
                                string smsmessage = "PATIENT NAME: " + patient_name +
                                "\nHOSPITAL: " + hosp_name +
                                "\nPAYER: " + patient_TPA +
                                "\nPAYER RESPONSE: " + ddl +
                                "\nAPPROVED AMT: " + appamt.ToString() +
                                "\nPOWERED BY www.remedinet.com";
                                string smssender = " eClaims";
                                objSMSEmailFooterMsgBAL.SMSGen(tomobile, smsmessage, smssender);
                            }
                            if (to.Length > 3)
                            {
                                string cc = "";

                                message = "\n\t\tPATIENT NAME: " + patient_name +
                                "\n\t\tHOSPITAL: " + hosp_name +
                                "\n\t\tPAYER: " + patient_TPA +
                                "\n\t\tPAYER RESPONSE: " + ddl +
                               "\n\t\tAPPROVED AMOUNT: " + appamt.ToString() +
                                "\n\t\tPAYER REMARKS: " + remarks +
                                "\n\t\tRESPONSE DATE TIME: " + timeNow +
                                "\n\n\n-------------------------------------------------------------------------------------------------------------------------------------------------------------------\n" +
                                "POWERED BY  www.remedinet.com .\n\n\n" +
                                "DISCLAIMER: The information in this message is confidential and may be legally privileged. It is intended solely for the addressee. Access to this message by anyone else is unauthorized. If you are not the intended recipient, any disclosure, copying, or distribution of the message, or any action or omission taken by you in reliance on it, is prohibited and may be unlawful. Please immediately contact the sender if you have received this message in error. The organization is not responsible for any damage caused by a virus or alteration of the e-mail by a third  party or otherwise .The contents of this message may not necessarily represent the views or policies of Remedinet Technologies Private Limited. Thank you: Remedinet Technologies Private Limited.";

                                objHelperBAL.EmailGenerator(to, cc, subject, message);
                            }
                        }
                    }
                }
                finally
                {
                    if (emailSend)
                    {
                        Response.Redirect("Claims.aspx");
                    }
                }
            }
        } //IF ODRTPA>READ
    }

    private bool FinalValidation()
    {
        HtmlInputText[] BillAmnt = new HtmlInputText[] { txtroomrent, TxtICUCap, Text2, Text3, TxtSurgeonChargesCAP, TxtAnesthesiaCAP, txtexpenCAP, txtdocfee, TxtOthercaps, TxtDurationCAP, TxtOTPackageCAP, TxtAsstSurgeonCAP };
        long result1;
        double result = 0;
        for (int i = 0; i < BillAmnt.Length; i++)
        {
            if (BillAmnt[i].Value.Trim().Length > 0)
            {
                if (!Int64.TryParse(BillAmnt[i].Value.Trim(), out result1))
                {
                    MessageLBL.Text = "Please Enter Payer/TPA CAP Details value in Number !! ";
                    return false;
                }
            }
        }

        if (txtappamount.Text.Trim().Length > 0)
        {
            if (!Int64.TryParse(txtappamount.Text.Trim(), out result1))
            {
                MessageLBL.Text = "Please Enter Approved Amount value in Number !! ";
                return false;
            }
        }
        if (TextBox2.Text.Trim().Length > 0)
        {
            if (!Int64.TryParse(TextBox2.Text.Trim(), out result1))
            {
                MessageLBL.Text = "Please Enter Approved Amount value in Number !! ";
                return false;
            }
        }
        return true;
    }

    private void FillPatientDetails(string refno)
    {
        string entitycode = Session["entitycode"].ToString();
        objEntityInvoicesBAL = new EntityInvoicesBAL();
        objReImbursementClaimsBAL = new ReImbursementClaimsBAL();
        objMemberBAL = new MemberBAL();
        //string sql = "SELECT * FROM CLAIM_REIMBURSE where refno=?";
        //OleDbCommand cmd = new OleDbCommand(sql, conn);
        //cmd.Parameters.AddWithValue("vrefnO", refno);
        //OleDbDataAdapter adpt = new OleDbDataAdapter(cmd);
        DataTable claimdt = new DataTable();
        //adpt.Fill(claimdt);
        claimdt = objReImbursementClaimsBAL.FillRerequestDetails(refno);
        if (claimdt.Rows.Count > 0)
        {
            DataRow odr = claimdt.Rows[0];
            txtpname.Text = odr["PR_NAME"].ToString();
            ddlsex.Text = odr["PR_SEX"].ToString();
            if (odr["PR_SEX"].ToString().Equals("Male"))
            {
                TRMAT0.Visible = false;
                TRMAT1.Visible = false;
                TRMAT2.Visible = false;
                TRMAT3.Visible = false;
            }

            string cachekey = "PISEnable_" + entitycode;
            if (Cache[cachekey] == null)
            {
                objEntityInvoicesBAL.isPayerPlatformEnable(entitycode);
            }
            bool isPISEnable = (bool)Cache[cachekey];
            if (isPISEnable)
            {
                TR_BalanceSumAssured.Visible = true;
                TR_BalanceSumAssured1.Visible = true;
                string submission_time = odr["DATETIME1"].ToString();
                string[] Balance_SumAssured = objMemberBAL.CalculateSumAssured(odr["PR_POLNO"].ToString(), odr["PR_TPAID"].ToString(), entitycode, submission_time);

                LblMember_PolicyValid.Text = Balance_SumAssured[0];
                lblRemAmt.Text = Convert.ToString(Balance_SumAssured[3]);
                TxtHidRemAmt.Value = Convert.ToString(Balance_SumAssured[3]);
                LblPreAuth.Text = Balance_SumAssured[4];
                LblClaim.Text = Balance_SumAssured[5];

            }

            string tpaid = odr["pr_tpaid"].ToString();
            string cardno = odr["pr_polno"].ToString();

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
                a_ViewClaims.HRef = "~/Payer/PayerMemberPreauthClaimData.aspx?cardno=" + cardno + "&membid=" + tpaid;
            }


            txtage.Text = odr["PR_AGE"].ToString();
            txtcorporate.Text = odr["PR_CORP"].ToString();
            txtEmpName.Text = odr["EMPLOYEENAME"].ToString();
            LblProvider.Text = odr["PR_TPA"].ToString();
            txtEmpID.Text = odr["PR_CORPID"].ToString();
            TxtPhone.Text = odr["PR_PHONE"].ToString();
            DDLtpaZone.Text = odr["TPAZONE"].ToString();
            TxtCGHSCardValidity.Text = odr["TOKEN_VAL"].ToString();
            txttpaid.Text = odr["PR_TPAID"].ToString();
            TXTIPNum.Text = odr["PR_IPOPNO"].ToString();
            txtmobile.Text = odr["PR_MOBILE"].ToString();
            txtaddr.Text = odr["PR_ADD"].ToString();
            CityTB.Text = odr["PR_LOC"].ToString();
            CountryTB.Text = odr["PR_COUNTRY"].ToString();
            txtcorporate.Text = odr["PR_CORP"].ToString();
            string[] Relation = odr["RELATION"].ToString().Split('|');
            if (Relation.Length == 2)
            {
                txtrelation.Text = Relation[1];
            }
            else
            {
                txtrelation.Text = odr["RELATION"].ToString(); ;
            }
            txtEmpID.Text = odr["PR_CORPID"].ToString();
            lblInsComp.Text = odr["PR_INSCOMP"].ToString();
            txtpolno.Text = odr["PR_POLNO"].ToString();
            txtmail.Text = odr["PR_EMAIL"].ToString();
            PostalCodeTB.Text = odr["PR_PINCODE"].ToString();
            txtcardtype.Text = odr["PR_POLTYPE"].ToString();
            TxtHospName.Text = odr["HOSPNAME"].ToString();
            txthospadd.Text = odr["HOSP_ADDRESS"].ToString();
            txthospcity.Text = odr["HOSP_LOC"].ToString();
            TxtProviderPhone.Text = odr["HOSP_PHONE"].ToString();
            ViewState["HID"] = odr["HISTORYSIZE"].ToString();
            txtbankname.Text = odr["PR_BANK"].ToString();
            txtbankmicr.Text = odr["PR_MICRCODE"].ToString();
            txtbankac.Text = odr["PR_ACCNO"].ToString();
            txtbankcity.Text = odr["BANK_LOC"].ToString();
            if (odr["PR_INSCOMP"].ToString().Length > 3)
            {
                lblInsComp.Text = GetIncompName(odr["PR_INSCOMP"].ToString());
            }
            txtailment.Text = odr["ADAILMENT"].ToString();
            txtdofpail.Text = odr["DURADAILMENT"].ToString();
            txtehistory.Text = odr["EARHISOFAILMENT"].ToString();
            txtcfinding.Text = odr["RELAVANTCLINFIND"].ToString();
            TxtComplication.Text = odr["ANYPREDIS"].ToString();
            //new field add
            DdlFamilyType.Text = odr["FAMILYTYPE"].ToString();
            DdlFamilyCardType.Text = odr["FAMILYCARDTYPE"].ToString();
            DdlVillage.Text = odr["VILLAGE"].ToString();
            lblEpilepsy.Text = odr["EPILEPSY"].ToString();
            LblCancer.Text = odr["CANCER"].ToString();
            lblarthiritis.Text = odr["ARTHRITIS"].ToString();
            LblCongDisease.Text = odr["CONGENT_DISEASE"].ToString();
            LblConsagMarriage.Text = odr["CONSANG_MARRIAGE"].ToString();
            lblsmoking.Text = odr["SMOKING"].ToString();
            lbldutydoctor.Text = odr["DUTYDOC_CHARGES"].ToString();
            LblAnesthesia.Text = odr["ANESTHESIA_CHARGES"].ToString();
            LblConsumables.Text = odr["CONSUMABLES_CHARGES"].ToString();
            lblDiet.Text = odr["DIET_CHARGES"].ToString();
            LblBedsidecharges.Text = odr["BEDSIDE_CHARGES"].ToString();
            txtexpen.Text = odr["ASSTSURGEON_CHARGES"].ToString();

            string[] preillnessdueto = odr["PRESENTILLNESSDUETO"].ToString().Split('|');
            for (int i = 0; i < preillnessdueto.Length; i++)
            {
                foreach (ListItem item in CBLIllnessReasons.Items)
                {
                    if (item.Text.Equals(preillnessdueto[i]))
                    {
                        item.Selected = true;
                        break;
                    }
                }
            }
            string[] tpoanesthesia = odr["TYPEOFANESTHESIA"].ToString().Split('|');
            for (int i = 0; i < tpoanesthesia.Length; i++)
            {
                foreach (ListItem item in CBLAnesthesiaType.Items)
                {
                    if (item.Text.Equals(tpoanesthesia[i]))
                    {
                        item.Selected = true;
                        break;
                    }
                }
            }
            LblPulse.Text = odr["PULSE"].ToString();
            LblCNS.Text = odr["CNS"].ToString();
            LblICUCharge.Text = odr["ICU_CHARGES"].ToString();

            string spclaimtypegvfill = odr["CLAIMTYPE"].ToString().Trim();
            if (spclaimtypegvfill.Equals("SP"))
            {
                TR_Special_Process.Visible = true;
                string spappclaimtype = odr["SP_CLAIMTYPE"].ToString().Trim();
                string spappclaimtypeCAP = odr["SP_CLAIMTYPECAP"].ToString().Trim();
                if (spappclaimtype.Length > 3)
                {
                    string[] spclaimtype = spappclaimtype.Split('|');
                    string[] spclaimtypeCAP = spappclaimtypeCAP.Split('|');
                    int count = 0;
                    DataTable spclaimdt = new DataTable();
                    spclaimdt.Columns.Add("SP_CLAIMTYPE");
                    spclaimdt.Columns.Add("SP_CLAIMTYPECAP");
                    for (int i = 0; i < spclaimtype.Length; i++)
                    {
                        if (spclaimtype[i].Length > 3)
                        {
                            DataRow newrow = spclaimdt.NewRow();
                            newrow["SP_CLAIMTYPE"] = spclaimtype[i];

                            if (odr["SP_APPCLAIMTYPE"].ToString().Length > 2)
                            {
                                newrow["SP_CLAIMTYPECAP"] = spclaimtypeCAP[i];
                            }
                            spclaimdt.Rows.Add(newrow);

                            count++;
                        }
                    }
                    GridSpecialClaim.DataSource = spclaimdt;
                    GridSpecialClaim.DataBind();
                }
            }
            else
            {
                TR_Special_Process.Visible = false;
            }
            //new field add

            txtpdiagnosis1.Text = odr["PDIAGNOSIS1"].ToString();
            txtpdiagnosis2.Text = odr["PDIAGNOSIS2"].ToString();
            TxtICD1.Text = odr["ICD1"].ToString();
            TxtICD2.Text = odr["ICD2"].ToString();
            txtinvest.Text = odr["INVESTIGATION"].ToString();
            txtintensive.Text = odr["INTENSIVECARE"].ToString();
            txtmedical.Text = odr["MEDICALMANGEMENT"].ToString();
            txtsmanage.Text = odr["SURGICALMANAGEMENT"].ToString();
            txtprothers.Text = odr["OTHERTREATMENT"].ToString();
            TxtCPT1.Text = odr["CPTCODE1"].ToString();
            TxtCPT2.Text = odr["CPTCODE2"].ToString();
            TxtCPT3.Text = odr["CPTCODE3"].ToString();
            TxtCPT4.Text = odr["CPTCODE4"].ToString();
            TxtCPT5.Text = odr["CPTCODE5"].ToString();

            txtBP.Text = odr["BP"].ToString();
            txtCVS.Text = odr["CSV"].ToString();
            txtPA.Text = odr["PA"].ToString();
            txtRS.Text = odr["RS"].ToString();
            txtHT.Text = odr["HYPERTENSION"].ToString();
            txtDiabetic.Text = odr["DIABETICS"].ToString();
            txtHeart.Text = odr["HEARTDISEASE"].ToString();
            txtcopd.Text = odr["COPD"].ToString();
            txtstd.Text = odr["STD"].ToString();
            txtAsthama.Text = odr["ASTHMA"].ToString();
            txtDiseases.Text = odr["OTHERDISEAS"].ToString();
            txtAlcoholDrug.Text = odr["ALCOHOL_DRUGS"].ToString();
            txtg.Text = odr["G"].ToString();
            txtp.Text = odr["P"].ToString();
            txtl.Text = odr["L"].ToString();
            txta.Text = odr["A"].ToString();
            txtlmp.Text = odr["LMP"].ToString();
            txtedd.Text = odr["EDD"].ToString();
            ddlexpected.Text = odr["EXPECTED"].ToString();

            txtinjuri.Text = odr["CAUSEOFINJURY"].ToString();
            txtinjurydate.Text = odr["DATEOFINJURY"].ToString();
            rbDocCer.Text = odr["FIR"].ToString();
            txtFromDate.Text = odr["ADATE"].ToString();
            txtToDate.Text = odr["DDATE"].ToString();
            TxtDocName.Text = odr["TREATDOCTOR"].ToString();
            txtregno.Text = odr["DOC_REGNO"].ToString();
            txtdphone.Text = odr["DOCPHONE"].ToString();


            string packagedesc = "";
            if (odr["PACKAGE_PRO"].ToString().Length > 0)
            {
                packagedesc = odr["PACKAGE_PRO"].ToString() + " : " + odr["PACKAGE_RATE"].ToString();
            }
            if (odr["PACKAGE_PROC2"].ToString().Length > 0)
            {
                packagedesc = packagedesc + "<br>" + odr["PACKAGE_PROC2"].ToString() + " : " + odr["PACKAGE_RATE2"].ToString();
            }
            if (odr["PACKAGE_PROC3"].ToString().Length > 0)
            {
                packagedesc = packagedesc + "<br>" + odr["PACKAGE_PROC3"].ToString() + " : " + odr["PACKAGE_RATE3"].ToString();
            }
            if (odr["PACKAGE_PROC4"].ToString().Length > 0)
            {
                packagedesc = packagedesc + "<br>" + odr["PACKAGE_PROC4"].ToString() + " : " + odr["PACKAGE_RATE4"].ToString();
            }
            if (odr["PACKAGE_PROC5"].ToString().Length > 0)
            {
                packagedesc = packagedesc + "<br>" + odr["PACKAGE_PROC5"].ToString() + " : " + odr["PACKAGE_RATE5"].ToString();
            }
            //lblpackage.Text = packagedesc;
            if (packagedesc.Length > 2)
            {
                TR_Packagerate.Visible = true;
                TxtPackage.Text = packagedesc;
            }
            else
            {
                TR_Packagerate.Visible = false;
            }


            string[] RoomType = odr["ROOMTYPE"].ToString().Split('|');
            string roomno = "";
            if (RoomType.Length == 3)
            {
                if (RoomType[0] != null)
                {
                    TxtRoomType.Text = RoomType[0];
                }
                if (RoomType[1] != null)
                {
                    if (RoomType[1].Length > 0)
                    {
                        roomno = RoomType[1];
                    }
                }
                if (RoomType[2] != null)
                {
                    if (RoomType[2].Length > 0)
                    {
                        roomno = roomno + "/" + RoomType[2];
                    }
                }
            }
            else
            {
                TxtRoomType.Text = odr["ROOMTYPE"].ToString();
            }
            TxtRoomNo.Text = roomno;

            txtdfee.Text = odr["docfees"].ToString();
            TxtImplantName.Text = odr["IMPLANTNAME"].ToString();
            txtdurstay.Text = odr["DURSTAY"].ToString();
            txtrrent.Text = odr["ROOMRENT"].ToString();
            txtmedicine.Text = odr["MEDICINE"].ToString();
            txticharge.Text = odr["INVCHARGES"].ToString();
            txtothers.Text = odr["OTHERCHARGES"].ToString();
            txtexpen.Text = odr["SEREXPENCIES"].ToString();
            txttcost.Text = odr["TREATMENTCOST"].ToString();
            Txttcostwords.Text = odr["TCINWORDS"].ToString();
            txtcasheet.Text = odr["CASESHEET"].ToString();

            string uploadedfiles = odr["FILES"].ToString().Trim();
            string fileremarks = odr["FILE_REMARKS"].ToString().Trim();
            if (uploadedfiles.Length > 3)
            {
                string[] upfiles = uploadedfiles.Split('|');
                string[] remarks = fileremarks.Split('|');
                int count = 0;
                DataTable Filedt = new DataTable();
                Filedt.Columns.Add("FILENAME");
                Filedt.Columns.Add("REMARKS");
                for (int i = 0; i < upfiles.Length; i++)
                {
                    if (upfiles[i].Length > 3)
                    {
                        DataRow newrow = Filedt.NewRow();
                        newrow["FILENAME"] = upfiles[i];
                        newrow["REMARKS"] = remarks[i];
                        Filedt.Rows.Add(newrow);
                        count++;
                    }
                }
                GVUploadedFiles.DataSource = Filedt;
                GVUploadedFiles.DataBind();

                if (count > 1)
                {
                    LbDownloadAll.Visible = true;
                }

            }

            LblHospRegno.Text = odr["HOSPREGNO"].ToString();
            LblHospSize.Text = odr["HOSPSIZE"].ToString();
            LblImplantCharge.Text = odr["IMPLANTCHARGES"].ToString();
            LblSurgeonfees.Text = odr["SURGEONFEES"].ToString();
            LblNurseCharge.Text = odr["NURSECHARGES"].ToString();
            LblOTCharges.Text = odr["OTCHARGE"].ToString();
            LblICUCharge.Text = odr["ICUCAP"].ToString();
            if (odr["ENCLOSEDDOC"].ToString().Length > 3)
            {
                string[] chklist = odr["ENCLOSEDDOC"].ToString().Split('|');
                string enclosdoc = "";
                for (int i = 1; i < chklist.Length; i++)
                {
                    enclosdoc += i.ToString() + "." + chklist[i - 1] + " ";
                }
                LblEnloseddoc.Text = enclosdoc;
            }

            if (odr["VISITTYPE"].ToString().Equals("1"))
            {
                LblVisitType.Text = "Post-Hospitalization";
            }
            else
            {
                LblVisitType.Text = "Pre-Hospitalization";
            }
            if (odr["CLAIMSTATUS"].ToString().Equals("CANCELLED"))
            {
                BtnSubmit.Visible = false;
                if (odr["CANCEL_REM"].ToString().Length > 3)
                {
                    LblCancelRem.Text = "Cancellation Remarks: " + odr["CANCEL_REM"].ToString() + "; Cancelled By " + odr["CANCELBY"].ToString();
                }
            }
            string tparesponse = odr["TPARESPONSE"].ToString().Trim();
            string userrole = Convert.ToString(Session["userRole"]);

            if (tparesponse.Length > 3)
            {
                BtnSubmit.Visible = false;
                ddlstatus.Visible = false;
                LblStatus.Visible = true;
                if (userrole.Contains("Executive Director"))
                {
                    if (odr["EDC_STATUS"].ToString().Trim().Length < 3)
                    {
                        BtnSubmit.Visible = true;
                        TR_EDC.Visible = true;
                        TextBox1.ReadOnly = false;
                        txtappamount.ReadOnly = true;
                        DropDownList1.Items.Add("Select Status");
                        DropDownList1.Items.Add("APPROVED");
                        DropDownList1.Items.Add("NEED MORE INFO");
                        DropDownList1.Items.Add("DENIED");
                        DropDownList1.Items.Add("CANCELLED");
                    }
                }
                if (odr["APVR_STATUS"].ToString().Trim().Length > 3)
                {
                    LblStatus.Text = odr["APVR_STATUS"].ToString().Trim();
                    lblappname.Text = odr["APVR_BY"].ToString().Trim();
                    txtappamount.Text = odr["APVR_AMT"].ToString().Trim();
                    txtappinwords.Value = odr["APVR_AMTWORDS"].ToString().Trim();
                    txtaremarks.Value = odr["APVR_REMARKS"].ToString().Trim();
                }
                if (odr["EDC_STATUS"].ToString().Trim().Length > 3)
                {
                    TR_EDC.Visible = true;
                    DropDownList1.Visible = false;
                    Label1.Visible = true;
                    Label1.Text = odr["EDC_STATUS"].ToString().Trim();
                    Label2.Text = odr["EDC_BY"].ToString().Trim();
                    TextBox2.Text = odr["EDC_AMT"].ToString().Trim();
                    Text1.Value = odr["EDC_AMTWORDS"].ToString().Trim();
                    TextBox1.Text = odr["EDC_REMARKS"].ToString().Trim();
                }
                else
                {
                    LblStatus.Text = odr["CLAIMSTATUS"].ToString().Trim();
                    lblappname.Text = odr["APPROVEDBY"].ToString().Trim();
                    LBLauthNo.Text = odr["CLAIMNO"].ToString().Trim();
                    txtappamount.Text = odr["APPAMOUNT"].ToString().Trim();
                    txtappinwords.Value = odr["APPAMOUNTWORDS"].ToString().Trim();
                    txtaremarks.Value = odr["REMARKS"].ToString().Trim();
                }
                LBLauthNo.Text = odr["CLAIMNO"].ToString().Trim();
                txtroomrent.Value = odr["TPAROOMRENT"].ToString().Trim();
                txtdocfee.Value = odr["TPADOCTORFEE"].ToString().Trim();
                TxtOthercaps.Value = odr["TPAOTHERCAPS"].ToString().Trim();
                TxtICUCap.Value = odr["ICUCAP"].ToString().Trim();
                Text2.Value = odr["MEDICINE_CAP"].ToString().Trim();
                Text3.Value = odr["INVESTIGATION_CAP"].ToString().Trim();
                TxtSurgeonChargesCAP.Value = odr["SURGEON_CAP"].ToString().Trim();
                TxtAsstSurgeonCAP.Value = odr["ASSTSURGEON_CAP"].ToString().Trim();
                TxtAnesthesiaCAP.Value = odr["ANESTHESIA_CAP"].ToString().Trim();
                txtexpenCAP.Value = odr["OT_CAP"].ToString().Trim();
                TxtDurationCAP.Value = odr["DURSTAY_CAP"].ToString().Trim();
                TxtOTPackageCAP.Value = odr["OTPACKAGE_CAP"].ToString().Trim();

            }
            else
            {
                if (userrole.Contains("Executive Director"))
                {
                    if (odr["EDC_STATUS"].ToString().Trim().Length < 3)
                    {
                        BtnSubmit.Visible = false;
                    }
                }
                ddlstatus.Items.Add("Select Status");
                ddlstatus.Items.Add("APPROVED");
                ddlstatus.Items.Add("NEED MORE INFO");
                ddlstatus.Items.Add("DENIED");
                ddlstatus.Items.Add("CANCELLED");
            }
            if (odr["VREMARKS"].ToString().Trim().Length > 5)
            {
                TxtValidation.Text = odr["VREMARKS"].ToString().Trim();
                LblValidatorTime.Text = "Validated By " + odr["VID"].ToString() + " at Time: " + odr["VTIME"].ToString();
                BtnClaimRem.Visible = false;
            }
            else
            {
                if (userrole.ToLower().Contains("validator"))
                {
                }
                else
                {
                    TR_CGHS_ECHS.Visible = false;
                }
            }

            claimdt = new DataTable();
            claimdt = objReImbursementClaimsBAL.FillReImbursementHistory(refno);
            //sql = "SELECT HID,refno,claimtype,CUS_REQUEST,CLAIMSTATUS,TPARESPONSE,TO_CHAR(DATETIME,'dd/MM/yyyy HH12:MI:SS AM') DATETIME,TO_CHAR(AUTHORIZEDTIME,'dd/MM/yyyy HH12:MI:SS AM') AUTHORIZEDTIME,TOTALAPPAMOUNT,approvedby FROM CLAIM_REIMBURSE_HIST where REFNO=? order by HID asc";
            //cmd = new OleDbCommand(sql, conn);
            //cmd.Parameters.AddWithValue("vrefno", refno);
            //adpt = new OleDbDataAdapter(cmd);

            //adpt.Fill(claimdt);
            HistoryGridView.DataSource = claimdt;
            HistoryGridView.DataBind();
        }
    }

    private bool Check_PackageRateAvailable(string payercode, string providercode)
    {
        objPackageBAL = new PackageBAL();
        bool isPackageAvailable = objPackageBAL.Check_PackageRateAvailable(payercode, providercode);
        //string select_string = "select PAYER,PROVIDER FROM PACKAGERATE_DATA1 where PAYER=?  AND PROVIDER=? ";
        //OleDbCommand cmd = new OleDbCommand(select_string, conn);
        //cmd.Parameters.AddWithValue("vpayercode", payercode);
        //cmd.Parameters.AddWithValue("vprovidercpde", providercode);
        //try
        //{
        //    conn.Open();
        //    OleDbDataReader odr = cmd.ExecuteReader();
        //    bool odrData = odr.Read();
        //    conn.Close();
        //    return odrData;
        //}
        //finally
        //{
        //    if (conn != null)
        //        conn.Close();
        //}
        return isPackageAvailable;
    }

    private string GetIncompName(string inscompcode)
    {
        string inscompname = "";
        try
        {
            DataTable entityDT = null;
            objNewEntityBAL = new NewEntityBAL();

            if (Application["InsCompName"] == null)
            {
                Application["InsCompName"] = objNewEntityBAL.GetINSCompName();
            }
            entityDT = (DataTable)Application["InsCompName"];
            foreach (DataRow dr in entityDT.Rows)
            {
                if (dr[dr.Table.Columns[0]].ToString().Equals(inscompcode.Trim()))
                {
                    inscompname = dr[dr.Table.Columns[1]].ToString();
                    break;
                }
            }
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return inscompname;
    }


    #endregion


}
