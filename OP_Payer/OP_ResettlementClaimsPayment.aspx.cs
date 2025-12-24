using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Drawing;
using System.IO;
using System.Net.Mail;
using System.Web.Services;
using System.Net.Mime;
using System.Net;
using System.Web.UI.WebControls;
using System.Configuration;
using System.Threading;

public partial class OP_Payer_OP_ResettlementClaimsPayment : System.Web.UI.Page
{
    #region PRIVATE FIELSD
    HelperBAL ObjHelperBAL = new HelperBAL();
    NewEntityBAL ObjEntityBAL = new NewEntityBAL();
    OPEPaymentBAL ObjEPaymentBAL = new OPEPaymentBAL();
    PayerEFTFileBO ObjEFTFileBo = new PayerEFTFileBO();
    OPMemberClaimEPaymentBAL objMemberClaimEPaymentBAL = new OPMemberClaimEPaymentBAL();
    EPaymentTDSBAL ObjEPaymentTDSBAL = new EPaymentTDSBAL();
    PayerBankAccountBAL ObjPayerBankAccountBAL = new PayerBankAccountBAL();
    ClaimProcessFeesBAL objClaimProcess = new ClaimProcessFeesBAL();
    OPPayerEFTBankCode objPayerEFTBankCode = null;
    EnablePayerClaimsHeadPaymentBAL objEnablePayerClaimsHeadPaymentBAL = null;
    PayerBankAccountDAL objPayerBankAccountDAL = null;
    ZoneBAL objZoneBAL = new ZoneBAL();
    //string EFTFileLoc = ConfigurationManager.AppSettings["pgfilelocation"] + @"\";
    int inboxsize = 100;
    int EftEntryCnt = 200;
    //Added by Karthick Hiding error log from user on 16/03/2016
    Err_Log appErr = new Err_Log();
    string Err_Text = ConfigurationManager.AppSettings["ERRORMSG"].ToString();
    DownloadBAL fBAL = new DownloadBAL(); //added by Karthick on 19-04-2016 - file upload download
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    UserBAL objUserBAL = new UserBAL();
    #endregion

