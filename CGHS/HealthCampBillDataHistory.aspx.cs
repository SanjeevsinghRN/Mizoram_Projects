using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using AjaxControlToolkit;
using System.IO;
using PdfSharp.Pdf;
using PdfSharp.Drawing;
using PdfSharp.Pdf.IO;
using ICSharpCode.SharpZipLib.Zip;

public partial class CGHS_HealthCampBillData : System.Web.UI.Page
{
    #region PRIVATE DATA
    HealthCampBillRequestBAL objHealthCampBillRequestBAL = null;
    HelperBAL objHelperBAL = null;
    #endregion

    #region EVENT METHODS
    protected void Page_Load(object sender, EventArgs e)
    {
        string refno = "";
        string Hid = "";
        string logOutURL = "~/hConnect/SessionExpiredhCon.htm";
        objHelperBAL = new HelperBAL();
        objHealthCampBillRequestBAL = new HealthCampBillRequestBAL();
        try
        {
            if (Session["userid"] == null)
            {
                Response.Redirect(logOutURL);
            }
            else
            {

                if (!IsPostBack)
                {
                    //ViewState["PKGTOTALAMT"] = "";
                    string entitytype = Convert.ToString(Session["entitytype"]);
                    string userrole = Convert.ToString(Session["userRole"]);
                    string userid = Convert.ToString(Session["userid"]);
                    string entitycode = Convert.ToString(Session["entitycode"]);
                    if (userrole.Contains("Manager") || userrole.Contains("CampCoordinator"))
                    {
                        if (Convert.ToString(Request.QueryString["REFNO"]) != null)
                        {
                            refno = Convert.ToString(Request.QueryString["REFNO"]);
                            ViewState["Reffno"] = Convert.ToString(refno);
                            if (refno.Length > 3 && refno.Length < 31)
                            {
                                if (objHelperBAL.CheckBlackList(refno))
                                {
                                    Session["msg"] = "Invalid Ref No.";
                                    Server.Transfer("HealthCampBillInbox.aspx", false);
                                }
                                else
                                {
                                    if (Convert.ToString(Request.QueryString["HID"]) != null)
                                    {
                                        Hid = Convert.ToString(Request.QueryString["HID"]);
                                        if (objHelperBAL.CheckBlackList(Hid) || (Hid.Length < 0 && Hid.Length > 3))
                                        {
                                            Session["msg"] = "Invalid Hid No.";
                                            Server.Transfer("HealthCampBillInbox.aspx", false);
                                        }
                                    }
                                    else
                                    {
                                        Hid = objHealthCampBillRequestBAL.GetMaxHid(refno);
                                    }
                                    txtappamount.Attributes.Add("OnKeyPress", "javascript:return NumValidate(event);");
                                    txtPackagerate.Attributes.Add("OnKeyPress", "javascript:return NumValidate(event);");
                                    if (entitytype.Equals("H"))
                                    {
                                        BtnUnlock.Visible = false;
                                        BtnProcess.Visible = false;
                                    }
                                    else if (entitytype.Equals("T"))
                                    {

                                    }
                                    else
                                    {
                                        Response.Redirect(logOutURL);
                                    }
                                    DisplaySpeacialityGV(refno, Hid);
                                    DisplayFunctionaryGV(refno, Hid);
                                    DisplayMedicalStaffDetailGV(refno, Hid);
                                    DisplayNonMedicalStaffDetailGV(refno, Hid);
                                    DisplayHealthCampData(refno, Hid);
                                    DisplayHealthBillDetailData(refno, Hid);
                                    DisplayHCPackageGV(refno);
                                    DisplayRequestFielInfo(refno, Hid);
                                    //txtPackagerate.Text = Convert.ToString(ViewState["PKGTOTALAMT"]);
                                    //LOCK-UNLOCK
                                    // if (!userrole.Contains("CampCoordinator"))
                                    // {
                                    double lockval = 15;
                                    string cachkey = "HealthCampLockBill_" + refno + userrole;

                                    userid = Convert.ToString(Session["userid"]);
                                    if (Cache[cachkey] == null)
                                    {
                                        Cache.Insert(cachkey, userid, null, DateTime.Now.AddMinutes(lockval), TimeSpan.Zero);
                                        BtnUnlock.Visible = true;
                                    }
                                    else
                                    {
                                        string lockedby = Convert.ToString(Cache[cachkey]);
                                        if (lockedby != userid)
                                        {
                                            LblLockedBy.Text = "Locked By: " + lockedby;
                                            BtnUnlock.Visible = false;
                                            BtnProcess.Visible = false;
                                        }
                                        else
                                        {
                                            BtnUnlock.Visible = true;
                                        }
                                        lockedby = null;
                                    }
                                    userid = null;
                                    cachkey = null;
                                    //  }
                                }
                            }
                            else
                            {
                                Session["msg"] = "Invalid Ref No.";
                                Server.Transfer("HealthCampBillInbox.aspx", false);
                            }
                        }
                        else
                        {
                            Session["msg"] = "Invalid Ref No.";
                            Server.Transfer("HealthCampBillInbox.aspx", false);
                        }
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "popup_window=window.open('../hConnect/LoginPPN.aspx','_top','menubar=1,scrollbars=1,resizable=1');", true);
                    }
                }
            }
        }
        catch (HttpException ex)
        {
            LblMsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            LblMsg.Text = "There seems to be an Exception.  !!" + ex.ToString();
        }
        finally
        {
            objHelperBAL = null;
            objHealthCampBillRequestBAL = null;
        }
    }

    protected void GV_Specialities_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {

        }
        catch (HttpException ex)
        {
            LblMsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            LblMsg.Text = "There seems to be an Exception.  !!" + ex.ToString();
        }
    }

    protected void GVPackageDetail_OnRowDataBound(object sender, GridViewRowEventArgs e)
    {
        //if (!IsCallback)
        //{
            try
            {
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    ((CheckBox)e.Row.FindControl("chkpackege")).Attributes.Add("onclick", "javascript:GetPkgBillAmount()");

                    if (GVPackageDetail.DataKeys[e.Row.RowIndex].Values[0].ToString().Equals("1"))
                    {
                        ((CheckBox)e.Row.FindControl("chkpackege")).Checked = true;
                    }
                }
            }
            catch (HttpException ex)
            {
                LblMsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
            }
            catch (Exception ex)
            {
                LblMsg.Text = "There seems to be an Exception.  !!" + ex.ToString();
            }
        //}
    }

    protected void lnkPackageDetails_Click(object sender, EventArgs e)
    {
        try
        {
            string reffno = Convert.ToString(ViewState["Reffno"]);
            // Fetch the PACKAGEID
            LinkButton lb = sender as LinkButton;
            string PACKAGEID = lb.Text;
            lblCustValue.Text = PACKAGEID;
            DisplayHCPackageItemsGV(PACKAGEID, reffno);
            ModalPopupExtender1.Show();
        }
        catch (HttpException ex)
        {
            LblMsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            LblMsg.Text = "There seems to be an Exception.  !!" + ex.ToString();
        }
    }

    protected void BtnUnlock_Click(object sender, EventArgs e)
    {
        try
        {
            string userrole = Convert.ToString(Session["userRole"]);
            string refno = Convert.ToString(Request.QueryString["refno"]);
            string cachkey = "HealthCampLockBill_" + refno + userrole;
            Cache.Remove(cachkey);
            Session["msg"] = "Health Camp for Ref No: " + refno + " has been Unlocked !! ";
            if (userrole.Contains("Manager"))
            {
                Response.Redirect("~/CGHS/HealthCampTpaBillInbox.aspx");
            }
            else if (userrole.Contains("CampCoordinator"))
            {
                Response.Redirect("~/CGHS/HealthCampHospBillInbox.aspx");
            }
        }
        catch (HttpException ex)
        {
            LblMsg.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            LblMsg.Text = ex.ToString() + "There seems to be an exception. Please Inform the IT Team !!";
        }
    }

    protected void LbDownloadAll_OnClick(object sender, EventArgs e)
    {
        int filecount = GV_AttachDocuments.Rows.Count;
        string[] fPath = new string[filecount];
        FileInfo filetotal, tempfile;
        string fext = "";
        bool flagcreate = false;
        bool isopen = true;
        string fixedpath = ConfigurationManager.AppSettings["HCLocation"] + "\\";
        string refno = Convert.ToString(Request.QueryString["refno"]);
        string payer = Session["entityname"].ToString();
        string pdfFilePath = fixedpath + refno + "_"+ payer.Replace(" ","") + ".pdf";
        string zipFilePath = fixedpath + refno + "_" + payer.Replace(" ", "") + ".zip";
        GridViewRow row = null;
        string filename = "";
        for (int i = 0; i < filecount; i++)
        {
            filename = GV_AttachDocuments.Rows[i].Cells[0].Text;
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

    protected void BtnProcess_Click(object sender, EventArgs e)
    {
        objHealthCampBillRequestBAL = new HealthCampBillRequestBAL();
        DataTable dtTable = null;
        string refno = Convert.ToString(Request.QueryString["refno"]);
        string UpdateBy = Convert.ToString(Session["userid"]);
        string Hid = "";
        //string HospIsInPkg = "";
        string AppIsInPkg = "";
        double TotalPkgRate = 0;
        double ApproveAmt = 0;
        string status = "";
        string Payerremark = "";
        string ApproveAmtword = "";
        double TotalApprovepaybal = 0;
        try
        {
            if (validatestatus())
            {
                if (Convert.ToString(Request.QueryString["HID"]) != null)
                {
                    Hid = Convert.ToString(Request.QueryString["HID"]);
                }
                else
                {
                    Hid = objHealthCampBillRequestBAL.GetMaxHid(refno);
                }
                dtTable = new DataTable();
                dtTable.Columns.Add("REFNO");
                dtTable.Columns.Add("HID");
                dtTable.Columns.Add("CHARGE_TYPE_ID");
                dtTable.Columns.Add("AMOUNT_PAYABLE");
                dtTable.Columns.Add("AMOUNT_NOT_PAYABLE");
                dtTable.Columns.Add("CONFIRM_PACKAGE");

                foreach (GridViewRow GRrow in gvHealthCampBillingDetails.Rows)
                {
                    RadioButtonList RbConfirm = (RadioButtonList)GRrow.FindControl("RbConfirm");
                    TextBox TxtAmountPayable = (TextBox)GRrow.FindControl("txtAmountPayable");
                    TextBox TxtNotAmountPayable = (TextBox)GRrow.FindControl("txtAmountNotPayable");
                    DataRow dr = dtTable.NewRow();
                    dr["REFNO"] = refno;
                    dr["HID"] = Convert.ToInt64(Hid.Trim());
                    dr["CHARGE_TYPE_ID"] = gvHealthCampBillingDetails.DataKeys[GRrow.RowIndex].Value.ToString();
                    AppIsInPkg = RbConfirm.Text.Trim();
                    if (TxtAmountPayable.Text.Trim().Length < 1)
                    {
                        dr["AMOUNT_PAYABLE"] =0;
                    }
                    else
                    {
                        dr["AMOUNT_PAYABLE"] = TxtAmountPayable.Text.Trim();
                    }
                    if (TxtNotAmountPayable.Text.Trim().Length < 1)
                    {
                        dr["AMOUNT_NOT_PAYABLE"] = 0;
                    }
                    else
                    {
                        dr["AMOUNT_NOT_PAYABLE"] = TxtNotAmountPayable.Text.Trim();
                    }
                    dr["CONFIRM_PACKAGE"] = AppIsInPkg.ToString();
                    dtTable.Rows.Add(dr);
                }
                if (txtPackagerate.Text != "")
                {
                    TotalPkgRate = Convert.ToDouble(txtPackagerate.Text.Trim());
                }
                if (txtappamount.Text != "")
                {
                    ApproveAmt = Convert.ToDouble(txtappamount.Text.Trim());
                }
                if (txtTotalAmountPayable.Text != "")
                {
                    TotalApprovepaybal = Convert.ToDouble(txtTotalAmountPayable.Text.Trim());
                }
                ApproveAmtword = txtappinwords.Value;
                if (ApproveAmtword.Length >= 500)
                {
                    ApproveAmtword = ApproveAmtword.Substring(500);
                }
                status = DdlStatus.SelectedItem.Text.Trim();
                Payerremark = txtPayerRemarks.Text.Trim();
                string hid_pkgd = hid_pkgds.Value.ToString();
                objHealthCampBillRequestBAL.ApproverCampBillingReq(dtTable, refno, Hid, status, Payerremark, TotalPkgRate, ApproveAmt, TotalApprovepaybal, ApproveAmtword, UpdateBy);
                if (hid_pkgd != "")
                {
                    objHealthCampBillRequestBAL.BillingApprovePkgid(refno, hid_pkgd);
                }
                Session["msg"] = "Ref ID " + refno + " Has Been " + DdlStatus.SelectedItem.Text + "!!";
                string cachkey = "HealthCampAffPackageDetail_" + refno;
                Cache.Remove(cachkey);
                Response.Redirect("HealthCampTpaBillInbox.aspx");
            }
        }
        catch (HttpException ex)
        {
            LblMsg.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            LblMsg.Text = ex.ToString() + "There seems to be an exception. Please Inform the IT Team !!";
        }
    }

    protected void BtnReRequest_Click(object sender, EventArgs e)
    {
        try
        {
            objHealthCampBillRequestBAL = new HealthCampBillRequestBAL();
            string refno = Convert.ToString(Request.QueryString["refno"]);
            string Hid = "";
            if (Convert.ToString(Request.QueryString["HID"]) != null)
            {
                Hid = Convert.ToString(Request.QueryString["HID"]);
            }
            else
            {
                Hid = objHealthCampBillRequestBAL.GetMaxHid(refno);
            }
            Response.Redirect("HealthCampBillRequest.aspx?refno=" + refno + "&HID=" + Hid);
        }
        catch (HttpException ex)
        {
            LblMsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            LblMsg.Text = "There seems to be an Exception.  !!" + ex.ToString();
        }
    }

    protected void gvHealthCampBillingDetails_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (!IsCallback)
        {
            try
            {
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    string userrole = Convert.ToString(Session["userrole"]);
                    TextBox TxtBillAmt = ((TextBox)e.Row.FindControl("txtBillAmount"));
                    TextBox TxtAmountPayable = ((TextBox)e.Row.FindControl("txtAmountPayable"));
                    TextBox TxtAmountNotPayable = ((TextBox)e.Row.FindControl("txtAmountNotPayable"));
                    TxtBillAmt.Attributes.Add("onchange", "javascript:GetTotal('" + TxtBillAmt.ClientID + "', '" + TxtAmountPayable.ClientID + "', '" + TxtAmountNotPayable.ClientID + "');");
                    TxtAmountPayable.Attributes.Add("onchange", "javascript:GetTotal('" + TxtBillAmt.ClientID + "', '" + TxtAmountPayable.ClientID + "', '" + TxtAmountNotPayable.ClientID + "');");
                    TxtAmountNotPayable.Attributes.Add("onchange", "javascript:GetTotal('" + TxtBillAmt.ClientID + "', '" + TxtAmountPayable.ClientID + "', '" + TxtAmountNotPayable.ClientID + "');");

                    TxtBillAmt.Attributes.Add("OnKeyPress", "javascript:return NumValidate(event);");
                    TxtAmountPayable.Attributes.Add("OnKeyPress", "javascript:return NumValidate(event);");
                    TxtAmountNotPayable.Attributes.Add("OnKeyPress", "javascript:return NumValidate(event);");

                    TxtBillAmt.Attributes.Add("onpaste", "JavaScript:return false;");
                    TxtAmountPayable.Attributes.Add("onpaste", "JavaScript:return false;");
                    TxtAmountNotPayable.Attributes.Add("onpaste", "JavaScript:return false;");
                    RadioButtonList RbConfirm = (RadioButtonList)e.Row.FindControl("RbConfirm");
                    if (RbConfirm.ToolTip.Equals("True"))
                    {
                        RbConfirm.ClearSelection();
                        RbConfirm.Items.FindByValue("1").Selected = true;
                    }
                }
            }
            catch (HttpException ex)
            {
                LblMsg.Text = "There seems to be problem in Network Connectivity. Please try again.";
            }
            catch (Exception ex)
            {
                LblMsg.Text = "There seems to be an Exception.  !!" + ex.ToString();
            }
        }
    }

    protected void GV_AttachDocuments_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {
            if (e.CommandName == "Download")
            {
                ViewState["file"] = e.CommandArgument.ToString();
                Download_Click();
            }
        }
        catch (HttpException ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.alert('There Seems to be an Network Exception');", true);
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.alert('There Seems to be an Exception');", true);
        }
    }

    protected void BilHistoryGridView_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {
            if (e.CommandName == "Download1")
            {
                string TPAResponseLetter = "IndentLetter.aspx";
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.open('" + TPAResponseLetter + "','Form','menubar=1,scrollbars=1,resizable=1,height=800,width=900');", true);
            }
        }
        catch (HttpException ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.alert('There Seems to be an Network Exception');", true);
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.alert('There Seems to be an Exception');", true);
        }
    }
    #endregion

    #region PRIVATE METHODS
    private void Download_Click()
    {
        string fixedpath = ConfigurationManager.AppSettings["HCLocation"] + "\\";
        string buff = ViewState["file"].ToString();
        // int buff1 = GV_AttachDocuments.SelectedIndex;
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
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "popup_window=window.alert('This file does not exist. !!');", true);
        }
    }

    private void DisplayFunctionaryGV(string Reffno, string Hid)
    {
        DataTable dt = null;
        objHealthCampBillRequestBAL = new HealthCampBillRequestBAL();
        try
        {
            dt = new DataTable();
            string cachkey = "HealthCampFunctionary_" + Reffno + "_" + Hid;
            if (Cache[cachkey] == null)
            {
                objHealthCampBillRequestBAL.DisplayFunctionaryGV(Reffno, Hid);
            }
            dt = (DataTable)Cache[cachkey];
            if (dt.Rows.Count < 1)
            {
                LblFunctionaryUsers.Text = "There Is no Functionary Detail !!";
            }
            GV_Functionary.DataSource = dt;
            GV_Functionary.DataBind();
        }
        finally
        {
            if (dt != null)
            {
                dt.Dispose();
            }
            objHealthCampBillRequestBAL = null;
        }
    }

    private void DisplaySpeacialityGV(string Reffno, String Hid)
    {
        objHealthCampBillRequestBAL = new HealthCampBillRequestBAL();
        DataTable Dtbl = null;
        try
        {
            Dtbl = new DataTable();
            string cachkey = "HealthCampAFFSpeaciality_" + Reffno + "_" + Hid;
            if (Cache[cachkey] == null)
            {
                objHealthCampBillRequestBAL.DisplaySpeacialityGV(Reffno, Hid);
            }
            Dtbl = (DataTable)Cache[cachkey];

            DataTable dt = new DataTable();
            DataRow dr = null;
            dt.Columns.Add(new DataColumn("SPECIALITY1", typeof(string)));
            dt.Columns.Add(new DataColumn("SPECIALITY2", typeof(string)));
            dt.Columns.Add(new DataColumn("SPECIALITY3", typeof(string)));
            dt.Columns.Add(new DataColumn("SPECIALITY4", typeof(string)));

            if (Dtbl.Rows.Count > 0)
            {
                int k = 0;
                for (int i = 0; i <= 7; i++)
                {
                    dr = dt.NewRow();
                    dr["SPECIALITY1"] = "";
                    dr["SPECIALITY2"] = "";
                    dr["SPECIALITY3"] = "";
                    dr["SPECIALITY4"] = "";
                    dt.Rows.Add(dr);
                    for (int j = 0; j < 4; j++)
                    {
                        if (k >= Dtbl.Rows.Count)
                        {
                            break;
                        }
                        else
                        {
                            dt.Rows[i][j] = Dtbl.Rows[k]["SPECIALITYNAME"].ToString().Replace("&amp;", "");
                            k++;
                        }
                    }
                    if (k >= Dtbl.Rows.Count)
                    {
                        break;
                    }
                }
            }
            GV_Specialities.Columns[0].Visible = true;
            GV_Specialities.Columns[1].Visible = true;
            GV_Specialities.Columns[2].Visible = true;
            GV_Specialities.Columns[3].Visible = true;
            //GV_Specialities.Columns[4].Visible = true;
            //GV_Specialities.Columns[5].Visible = true;
            //GV_Specialities.Columns[6].Visible = true;

            GV_Specialities.DataSource = dt;
            GV_Specialities.DataBind();

            //foreach (GridViewRow Gr in GV_Specialities.Rows)
            //{
            //    CheckBox chk1 = Gr.FindControl("chkSpeciality1") as CheckBox;
            //    CheckBox chk2 = Gr.FindControl("chkSpeciality2") as CheckBox;
            //    CheckBox chk3 = Gr.FindControl("chkSpeciality3") as CheckBox;
            //    CheckBox chk4 = Gr.FindControl("chkSpeciality4") as CheckBox;
            //    chk1.Checked = true;
            //    chk2.Checked = true;
            //    chk3.Checked = true;
            //    chk4.Checked = true;
            //    int Gc = gvSpecialities.Rows.Count;
            //    for (int d = 0; d < GV_Specialities.Rows.Count; d++)
            //    {
            //        for (int h = 0; h <= 3; h++)
            //        {
            //            if (Gr.Cells[h].Text.Length < 0)
            //            {
            //                Gr.Cells[h].Visible = false;
            //            }
            //        }
            //        d++;
            //    }
            //}
        }
        finally
        {
            if (Dtbl != null)
            {
                Dtbl.Dispose();
            }
            objHealthCampBillRequestBAL = null;
        }
    }

    private void DisplayMedicalStaffDetailGV(string Reffno, string Hid)
    {
        DataTable dt = null;
        objHealthCampBillRequestBAL = new HealthCampBillRequestBAL();
        try
        {
            dt = new DataTable();
            string cachkey = "HealthCampMedicalStaffDetail_" + Reffno + "_" + Hid;
            if (Cache[cachkey] == null)
            {
                objHealthCampBillRequestBAL.DisplayMedicalStaffDetailGV(Reffno, Hid);
            }
            dt = (DataTable)Cache[cachkey];
            GV_MedicalStaff.DataSource = dt;
            GV_MedicalStaff.DataBind();
        }
        finally
        {
            if (dt != null)
            {
                dt.Dispose();
            }
            objHealthCampBillRequestBAL = null;
        }
    }

    private void DisplayNonMedicalStaffDetailGV(string Reffno, string Hid)
    {
        DataTable dt = null;
        objHealthCampBillRequestBAL = new HealthCampBillRequestBAL();
        try
        {
            dt = new DataTable();
            string cachkey = "HealthCampNonMedicalStaffDetail_" + Reffno + "_" + Hid;
            if (Cache[cachkey] == null)
            {
                objHealthCampBillRequestBAL.DisplayNonMedicalStaffDetailGV(Reffno, Hid);
            }
            dt = (DataTable)Cache[cachkey];
            GV_NonMedicalStaff.DataSource = dt;
            GV_NonMedicalStaff.DataBind();
        }
        finally
        {
            if (dt != null)
            {
                dt.Dispose();
            }
            objHealthCampBillRequestBAL = null;
        }
    }

    private void DisplayHealthCampData(string Reffno, string Hid)
    {
        DataSet HealthCamphData = null;
        DataTable dthistory = null;
        DataTable dthospinfo = null;
        DataTable dtLabEquipment = null;
        DataTable dtDrugList = null;
        DataTable dtPromotionalMaterials = null;
        DataTable dtGAMaterials = null;
        DataTable dtAttachDocuments = null;
        objHealthCampBillRequestBAL = new HealthCampBillRequestBAL();
        try
        {
            HealthCamphData = new DataSet();
            HealthCamphData = objHealthCampBillRequestBAL.DisplayHealthCampData(Reffno, Hid);
            dthistory = new DataTable();
            dthistory = HealthCamphData.Tables[1];
            if (dthistory.Rows.Count > 0)
            {
                BilHistoryGridView.DataSource = dthistory;
                BilHistoryGridView.DataBind();
            }
            dthospinfo = new DataTable();
            dthospinfo = HealthCamphData.Tables[0];
            if (dthospinfo.Rows.Count > 0)
            {
                DataRow drhospinfo = dthospinfo.Rows[0];
                LblScheme.Text = drhospinfo["HEALTHSCHEME"].ToString();
                LblHcType.Text = drhospinfo["HEALTH_CAMP_TYPE"].ToString();
                LblDistrict.Text = drhospinfo["HC_DISTRICT"].ToString();
                LblFrom.Text = drhospinfo["HC_DATE_FROM"].ToString();
                LblTo.Text = drhospinfo["HC_DATE_TO"].ToString();
                LblTaluk.Text = drhospinfo["HC_TALUK"].ToString();
                LblDuration.Text = drhospinfo["DURATION"].ToString();
                LblTime.Text = drhospinfo["HC_TIME"].ToString();
                LblTime2.Text = drhospinfo["HC_ENDTIME"].ToString();
                Lblvillage.Text = drhospinfo["HC_VILLAGE"].ToString();
                LblHospName.Text = drhospinfo["HOSPNAME"].ToString();
                LblHealthCampDr.Text = drhospinfo["DOCNAME"].ToString();
                LblContact.Text = drhospinfo["CONTACT_NO"].ToString();
                LblHCAddress.Text = drhospinfo["HC_ADDRESS"].ToString();
                Lblhczone.Text = drhospinfo["HOSPITAL_ZONE"].ToString();

            }
            dtLabEquipment = new DataTable();
            dtLabEquipment = HealthCamphData.Tables[2];
            if (dtLabEquipment.Rows.Count > 0)
            {
                GV_LabEquipment.DataSource = dtLabEquipment;
                GV_LabEquipment.DataBind();
            }
            dtDrugList = new DataTable();
            dtDrugList = HealthCamphData.Tables[3];
            if (dtDrugList.Rows.Count > 0)
            {
                GV_DrugList.DataSource = dtDrugList;
                GV_DrugList.DataBind();
            }
            dtPromotionalMaterials = new DataTable();
            dtPromotionalMaterials = HealthCamphData.Tables[4];
            if (dtPromotionalMaterials.Rows.Count > 0)
            {
                GV_Promotionalmaterials.DataSource = dtPromotionalMaterials;
                GV_Promotionalmaterials.DataBind();
            }
            dtGAMaterials = new DataTable();
            dtGAMaterials = HealthCamphData.Tables[5];
            if (dtGAMaterials.Rows.Count > 0)
            {
                GV_AdministrativeMaterials.DataSource = dtGAMaterials;
                GV_AdministrativeMaterials.DataBind();
            }
            dtAttachDocuments = new DataTable();
            dtAttachDocuments = HealthCamphData.Tables[6];
            if (dtAttachDocuments.Rows.Count > 0)
            {
                GV_AttachDocuments.DataSource = dtAttachDocuments;
                GV_AttachDocuments.DataBind();
            }
        }
        finally
        {
            if (dthistory != null)
            {
                dthistory.Dispose();
            }
            if (dthospinfo != null)
            {
                dthospinfo.Dispose();
            }
            if (dtLabEquipment != null)
            {
                dtLabEquipment.Dispose();
            }
            if (dtDrugList != null)
            {
                dtDrugList.Dispose();
            }
            if (dtPromotionalMaterials != null)
            {
                dtPromotionalMaterials.Dispose();
            }
            if (dtAttachDocuments != null)
            {
                dtAttachDocuments.Dispose();
            }
            if (HealthCamphData != null)
            {
                HealthCamphData.Dispose();
            }
            objHealthCampBillRequestBAL = null;
        }
    }

    private void DisplayHealthBillDetailData(string Reffno, string Hid)
    {
        DataTable dt = null;
        objHealthCampBillRequestBAL = new HealthCampBillRequestBAL();
        try
        {
            dt = new DataTable();
            //string cachkey = "HealthCampMedicalStaffDetail_" + Reffno + "_" + Hid;
            //if (Cache[cachkey] == null)
            //{
            //    objHealthCampBillRequestBAL.DisplayMedicalStaffDetailGV(Reffno, Hid);
            //}
            // dt = (DataTable)Cache[cachkey];
            dt = objHealthCampBillRequestBAL.DisplayHealthBillDetailData(Reffno, Hid);
            gvHealthCampBillingDetails.DataSource = dt;
            gvHealthCampBillingDetails.DataBind();
        }
        finally
        {
            if (dt != null)
            {
                dt.Dispose();
            }
            objHealthCampBillRequestBAL = null;
        }
    }

    private void DisplayHCPackageGV(string Reffno)
    {
        DataTable dt = null;
        objHealthCampBillRequestBAL = new HealthCampBillRequestBAL();
        try
        {
            dt = new DataTable();
            string cachkey = "HealthCampAffPackageDetail_" + Reffno;
            if (Cache[cachkey] == null)
            {
                objHealthCampBillRequestBAL.DisplayHCPackageGV(Reffno);
            }
            dt = (DataTable)Cache[cachkey];
            if (dt.Rows.Count > 0)
            {
                GVPackageDetail.DataSource = dt;
                GVPackageDetail.DataBind();
            }
            else
            {
                LblPackageDetail.Text = "No Package is selected At Shdule Time !!";
            }
        }
        finally
        {
            if (dt != null)
            {
                dt.Dispose();
            }
            objHealthCampBillRequestBAL = null;
        }

    }

    private void DisplayHCPackageItemsGV(string PackageId, string Reffno)
    {
        DataTable dt = null;
        objHealthCampBillRequestBAL = new HealthCampBillRequestBAL();
        try
        {
            dt = new DataTable();
            dt = objHealthCampBillRequestBAL.DisplayHCPackageItemsGV(PackageId, Reffno);
            if (dt.Rows.Count > 0)
            {
                GVpackageItemDetail.DataSource = dt;
                GVpackageItemDetail.DataBind();
            }
        }
        finally
        {
            if (dt != null)
            {
                dt.Dispose();
            }
            objHealthCampBillRequestBAL = null;
        }
    }

    private void DisplayRequestFielInfo(string Reffno, string Hid)
    {
        DataTable dt = null;
        objHealthCampBillRequestBAL = new HealthCampBillRequestBAL();
        string userrole = Convert.ToString(Session["userRole"]);
        try
        {
            dt = objHealthCampBillRequestBAL.DisplayRequestFielInfo(Reffno, Hid);
            if (dt.Rows.Count > 0)
            {
                DataRow RequestInfo = dt.Rows[0];
                LBLRefNo.Text = RequestInfo["REFNO"].ToString();
                LBLHistoryId.Text = Hid;
                txtTotalBillAmount.Text = RequestInfo["TOTAL_BILL_AMOUNT"].ToString();
                LblProviderRemarks.Text = RequestInfo["PROVIDER_REMARKS"].ToString();
                txtTotalAmountPayable.Text = RequestInfo["TOTAL_AMOUNT_PAYABLE"].ToString();
                txtappamount.Text = RequestInfo["APPROVED_AMOUNT"].ToString();
                txtappinwords.Value = RequestInfo["APPROVED_AMOUNT_IN_WORDS"].ToString();
                txtPackagerate.Text = RequestInfo["TOTAL_PACKAGE_RATE_APP"].ToString();
                if (RequestInfo["APPROVE_TIME"].ToString() != "")
                {
                    LblStatusPayer.Text = RequestInfo["APPROVE_STATUS"].ToString();
                    DdlStatus.Visible = false;
                    BtnProcess.Visible = false;
                    //if (objHealthCampBillRequestBAL.GetMaxHid(Reffno).Equals(Hid) && RequestInfo["APPROVE_STATUS"].ToString() != "APPROVED" && userrole.Contains("CampCoordinator"))
                    //{
                    //    BtnReRequest.Visible = true;
                    //}
                }
                if (objHealthCampBillRequestBAL.GetMaxHid(Reffno).Equals(Hid) && (RequestInfo["APPROVE_STATUS"].ToString() != "APPROVED" || RequestInfo["APPROVE_TIME"].ToString() == "") && userrole.Contains("CampCoordinator"))
                {
                        BtnReRequest.Visible = true;
                }
                else if (objHealthCampBillRequestBAL.GetMaxHid(Reffno).Equals(Hid) && RequestInfo["APPROVE_STATUS"].ToString() != "APPROVED" && userrole.Contains("CampManager"))
                {
                    BtnProcess.Visible = true;
                }
                else
                {
                    BtnProcess.Visible = false;
                }
                txtPayerRemarks.Text = RequestInfo["PAYER_REMARKS"].ToString();
            }
        }
        finally
        {
            objHealthCampBillRequestBAL = null;
            if (dt != null)
            {
                dt.Dispose();
            }
        }
    }

    private bool validatestatus()
    {
        bool flag = true;
        double num;
        if (txtappamount.Text.Trim().Length > 0)
        {
            if (double.Parse(txtappamount.Text.Trim()) > double.Parse(txtTotalBillAmount.Text.Trim()))
            {
                LblMsg.Text = "Please Enter Approved Amount Less Then or equal Total Bill Amount !!";
                return false;
            }
        }
        else if (DdlStatus.SelectedIndex <= 0)
        {
            LblMsg.Text = "Please Select Status !! ";
            flag = false;
        }
        else if (DdlStatus.SelectedItem.Text.Equals("NEED MORE INFO") && txtPayerRemarks.Text.Length < 3)
        {
            LblMsg.Text = "Please Enter Remarks(min 3 char.) !! ";
            flag = false;
        }
        else if (DdlStatus.SelectedItem.Text.Equals("APPROVED") && txtappamount.Text.Trim().Length < 1)
        {
            LblMsg.Text = "Please Enter Approved Amount !!";
            flag = false;
        }
        else
        {
            flag = true;
        }
        return flag;
    }
    #endregion
}
