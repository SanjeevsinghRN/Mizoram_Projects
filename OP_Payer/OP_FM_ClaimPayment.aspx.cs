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

public partial class OP_Payer_OP_FM_ClaimPayment : System.Web.UI.Page
{
    #region PRIVATE FIELSD
    HelperBAL ObjHelperBAL = new HelperBAL();
    NewEntityBAL ObjEntityBAL = new NewEntityBAL();
    OPEPaymentBAL ObjOPEPaymentBAL = new OPEPaymentBAL();
    PayerEFTFileBO ObjEFTFileBo = new PayerEFTFileBO();
    OPMemberClaimEPaymentBAL objMemberClaimEPaymentBAL = new OPMemberClaimEPaymentBAL();
    EPaymentTDSBAL ObjEPaymentTDSBAL = new EPaymentTDSBAL();
    PayerBankAccountBAL ObjPayerBankAccountBAL = new PayerBankAccountBAL();
    ClaimProcessFeesBAL objClaimProcess = new ClaimProcessFeesBAL();
    OPPayerEFTBankCode objPayerEFTBankCode = null;
    EnablePayerClaimsHeadPaymentBAL objEnablePayerClaimsHeadPaymentBAL = null;
    PayerBankAccountBAL objPayerBankAccountBAL = null;
    ZoneBAL objZoneBAL = new ZoneBAL();
    //string EFTFileLoc = ConfigurationManager.AppSettings["pgfilelocation"] + @"\";//need to change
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
                ObjectDataSource1.TypeName = "OPPayerEFTIbx";
                GridEFTData.DataSourceID = "ObjectDataSource1";