    #region EVENT METHODS
    protected void Page_Load(object sender, EventArgs e)
    {
        DataTable dt = null;
        DataTable hospDT = null;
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
                ObjectDataSource1.SelectMethod = "Select";
                ObjectDataSource1.TypeName = "RESETPayerEFTIbx";
                GridEFTData.DataSourceID = "ObjectDataSource1";

                ObjectDataSource2.SelectMethod = "Select";
                ObjectDataSource2.TypeName = "RESETPayerEFTFileIbx";
                GridEFTFile.DataSourceID = "ObjectDataSource2";

                Lblmsg.Text = "";
                if (!IsPostBack)
                {
                    TxtMin.Attributes.Add("OnChange", "javascript:return ValidateMinute();");
                    string entitytype = Session["entitytype"].ToString();
                    string userrole = Convert.ToString(Session["userRole"]);
                    ViewState["isShowBtnEFT"] = false;
                    GridEFTFile.Visible = false;
                    string entitycode = Convert.ToString(Session["entitycode"]);
                    string cachekey = entitycode + "_AFF";
                    if (Cache[cachekey] == null)
                    {
                        ObjEntityBAL.getAffEntities(entitycode, entitytype);
                    }
                    if (Cache[cachekey] != null)
                    {
                        hospDT = (DataTable)Cache[cachekey];
                        DdlProvider.DataSource = hospDT;
                        DdlProvider.DataTextField = Convert.ToString(hospDT.Columns[1]);
                        DdlProvider.DataValueField = Convert.ToString(hospDT.Columns[0]);
                        DdlProvider.DataBind();
                    }

                    getTPAZOne(); //Added by Nithya on 14/1/2015 - Zone Filtration

                    ViewState["searchquery"] = "";
                    if (entitytype == "H")
                    {
                        BtnEFT.Visible = false;
                        BtnShowEFTFile.Visible = false;
                        GridEFTData.Columns[0].Visible = false;

                        ViewState["condquery"] = " AND STATUS='PAID' ";
                        DdlProvider.Items.Insert(0, "Select Payer");
                        DdlProvider.Items[0].Value = "0";
                        GridEFTData.Columns[4].HeaderText = "Payer";

                        FillPaymentData();
                    }
                    else
                    {
                        ViewState["condquery"] = " AND STATUS='UNPAID' order by CLAIMPROTIME asc";
                        DdlProvider.Items.Insert(0, "Select Provider");
                        DdlProvider.Items[0].Value = "0";
                        dt = new DataTable();

                        dt = ObjEPaymentTDSBAL.SelectTaxTDSDetails();
                        if (dt.Rows.Count > 0)
                        {
                            if (dt.Rows.Count > 1)
                            {
                                //changes done by Nithya on 29/01/2014
                                //if (CheckSTTDSCalc())
                                //{
                                    FillPaymentData();
                                //}
                            }
                            else
                            {
                                if (dt.Rows[0].ItemArray.GetValue(0).ToString() == "CURRENT")
                                {
                                    LblTDS.Text = "TDS master for Previous Financial Year is not Created.";
                                }
                                else
                                {
                                    LblTDS.Text = "TDS master for Current Financial Year is not Created.";
                                }
                                ModalPopupExtender4.Show();
                            }
                        }
                        else
                        {
                            LblTDS.Text = "TDS master for Current and Previous Financial Year is not Created.";
                            ModalPopupExtender4.Show();
                        }
                        if (userrole.Equals("Viewer"))
                        {
                            BtnTDSCalc.Visible = false;
                            BtnEFT.Visible = false;
                            BtnConfirmPay.Visible = false;
                            BtnCancel.Visible = false;
                            GridEFTData.Columns[0].Visible = false;
                            GridEFTFile.Columns[0].Visible = false;
                        }
                    }
                }
            }
            string UserZoneGroupAffEnable = Convert.ToString(Session["UserZoneGroupAff"]);
            if (UserZoneGroupAffEnable == "Y")
            {
                int count = Convert.ToInt16(Session["UserZoneGroupCount"].ToString());
                if (count == 0)
                {
                    Lblmsg.Text = "You are not affiliated to any of the Zones. You'll have limited access to the platform. Please contact your Manager...";
                }
            }
        }
		catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {

            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("Page_Load ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {

            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("Page_Load ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
        finally
        {
            if (hospDT != null)
            {
                hospDT.Dispose();
            }
            if (dt != null)
            {
                dt.Dispose();
            }
        }
    }


    protected void BtnShowEFTFile_Click(object sender, EventArgs e)
    {
        try
        {
            ViewState["IndividualEpayment"] = "0";
            string entitycode = Convert.ToString(Session["entitycode"]);
            objPayerBankAccountDAL = new PayerBankAccountDAL();
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "ShowHideButtons();", true);

            ViewState["isShowBtnEFT"] = true;
            GridEFTData.Visible = false;
            FillEFTFiles();
            if (objPayerBankAccountDAL.IndividualByEpayment(entitycode))
            {
                ViewState["IndividualEpayment"] = "1";
                HidIndv.Value = Convert.ToString(ViewState["IndividualEpayment"]);
                GridEFTFile.Columns[0].Visible = false;
            }
            GridEFTFile.Visible = true;
        }
		catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {

            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("BtnShowEFTFile_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {

            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("BtnShowEFTFile_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    protected void BtnEFT_Click(object sender, EventArgs e)
    {
        Excel.Application oXL;
        Excel._Workbook oWB;
        Excel._Worksheet oSheet;
        Excel.Range oRng;
        DataTable EftdDt = null;
        DataTable dt = null;
        DataTable Gdt = null;
        DataTable Dt = null;
        string UserId = Convert.ToString(Session["userid"]);
        string[] attactFilesArr = null;
        int noOfEftfiles = 0;
        string massage = "";
        string message1 = "";
        objPayerEFTBankCode = new OPPayerEFTBankCode();
        string strh2hmapping = "";
        try
        {
            string UserZoneGroupAffEnable = Convert.ToString(Session["UserZoneGroupAff"]);
            string entitycode = Session["entitycode"].ToString();
            Gdt = new DataTable();
            Gdt = ObjPayerBankAccountBAL.SelectMemberBankInformation(entitycode, UserId, UserZoneGroupAffEnable);

            if (Gdt.Rows.Count > 0)
            {
                string eftrefid = entitycode + Convert.ToString(Gdt.Rows[0].ItemArray.GetValue(0)) + "EFT";
                string payeraccno = Convert.ToString(Gdt.Rows[0].ItemArray.GetValue(1));
                string bankmgrEmail = Convert.ToString(Gdt.Rows[0].ItemArray.GetValue(2));
                string FmEmail = Convert.ToString(Gdt.Rows[0].ItemArray.GetValue(3));
                string payerbank = Convert.ToString(Gdt.Rows[0].ItemArray.GetValue(4));
                string FmEmail1 = Convert.ToString(Gdt.Rows[0].ItemArray.GetValue(5));
                string FmEmail2 = Convert.ToString(Gdt.Rows[0].ItemArray.GetValue(6));
                string FmEmail3 = Convert.ToString(Gdt.Rows[0].ItemArray.GetValue(7));
                string FmEmail4 = Convert.ToString(Gdt.Rows[0].ItemArray.GetValue(8));
                string payer_bankcode = Convert.ToString(Gdt.Rows[0].ItemArray.GetValue(9));
                string Payer_IFSCCODE = Convert.ToString(Gdt.Rows[0].ItemArray.GetValue(10));
                string TpaEmail = Convert.ToString(Gdt.Rows[0].ItemArray.GetValue(11));
                string refnos = "";
                strh2hmapping = Convert.ToString(Gdt.Rows[0].ItemArray.GetValue(12));
                CreateCheckedClaims();
                string Cachekey = "RESETPayerEFTIbx_" + Session.SessionID;
                dt = (DataTable)Cache[Cachekey];
                foreach (DataRow drow in dt.Rows)
                {
                    if (drow["CHKBOX"].ToString().Equals("Y"))
                    {
                        refnos += "'" + drow["REFNO"].ToString() + "',";
                    }
                }
                refnos = refnos.TrimEnd(',');
                EftdDt = new DataTable();
                EftdDt = objMemberClaimEPaymentBAL.ResetFillMemberBankAccountInfo(entitycode, refnos);

                int totalcount = EftdDt.Rows.Count;
                int actualCreatecnt = 0;
                double TotalPaidAmt = 0;
                bool isDiscard = false;
                foreach (DataRow grow in EftdDt.Rows)
                {
                    if (grow["ACCNO"].ToString().Length > 3)
                    {
                        actualCreatecnt++;
                    }
                    else
                    {
                        isDiscard = true;
                    }
                }
                if (actualCreatecnt < 1)
                {
                    Lblmsg.Text = "EFT File Cannot be created as Bank Account for Selected Providers are not Created...Please add Account Details and Create the EFT File.";
                }
                else
                {
                    int eftrefid1 = 0;
                    int actualCreatecnt1 = 0;
                    attactFilesArr = objPayerEFTBankCode.EFTCreation("Resettlement OP", "create", string.Empty, EftdDt, entitycode, EftEntryCnt, payeraccno, payerbank, payer_bankcode, Payer_IFSCCODE, "CP", UserId, TpaEmail, strh2hmapping, out massage);
                    if (attactFilesArr != null)
                    {
                        noOfEftfiles = attactFilesArr.Length;
                        message1 = Convert.ToString(noOfEftfiles) + massage;
                    }
                    else
                    {
                        message1 = massage;
                    }
                    refnos = refnos.Replace("'", "");
                    if (refnos.Contains(",") || refnos.Length > 3)
                    {
                        String[] arrRefno = refnos.Split(',');
                        for (int i = 0; i < arrRefno.Length; i++)
                        {
                            ObjEPaymentBAL.ResettleTdsExemptionCalculation(arrRefno[i].ToString(), entitycode, ""); //  Third parameter indicates Payment Status is PAID
                        }
                    }
                }

                if (isDiscard)
                {
                    message1 += "<br>" + Convert.ToString(totalcount - actualCreatecnt) + " Claims has been Discarded as bank account for the same is not Created.";
                }
                Lblmsg.Text = message1;
                FillPaymentData();
                if (bankmgrEmail.Length > 3)
                {
                    ViewState["bankmgrEmail"] = bankmgrEmail;
                    ViewState["FmEmail"] = FmEmail;
                    ViewState["FmEmail1"] = FmEmail1;
                    ViewState["FmEmail2"] = FmEmail2;
                    ViewState["FmEmail3"] = FmEmail3;
                    ViewState["FmEmail4"] = FmEmail4;
                    ViewState["attachfilename"] = attactFilesArr;
                    ViewState["massage"] = massage;
                    if (attactFilesArr != null)
                    {
                        ModalPopupExtender3.Show();
                    }
                }
            }
            else
            {
                Lblmsg.Text = "Please Add the Payer Bank Account Details and Create the EFT File...";
            }
        }
		catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {

            if (ex.ToString().ToLower().Contains("ftp"))
            {
                Lblmsg.Text = ex.ToString();
            }
            else
            {
                Lblmsg.Text = Err_Text;
                appErr.Err_Log_Write("BtnEFT_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
            }
        }
        catch (Exception ex)
        {

            if (ex.ToString().ToLower().Contains("ftp"))
            {
                Lblmsg.Text = ex.ToString();
            }
            else
            {
    
                Lblmsg.Text = Err_Text;
                appErr.Err_Log_Write("BtnEFT_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
            }
        }
        finally
        {
            if (EftdDt != null)
            {
                EftdDt.Dispose();
            }
            if (Gdt != null)
            {
                Gdt.Dispose();
            }
            if (Dt != null)
            {
                Dt.Dispose();
            }
            if (dt != null)
            {
                dt.Dispose();
            }
        }
    }

    protected void BtnCancelYes_Click(object sender, EventArgs e)
    {
        try
        {
            string Eftfileid = IfEFTFileChecked();
            string entitycode = Session["entitycode"].ToString();
            string UserId = Convert.ToString(Session["userid"]);
            if (Eftfileid.Length > 3)
            {
                string confrem = TxtCancelremarks.Text.Trim();
                if (confrem.Length > 100)
                {
                    confrem = confrem.Substring(0, 100);
                }

                ObjEPaymentBAL.CancelClaimPayment(entitycode, UserId, Eftfileid, confrem);
                FillEFTFiles();
                Lblmsg.Text = "Payment for EFT File " + Eftfileid + ".xls has been Cancelled.";
                TxtCancelremarks.Text = "";
            }
            else
            {
                Lblmsg.Text = "Please select an EFT File.";
            }
        }
		catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {

            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("BtnCancelYes_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {

            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("BtnCancelYes_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    protected void BtnConfYes_Click(object sender, EventArgs e)
    {
        try
        {
            string Eftfileid = IfEFTFileChecked();
            string entitycode = Session["entitycode"].ToString();
            string UserId = Convert.ToString(Session["userid"]);
            if (Eftfileid.Length > 3)
            {
                string EFTRefId = TxtEFTID.Text.Trim();
                string confrem = TxtConfRem.Text.Trim();
                if (confrem.Length > 500)
                {
                    confrem = confrem.Substring(0, 500);
                }

                ObjEPaymentBAL.ConfirmClaimPayment(entitycode, UserId, Eftfileid, EFTRefId, confrem);
                FillEFTFiles();
                Lblmsg.Text = "Payment for EFT File " + Eftfileid + ".xls has been confirmed.";
                TxtConfRem.Text = "";
                TxtEFTID.Text = "";
                txtFromDate.Value = "";
                TxtMin.Text = "";
                ddlhour.ClearSelection();
                ddlampm.ClearSelection();

            }
            else
            {
                Lblmsg.Text = "Please select an EFT File.";
            }
        }
		catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {

            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("BtnConfYes_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {

            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("BtnConfYes_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    protected void GridEFTData_OnRowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                HyperLink hlink = (HyperLink)e.Row.Cells[18].Controls[0];
                string eftid = hlink.Text.Replace("&nbsp;", "");     // e.Row.Cells[13].Text.Trim().Replace("&nbsp;", "");

                if (eftid.Length > 3)
                {
                    CheckBox cbox = (CheckBox)e.Row.Cells[0].Controls[1];
                    cbox.Enabled = false;
                }
                else
                {
                    if (GridEFTData.DataKeys[e.Row.RowIndex].Value.ToString().Equals("Y"))
                    {
                        CheckBox cbox = (CheckBox)e.Row.Cells[0].Controls[1];
                        cbox.Checked = true;
                    }
                }

                string entitytype = Session["entitytype"].ToString();
                if (entitytype == "H")
                {
                    HyperLink btn = (HyperLink)e.Row.Cells[10].Controls[0];
                    btn.NavigateUrl = "";
                    hlink.NavigateUrl = "";
                }
                hlink.NavigateUrl = QueryStringModule.Encrypt(hlink.NavigateUrl);

                CheckBox chk = e.Row.FindControl("chkSelect") as CheckBox;
                ImageButton imglock = e.Row.FindControl("ImgLock") as ImageButton;
                //if (chk.Checked == true)
                //{
                string refno = e.Row.Cells[1].Text;
                HyperLink eftfileExist = (HyperLink)e.Row.Cells[18].Controls[0];
                //string eftfileExist = e.Row.Cells[15].Text;
                /*-------------------Claims Head Lock (CMCHISTN)----------------------------*/
                string ID = "";
                string locked = "";
                PreAuthBAL objpreAuth = new PreAuthBAL();
                DataTable dtref = new DataTable();
                dtref = objpreAuth.RefNoExists(refno);
                if (dtref.Rows.Count > 0)
                {
                    ID = dtref.Rows[0]["REFNO"].ToString();
                    locked = dtref.Rows[0]["LOCKEDBY"].ToString();
                }
                if (ID.Length > 3 && eftfileExist.Text.Length < 1)
                {
                    imglock.Visible = true;
                    chk.Visible = false;
                }
                else
                {
                    chk.Visible = true;
                    imglock.Visible = false;
                }
                // }
            }
        }
		catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {

            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("GridEFTData_OnRowDataBound ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {

            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("GridEFTData_OnRowDataBound ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    protected void GridEFTData_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        try
        {
            string entitytype = Session["entitytype"].ToString();
            if (entitytype != "H")
            {
                CreateCheckedClaims();
            }
            GridEFTData.PageIndex = e.NewPageIndex;
        }
		catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {

            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("GridEFTData_PageIndexChanging ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {

            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("GridEFTData_PageIndexChanging ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    protected void GridEFTFile_OnRowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {

                HyperLink link = (HyperLink)e.Row.Cells[1].Controls[0];
                //string eftid = link.Text.Trim().Replace("&nbsp;", "");
                string eftid1 = GridEFTFile.DataKeys[e.Row.RowIndex].Values[1].ToString();
                string eftid = GridEFTFile.DataKeys[e.Row.RowIndex].Values[0].ToString();
                LinkButton btn = (LinkButton)e.Row.Cells[2].Controls[1];
                btn.Text = eftid;
                if (ViewState["IndividualEpayment"].Equals("1"))
                {
                    link.NavigateUrl = "OP_FM_INDV_EFT_CONF.aspx?EFTFILEID=" + eftid1 + "&PAGETYPE1='RESET'";
                }
                else
                {
                    link.NavigateUrl = "OP_FM_EFT_Data.aspx?EFTFILEID=" + eftid1;
                }
                link.NavigateUrl = QueryStringModule.Encrypt(link.NavigateUrl);
            }
        }
		catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {

            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("GridEFTFile_OnRowDataBound ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {

            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("GridEFTFile_OnRowDataBound ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    protected void PostBackBind_DataBinding(object sender, EventArgs e)
    {
        try
        {
            LinkButton lb = (LinkButton)sender;
            //this.ScriptManager1.RegisterPostBackControl(lb);
        }
		catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {

            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("PostBackBind_DataBinding ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {

            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("PostBackBind_DataBinding ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    protected void GridEFTFile_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            string fname = GridEFTFile.SelectedDataKey.Value.ToString();
            byte[] returnFile = fBAL.downloadFiles("PG", fname);   //added by Karthick on 19-04-2016 - file upload download           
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
                    Response.AddHeader("Content-Disposition", "attachment; filename=" + fname);
                    Response.AddHeader("Content-Length", returnFile.Length.ToString());
                    Response.ContentType = "application/octet-stream";
                    Response.BinaryWrite(returnFile);
                    Response.End();
                }
            }
            else
            {
                Lblmsg.Text = "This file does not exist.";
            }
        }
		catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {

            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("GridEFTFile_SelectedIndexChanged ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {

            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("GridEFTFile_SelectedIndexChanged ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    protected void BtnEmailYes_Click(object sender, EventArgs e)
    {
        try
        {
            SendEmailEft(true);
        }
		catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {

            //Lblmsg.Text = "Email Quota Exceeded";
			Lblmsg.Text = "";
            appErr.Err_Log_Write("BtnEmailYes_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {

            //Lblmsg.Text = "Email Quota Exceeded";
			Lblmsg.Text = "";
            appErr.Err_Log_Write("BtnEmailYes_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    protected void BtnEmailNo_Click(object sender, EventArgs e)
    {
        try
        {
            SendEmailEft(false);
        }
		catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {

            //Lblmsg.Text = "Email Quota Exceeded";
			Lblmsg.Text = "";
            appErr.Err_Log_Write("BtnEmailNo_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {

            //Lblmsg.Text = "Email Quota Exceeded";
			Lblmsg.Text = "";
            appErr.Err_Log_Write("BtnEmailNo_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    protected void CheckBox_Load(object sender, EventArgs e)
    {
        try
        {
            ((System.Web.UI.WebControls.CheckBox)sender).Attributes.Add("onclick", "validate_checkbox(this)");
        }
		catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {

            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("CheckBox_Load ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {

            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("CheckBox_Load ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    protected void BtnTDSOK_Click(object sender, EventArgs e)
    {
        try
        {
            Response.Redirect("../LabSync/TaxServiceTDS_Insurance.aspx");
        }
		catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {

            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("BtnTDSOK_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {

            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("BtnTDSOK_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }

    }

    protected void BtnTDSCalc_Click(object sender, EventArgs e)
    {
        try
        {
            //    string entitycode = Session["entitycode"].ToString();
            //    ObjEPaymentBAL.ClaimTDSCalculation(entitycode);

            //    FillPaymentData();
            //    Lblmsg.Text = "Tax Re-Calculation has been Completed.";

            string entitycode = Session["entitycode"].ToString();
            string cachkey1 = "PaymentClaimFeesType_" + entitycode;
            string cachkey2 = "PaymentClaimFeeValue_" + entitycode;
            string cachkey3 = "PaymentSTEnable_" + entitycode;

            if (Cache[cachkey1] == null || Cache[cachkey2] == null || Cache[cachkey3] == null)
            {
                ClaimProcessFeesMaster(entitycode);
            }
            string feetype = (string)Cache[cachkey1];
            string feevalue = (string)Cache[cachkey2];
            double feevalue1 = Convert.ToDouble(feevalue);
            string STEnable = (string)Cache[cachkey3];
            string userid = Convert.ToString(Session["userid"]);
            ObjEPaymentBAL.ClaimResettlementTDSCalculation(entitycode, feetype, feevalue, feevalue1, STEnable, userid);
            FillPaymentData();
            Lblmsg.Text = "Tax Re-Calculation has been Completed.";
        }
		catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {

            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("BtnTDSCalc_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {

            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("BtnTDSCalc_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }
    #endregion

    #region PRIVATE METHODS

    private void getTPAZOne()
    {
        DataTable zonedt = null;

        try
        {
            string entitycode = Session["entitycode"].ToString();

            if (Cache["AffZone"] == null)
            {
                objZoneBAL.GetAffZone();
            }

            zonedt = new DataTable();
            zonedt = (DataTable)Cache["AffZone"];
            bool flag = false;
            int i = 0;

            if (entitycode.Contains("CGHS"))
            {
                ddlZone.Items.Insert(i, "Select CGHS Dispensary");
                ddlZone.Items[i].Value = "0";
            }
            else if (entitycode.Contains("ECHS"))
            {
                ddlZone.Items.Insert(i, "Select ECHS Polyclinics");
                ddlZone.Items[i].Value = "0";
            }
            else
            {
                ddlZone.Items.Insert(i, "Select Payer Zone");
                ddlZone.Items[i].Value = "0";
            }

            foreach (DataRow row in zonedt.Rows)
            {
                if (row["PAYERCODE"].ToString().Equals(entitycode))
                {
                    flag = true;
                    string[] Zonename = row["ZONENAME"].ToString().Split('|');
                    for (i = 0; i < Zonename.Length; i++)
                    {
                        ddlZone.Items.Insert(i + 1, Zonename[i]);
                        ddlZone.Items[i + 1].Value = Zonename[i];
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
                ddlZone.DataSource = zonedt;
                ddlZone.DataTextField = Convert.ToString(zonedt.Columns[0]);
                ddlZone.DataBind();
                ddlZone.Items.Insert(0, "Select Payer Zone");
            }
        }
        finally
        {
            if (zonedt != null) zonedt.Dispose();
        }
    }


    private void SendEmailEft(bool isbankmgr)
    {
        string entityname = Convert.ToString(Session["entityname"]);
        string[] attachfilename = (string[])ViewState["attachfilename"];
        string to = "";
        string cc = "";
        string sub = "";
        string msg = "";

        string cc1 = Convert.ToString(ViewState["FmEmail1"]);
        string cc2 = Convert.ToString(ViewState["FmEmail2"]);
        string cc3 = Convert.ToString(ViewState["FmEmail3"]);
        string cc4 = Convert.ToString(ViewState["FmEmail4"]);

        if (cc1.Length > 3)
        {
            cc = cc + "," + cc1;
        }
        if (cc2.Length > 3)
        {
            cc = cc.Trim(',') + "," + cc2;
        }
        if (cc3.Length > 3)
        {
            cc = cc.Trim(',') + "," + cc3;
        }
        if (cc4.Length > 3)
        {
            cc = cc.Trim(',') + "," + cc4;
        }


        string lblemailmsg = "";
        if (isbankmgr)
        {
            to = Convert.ToString(ViewState["bankmgrEmail"]);
            cc = cc.Trim(',') + "," + Convert.ToString(ViewState["FmEmail"]);

            sub = "Claim Settlement Information for " + entityname + " on " + DateTime.Now.ToString("dd-MMM-yyyy");
            msg = "\n\nDear Bank Manager,\n\nPlease find the attached EFT Excel file for Claim Settlement Information for " + entityname + " on " + DateTime.Now.ToString("dd-MMM-yyyy") + "\n\n\n\nThanking You,\nFinance Manager\n" + entityname + "";

            lblemailmsg = "EFT Excel file has been send to the bank manager.";
        }
        else
        {
            to = Convert.ToString(ViewState["FmEmail"]);
            sub = "Claim Settlement Information for " + entityname + " on " + DateTime.Now.ToString("dd-MMM-yyyy");
            msg = "\n\nDear Finance Manager,\n\nPlease find the attached EFT Excel file for Claim Settlement Information for " + entityname + " on " + DateTime.Now.ToString("dd-MMM-yyyy");
            lblemailmsg = "EFT Excel file has been send to Finance manager.";
        }
        cc = cc.Trim(',');
        ObjHelperBAL.EmailAttachGenerator(to, cc, sub, msg, attachfilename);
        Lblmsg.Text = lblemailmsg;
    }

    private void FillEFTFiles()
    {
        string UserZoneGroupAffEnable = Convert.ToString(Session["UserZoneGroupAff"]);
        string userid = Convert.ToString(Session["userid"]);
        string entitycode = Session["entitycode"].ToString();
        DataTable Gdt = null;
        try
        {
            Gdt = new DataTable();
            Gdt = ObjEPaymentBAL.FillResettlementEFTFiles(entitycode, UserZoneGroupAffEnable, userid);
            string Cachekey = "RESETPayerEFTFileIbx_" + Session.SessionID;
            Cache.Insert(Cachekey, Gdt, null, DateTime.MaxValue, TimeSpan.FromMinutes(5));
            if (Gdt.Rows.Count < 1)
            {
                Lblmsg.Text = "There is no Item to Show.";
            }
        }
        finally
        {
            if (Gdt != null)
            {
                Gdt.Dispose();
            }
        }
    }

    private string IfEFTFileChecked()
    {
        string eftFileid = "";
        bool isChecked = false;
        GridViewRow row = null;
        for (int i = 0; i < GridEFTFile.Rows.Count; i++)
        {
            row = GridEFTFile.Rows[i];
            isChecked = ((System.Web.UI.WebControls.CheckBox)row.FindControl("chkSelect")).Checked;
            if (isChecked)
            {
                Control c = row.Cells[1].Controls[0];
                HyperLink hl = new HyperLink();
                hl = (HyperLink)c;
                eftFileid = hl.Text;
                break;
            }
        }
        return eftFileid;
    }

    private void CreateCheckedClaims()
    {
        DataTable dt = null;

        try
        {
            string Cachekey = "RESETPayerEFTIbx_" + Session.SessionID;
            if (Cache[Cachekey] == null)
            {
                FillPaymentData();
            }
            dt = (DataTable)Cache[Cachekey];
            string refno = "";
            foreach (GridViewRow Grow in GridEFTData.Rows)
            {
                if (((CheckBox)Grow.FindControl("chkSelect")).Checked)
                {
                    refno = Grow.Cells[1].Text.ToString().Trim();
                    foreach (DataRow frow in dt.Rows)
                    {
                        if (frow["REFNO"].ToString().Trim().Equals(refno))
                        {
                            frow["CHKBOX"] = "Y";
                            break;
                        }
                    }
                }
                else
                {
                    if (GridEFTData.DataKeys[Grow.RowIndex].Value.ToString().Equals("Y"))
                    {
                        refno = Grow.Cells[1].Text.ToString().Trim();
                        foreach (DataRow frow in dt.Rows)
                        {
                            if (frow["REFNO"].ToString().Trim().Equals(refno))
                            {
                                frow["CHKBOX"] = "N";
                                break;
                            }
                        }
                    }
                }
            }
            Cache.Insert(Cachekey, dt, null, DateTime.MaxValue, TimeSpan.FromMinutes(10));
        }
        finally
        {
            if (dt != null) dt.Dispose();
        }
    }

    //private bool CheckSTTDSCalc()
    //{
    //    string entitycode = Session["entitycode"].ToString();
    //    bool flag = false;
    //    flag =  CheckSTTDSCalc();

    //    return flag;
    //}
    private bool CheckSTTDSCalc()
    {
        objEnablePayerClaimsHeadPaymentBAL = new EnablePayerClaimsHeadPaymentBAL();
        string entitycode = Session["entitycode"].ToString();
        string cachkey1 = "PaymentClaimFeesType_" + entitycode;
        string cachkey2 = "PaymentClaimFeeValue_" + entitycode;
        string cachkey3 = "PaymentSTEnable_" + entitycode;
        Lblmsg.Text = "";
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
        string userid = Convert.ToString(Session["userid"]);
        if (Cache[claimcachekey] == null)
        {
            objEnablePayerClaimsHeadPaymentBAL.ClaimsheadroleEnable_Entity(entitycode);
        }
        bool isClaimsHeadEnable = (bool)Cache[claimcachekey];
        if (isClaimsHeadEnable)
        {
            flag = ObjEPaymentBAL.ResettleCheckSTTDSCalcClaimsHeadEnable(entitycode, feetype, feevalue, feevalue1, STEnable, userid);//this function need to change
        }
        else
        {
            flag = ObjEPaymentBAL.CheckSTTDSCalc(entitycode, feetype, feevalue, feevalue1, STEnable);
        }
        return flag;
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

    private void FillPaymentData()
    {
        DataTable dt = null;

        try
        {
            objEnablePayerClaimsHeadPaymentBAL = new EnablePayerClaimsHeadPaymentBAL();
            string UserZoneGroupAffEnable = Convert.ToString(Session["UserZoneGroupAff"]);
            string userid = Convert.ToString(Session["userid"]);
            bool isShowBtnEFT = false;
            isShowBtnEFT = (bool)ViewState["isShowBtnEFT"];
            string searchquery = Convert.ToString(ViewState["searchquery"]);
            string entitytype = Session["entitytype"].ToString();
            string entitycode = Session["entitycode"].ToString();
            string Provider = DdlProvider.SelectedValue.Trim();
            string Zone = ddlZone.SelectedValue.Trim();
            string searchstr = "";
            string condquery1 = Convert.ToString(ViewState["condquery"]);

            string cachkey = "PaymentClaimFeesType_" + entitycode;
            //string claimcachekey = "CLAIMSHEADEnable_" + entitycode;
            if (Cache[cachkey] == null)
            {
                ClaimProcessFeesMaster(entitycode);
            }
            string feetype = (string)(Cache[cachkey]);
            if (feetype == "N")
            {
                GridEFTData.Columns[14].Visible = false;//check column no
            }


            dt = new DataTable();
            string claimcachekey = "CLAIMSHEADEnable_" + entitycode;
            //if (Cache[claimcachekey] == null)
            //{
            objEnablePayerClaimsHeadPaymentBAL.ClaimsheadroleEnable_Entity(entitycode);
            //}

            bool isClaimsHeadEnable = (bool)Cache[claimcachekey];

            dt = objMemberClaimEPaymentBAL.CashLessResettlementInbox(entitycode, userid, Zone, Provider);

            string Cachekey = "RESETPayerEFTIbx_" + Session.SessionID;
            Cache.Insert(Cachekey, dt, null, DateTime.MaxValue, TimeSpan.FromMinutes(5));

            if (dt.Rows.Count < 1)
            {
                Lblmsg.Text = "There is no Item to Show.";
            }
        }
        finally
        {
            if (dt != null)
            {
                dt.Dispose();
            }
        }
    }


    private bool FinalValidation_Search(bool isShowBtnEFT)
    {
        ObjHelperBAL = new HelperBAL();
        string specialCharError = ObjHelperBAL.SpecialCharacterErrorMsg();
        string userrole = Convert.ToString(Session["userRole"]);
        string userId = Convert.ToString(Session["userid"]);
        string entitytype = Session["entitytype"].ToString();
        string entitycode = Session["entitycode"].ToString();
        string userName = txtname.Value.Trim().ToUpper();
        string refno = txtRefNo.Value.Trim();
        string urnNo = txtUrnNo.Value.Trim();
        string Provider = DdlProvider.SelectedValue.Trim();
        string Zone = ddlZone.SelectedValue.Trim();
        string eftFileId = txtEftFileId.Value.Trim();
        string eftFileName = txtEftFileName.Value.Trim();
        string createdBy = txtCreatedBy.Value.Trim();
        string confirmBy = txtConfirmBy.Value.Trim();

        string paymentStatus = ddlPaymentStatus.SelectedValue.Trim();

        if (isShowBtnEFT)
        {
            if (!((eftFileId.Length > 2) || (eftFileName.Length > 2) || (createdBy.Length > 2) || (confirmBy.Length > 2) || (paymentStatus.Length > 2) ))
            {
                Lblmsg.Text = "Please use EFT File ID for searching.";
                return false;
            }
        }
        else
        {
            if (!((userName.Length > 2) || (refno.Length > 2) || (urnNo.Length > 2) || (eftFileId.Length > 2) || (eftFileName.Length > 2) || (createdBy.Length > 2) || (confirmBy.Length > 2) || (DdlProvider.SelectedIndex > 0) || (ddlZone.SelectedIndex > 0) || (paymentStatus.Length > 2)))
            {
                Lblmsg.Text = "Please enter search input with minimum 3 characters or Select Zone or Hospital or Payment Status..";
                return false;
            }

            if (refno.Length > 0 && !ObjHelperBAL.checkRefNo(refno))
            {
                Lblmsg.Text = specialCharError + " in RefNo.";
                return false;
            }

            if (userName.Length > 0 && !ObjHelperBAL.checkSpecialChar(userName))
            {
                Lblmsg.Text = specialCharError + " in Name.";
                return false;
            }

            if (urnNo.Length > 0 && !ObjHelperBAL.checkSpecialChar(urnNo))
            {
                Lblmsg.Text = specialCharError + " in urnNo.";
                return false;
            }
        }
        return true;
    }

    protected void btnCashelessSearch_Click(object sender, EventArgs e)
    {

        DataTable dt = null;
        objMemberClaimEPaymentBAL = new OPMemberClaimEPaymentBAL();

        string userrole = Convert.ToString(Session["userRole"]);
        string userId = Convert.ToString(Session["userid"]);
        string entitytype = Session["entitytype"].ToString();
        string entitycode = Session["entitycode"].ToString();

        string userName = txtname.Value.Trim().ToUpper();
        string refno = txtRefNo.Value.Trim();
        string urnNo = txtUrnNo.Value.Trim();

        string Provider = DdlProvider.SelectedValue.Trim();
        string Zone = ddlZone.SelectedValue.Trim();

        string eftFileId = txtEftFileId.Value.Trim();
        string eftFileName = txtEftFileName.Value.Trim();
        string createdBy = txtCreatedBy.Value.Trim();
        string confirmBy = txtConfirmBy.Value.Trim();
        string paymentStatus = ddlPaymentStatus.SelectedIndex > 0 ? ddlPaymentStatus.SelectedItem.Value : string.Empty;
        try
        {
            bool isShowBtnEFT = (bool)ViewState["isShowBtnEFT"];
            if (isShowBtnEFT)
            {
                if (FinalValidation_Search(isShowBtnEFT))
                {
                    dt = objMemberClaimEPaymentBAL.CashLessResettlementSearch_EFT(entitytype, entitycode, userId, eftFileId, eftFileName, createdBy, confirmBy, paymentStatus);
                    string Cachekey = "RESETPayerEFTFileIbx_" + Session.SessionID;
                    Cache.Insert(Cachekey, dt, null, DateTime.MaxValue, TimeSpan.FromMinutes(5));
                    if (dt.Rows.Count < 1)
                    {
                        Lblmsg.Text = "There is no Item to Show.";
                    }
                }
            }
            else
            {
                if (FinalValidation_Search(isShowBtnEFT))
                {
                    dt = objMemberClaimEPaymentBAL.CashLessResettlementSearch(entitytype, entitycode, userId, refno, userName, urnNo, eftFileId, eftFileName, createdBy, confirmBy, Zone, Provider, paymentStatus);
                    string Cachekey = "RESETPayerEFTIbx_" + Session.SessionID;
                    Cache.Insert(Cachekey, dt, null, DateTime.MaxValue, TimeSpan.FromMinutes(5));
                    if (dt.Rows.Count < 1)
                    {
                        Lblmsg.Text = "There is no Item to Show.";
                    }
                }
            }
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = ex.ToString() + " There seems to be network problem. Please try again.";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString();
        }
        finally
        {
            if (dt != null)
            {
                dt.Dispose();
            }
        }
    }

    protected void ExcelImageBtn_Click(object sender, EventArgs e)
    {
        DataTable oDt = null;
        DataTable soDt = null;
        string entitytype = "";
        string cachkey = "";
        string strBody = "";
        try
        {
            cachkey = "RESETPayerEFTIbx_" + Session.SessionID;
            entitytype = Session["entitytype"].ToString();
            ObjHelperBAL = new HelperBAL();
            if (Cache[cachkey] == null)
            {
                FillPaymentData();
            }
            soDt = (DataTable)Cache[cachkey];
            oDt = soDt.Copy();

            if (oDt.Columns.Contains("parentrefno"))
                oDt.Columns["parentrefno"].ColumnName = "RESETTLE REF ID";    
            if (oDt.Columns.Contains("TPACODE"))
                oDt.Columns.Remove("TPACODE");
            if (oDt.Columns.Contains("CLAIMSTATUS"))
                oDt.Columns.Remove("CLAIMSTATUS");
            if (oDt.Columns.Contains("HOSPCODE"))
                oDt.Columns.Remove("HOSPCODE");
            if (oDt.Columns.Contains("CLAIMPROTIME"))
                oDt.Columns.Remove("CLAIMPROTIME");
            if (oDt.Columns.Contains("CREATIONTIME"))
                oDt.Columns.Remove("CREATIONTIME");
            if (oDt.Columns.Contains("CONFIRMTIME"))
                oDt.Columns.Remove("CONFIRMTIME");
            if (oDt.Columns.Contains("CHKBOX"))
                oDt.Columns.Remove("CHKBOX");
            if (oDt.Columns.Contains("ST"))
                oDt.Columns.Remove("ST");
            if (oDt.Columns.Contains("CLAIMPROCESSFEE"))
                oDt.Columns.Remove("CLAIMPROCESSFEE");
            if (oDt.Columns.Contains("CREATEDON"))
                oDt.Columns.Remove("CREATEDON");


            if (oDt.Columns.Contains("CLAIMPROTIME1"))
                oDt.Columns["CLAIMPROTIME1"].ColumnName = "CLAIM PROCESS TIME";
            if (oDt.Columns.Contains("CREATIONTIME1"))
                oDt.Columns["CREATIONTIME1"].ColumnName = "CREATION TIME";
            if (oDt.Columns.Contains("CONFIRMTIME1"))
                oDt.Columns["CONFIRMTIME1"].ColumnName = "CONFIRM TIME";
            if (oDt.Columns.Contains("timediff"))
                oDt.Columns["timediff"].ColumnName = "TAT";
            if (oDt.Columns.Contains("Resetclaimtime"))
                oDt.Columns["Resetclaimtime"].ColumnName = "RESETTLE CLAIM PROCESS TIME";


            strBody = ObjHelperBAL.DataTable2ExcelString(oDt);
            Response.AppendHeader("Content-Type", "application/vnd.ms-excel");
            Response.AppendHeader("Content-disposition", "attachment; filename=CashlessReport.xls");
            Response.Write(strBody);
            Response.End();
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("ExcelImageBtn_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("ExcelImageBtn_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
        finally
        {
            if (oDt != null) oDt.Dispose();
            if (soDt != null) soDt.Dispose();
        }
    }
    #endregion
}
