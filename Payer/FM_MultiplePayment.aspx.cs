using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Drawing;
using System.IO;
using System.Net.Mail;
using System.Web.Services;
using System.Net.Mime;
using System.Net;

public partial class Payer_FM_MultiplePayment : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    HelperBAL objHelperBAL = null;
    EPaymentBAL objEPaymentBAL = null;
    MemberClaimEPaymentBAL objMemberClaimEPaymentBAL = null;
    NewEntityBAL EntityBAL = null;
    PayerEFTFileBO ObjEFTFileBo = null;
    PayerBankAccountBAL objPayerBankAccountBAL = null;
    ClaimProcessFeesBAL objClaimProcess = new ClaimProcessFeesBAL();
    string EFTFileLoc = ConfigurationManager.AppSettings["pgfilelocation"] + @"\";

    PayerEFTBankCode objPayerEFTBankCode = new PayerEFTBankCode();
    int inboxsize = 120;
    int EftEntryCnt = 200;
    #endregion

    #region EVENT METHODS
    protected void Page_Load(object sender, EventArgs e)
    {
        DataTable hospDT = null;

        try
        {
            if (Session["userid"] == null)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "popup_window=window.open('../hConnect/LoginPPN.aspx','_top','menubar=1,scrollbars=1,resizable=1');", true);
            }
            else
            {
                ObjectDataSource1.SelectMethod = "Select";
                ObjectDataSource1.TypeName = "PayerMultipleEFTIbx";
                GridEFTData.DataSourceID = "ObjectDataSource1";

                ObjectDataSource2.SelectMethod = "Select";
                ObjectDataSource2.TypeName = "PayerMultipleEFTFileIbx";
                GridEFTFile.DataSourceID = "ObjectDataSource2";

                Lblmsg.Text = "";
                if (!IsPostBack)
                {
                    TxtMin.Attributes.Add("OnChange", "javascript:return ValidateMinute();");
                    string entitytype = Session["entitytype"].ToString();
                    ViewState["isShowBtnEFT"] = false;
                    GridEFTFile.Visible = false;
                    string entitycode = Convert.ToString(Session["entitycode"]);
                    string cachekey = entitycode + "_AFF";
                    if (Cache[cachekey] == null)
                    {
                        EntityBAL = new NewEntityBAL();
                        EntityBAL.getAffEntities(entitycode, entitytype);
                    }

                    if (Cache[cachekey] != null)
                    {
                        hospDT = new DataTable();
                        hospDT = (DataTable)Cache[cachekey];
                        DdlProvider.DataSource = hospDT;
                        DdlProvider.DataTextField = Convert.ToString(hospDT.Columns[1]);
                        DdlProvider.DataValueField = Convert.ToString(hospDT.Columns[0]);
                        DdlProvider.DataBind();
                    }
                    DdlProvider.Items.Insert(0, "Select Provider");
                    DdlProvider.Items[0].Value = "0";
                    ViewState["searchquery"] = "";
                    FillPaymentData();
                }

            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = ex.ToString() + " There seems to be network problem. Please try again !!";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString();
        }
        finally
        {
            EntityBAL = null;
            objEPaymentBAL = null;
            if (hospDT != null) hospDT.Dispose();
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
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be network problem. Please try again !!";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString();
        }
    }

    protected void BtnShowEFTFile_Click(object sender, EventArgs e)
    {
        try
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "ShowHideButtons();", true);
            ViewState["searchquery"] = "";
            ViewState["condquery"] = " AND STATUS='UNPAID'";
            ViewState["isShowBtnEFT"] = true;
            GridEFTData.Visible = false;
            FillEFTFiles();
            GridEFTFile.Visible = true;

        }
        catch (HttpException ex)
        {
            Lblmsg.Text = ex.ToString() + " There seems to be network problem. Please try again !!";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString();
        }

    }

    protected void BtnEFT_Click(object sender, EventArgs e)
    {

        DataTable eftdt = null;
        DataTable NewDt = null;

        try
        {
            CreateCheckedClaims();

            string Cachekey = "PayerMultipleEFTIbx_" + Session.SessionID;
            if (Cache[Cachekey] == null)
            {
                FillPaymentData();
            }
            eftdt = new DataTable();
            NewDt = new DataTable();
            eftdt = (DataTable)Cache[Cachekey];
            NewDt = eftdt.Clone();

            foreach (DataRow drow in eftdt.Rows)
            {
                if (drow["CHKBOX"].ToString().Equals("Y"))
                {
                    NewDt.ImportRow(drow);
                }
            }
            GridEFTData.Visible = false;
            GridCreateEFT.Visible = true;
            BtnCreateEFTMultiple.Visible = true;
            GridCreateEFT.DataSource = NewDt;
            GridCreateEFT.DataBind();
            Cache.Insert(Cachekey, NewDt, null, DateTime.MaxValue, TimeSpan.FromMinutes(10));
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = ex.ToString() + " There seems to be network problem. Please try again !!";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString();
        }
        finally
        {
            if (eftdt != null) eftdt.Dispose();
            if (NewDt != null) NewDt.Dispose();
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
                ViewState["condquery"] = " AND STATUS='CANCELLED' order by CANCELTIME desc";
                FillPaymentData();
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = ex.ToString() + " There seems to be network problem. Please try again !!";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString();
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
        catch (HttpException ex)
        {
            Lblmsg.Text = ex.ToString() + " There seems to be network problem. Please try again !!";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString();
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
                ViewState["condquery"] = " AND (STATUS='UNPAID' ) order by CREATIONTIME asc";
                FillEFTFiles();
            }
            else
            {
                ViewState["condquery"] = " AND (STATUS='UNPAID' ) order by CLAIMPROTIME asc";
                FillPaymentData();
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = ex.ToString() + " There seems to be network problem. Please try again !!";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString();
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
                        ViewState["searchquery"] = " AND (UPPER(STATUS)=? OR UPPER(EFTFILEID) LIKE '%'+?+'%' OR UPPER(EFTFILE) LIKE '%'+?+'%' OR UPPER(CONFIRMBY) LIKE '%'+?+'%' OR UPPER(CREATEDBY) LIKE '%'+?+'%' OR CONVERT(varchar,CREATIONTIME,103) LIKE '%'+?+'%'  OR CONVERT(varchar,CONFIRMTIME,103) LIKE '%'+?+'%' ) ";
                        ViewState["condquery"] = " order by CREATIONTIME desc";
                    }
                    else
                    {
                        ViewState["searchquery"] = " AND (UPPER(STATUS)=? OR UPPER(EFTFILEID) LIKE '%'+?+'%' OR UPPER(EFTFILE) LIKE '%'+?+'%' OR UPPER(CONFIRMBY) LIKE '%'+?+'%' OR UPPER(CREATEDBY) LIKE '%'+?+'%' OR CONVERT(varchar,CREATIONTIME,103) LIKE '%'+?+'%'  OR CONVERT(varchar,CONFIRMTIME,103) LIKE '%'+?+'%' ) order by CREATIONTIME desc ";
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
                            ViewState["condquery"] = " order by CLAIMPROTIME desc";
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
                            ViewState["searchquery"] = " AND (UPPER(REFNO) LIKE '%'+?+'%' OR UPPER(ENTITYNAME) LIKE '%'+?+'%' OR UPPER(PR_NAME) LIKE '%'+?+'%' OR UPPER(PR_TPAID) LIKE '%'+?+'%' OR UPPER(CLAIMSTATUS) LIKE '%'+?+'%' OR LOWER(STATUS)=? OR UPPER(EFTFILEID) LIKE '%'+?+'%' OR UPPER(CREATEDBY) LIKE '%'+?+'%' OR UPPER(CONFIRMBY) LIKE '%'+?+'%') ";
                            ViewState["condquery"] = " order by CLAIMPROTIME desc ";
                        }
                        else
                        {
                            ViewState["searchquery"] = " AND (UPPER(REFNO) LIKE '%'+?+'%' OR UPPER(ENTITYNAME) LIKE '%'+?+'%' OR UPPER(PR_NAME) LIKE '%'+?+'%' OR UPPER(PR_TPAID) LIKE '%'+?+'%' OR UPPER(CLAIMSTATUS) LIKE '%'+?+'%' OR LOWER(STATUS)=? OR UPPER(EFTFILEID) LIKE '%'+?+'%' OR UPPER(CREATEDBY) LIKE '%'+?+'%' OR UPPER(CONFIRMBY) LIKE '%'+?+'%') order by CLAIMPROTIME desc";
                        }
                    }

                    FillPaymentData();
                }
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = ex.ToString() + " There seems to be network problem. Please try again !!";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString();
        }

    }

    protected void BtnCreateEFTMultiple_Click(object sender, EventArgs e)
    {
        DataTable Createftdt = null;
        DataTable Dt = null;
        DataTable Gdt = null;
        DataTable EftdDt = null;
        objEPaymentBAL = new EPaymentBAL();
        objPayerBankAccountBAL = new PayerBankAccountBAL();
        string UserId = Convert.ToString(Session["userid"]);
        string[] attactFilesArr = null;
        try
        {
            string entitycode = Session["entitycode"].ToString();
            string cachkey = "PaymentSTEnable_" + entitycode;
            if (Cache[cachkey] == null)
            {
                ClaimProcessFeesMaster(entitycode);
            }
            string isSTENABLE = (string)(Cache[cachkey]);
            string Cachekey = "PayerMultipleEFTIbx_" + Session.SessionID;
            if (Cache[Cachekey] != null)
            {
                Excel.Application oXL;
                Excel._Workbook oWB;
                Excel._Worksheet oSheet;
                Excel.Range oRng;
                Gdt = new DataTable();
                string UserZoneGroupAffEnable = Convert.ToString(Session["UserZoneGroupAff"]);
                Gdt = objPayerBankAccountBAL.SelectMemberBankInformation(entitycode, UserId, UserZoneGroupAffEnable);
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
                    Createftdt = new DataTable();
                    Createftdt = (DataTable)Cache[Cachekey];

                    string refnos = "";
                    string mulPayAmt = "";
                    double resulmulPayAmt = 0;
                    bool isamountvalid = true;
                    bool isamountgreater = true;

                    foreach (DataRow drow in Createftdt.Rows)
                    {
                        refnos += "'" + drow["REFNO"].ToString() + "',";//m refno

                        foreach (GridViewRow gvRow in GridCreateEFT.Rows)
                        {
                            if (gvRow.Cells[0].Text == drow["REFNO"].ToString())
                            {
                                mulPayAmt = ((TextBox)gvRow.Cells[5].Controls[1]).Text.Trim();

                                if (Double.TryParse(mulPayAmt, out resulmulPayAmt))
                                {
                                    if (resulmulPayAmt > 0)
                                    {
                                        drow["NETPAYBLE"] = mulPayAmt;//netamount
                                    }
                                    else
                                    {
                                        isamountgreater = false;
                                        break;
                                    }
                                }
                                else
                                {
                                    isamountvalid = false;
                                    break;
                                }
                            }
                        }
                    }
                    if (isamountvalid)
                    {
                        if (isamountgreater)
                        {
                            refnos = refnos.TrimEnd(',');
                            EftdDt = new DataTable();
                            objEPaymentBAL = new EPaymentBAL();
                            EftdDt = objEPaymentBAL.EFTMultiple(entitycode, refnos);//add email
                            int totalcount = EftdDt.Rows.Count;
                            int actualCreatecnt = 0;
                            double TotalPaidAmt = 0;
                            bool isDiscard = false;
                            double st = 0;
                            double tds = 0;
                            double netpayable = 0;
                            foreach (DataRow grow in EftdDt.Rows)
                            {
                                if (grow["ACCNO"].ToString().Length > 3)
                                {
                                    actualCreatecnt++;
                                    foreach (DataRow eftrow in Createftdt.Rows)
                                    {
                                        if (eftrow["REFNO"].ToString() == grow["REFNO"].ToString())
                                        {
                                            if (isSTENABLE.Equals("N"))
                                            {
                                                st = 0;
                                            }
                                            else
                                            {
                                                st = Convert.ToDouble(Convert.ToString(grow["ST"]));
                                            }
                                            tds = Convert.ToDouble(Convert.ToString(grow["TDS"]));
                                            netpayable = Convert.ToDouble(Convert.ToString(eftrow["NETPAYBLE"]));
                                            grow["PAYAMT"] = netpayable;
                                            grow["ST"] = Math.Round(netpayable * st / 100);
                                            grow["TDS"] = Math.Round((netpayable + (netpayable * st / 100)) * tds / 100);
                                            grow["NETPAYBLE"] = Math.Round(netpayable + (netpayable * st / 100) - ((netpayable + (netpayable * st / 100)) * tds / 100));
                                            grow["HISTORYID"] = Convert.ToInt16(Convert.ToString(eftrow["HISTORYID"])) + 1;
                                            grow["BILLAMT"] = Convert.ToString(eftrow["BILLTOT"]);

                                            grow["TOTALST"] = Convert.ToString(eftrow["ST1"]);
                                            grow["TOTALTDS"] = Convert.ToString(eftrow["TDS1"]);
                                            grow["TOTALNETPAYABLE"] = Convert.ToString(eftrow["NETPAYBLE1"]);
                                            break;
                                        }
                                    }
                                }
                                else
                                {
                                    isDiscard = true;
                                }
                            }
                           // int noOfEftfiles = 1;
                           //// if (EftEntryCnt > 0)
                          //  {
                           //     noOfEftfiles = Convert.ToInt32(Math.Ceiling(Convert.ToDouble(actualCreatecnt) / EftEntryCnt));
                          //  }

                           // string[] Sheet3Header = new string[] { "SL_NO", "IFSC_CODE", "ACCOUNT_TYPE", "ACCOUNT_NO", "BENEFICIERY_NAME", "ADDRESS1", "ADDRESS2", "CITY", "ZIP_PIN", "NEFT_AMOUNT", "TRANSACTION_DETAILS", "RECORD_STATUS" };
                            if (actualCreatecnt < 1)
                            {
                                Lblmsg.Text = "EFT File Cannot be created as Bank Account for Selected Providers are not Created...Please add Account Details and Create the EFT File !! ";
                            }
                            #region Conmment
                            // else
                            //{
                            //    string strFile = "";
                            //    string message = "";
                            //    int TotalCreateCount = 0;
                            //    string[] attactFilesArr = new string[noOfEftfiles];

                            //    for (int j = 0; j < noOfEftfiles; j++)
                            //    {
                            //        if (j > 0)
                            //        {

                            //            string EftIddt = objEPaymentBAL.GetSequenceNo();
                            //            eftrefid = entitycode + Convert.ToString(EftIddt) + "EFT";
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

                            //        string[] ArrayHospcode = new string[actualCreatecnt];
                            //        string[] ArrayBillAmt = new string[actualCreatecnt];
                            //        string[] ArrayHid = new string[actualCreatecnt];
                            //        string[] ArrayST = new string[actualCreatecnt];
                            //        string[] ArrayTDS = new string[actualCreatecnt];
                            //        string[] ArrayNetPayable = new string[actualCreatecnt];

                            //        string[] ArrayTotalST = new string[actualCreatecnt];
                            //        string[] ArrayTotalTDS = new string[actualCreatecnt];
                            //        string[] ArrayTotalNetPayable = new string[actualCreatecnt];
                            //        string[] ArrayPayAmt = new string[actualCreatecnt];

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

                            //                    ArrayHospcode[createcount] = grow["HOSPCODE"].ToString();
                            //                    ArrayBillAmt[createcount] = grow["BILLAMT"].ToString();
                            //                    ArrayHid[createcount] = grow["HISTORYID"].ToString();
                            //                    ArrayST[createcount] = grow["ST"].ToString();
                            //                    ArrayTDS[createcount] = grow["TDS"].ToString();
                            //                    appamt = grow["NETPAYBLE"].ToString();
                            //                    ArrayNetPayable[createcount] = appamt;

                            //                    ArrayTotalTDS[createcount] = grow["TOTALTDS"].ToString();
                            //                    ArrayTotalST[createcount] = grow["TOTALST"].ToString();
                            //                    ArrayTotalNetPayable[createcount] = grow["TOTALNETPAYABLE"].ToString();
                            //                    ArrayPayAmt[createcount] = grow["PAYAMT"].ToString();


                            //                    createcount++;
                            //                    for (int i = 0; i < Sheet3Header.Length; i++)
                            //                    {
                            //                        oSheet.Cells[rowcount, i + 1] = grow[i].ToString();
                            //                    }

                            //                    rowcount++;
                            //                    result = 0;

                            //                    if (Double.TryParse(appamt, out result))
                            //                    {
                            //                        totalamt += result;//netamount(tds) 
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
                            //        Dt.Columns.Add(new DataColumn("REFNOS", typeof(string)));
                            //        Dt.Columns.Add(new DataColumn("HOSPCODE", typeof(string)));
                            //        Dt.Columns.Add(new DataColumn("BILLAMT", typeof(string)));
                            //        Dt.Columns.Add(new DataColumn("HIDVALUES", typeof(string)));
                            //        Dt.Columns.Add(new DataColumn("PAYAMT", typeof(string)));
                            //        Dt.Columns.Add(new DataColumn("SRVTAX", typeof(string)));
                            //        Dt.Columns.Add(new DataColumn("TDS", typeof(string)));
                            //        Dt.Columns.Add(new DataColumn("NETPAYABLE", typeof(string)));
                            //        Dt.Columns.Add(new DataColumn("TOTALST", typeof(string)));
                            //        Dt.Columns.Add(new DataColumn("TOTALTDS", typeof(string)));
                            //        Dt.Columns.Add(new DataColumn("TOTALNETPAYABLE", typeof(string)));
                            //        for (int i = 0; i < Arrayrefnos.Length; i++)
                            //        {
                            //            DataRow Dr = Dt.NewRow();
                            //            Dr[0] = Arrayrefnos[i];
                            //            Dr[1] = ArrayHospcode[i];
                            //            Dr[2] = ArrayBillAmt[i];
                            //            Dr[3] = ArrayHid[i];
                            //            Dr[4] = ArrayPayAmt[i];
                            //            Dr[5] = ArrayST[i];
                            //            Dr[6] = ArrayTDS[i];
                            //            Dr[7] = ArrayNetPayable[i];
                            //            Dt.Rows.Add(Dr);
                            //        }
                            //        ObjEFTFileBo = new PayerEFTFileBO();
                            //        ObjEFTFileBo.EFTRefId = eftrefid;
                            //        ObjEFTFileBo.PayerCode = entitycode;
                            //        ObjEFTFileBo.EFTFile = strFile;
                            //        ObjEFTFileBo.TotalAmt = totalamt;
                            //        ObjEFTFileBo.TotalCount = createcount;
                            //        ObjEFTFileBo.CreatedBy = Convert.ToString(Session["userid"]);
                            //        objEPaymentBAL = new EPaymentBAL();
                            //       // objEPaymentBAL.CreateEFTMultiplePayment(ObjEFTFileBo, Dt);
                            //        attactFilesArr[j] = EFTFileLoc + strFile;
                            //        BtnCreateEFTMultiple.Visible = false;
                            //    }
                            //    message = Convert.ToString(noOfEftfiles) + " EFT file(s) has been created.<br>Total No. of Claims: " + actualCreatecnt.ToString() + " And Total Amount: " + TotalPaidAmt.ToString();
                            //    if (isDiscard)
                            //    {
                            //        message += "<br>" + Convert.ToString(totalcount - actualCreatecnt) + " Claims has been Discarded as bank account for the same is not Created.";
                            //    }
                            //    Lblmsg.Text = message;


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
                                string message = "";
                                int noOfEftfiles = 0;
                                attactFilesArr = objPayerEFTBankCode.MultiplEFTCreation(EftdDt, entitycode, eftrefid, actualCreatecnt, EftEntryCnt, payeraccno, payerbank, payer_bankcode, Payer_IFSCCODE, "CP", UserId, TpaEmail, out message);
                                noOfEftfiles = attactFilesArr.Length;
                                BtnCreateEFTMultiple.Visible = false;
                                message = message;
                                if (isDiscard)
                                {
                                    message += "<br>" + Convert.ToString(totalcount - actualCreatecnt) + " Claims has been Discarded as bank account for the same is not Created.";
                                }
                                Lblmsg.Text = message;


                                if (bankmgrEmail.Length > 3)
                                {
                                    ViewState["bankmgrEmail"] = bankmgrEmail;
                                    ViewState["FmEmail"] = FmEmail;
                                    ViewState["FmEmail1"] = FmEmail1;
                                    ViewState["FmEmail2"] = FmEmail2;
                                    ViewState["FmEmail3"] = FmEmail3;
                                    ViewState["FmEmail4"] = FmEmail4;

                                    ViewState["attachfilename"] = attactFilesArr;
                                    ModalPopupExtender3.Show();
                                }
                            }
                        }
                        else
                        {
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Pay Amt. Should be greater than 0 !!')", true);

                        }
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Enter Pay Amt. In Numbers !!')", true);
                    }

                }
                else
                {
                    Lblmsg.Text = "Please Add the Payer Bank Account Details and Create the EFT File...";
                }
            }

        }

        catch (HttpException ex)
        {
            Lblmsg.Text = ex.ToString() + " There seems to be network problem. Please try again !!";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString();
        }
        finally
        {


            if (Dt != null) { Dt.Dispose(); }
            if (Gdt != null) { Gdt.Dispose(); }
            if (EftdDt != null) { EftdDt.Dispose(); }
            if (Createftdt != null) { Createftdt.Dispose(); }
            ObjEFTFileBo = null;
            objEPaymentBAL = null;
        }
    }

    protected void BtnEmailYes_Click(object sender, EventArgs e)
    {
        try
        {
            SendEmailEft(true);
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = ex.ToString() + " There seems to be network problem. Please try again !!";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString();
        }

    }

    protected void BtnEmailNo_Click(object sender, EventArgs e)
    {
        try
        {
            SendEmailEft(false);
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = ex.ToString() + " There seems to be network problem. Please try again !!";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString();
        }
    }

    protected void BtnCancelYes_Click(object sender, EventArgs e)
    {
        objEPaymentBAL = new EPaymentBAL();
        string Eftfileid = IfEFTFileChecked();
        try
        {
            if (Eftfileid.Length > 3)
            {

                string entitycode = Session["entitycode"].ToString();
                string userid = Convert.ToString(Session["userid"]);
                string confrem = TxtCancelremarks.Text.Trim();
                if (confrem.Length > 100)
                {
                    confrem = confrem.Substring(0, 100);
                }
                objEPaymentBAL.cancelEFTMultiple(Eftfileid, entitycode, userid, confrem);
                FillEFTFiles();

                Lblmsg.Text = "Payment for EFT File " + Eftfileid + ".xls has been Cancelled !!";
                TxtCancelremarks.Text = "";
            }

            else
            {
                Lblmsg.Text = "Please select an EFT File!!";
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = ex.ToString() + " There seems to be network problem. Please try again !!";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString();
        }
        finally
        {
            objEPaymentBAL = null;
        }
    }

    protected void BtnConfYes_Click(object sender, EventArgs e)
    {
        try
        {
            objEPaymentBAL = new EPaymentBAL();
            string Eftfileid = IfEFTFileChecked();
            string UserId = Convert.ToString(Session["userid"]);
            string conftime = txtFromDate.Value.Trim() + " " + ddlhour.SelectedItem.Text + ":" + TxtMin.Text.Trim() + " " + ddlampm.SelectedItem.Text;
            string confrem = TxtConfRem.Text.Trim();
            string entitycode = Session["entitycode"].ToString();
            string EFTrefField = TxtEFTID.Text.Trim();
            if (Eftfileid.Length > 3)
            {
                try
                {
                    if (confrem.Length > 500)
                    {
                        confrem = confrem.Substring(0, 500);
                    }
                    objEPaymentBAL.ConfirmationYes(Eftfileid, EFTrefField, entitycode, UserId, conftime, confrem);

                    FillEFTFiles();

                    Lblmsg.Text = "Payment for EFT File " + Eftfileid + ".xls has been confirmed !!";
                    TxtConfRem.Text = "";
                    TxtEFTID.Text = "";
                    txtFromDate.Value = "";
                    TxtMin.Text = "";
                    ddlhour.ClearSelection();
                    ddlampm.ClearSelection();
                }
                catch (Exception ex)
                {
                    Lblmsg.Text = "There seems to be an Exception...Payment cannot be confirmed !!";
                }
                finally
                {
                    objEPaymentBAL = null;
                }
            }
            else
            {
                Lblmsg.Text = "Please select an EFT File!!";
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = ex.ToString() + " There seems to be network problem. Please try again !!";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString();
        }
    }

    protected void GridEFTData_OnRowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                string status = e.Row.Cells[14].Text.Trim().Replace("&nbsp;", "");
                CheckBox cbox = (CheckBox)e.Row.Cells[0].Controls[1];
                if (status == "UNPAID")
                {
                    cbox.Enabled = false;
                }
                else
                {
                    if (GridEFTData.DataKeys[e.Row.RowIndex].Value.ToString().Equals("Y"))
                    {
                        cbox.Checked = true;
                    }
                    else
                    {
                        string hid = e.Row.Cells[2].Text.Trim().Replace("&nbsp;", "");
                        if (hid == "6")
                        {
                            cbox.Enabled = false;
                        }
                    }
                }

                string refno = e.Row.Cells[1].Text.Trim().Replace("&nbsp;", "");

                HyperLink hLink = (HyperLink)e.Row.Cells[10].Controls[0];
                hLink.Attributes.Add("Onclick", "javascript:return LoadHistory('" + refno + "');");
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = ex.ToString() + " There seems to be network problem. Please try again !!";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString();
        }
    }

    protected void GridEFTData_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        try
        {
            CreateCheckedClaims();
            GridEFTData.PageIndex = e.NewPageIndex;
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = ex.ToString() + " There seems to be network problem. Please try again !!";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString();
        }
    }

    protected void GridEFTFile_OnRowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {

                string eftid = GridEFTFile.DataKeys[e.Row.RowIndex].Value.ToString();
                LinkButton btn = (LinkButton)e.Row.Cells[2].Controls[1];
                btn.Text = eftid;

            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = ex.ToString() + " There seems to be network problem. Please try again !!";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString();
        }
    }

    protected void PostBackBind_DataBinding(object sender, EventArgs e)
    {
        try
        {
            LinkButton lb = (LinkButton)sender;
            this.ScriptManager1.RegisterPostBackControl(lb);
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = ex.ToString() + " There seems to be network problem. Please try again !!";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString();
        }
    }

    protected void GridEFTFile_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            string fname = GridEFTFile.SelectedDataKey.Value.ToString();
            string path = EFTFileLoc + fname;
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
                Lblmsg.Text = "This file does not exist.";
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = ex.ToString() + " There seems to be network problem. Please try again !!";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString();
        }
    }

    private void SendEmailEft(bool isbankmgr)
    {
        objHelperBAL = new HelperBAL();
        try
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
            objHelperBAL.EmailAttachGenerator(to, cc, sub, msg, attachfilename);
            Lblmsg.Text = lblemailmsg;
            FillPaymentData();
        }
        finally
        {
            objHelperBAL = null;
        }
    }

    protected void CheckBox_Load(object sender, EventArgs e)
    {
        try
        {
            ((System.Web.UI.WebControls.CheckBox)sender).Attributes.Add("onclick", "validate_checkbox(this)");
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = ex.ToString() + " There seems to be network problem. Please try again !!";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString();
        }
    }

    protected void TxtPayAmt_OnLoad(object sender, EventArgs e)
    {
        try
        {
            ((System.Web.UI.WebControls.TextBox)sender).Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
            ((System.Web.UI.WebControls.TextBox)sender).Attributes.Add("OnPaste", "javascript:return false");
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = ex.ToString() + " There seems to be network problem. Please try again !!";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString();
        }
    }
    #endregion

    #region PRIVATE METHODS
    private void FillPaymentData()
    {
        objMemberClaimEPaymentBAL = new MemberClaimEPaymentBAL();
        DataTable Gdt = null;
        try
        {
            string UserZoneGroupAffEnable = Convert.ToString(Session["UserZoneGroupAff"]);
            string userid = Convert.ToString(Session["userid"]);
            string entitycode = Session["entitycode"].ToString();
            GridCreateEFT.Visible = false;
            GridEFTData.Visible = true;
            string searchquery = Convert.ToString(ViewState["searchquery"]);
            string condquery = "";
            string entitytype = Session["entitytype"].ToString();
            string Provoider = DdlProvider.SelectedValue.Trim();
            int ProvoiderIndex = DdlProvider.SelectedIndex;
            string searchstr = Textsearch.Text.Trim().ToUpper();

            if (ProvoiderIndex > 0)
            {
                condquery = " AND HOSPCODE=? ";
            }
            string datequery = "";
            if (searchquery.Length < 5)
            {
                datequery = " AND CLAIMPROTIME>sysdatetime()-" + inboxsize;
            }
            condquery += Convert.ToString(ViewState["condquery"]);

            Gdt = new DataTable();
            Gdt = objMemberClaimEPaymentBAL.FillMultiplePaymentData(entitycode, condquery, searchquery, searchstr, ProvoiderIndex, Provoider, UserZoneGroupAffEnable, userid);

            string Cachekey = "PayerMultipleEFTIbx_" + Session.SessionID;
            Cache.Insert(Cachekey, Gdt, null, DateTime.MaxValue, TimeSpan.FromMinutes(10));
            if (Gdt.Rows.Count < 1)
            {
                Lblmsg.Text = "There is no Item to Show !!";
            }
        }
        finally
        {
            if (Gdt != null) { Gdt.Dispose(); }
            objMemberClaimEPaymentBAL = null;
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

    private void FillEFTFiles()
    {
        DataTable Gdt = null;
        objEPaymentBAL = new EPaymentBAL();
        try
        {
            string UserZoneGroupAffEnable = Convert.ToString(Session["UserZoneGroupAff"]);
            string userid = Convert.ToString(Session["userid"]);
            string entitycode = Session["entitycode"].ToString();
            string searchquery = Convert.ToString(ViewState["searchquery"]);
            string condquery = Convert.ToString(ViewState["condquery"]);
              string sql="";
            string searchstr = Textsearch.Text.Trim().ToLower();
            Gdt = new DataTable();
            if (UserZoneGroupAffEnable != "Y")
            {
                 sql = "SELECT a.*,ROUND(TOTALAMT,0) TOTALAMT1,(CONVERT(varchar,CREATIONTIME,103)+ ''+RIGHT(CONVERT(varchar,CREATIONTIME,100),7)) CREATIONTIME1,(CONVERT(varchar,CONFIRMTIME,103)+ ''+RIGHT(CONVERT(varchar,CONFIRMTIME,100),7))CONFIRMTIME1 FROM PAYER_EFTFILE a WHERE PAYMENTTYPE='MULTIPLE' and PAYERCODE=?" + condquery + searchquery;
            }
            else
            {
                sql = "SELECT z.* from (SELECT a.*,ROUND(TOTALAMT,0) TOTALAMT1,(CONVERT(varchar,CREATIONTIME,103)+ ''+RIGHT(CONVERT(varchar,CREATIONTIME,100),7)) CREATIONTIME1,(CONVERT(varchar,CONFIRMTIME,103)+ ''+RIGHT(CONVERT(varchar,CONFIRMTIME,100),7))CONFIRMTIME1 FROM PAYER_EFTFILE a WHERE PAYMENTTYPE='MULTIPLE' and PAYERCODE=? " + searchquery + " )z LEFT OUTER JOIN ZONEGROUPUSERIDAFFILIATION ZU  ON z.CREATEDBY=zu.USERID LEFT OUTER JOIN ZONEGROUPZONEAFFILIATION ZG ON ZU.ZONEGROUPID=ZG.ZONEGROUPID WHERE ZU.USERID=? " + condquery;
            }
            Gdt = objEPaymentBAL.FillEFTFiles(searchquery, sql, searchstr, entitycode,UserZoneGroupAffEnable, userid);
            string Cachekey = "PayerMultipleEFTFileIbx_" + Session.SessionID;
            Cache.Insert(Cachekey, Gdt, null, DateTime.MaxValue, TimeSpan.FromMinutes(10));
            if (Gdt.Rows.Count < 1)
            {
                Lblmsg.Text = "There is no Item to Show !!";
            }
        }
        finally
        {
            if (Gdt != null) { Gdt.Dispose(); }
            objEPaymentBAL = null;
        }
    }

    private void CreateCheckedClaims()
    {
        DataTable dt = null;
        try
        {
            string Cachekey = "PayerMultipleEFTIbx_" + Session.SessionID;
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
            if (dt != null)
            { dt.Dispose(); }
        }
    }

    public void ClaimProcessFeesMaster(string entitycode)
    {
        DataTable dt = null;
        string STEnable = "N";
        string cachkey = "PaymentSTEnable_" + entitycode;
        try
        {
            dt = objClaimProcess.display(entitycode);
            if (dt.Rows.Count > 0)
            {
                DataRow dr = dt.Rows[0];
                STEnable = Convert.ToString(dr["SERVICETAXENABLE"]);
            }

            Cache.Insert(cachkey, STEnable, null, DateTime.MaxValue, TimeSpan.FromDays(1));

        }
        finally
        {
            if (dt != null) dt.Dispose();
        }
    }
    #endregion
}