                ObjectDataSource2.SelectMethod = "Select";
                ObjectDataSource2.TypeName = "OPPayerEFTFileIbx";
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
                    string cachekey = entitycode + "_OP_AFF";
                    if (Cache[cachekey] == null)
                    {
                        ObjEntityBAL.GetDiagnosticCenterDetails(entitycode);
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
                        GridEFTData.Columns[3].HeaderText = "Payer";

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
                                //Changes done by Nithya on 29/01/2014
                                //if (CheckSTTDSCalc())
                                //{
                                    FillPaymentData();
                                //}
                            }
                            else
                            {
                                if (dt.Rows[0].ItemArray.GetValue(0).ToString() == "CURRENT")
                                {
                                    LblTDS.Text = "TDS master for Previous Financial Year is not Created";
                                }
                                else
                                {
                                    LblTDS.Text = "TDS master for Current Financial Year is not Created";
                                }
                                ModalPopupExtender4.Show();
                            }
                        }
                        else
                        {
                            LblTDS.Text = "TDS master for Current and Previous Financial Year is not Created";
                            ModalPopupExtender4.Show();
                        }
                        if (userrole.Equals("Viewer"))
                        {
                            BtnTDSCalc.Visible = false;
                            GridEFTData.Columns[0].Visible = false;
                            GridEFTFile.Columns[0].Visible = false;
                            BtnEFT.Visible = false;
                            BtnConfirmPay.Visible = false;
                            BtnCancel.Visible = false;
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
            //Added by Karthick Hiding error log from user on 16/03/2016
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("Page_Load ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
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

    protected void BtnTDSCalc_Click(object sender, EventArgs e)
    {
        try
        {
            string entitycode = Session["entitycode"].ToString();
            string cachkey1 = "PaymentClaimFeesType_" + entitycode;
            string cachkey2 = "PaymentClaimFeeValue_" + entitycode;
            string cachkey3 = "PaymentSTEnable_" + entitycode;
            string userid = Convert.ToString(Session["userid"]);
            if (Cache[cachkey1] == null || Cache[cachkey2] == null || Cache[cachkey3] == null)
            {
                ClaimProcessFeesMaster(entitycode);
            }
            string feetype = (string)Cache[cachkey1];
            string feevalue = (string)Cache[cachkey2];
            double feevalue1 = Convert.ToDouble(feevalue);
            string STEnable = (string)Cache[cachkey3];
            string fromDate = Text1.Value.Length == 10 ? Text1.Value.ToString().Trim() : string.Empty;
            string toDate = txtToDate.Value.Length == 10 ? txtToDate.Value.ToString().Trim() : string.Empty;
           // ObjOPEPaymentBAL.OPClaimTDSCalculation(entitycode, feetype, feevalue, feevalue1, STEnable, userid); //userid added by Nithya on 20/1/2014
            ObjOPEPaymentBAL.OPClaimTDSCalculation(entitycode, feetype, feevalue, feevalue1, STEnable, userid, fromDate, toDate); 
            FillPaymentData();
            Lblmsg.Text = "Tax Re-Calculation has been Completed";
        }
		catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("BtnTDSCalc_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("BtnTDSCalc_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    protected void Btnsearch_Click(object sender, EventArgs e)
    {
        string UserZoneGroupAffEnable = Convert.ToString(Session["UserZoneGroupAff"]);
        try
        {
            ViewState["searchquery"] = "";
            ViewState["condquery"] = "";
            string searchstr = Textsearch.Text.Trim();
            if (searchstr.Length > 2)
            {
                bool isShowBtnEFT = (bool)ViewState["isShowBtnEFT"];
                if (isShowBtnEFT)
                {

                    if (UserZoneGroupAffEnable == "Y")
                    {
                        ViewState["searchquery"] = " AND (UPPER(a.STATUS)=? OR UPPER(a.EFTFILEID) LIKE '%'+?+'%' OR UPPER(a.EFTFILE) LIKE '%'+ ? +'%' OR UPPER(a.CONFIRMBY) LIKE '%'+ ? +'%' OR UPPER(a.CREATEDBY) LIKE '%'+?+'%' OR CONVERT(DATETIME,a.CREATIONTIME,103) LIKE '%'+?+'%'  OR CONVERT(DATETIME,a.CONFIRMTIME,103) LIKE '%'+?+'%' ) ";
                        ViewState["condquery"] = " order by CREATIONTIME desc ";
                    }
                    else
                    {
                        ViewState["searchquery"] = " AND (UPPER(STATUS)=? OR UPPER(EFTFILEID) LIKE '%'+?+'%' OR UPPER(EFTFILE) LIKE '%'+ ? +'%' OR UPPER(CONFIRMBY) LIKE '%'+ ? +'%' OR UPPER(CREATEDBY) LIKE '%'+?+'%' OR CONVERT(DATETIME,CREATIONTIME,103) LIKE '%'+?+'%'  OR CONVERT(DATETIME,CONFIRMTIME,103) LIKE '%'+?+'%' ) order by CREATIONTIME desc ";
                    }
                    FillEFTFiles();
                }
                else
                {
                    if ((searchstr.Length == 10) && searchstr.Contains("/"))
                    {

                        if (UserZoneGroupAffEnable == "Y")
                        {
                            ViewState["searchquery"] = " AND (CLAIMPROTIME1 LIKE '%'+?+'%' OR CONFIRMTIME1 LIKE '%'+?+'%' OR CREATIONTIME1 LIKE '%'+?+'%') ";
                            ViewState["condquery"] = " order by CLAIMPROTIME desc ";
                        }
                        else
                        {
                            ViewState["searchquery"] = " AND (CLAIMPROTIME1 LIKE '%'+?+'%' OR CONFIRMTIME1 LIKE '%'+?+'%' OR CREATIONTIME1 LIKE '%'+?+'%') order by CLAIMPROTIME desc";
                        }
                    }
                    else
                    {
                        if (UserZoneGroupAffEnable == "Y")
                        {
                            ViewState["searchquery"] = " AND (UPPER(REFNO) LIKE '%'+?+'%' OR UPPER(ENTITYNAME) LIKE '%'+?+'%' OR UPPER(PR_NAME) LIKE '%'+?+'%' OR UPPER(PR_TPAID) LIKE '%'+?+'%' OR UPPER(CLAIMSTATUS) LIKE '%'+?+'%' OR UPPER(STATUS)=? OR UPPER(EFTFILEID) LIKE '%'+?+'%' OR UPPER(CREATEDBY) LIKE '%'+?+'%' OR UPPER(CONFIRMBY) LIKE '%'+?+'%') ";
                            ViewState["condquery"] = " order by CLAIMPROTIME desc ";
                        }
                        else
                        {
                            ViewState["searchquery"] = " AND (UPPER(REFNO) LIKE '%'+?+'%' OR UPPER(ENTITYNAME) LIKE '%'+?+'%' OR UPPER(PR_NAME) LIKE '%'+?+'%' OR UPPER(PR_TPAID) LIKE '%'+?+'%' OR UPPER(CLAIMSTATUS) LIKE '%'+?+'%' OR UPPER(STATUS)=? OR UPPER(EFTFILEID) LIKE '%'+?+'%' OR UPPER(CREATEDBY) LIKE '%'+?+'%' OR UPPER(CONFIRMBY) LIKE '%'+?+'%') order by CLAIMPROTIME desc ";
                        }
                    }

                    FillPaymentData();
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
            appErr.Err_Log_Write("Btnsearch_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("Btnsearch_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    protected void DdlProvider_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            ViewState["searchquery"] = "";
            ViewState["condquery"] = "";
            FillPaymentData();
        }
		catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("DdlProvider_SelectedIndexChanged ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("DdlProvider_SelectedIndexChanged ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    protected void ddlZone_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            ViewState["searchquery"] = "";
            ViewState["condquery"] = "";
            FillPaymentData();
        }
		catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("ddlZone_SelectedIndexChanged ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("ddlZone_SelectedIndexChanged ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }
    protected void BtnShowEFTFile_Click(object sender, EventArgs e)
    {
        try
        {
            ViewState["IndividualEpayment"] = "0";
            string entitycode = Convert.ToString(Session["entitycode"]);
            objPayerBankAccountBAL = new PayerBankAccountBAL();
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "ShowHideButtons();", true);
            ViewState["searchquery"] = "";
            ViewState["condquery"] = " AND STATUS='UNPAID'";
            ViewState["isShowBtnEFT"] = true;
            GridEFTData.Visible = false;
            FillEFTFiles();
            if (objPayerBankAccountBAL.IndividualByEpayment(entitycode))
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
            //Added by Karthick Hiding error log from user on 16/03/2016
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("BtnShowEFTFile_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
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
        ObjOPEPaymentBAL = new OPEPaymentBAL();
        string strh2hmapping = "";
        try
        {
            string UserZoneGroupAffEnable = Convert.ToString(Session["UserZoneGroupAff"]);
            string entitycode = Session["entitycode"].ToString();
            Gdt = new DataTable();
            Gdt = ObjPayerBankAccountBAL.SelectMemberBankInformation(entitycode, UserId, UserZoneGroupAffEnable);//comman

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
                string Cachekey = "OPPayerEFTIbx_" + Session.SessionID;
                dt = (DataTable)Cache[Cachekey];
                DataTable oedt = new DataTable();
                oedt.Columns.Add("refno");
                foreach (DataRow drow in dt.Rows)
                {
                    if (drow["CHKBOX"].ToString().Equals("Y"))
                    {
                        refnos += "'" + drow["REFNO"].ToString() + "',";
                        oedt.Rows.Add(drow["REFNO"].ToString());
                    }
                }
                refnos = refnos.TrimEnd(',');
                EftdDt = new DataTable();
                //EftdDt = objMemberClaimEPaymentBAL.FillMemberBankAccountInfo(entitycode, refnos, string.Empty);
                EftdDt = objMemberClaimEPaymentBAL.FillMemberBankAccountInfo(entitycode, oedt, string.Empty);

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

                // int noOfEftfiles = 1;
                //  if (EftEntryCnt > 0)
                //  {
                //      noOfEftfiles = Convert.ToInt32(Math.Ceiling(Convert.ToDouble(actualCreatecnt) / EftEntryCnt));
                //   }
                //
                //   string[] Sheet3Header = new string[] { "SL_NO", "IFSC_CODE", "ACCOUNT_TYPE", "ACCOUNT_NO", "BENEFICIERY_NAME", "ADDRESS1", "ADDRESS2", "CITY", "ZIP_PIN", "NEFT_AMOUNT", "TRANSACTION_DETAILS", "RECORD_STATUS" };
                if (actualCreatecnt < 1)
                {
                    Lblmsg.Text = "EFT File Cannot be created as Bank Account for Selected Providers are not Created...Please add Account Details and Create the EFT File.";
                }
                #region qqq
                //else
                //{

                //    string strFile = "";
                //    string message = "";
                //    int TotalCreateCount = 0;
                //    string StrSequNo = "";
                //    string[] attactFilesArr = new string[noOfEftfiles];

                //    for (int j = 0; j < noOfEftfiles; j++)
                //    {
                //        if (j > 0)
                //        {
                //            StrSequNo = ObjEPaymentBAL.GetSequenceNo();
                //            eftrefid = entitycode + StrSequNo + "EFT";
                //        }

                //        oXL = new Excel.Application();
                //        //Create Sheet 3
                //        oWB = (Excel._Workbook)(oXL.Workbooks.Add(Excel.XlWBATemplate.xlWBATWorksheet));
                //        oSheet = (Excel._Worksheet)oWB.ActiveSheet;
                //        oSheet.Name = "TRANSACTIONS";
                //        for (int i = 0; i < Sheet3Header.Length; i++)
                //        {
                //            oSheet.Cells[1, i + 1] = Sheet3Header[i];
                //        }
                //        //details 
                //        string[] Arrayrefnos = new string[actualCreatecnt];
                //        int createcount = 0;
                //        double result = 0;
                //        string appamt = "";
                //        double totalamt = 0;


                //        oSheet.get_Range("B2", "B1000").NumberFormat = "@";
                //        oSheet.get_Range("D2", "D1000").NumberFormat = "@";

                //        int rowcount = 2;

                //        DataRow grow;
                //        for (int rowid = TotalCreateCount; rowid < totalcount; rowid++)
                //        {
                //            if ((createcount < EftEntryCnt) || (EftEntryCnt == 0))
                //            {
                //                grow = EftdDt.Rows[rowid];
                //                if (grow["ACCNO"].ToString().Length > 3)
                //                {
                //                    Arrayrefnos[createcount] = grow["REFNO"].ToString();
                //                    createcount++;
                //                    for (int i = 0; i < Sheet3Header.Length; i++)
                //                    {
                //                        oSheet.Cells[rowcount, i + 1] = grow[i].ToString();
                //                    }

                //                    rowcount++;
                //                    result = 0;
                //                    appamt = grow["NETPAYBLE"].ToString();
                //                    if (Double.TryParse(appamt, out result))
                //                    {
                //                        totalamt += result;
                //                    }
                //                }
                //            }
                //            else
                //            {
                //                break;
                //            }

                //            TotalCreateCount++;

                //        }
                //        TotalPaidAmt += totalamt;

                //        oSheet.get_Range("A1", "Z1").Font.Bold = true;
                //        oSheet.get_Range("A1", "Z1").Font.Size = 9;
                //        oRng = oSheet.get_Range("A2", "Z2");
                //        oRng.EntireColumn.AutoFit();

                //        totalamt = Math.Round(totalamt);
                //        //Create Sheet 2
                //        oWB.Sheets.Add(Type.Missing, Type.Missing, 1, Type.Missing);
                //        oSheet = (Excel._Worksheet)oWB.ActiveSheet;
                //        oSheet.Name = "SENDER_DETAILS";

                //        oSheet.Cells[1, 1] = "REFERENCE_NO";
                //        oSheet.Cells[1, 2] = "DAY";
                //        oSheet.Cells[1, 3] = "MONTH";
                //        oSheet.Cells[1, 4] = "YEAR";
                //        oSheet.Cells[1, 5] = "ACCOUNT_NO";
                //        oSheet.Cells[1, 6] = "TOTAL_COUNT";
                //        oSheet.Cells[1, 7] = "TOTAL_AMOUNT";
                //        oSheet.Cells[1, 8] = "FILE_STATUS";

                //        oSheet.get_Range("E2", "E1000").NumberFormat = "@";
                //        oSheet.get_Range("G2", "G1000").NumberFormat = "@";


                //        oSheet.Cells[2, 1] = eftrefid;
                //        oSheet.Cells[2, 2] = DateTime.Now.Day.ToString();
                //        oSheet.Cells[2, 3] = DateTime.Now.ToString("MMM").ToUpper();
                //        oSheet.Cells[2, 4] = DateTime.Now.Year.ToString();
                //        oSheet.Cells[2, 5] = payeraccno;
                //        oSheet.Cells[2, 6] = createcount.ToString();
                //        oSheet.Cells[2, 7] = totalamt.ToString();
                //        oSheet.Cells[2, 8] = "VALID";
                //        oSheet.get_Range("A1", "Z1").Font.Bold = true;
                //        oSheet.get_Range("A1", "Z1").Font.Size = 9;
                //        oSheet.get_Range("A2", "Z2").Font.Size = 9;
                //        oRng = oSheet.get_Range("A1", "Z1");
                //        oRng.EntireColumn.AutoFit();

                //        //Create Sheet 1
                //        oWB.Sheets.Add(Type.Missing, Type.Missing, 1, Type.Missing);
                //        oSheet = (Excel._Worksheet)oWB.ActiveSheet;
                //        oSheet.Name = "TERMS_AND_CONDTIONS";

                //        Excel.Shape shape = oSheet.Shapes.AddTextbox(Microsoft.Office.Core.MsoTextOrientation.msoTextOrientationHorizontal, 20, 20, 600, 400);

                //        //shape.ZOrder(Microsoft.Office.Core.MsoZOrderCmd.msoSendToBack);
                //        //string imagefile = Server.MapPath("~/images_hcon/lakshmivilas.gif");
                //        //if (File.Exists(imagefile))
                //        //{
                //        //    oSheet.Shapes.AddPicture(imagefile, Microsoft.Office.Core.MsoTriState.msoFalse, Microsoft.Office.Core.MsoTriState.msoCTrue, 180, 30, 230, 25).ZOrder(Microsoft.Office.Core.MsoZOrderCmd.msoBringInFrontOfText);
                //        //}

                //        string term_cond = "\n\n\n\nNEFT BULK TRANSACTION DATA ENTRY SHEET.";
                //        int strlength = term_cond.Length;
                //        shape.TextFrame.Characters(0, strlength - 1).Insert(term_cond);
                //        term_cond = "\n\n Version 1.1.0.0 dated " + DateTime.Now.ToString("dd-MMM-yyyy").ToUpper() + "\n\n Copyright (c) 2009 " + payerbank;
                //        strlength += term_cond.Length;
                //        shape.TextFrame.Characters(strlength - term_cond.Length, strlength - 1).Insert(term_cond);
                //        term_cond = "\n\n\n TERMS & CONDITIONS";
                //        strlength += term_cond.Length;
                //        // shape.TextFrame.Characters(strlength - term_cond.Length, strlength).Insert(term_cond);                    
                //        term_cond = "\n\nUnauthorized usage of this file is illegal.Distributing without obtaining prior permission from " + payerbank + " is illegal.Any modification or reproduction of this file is illegal. Using this file for purposes other than actually intended is illegal.";
                //        strlength += term_cond.Length;
                //        // shape.TextFrame.Characters(strlength - term_cond.Length, strlength).Insert(term_cond);
                //        term_cond = "\n\n\nCAUTION\n\n\nThis file should be used for internal purpose and testing only.\nDo not distribute to customers or others.";
                //        strlength += term_cond.Length;
                //        // shape.TextFrame.Characters(strlength - term_cond.Length, strlength).Insert(term_cond);                    
                //        strFile = eftrefid + ".xls";
                //        oWB.SaveAs(EFTFileLoc + strFile, Excel.XlFileFormat.xlWorkbookNormal, null, null, false, false, Excel.XlSaveAsAccessMode.xlExclusive, false, false, null, null, null);
                //        //  oWB.SaveCopyAs(EFTFileLoc + strFile);

                //        System.Runtime.InteropServices.Marshal.ReleaseComObject(oRng);
                //        System.Runtime.InteropServices.Marshal.ReleaseComObject(oSheet);
                //        oSheet = null;
                //        oWB.Close(null, null, null);
                //        System.Runtime.InteropServices.Marshal.ReleaseComObject(oWB);
                //        oWB = null;
                //        oXL.Workbooks.Close();
                //        oXL.Application.Quit();
                //        System.Runtime.InteropServices.Marshal.ReleaseComObject(oXL);
                //        oXL = null;


                //        Dt = new DataTable();
                //        Dt.Columns.Add(new DataColumn("EFTFILEID", typeof(string)));
                //        DataRow Dr = null;

                    //        for (int i = 0; i < Arrayrefnos.Length; i++)
                //        {
                //            Dr = Dt.NewRow();
                //            Dr[0] = Arrayrefnos[i];
                //            Dt.Rows.Add(Dr);
                //        }

                //        Dt.AcceptChanges();

                //        ObjEFTFileBo.EFTRefId = eftrefid;
                //        ObjEFTFileBo.EFTFile = strFile;
                //        ObjEFTFileBo.PayerCode = entitycode;
                //        ObjEFTFileBo.TotalAmt = totalamt;
                //        ObjEFTFileBo.TotalCount = createcount;
                //        ObjEFTFileBo.CreatedBy = UserId;

                //        ObjEPaymentBAL.CreateEftPayment(ObjEFTFileBo, Dt);
                //        attactFilesArr[j] = EFTFileLoc + strFile;

                //    } // eft file loop

                //    message = Convert.ToString(noOfEftfiles) + " EFT file(s) has been created.<br>Total No. of Claims: " + actualCreatecnt.ToString() + " And Total Amount: " + TotalPaidAmt.ToString();
                //    if (isDiscard)
                //    {
                //        message += "<br>" + Convert.ToString(totalcount - actualCreatecnt) + " Claims has been Discarded as bank account for the same is not Created.";
                //    }
                //    Lblmsg.Text = message;

                //    FillPaymentData();
                //    if (bankmgrEmail.Length > 3)
                //    {
                //        ViewState["bankmgrEmail"] = bankmgrEmail;
                //        ViewState["FmEmail"] = FmEmail;
                //        ViewState["FmEmail1"] = FmEmail1;
                //        ViewState["FmEmail2"] = FmEmail2;
                //        ViewState["FmEmail3"] = FmEmail3;
                //        ViewState["FmEmail4"] = FmEmail4;

                //        ViewState["attachfilename"] = attactFilesArr;
                //        ModalPopupExtender3.Show();

                //    }
                //}
                #endregion
                else
                {
                    int eftrefid1 = 0;
                    int actualCreatecnt1 = 0;
                    attactFilesArr = objPayerEFTBankCode.EFTCreation("OP","create", string.Empty, EftdDt, entitycode, EftEntryCnt, payeraccno, payerbank, payer_bankcode, Payer_IFSCCODE, "CP", UserId, TpaEmail, strh2hmapping, out massage);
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
                        //if (arrRefno.Length > 0)
                        //{
                        for (int i = 0; i < arrRefno.Length; i++)
                        {
                            ObjOPEPaymentBAL.TdsExemptionCalculation(arrRefno[i].ToString(), entitycode, ""); //  Third parameter indicates Payment Status is PAID
                        }
                        //}
                        //else
                        //{
                        //    ObjEPaymentBAL.TdsExemptionCalculation(refnos, entitycode, ""); //  Third parameter indicates Payment Status is PAID
                        //}
                    }
                }

                if (isDiscard)
                {
                    message1 += "<br>" + Convert.ToString(totalcount - actualCreatecnt) + " Claims has been Discarded as bank account for the same is not Created.";
                }
                //Lblmsg.Text = message1;
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('" + message1 + "');", true);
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
            //Added by Karthick Hiding error log from user on 16/03/2016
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
            //Added by Karthick Hiding error log from user on 16/03/2016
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

    protected void BtnCancelled_Click(object sender, EventArgs e)
    {
        try
        {
            ViewState["searchquery"] = "";

            bool isShowBtnEFT = (bool)ViewState["isShowBtnEFT"];
            if (isShowBtnEFT)
            {
                ViewState["condquery"] = " AND STATUS='CANCELLED' order by CANCELTIME desc";
                FillEFTFiles();
            }
            else
            {
                //ViewState["condquery"] = " AND STATUS='CANCELLED' order by CANCELTIME desc";
                ViewState["condquery"] = " AND STATUS='NEFT RETURN' order by CANCELTIME desc";
                FillPaymentData();
            }
        }
		catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("BtnCancelled_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("BtnCancelled_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    protected void BtnPaid_Click(object sender, EventArgs e)
    {
        try
        {
            ViewState["searchquery"] = "";

            bool isShowBtnEFT = (bool)ViewState["isShowBtnEFT"];
            if (isShowBtnEFT)
            {
                ViewState["condquery"] = " AND STATUS='PAID' order by CONFIRMTIME desc ";
                FillEFTFiles();
            }
            else
            {
                ViewState["condquery"] = " AND STATUS='PAID' order by CONFIRMTIME,CLAIMPROTIME desc";
                FillPaymentData();
            }
        }
		catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("BtnPaid_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("BtnPaid_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    protected void BtnUnPaid_Click(object sender, EventArgs e)
    {
        try
        {
            ViewState["searchquery"] = "";
            bool isShowBtnEFT = (bool)ViewState["isShowBtnEFT"];

            if (isShowBtnEFT)
            {
                ViewState["condquery"] = " AND (STATUS='UNPAID' OR STATUS='CANCELLED') order by CREATIONTIME asc";
                FillEFTFiles();
            }
            else
            {
                ViewState["condquery"] = " AND (STATUS='UNPAID' OR STATUS='CANCELLED') order by CLAIMPROTIME asc";
                FillPaymentData();
            }
        }
		catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("BtnUnPaid_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("BtnUnPaid_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    protected void GridEFTData_OnRowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                HyperLink hlink = (HyperLink)e.Row.Cells[16].Controls[0];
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
                HyperLink eftfileExist = (HyperLink)e.Row.Cells[16].Controls[0];
                //string eftfileExist = e.Row.Cells[15].Text;
                /*-------------------Claims Head Lock (CMCHISTN)----------------------------*/
                string ID = "";
                string locked = "";
                PreAuthBAL objpreAuth = new PreAuthBAL();
                DataTable dtref = new DataTable();
                dtref = objpreAuth.RefNoExists(refno);//take from oppreauth file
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


            }


        }
		catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("GridEFTData_OnRowDataBound ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("GridEFTData_OnRowDataBound ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    protected void GridEFTData_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        try
        {
            string entitytype = Session["entitytype"].ToString();
            if (entitytype != "D")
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
            //Added by Karthick Hiding error log from user on 16/03/2016
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("GridEFTData_PageIndexChanging ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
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
                    link.NavigateUrl = "OP_FM_INDV_EFT_CONF.aspx?EFTFILEID=" + eftid1;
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
            //Added by Karthick Hiding error log from user on 16/03/2016
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("GridEFTFile_OnRowDataBound ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("GridEFTFile_OnRowDataBound ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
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
            //Added by Karthick Hiding error log from user on 16/03/2016
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("GridEFTFile_SelectedIndexChanged ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("GridEFTFile_SelectedIndexChanged ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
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
            //Added by Karthick Hiding error log from user on 16/03/2016
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("CheckBox_Load ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("CheckBox_Load ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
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
            //Added by Karthick Hiding error log from user on 16/03/2016
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("PostBackBind_DataBinding ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("PostBackBind_DataBinding ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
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
            //Added by Karthick Hiding error log from user on 16/03/2016
            //Lblmsg.Text = "Email Quota Exceeded";
			Lblmsg.Text = "";
            appErr.Err_Log_Write("BtnEmailYes_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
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
            //Added by Karthick Hiding error log from user on 16/03/2016
            //Lblmsg.Text = "Email Quota Exceeded";
			Lblmsg.Text = "";
            appErr.Err_Log_Write("BtnEmailNo_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            //Lblmsg.Text = "Email Quota Exceeded";
			Lblmsg.Text = "";
            appErr.Err_Log_Write("BtnEmailNo_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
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

                ObjOPEPaymentBAL.CancelClaimPayment(entitycode, UserId, Eftfileid, confrem);
                FillEFTFiles();
                Lblmsg.Text = "Payment for EFT File " + Eftfileid + ".xls has been Cancelled";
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
            //Added by Karthick Hiding error log from user on 16/03/2016
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("BtnCancelYes_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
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

                ObjOPEPaymentBAL.ConfirmClaimPayment(entitycode, UserId, Eftfileid, EFTRefId, confrem);
                FillEFTFiles();
                Lblmsg.Text = "Payment for EFT File " + Eftfileid + ".xls has been confirmed";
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
            //Added by Karthick Hiding error log from user on 16/03/2016
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("BtnConfYes_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("BtnConfYes_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    protected void BtnTDSOK_Click(object sender, EventArgs e)
    {
        try
        {
            Response.Redirect("../LabSync/TaxServiceTDS_Insurance.aspx");//need to check 
        }
		catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("BtnTDSOK_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("BtnTDSOK_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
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
            string searchstr = Textsearch.Text.Trim().ToUpper();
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
                GridEFTData.Columns[12].Visible = false;
            }


            dt = new DataTable();
            string claimcachekey = "CLAIMSHEADEnable_" + entitycode;
            //if (Cache[claimcachekey] == null)
            //{
            objEnablePayerClaimsHeadPaymentBAL.ClaimsheadroleEnable_Entity(entitycode);
            //}

            bool isClaimsHeadEnable = (bool)Cache[claimcachekey];

            if (entitytype == "T")
            {
                dt = objMemberClaimEPaymentBAL.CashLessInbox(entitycode, userid, Zone, Provider);
            }
            else
            {
                 dt = objMemberClaimEPaymentBAL.CashLessFillPaymentData(searchquery, condquery1, entitycode, entitytype, Provider, searchstr, isShowBtnEFT, UserZoneGroupAffEnable, userid, isClaimsHeadEnable, Zone);
            }
            string Cachekey = "OPPayerEFTIbx_" + Session.SessionID;
            Cache.Insert(Cachekey, dt, null, DateTime.MaxValue, TimeSpan.FromMinutes(5));

            if (dt.Rows.Count < 1)
            {
                Lblmsg.Text = "There is no Item to Show";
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
        if (Cache[claimcachekey] == null)
        {
            objEnablePayerClaimsHeadPaymentBAL.ClaimsheadroleEnable_Entity(entitycode);
        }
        bool isClaimsHeadEnable = (bool)Cache[claimcachekey];
        if (isClaimsHeadEnable)
        {
            flag = ObjOPEPaymentBAL.CheckSTTDSCalcClaimsHeadEnable(entitycode, feetype, feevalue, feevalue1, STEnable);
        }
        else
        {
            // flag = ObjEPaymentBAL.CheckSTTDSCalc(entitycode, feetype, feevalue, feevalue1, STEnable);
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

    private void FillEFTFiles()
    {
        string UserZoneGroupAffEnable = Convert.ToString(Session["UserZoneGroupAff"]);
        string userid = Convert.ToString(Session["userid"]);
        string searchquery = Convert.ToString(ViewState["searchquery"]);
        string condquery = Convert.ToString(ViewState["condquery"]);
        string searchstr = Textsearch.Text.Trim().ToUpper();
        string entitycode = Session["entitycode"].ToString();
        DataTable Gdt = null;
        string query_main = "";

        try
        {
            if (UserZoneGroupAffEnable != "Y")
            {
                query_main = "SELECT a.*,ROUND(TOTALAMT,0) TOTALAMT1,(CONVERT(varchar,CREATIONTIME,103)+' '+RIGHT(CONVERT(varchar,CREATIONTIME,100),7)) CREATIONTIME1,(CONVERT(varchar,CONFIRMTIME,103)+' '+RIGHT(CONVERT(varchar,CONFIRMTIME,100),7)) CONFIRMTIME1 FROM OP_PAYER_EFTFILE a WHERE PAYMENTTYPE='EFT' AND PAYERCODE=? " + searchquery + condquery;
            }
            else
            {
                // query_main = "SELECT z.* from (SELECT a.*,ROUND(TOTALAMT,0) TOTALAMT1,(CONVERT(varchar,CREATIONTIME,103)+' '+RIGHT(CONVERT(varchar,CREATIONTIME,100),7)) CREATIONTIME1,(CONVERT(varchar,CONFIRMTIME,103)+' '+RIGHT(CONVERT(varchar,CONFIRMTIME,100),7)) CONFIRMTIME1 FROM PAYER_EFTFILE a WHERE PAYMENTTYPE='EFT' AND PAYERCODE=? " + searchquery + "  ) z LEFT OUTER JOIN ZONEGROUPUSERIDAFFILIATION ZU  ON z.CREATEDBY=zu.USERID  WHERE ZU.USERID= ?" + condquery;
                //query_main = "SELECT z.* from (SELECT a.*,ROUND(TOTALAMT,0) TOTALAMT1,(CONVERT(varchar,CREATIONTIME,103)+' '+RIGHT(CONVERT(varchar,CREATIONTIME,100),7)) CREATIONTIME1,(CONVERT(varchar,CONFIRMTIME,103)+' '+RIGHT(CONVERT(varchar,CONFIRMTIME,100),7)) CONFIRMTIME1,PD.TPAZONE FROM PAYER_EFTFILE a INNER JOIN PAYER_EFTDATA  EF ON a.EFTFILEID=EF.EFTFILEID INNER JOIN PATIENTINFODETAILS PD ON EF.REFNO=PD.REFNO WHERE PAYMENTTYPE='EFT' AND PAYERCODE=? " + searchquery + "  ) z  LEFT OUTER JOIN ZONEGROUPZONEAFFILIATION ZZ ON ZZ.ZONENAME=Z.TPAZONE  LEFT OUTER JOIN ZONEGROUPUSERIDAFFILIATION ZU  ON z.CREATEDBY=zu.USERID  WHERE ZU.USERID= ?" + condquery;
                query_main = "SELECT z.* from (SELECT a.*,ROUND(TOTALAMT,0) TOTALAMT1,(CONVERT(varchar,CREATIONTIME,103)+' '+RIGHT(CONVERT(varchar,CREATIONTIME,100),7)) CREATIONTIME1,(CONVERT(varchar,CONFIRMTIME,103)+' '+RIGHT(CONVERT(varchar,CONFIRMTIME,100),7)) CONFIRMTIME1,pd.TPAZONE,pd.TPACODE FROM OP_PAYER_EFTFILE a left outer join  (select max(REFNO)REFNO,EFTFILEID  from OP_PAYER_EFTDATA group by EFTFILEID )  EF ON a.EFTFILEID=EF.EFTFILEID inner JOIN OP_PATIENTINFODETAILS PD ON EF.REFNO=PD.REFNO WHERE PAYMENTTYPE='EFT' AND PAYERCODE=? " + searchquery + ")z LEFT OUTER JOIN (select ZONENAME,ZU.USERID, zu.ENTITYCODE, zz.ZONEGROUPID from ZONEGROUPZONEAFFILIATION ZZ left outer JOIN ZONEGROUPUSERIDAFFILIATION ZU ON ZZ.ZONEGROUPID=ZU.ZONEGROUPID)V ON Z.TPAZONE=V.ZONENAME and z.TPACODE=v.ENTITYCODE WHERE V.USERID=?   and z.CREATEDBY in (select ch.USERID from ZONEGROUPUSERIDAFFILIATION ch inner join LOGINDETAILS u on u.USERID=ch.USERID and ch.ENTITYCODE=u.ENTITYCODE where ch.ZONEGROUPID=v.ZONEGROUPID and u.USERROLE in ('Payer FinanceManager' ,'FinanceManager Claims') and ch.ENTITYCODE=z.TPACODE) " + condquery;
            }
            Gdt = new DataTable();
            Gdt = ObjOPEPaymentBAL.FillEFTFiles(searchquery, query_main, searchstr, entitycode, UserZoneGroupAffEnable, userid);
            //Gdt = ObjEPaymentBAL.FillEFTFiles(searchquery, condquery, searchstr, entitycode);
            string Cachekey = "OPPayerEFTFileIbx_" + Session.SessionID;
            Cache.Insert(Cachekey, Gdt, null, DateTime.MaxValue, TimeSpan.FromMinutes(5));
            if (Gdt.Rows.Count < 1)
            {
                Lblmsg.Text = "There is no Item to Show";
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

    private void CreateCheckedClaims()
    {
        DataTable dt = null;

        try
        {
            string Cachekey = "OPPayerEFTIbx_" + Session.SessionID;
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
    protected void ExcelImageBtn_Click(object sender, EventArgs e)
    {
        DataTable oDt = null;
        DataTable soDt = null;
        string entitytype = "";
        string cachkey = "";
        string strBody = "";
        try
        {
            cachkey = "OPPayerEFTIbx_" + Session.SessionID;
            entitytype = Session["entitytype"].ToString();
            ObjHelperBAL = new HelperBAL();
            if (Cache[cachkey] == null)
            {
                FillPaymentData();
            }
            soDt = (DataTable)Cache[cachkey];
            oDt = soDt.Copy();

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
            if (oDt.Columns.Contains("ZONEGROUPID"))
                oDt.Columns.Remove("ZONEGROUPID");
            if (oDt.Columns.Contains("ZONENAME"))
                oDt.Columns.Remove("ZONENAME");
            if (oDt.Columns.Contains("ENTITYCODE"))
                oDt.Columns.Remove("ENTITYCODE");
            if (oDt.Columns.Contains("UPDATEDBY"))
                oDt.Columns.Remove("UPDATEDBY");
            if (oDt.Columns.Contains("UPDATEDTIME"))
                oDt.Columns.Remove("UPDATEDTIME");
            if (oDt.Columns.Contains("USERID"))
                oDt.Columns.Remove("USERID");
            if (oDt.Columns.Contains("ZONEGROUPID1"))
                oDt.Columns.Remove("ZONEGROUPID1");
            if (oDt.Columns.Contains("ENTITYCODE1"))
                oDt.Columns.Remove("ENTITYCODE1");
            if (oDt.Columns.Contains("UPDATEDBY1"))
                oDt.Columns.Remove("UPDATEDBY1");
            if (oDt.Columns.Contains("UPDATEDTIME1"))
                oDt.Columns.Remove("UPDATEDTIME1");
            if (oDt.Columns.Contains("USERID1"))
                oDt.Columns.Remove("USERID1");

            if (oDt.Columns.Contains("CLAIMPROTIME1"))
                oDt.Columns["CLAIMPROTIME1"].ColumnName = "CLAIM PROCESS TIME";
            if (oDt.Columns.Contains("CREATIONTIME1"))
                oDt.Columns["CREATIONTIME1"].ColumnName = "CREATION TIME";
            if (oDt.Columns.Contains("CONFIRMTIME1"))
                oDt.Columns["CONFIRMTIME1"].ColumnName = "CONFIRM TIME";
            if (oDt.Columns.Contains("timediff"))
                oDt.Columns["timediff"].ColumnName = "TAT";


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
            if (!((eftFileId.Length > 2) || (eftFileName.Length > 2) || (createdBy.Length > 2) || (confirmBy.Length > 2) || (paymentStatus.Length > 2)))
            {
                Lblmsg.Text = "Please use EFT File ID for searching.";
                return false;
            }
        }
        else
        {
            if (!((userName.Length > 2) || (refno.Length > 2) || (urnNo.Length > 2) || (eftFileId.Length > 2) || (eftFileName.Length > 2) || (createdBy.Length > 2) || (confirmBy.Length > 2) || (DdlProvider.SelectedIndex > 0) || (ddlZone.SelectedIndex > 0) || (paymentStatus.Length > 2)))
            {
                Lblmsg.Text = "Please enter search input with minimum 3 characters or Select Zone or Hospital..";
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
        string paymentStatus = ddlPaymentStatus.SelectedValue.Trim();
        string frmdate = Text1.Value;
        string todate = txtToDate.Value;
        if (frmdate.Length > 5 && todate.Length > 5)
        {
            lblmsg1.Text = "Search Result based on" + frmdate + "and " + todate;
        }
        try
        {
            bool isShowBtnEFT = (bool)ViewState["isShowBtnEFT"];
            if (isShowBtnEFT)
            {
                if (FinalValidation_Search(isShowBtnEFT))
                {
                    dt = objMemberClaimEPaymentBAL.CashLessSearch_EFT(entitytype, entitycode, userId, eftFileId, eftFileName, createdBy, confirmBy, paymentStatus, frmdate, todate);
                    string Cachekey = "OPPayerEFTFileIbx_" + Session.SessionID;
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
                    dt = objMemberClaimEPaymentBAL.CashLessSearch(entitytype, entitycode, userId, refno, userName, urnNo, eftFileId, eftFileName, createdBy, confirmBy, Zone, Provider, paymentStatus, frmdate, todate);
                    string Cachekey = "OPPayerEFTIbx_" + Session.SessionID;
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
    #endregion
}
