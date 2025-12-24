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

public partial class Payer_FM_ClaimPayment : System.Web.UI.Page
{
    #region PRIVATE FIELSD
    HelperBAL ObjHelperBAL = new HelperBAL();
    NewEntityBAL ObjEntityBAL = new NewEntityBAL();
    EPaymentHCBAL ObjEPaymentBAL = new EPaymentHCBAL();
    PayerEFTFileBO ObjEFTFileBo = new PayerEFTFileBO();
    MemberClaimEPaymentHCBAL objMemberClaimEPaymentBAL = new MemberClaimEPaymentHCBAL();
    EPaymentTDSBAL ObjEPaymentTDSBAL = new EPaymentTDSBAL();
    PayerBankAccountBAL ObjPayerBankAccountBAL = new PayerBankAccountBAL();
    ClaimProcessFeesBAL objClaimProcess = new ClaimProcessFeesBAL();

    string EFTFileLoc = ConfigurationManager.AppSettings["pgHCfilelocation"] + @"\";
    int inboxsize = 100;
    int EftEntryCnt = 200;
    #endregion

    #region EVENT METHODS
    protected void Page_Load(object sender, EventArgs e)
    {
        DataTable dt = null;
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
                ObjectDataSource1.TypeName = "PayerEFTIbxHC";
                GridEFTData.DataSourceID = "ObjectDataSource1";

                ObjectDataSource2.SelectMethod = "Select";
                ObjectDataSource2.TypeName = "PayerEFTFileIbxHC";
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
                        ViewState["condquery"] = " AND STATUS='UNPAID' order by APPROVE_TIME asc";
                        DdlProvider.Items.Insert(0, "Select Provider");
                        DdlProvider.Items[0].Value = "0";
                        dt = new DataTable();

                        dt = ObjEPaymentTDSBAL.SelectTaxTDSDetails();
                        if (dt.Rows.Count > 0)
                        {
                            if (dt.Rows.Count > 1)
                            {
                                if ( CheckSTTDSCalc())
                                {
                                    FillPaymentData();
                                }
                            }
                            else
                            {
                                if (dt.Rows[0].ItemArray.GetValue(0).ToString() == "CURRENT")
                                {
                                    LblTDS.Text = "TDS master for Previous Financial Year is not Created !!";
                                }
                                else
                                {
                                    LblTDS.Text = "TDS master for Current Financial Year is not Created !!";
                                }
                                ModalPopupExtender4.Show();
                            }
                        }
                        else
                        {
                            LblTDS.Text = "TDS master for Current and Previous Financial Year is not Created !!";
                            ModalPopupExtender4.Show();
                        }
                    }
                }
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be network problem. Please try again !!"+ ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString();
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
        Excel.Application oXL;
        Excel._Workbook oWB;
        Excel._Worksheet oSheet;
        Excel.Range oRng;
        DataTable EftdDt = null;
        DataTable dt = null;
        DataTable Gdt = null;
        DataTable Dt = null;
        string UserId = Convert.ToString(Session["userid"]);
        string UserZoneGroupAffEnable = Convert.ToString(Session["UserZoneGroupAff"]);
        try
        {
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

                string refnos = "";
                CreateCheckedClaims();
                string Cachekey = "PayerEFTIbxHC_" + Session.SessionID;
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
                EftdDt = objMemberClaimEPaymentBAL.FillMemberBankAccountInfo(entitycode, refnos);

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

                int noOfEftfiles = 1;
                if (EftEntryCnt > 0)
                {
                    noOfEftfiles = Convert.ToInt32(Math.Ceiling(Convert.ToDouble(actualCreatecnt) / EftEntryCnt));
                }

                string[] Sheet3Header = new string[] { "SL_NO", "IFSC_CODE", "ACCOUNT_TYPE", "ACCOUNT_NO", "BENEFICIERY_NAME", "ADDRESS1", "ADDRESS2", "CITY", "ZIP_PIN", "NEFT_AMOUNT", "TRANSACTION_DETAILS", "RECORD_STATUS" };
                if (actualCreatecnt < 1)
                {
                    Lblmsg.Text = "EFT File Cannot be created as Bank Account for Selected Providers are not Created...Please add Account Details and Create the EFT File !! ";
                }
                else
                {

                    string strFile = "";
                    string message = "";
                    int TotalCreateCount = 0;
                    string StrSequNo = "";
                    string[] attactFilesArr = new string[noOfEftfiles];

                    for (int j = 0; j < noOfEftfiles; j++)
                    {
                        if (j > 0)
                        {
                            StrSequNo = ObjEPaymentBAL.GetSequenceNo();
                            eftrefid = entitycode + StrSequNo + "EFT";
                        }

                        oXL = new Excel.Application();
                        //Create Sheet 3
                        oWB = (Excel._Workbook)(oXL.Workbooks.Add(Excel.XlWBATemplate.xlWBATWorksheet));
                        oSheet = (Excel._Worksheet)oWB.ActiveSheet;
                        oSheet.Name = "TRANSACTIONS";
                        for (int i = 0; i < Sheet3Header.Length; i++)
                        {
                            oSheet.Cells[1, i + 1] = Sheet3Header[i];
                        }
                        //details 
                        string[] Arrayrefnos = new string[actualCreatecnt];
                        int createcount = 0;
                        double result = 0;
                        string appamt = "";
                        double totalamt = 0;


                        oSheet.get_Range("B2", "B1000").NumberFormat = "@";
                        oSheet.get_Range("D2", "D1000").NumberFormat = "@";

                        int rowcount = 2;

                        DataRow grow;
                        for (int rowid = TotalCreateCount; rowid < totalcount; rowid++)
                        {
                            if ((createcount < EftEntryCnt) || (EftEntryCnt == 0))
                            {
                                grow = EftdDt.Rows[rowid];
                                if (grow["ACCNO"].ToString().Length > 3)
                                {
                                    Arrayrefnos[createcount] = grow["REFNO"].ToString();
                                    createcount++;
                                    for (int i = 0; i < Sheet3Header.Length; i++)
                                    {
                                        oSheet.Cells[rowcount, i + 1] = grow[i].ToString();
                                    }

                                    rowcount++;
                                    result = 0;
                                    appamt = grow["NETPAYBLE"].ToString();
                                    if (Double.TryParse(appamt, out result))
                                    {
                                        totalamt += result;
                                    }
                                }
                            }
                            else
                            {
                                break;
                            }

                            TotalCreateCount++;

                        }
                        TotalPaidAmt += totalamt;

                        oSheet.get_Range("A1", "Z1").Font.Bold = true;
                        oSheet.get_Range("A1", "Z1").Font.Size = 9;
                        oRng = oSheet.get_Range("A2", "Z2");
                        oRng.EntireColumn.AutoFit();

                        totalamt = Math.Round(totalamt);
                        //Create Sheet 2
                        oWB.Sheets.Add(Type.Missing, Type.Missing, 1, Type.Missing);
                        oSheet = (Excel._Worksheet)oWB.ActiveSheet;
                        oSheet.Name = "SENDER_DETAILS";

                        oSheet.Cells[1, 1] = "REFERENCE_NO";
                        oSheet.Cells[1, 2] = "DAY";
                        oSheet.Cells[1, 3] = "MONTH";
                        oSheet.Cells[1, 4] = "YEAR";
                        oSheet.Cells[1, 5] = "ACCOUNT_NO";
                        oSheet.Cells[1, 6] = "TOTAL_COUNT";
                        oSheet.Cells[1, 7] = "TOTAL_AMOUNT";
                        oSheet.Cells[1, 8] = "FILE_STATUS";

                        oSheet.get_Range("E2", "E1000").NumberFormat = "@";
                        oSheet.get_Range("G2", "G1000").NumberFormat = "@";


                        oSheet.Cells[2, 1] = eftrefid;
                        oSheet.Cells[2, 2] = DateTime.Now.Day.ToString();
                        oSheet.Cells[2, 3] = DateTime.Now.ToString("MMM").ToUpper();
                        oSheet.Cells[2, 4] = DateTime.Now.Year.ToString();
                        oSheet.Cells[2, 5] = payeraccno;
                        oSheet.Cells[2, 6] = createcount.ToString();
                        oSheet.Cells[2, 7] = totalamt.ToString();
                        oSheet.Cells[2, 8] = "VALID";
                        oSheet.get_Range("A1", "Z1").Font.Bold = true;
                        oSheet.get_Range("A1", "Z1").Font.Size = 9;
                        oSheet.get_Range("A2", "Z2").Font.Size = 9;
                        oRng = oSheet.get_Range("A1", "Z1");
                        oRng.EntireColumn.AutoFit();

                        //Create Sheet 1
                        oWB.Sheets.Add(Type.Missing, Type.Missing, 1, Type.Missing);
                        oSheet = (Excel._Worksheet)oWB.ActiveSheet;
                        oSheet.Name = "TERMS_AND_CONDTIONS";

                        Excel.Shape shape = oSheet.Shapes.AddTextbox(Microsoft.Office.Core.MsoTextOrientation.msoTextOrientationHorizontal, 20, 20, 600, 400);

                        //shape.ZOrder(Microsoft.Office.Core.MsoZOrderCmd.msoSendToBack);
                        //string imagefile = Server.MapPath("~/images_hcon/lakshmivilas.gif");
                        //if (File.Exists(imagefile))
                        //{
                        //    oSheet.Shapes.AddPicture(imagefile, Microsoft.Office.Core.MsoTriState.msoFalse, Microsoft.Office.Core.MsoTriState.msoCTrue, 180, 30, 230, 25).ZOrder(Microsoft.Office.Core.MsoZOrderCmd.msoBringInFrontOfText);
                        //}

                        string term_cond = "\n\n\n\nNEFT BULK TRANSACTION DATA ENTRY SHEET.";
                        int strlength = term_cond.Length;
                        shape.TextFrame.Characters(0, strlength - 1).Insert(term_cond);
                        term_cond = "\n\n Version 1.1.0.0 dated " + DateTime.Now.ToString("dd-MMM-yyyy").ToUpper() + "\n\n Copyright (c) 2009 " + payerbank;
                        strlength += term_cond.Length;
                        shape.TextFrame.Characters(strlength - term_cond.Length, strlength - 1).Insert(term_cond);
                        term_cond = "\n\n\n TERMS & CONDITIONS";
                        strlength += term_cond.Length;
                        // shape.TextFrame.Characters(strlength - term_cond.Length, strlength).Insert(term_cond);                    
                        term_cond = "\n\nUnauthorized usage of this file is illegal.Distributing without obtaining prior permission from " + payerbank + " is illegal.Any modification or reproduction of this file is illegal. Using this file for purposes other than actually intended is illegal.";
                        strlength += term_cond.Length;
                        // shape.TextFrame.Characters(strlength - term_cond.Length, strlength).Insert(term_cond);
                        term_cond = "\n\n\nCAUTION\n\n\nThis file should be used for internal purpose and testing only.\nDo not distribute to customers or others.";
                        strlength += term_cond.Length;
                        // shape.TextFrame.Characters(strlength - term_cond.Length, strlength).Insert(term_cond);                    
                        strFile = eftrefid + ".xls";
                        oWB.SaveAs(EFTFileLoc + strFile, Excel.XlFileFormat.xlWorkbookNormal, null, null, false, false, Excel.XlSaveAsAccessMode.xlExclusive, false, false, null, null, null);
                        //  oWB.SaveCopyAs(EFTFileLoc + strFile);

                        System.Runtime.InteropServices.Marshal.ReleaseComObject(oRng);
                        System.Runtime.InteropServices.Marshal.ReleaseComObject(oSheet);
                        oSheet = null;
                        oWB.Close(null, null, null);
                        System.Runtime.InteropServices.Marshal.ReleaseComObject(oWB);
                        oWB = null;
                        oXL.Workbooks.Close();
                        oXL.Application.Quit();
                        System.Runtime.InteropServices.Marshal.ReleaseComObject(oXL);
                        oXL = null;


                        Dt = new DataTable();
                        Dt.Columns.Add(new DataColumn("EFTFILEID", typeof(string)));
                        DataRow Dr = null;

                        for (int i = 0; i < Arrayrefnos.Length; i++)
                        {
                            Dr = Dt.NewRow();
                            Dr[0] = Arrayrefnos[i];
                            Dt.Rows.Add(Dr);
                        }

                        Dt.AcceptChanges();

                        ObjEFTFileBo.EFTRefId = eftrefid;
                        ObjEFTFileBo.EFTFile = strFile;
                        ObjEFTFileBo.PayerCode = entitycode;
                        ObjEFTFileBo.TotalAmt = totalamt;
                        ObjEFTFileBo.TotalCount = createcount;
                        ObjEFTFileBo.CreatedBy = UserId;

                        ObjEPaymentBAL.CreateEftPayment(ObjEFTFileBo, Dt);
                        attactFilesArr[j] = EFTFileLoc + strFile;

                    } // eft file loop

                    message = Convert.ToString(noOfEftfiles) + " EFT file(s) has been created.<br>Total No. of Bills: " + actualCreatecnt.ToString() + " And Total Amount: " + TotalPaidAmt.ToString();
                    if (isDiscard)
                    {
                        message += "<br>" + Convert.ToString(totalcount - actualCreatecnt) + " Claims has been Discarded as bank account for the same is not Created.";
                    }
                    Lblmsg.Text = message;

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
                        ModalPopupExtender3.Show();

                    }
                }
            }
            else
            {
                Lblmsg.Text = "Please Add the Payer Bank Account Details and Create the EFT File...";
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be network problem. Please try again !!"+ ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString();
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
                ViewState["condquery"] = " AND STATUS='PAID' order by CONFIRMTIME,APPROVE_TIME desc";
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
                ViewState["condquery"] = " AND (STATUS='UNPAID' OR STATUS='CANCELLED') order by CREATIONTIME asc";
                FillEFTFiles();
            }
            else
            {
                ViewState["condquery"] = " AND (STATUS='UNPAID' OR STATUS='CANCELLED') order by APPROVE_TIME asc";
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
                    ViewState["searchquery"] = " AND (UPPER(EFTFILEID) LIKE '%'+?+'%' OR UPPER(EFTFILE) LIKE '%'+ ? +'%' OR UPPER(CONFIRMBY) LIKE '%'+ ? +'%' OR UPPER(CREATEDBY) LIKE '%'+?+'%' OR CONVERT(DATETIME,CREATIONTIME,103) LIKE '%'+?+'%'  OR CONVERT(DATETIME,CONFIRMTIME,103) LIKE '%'+?+'%' ) order by CREATIONTIME desc ";
                    FillEFTFiles();
                }
                else
                {
                    if ((searchstr.Length == 10) && searchstr.Contains("/"))
                    {
                        ViewState["searchquery"] = " AND (APPROVE_TIME1 LIKE '%'+?+'%' OR CONFIRMTIME1 LIKE '%'+?+'%' OR CREATIONTIME1 LIKE '%'+?+'%') order by APPROVE_TIME desc";
                    }
                    else
                    {
                        ViewState["searchquery"] = " AND (UPPER(REFNO) LIKE '%'+?+'%' OR UPPER(ENTITYNAME) LIKE '%'+?+'%' OR UPPER(CURRENT_STATUS) LIKE '%'+?+'%' OR UPPER(EFTFILEID) LIKE '%'+?+'%' OR UPPER(CREATEDBY) LIKE '%'+?+'%' OR UPPER(CONFIRMBY) LIKE '%'+?+'%') order by APPROVE_TIME desc";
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
                Lblmsg.Text = "Payment for EFT File " + Eftfileid + ".xls has been confirmed !!";
                TxtConfRem.Text = "";
                TxtEFTID.Text = "";
                txtFromDate.Value = "";
                TxtMin.Text = "";
                ddlhour.ClearSelection();
                ddlampm.ClearSelection();

            }
            else
            {
                Lblmsg.Text = "Please select an EFT File!!";
            }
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

    protected void GridEFTData_OnRowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                HyperLink hlink = (HyperLink)e.Row.Cells[13].Controls[0];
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
                    // HyperLink btn = (HyperLink)e.Row.Cells[10].Controls[0];              
                    // btn.NavigateUrl = "";
                    hlink.NavigateUrl = "";
                }
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be network problem. Please try again !!+ ex.ToString()";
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
            string entitytype = Session["entitytype"].ToString();
            if (entitytype != "H")
            {
                CreateCheckedClaims();
            }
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

    protected void BtnTDSOK_Click(object sender, EventArgs e)
    {
        try
        {
            Response.Redirect("../LabSync/TaxServiceTDS_Insurance.aspx");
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

    protected void BtnTDSCalc_Click(object sender, EventArgs e)
    {
        try
       {
        //    string entitycode = Session["entitycode"].ToString();
        //    ObjEPaymentBAL.ClaimTDSCalculation(entitycode);

        //    FillPaymentData();
        //    Lblmsg.Text = "Tax Re-Calculation has been Completed !!";
        
            string entitycode = Session["entitycode"].ToString();
            string cachkey1 = "PaymentClaimFeesTypeHC_" + entitycode;
            string cachkey2 = "PaymentClaimFeeValueHC_" + entitycode;
            string cachkey3 = "PaymentSTEnableHC_" + entitycode;
            
            if (Cache[cachkey1] == null || Cache[cachkey2] == null || Cache[cachkey3] == null)
            {
                ClaimProcessFeesMaster(entitycode);
            }
            string feetype = (string)Cache[cachkey1];
            string feevalue = (string)Cache[cachkey2];
            double feevalue1 = Convert.ToDouble(feevalue);
            string STEnable = (string)Cache[cachkey3];
            ObjEPaymentBAL.ClaimTDSCalculation(entitycode,feetype,feevalue,feevalue1,STEnable);
            FillPaymentData();
            Lblmsg.Text = "Tax Re-Calculation has been Completed !!";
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

            sub = "Health Camp Bill Settlement Information for " + entityname + " on " + DateTime.Now.ToString("dd-MMM-yyyy");
            msg = "\n\nDear Bank Manager,\n\nPlease find the attached EFT Excel file for Health Camp Bill Settlement Information for " + entityname + " on " + DateTime.Now.ToString("dd-MMM-yyyy") + "\n\n\n\nThanking You,\nFinance Manager\n" + entityname + "";

            lblemailmsg = "EFT Excel file has been send to the bank manager.";
        }
        else
        {
            to = Convert.ToString(ViewState["FmEmail"]);
            sub = "Health Camp Bill Settlement Information for " + entityname + " on " + DateTime.Now.ToString("dd-MMM-yyyy");
            msg = "\n\nDear Finance Manager,\n\nPlease find the attached EFT Excel file for Health Camp Bill Settlement Information for " + entityname + " on " + DateTime.Now.ToString("dd-MMM-yyyy");
            lblemailmsg = "EFT Excel file has been send to Finance manager.";
        }
        cc = cc.Trim(',');
        ObjHelperBAL.EmailAttachGenerator(to, cc, sub, msg, attachfilename);
        Lblmsg.Text = lblemailmsg;
    }

    private void FillEFTFiles()
    {
        string searchquery = Convert.ToString(ViewState["searchquery"]);
        string condquery = Convert.ToString(ViewState["condquery"]);
        string searchstr = Textsearch.Text.Trim().ToUpper();
        string entitycode = Session["entitycode"].ToString();
        DataTable Gdt = null;
        string query_main = "";

        try
        {
            query_main = "SELECT a.*,ROUND(TOTALAMT,0) TOTALAMT1,(CONVERT(varchar,CREATIONTIME,103)+' '+RIGHT(CONVERT(varchar,CREATIONTIME,100),7)) CREATIONTIME1,(CONVERT(varchar,CONFIRMTIME,103)+' '+RIGHT(CONVERT(varchar,CONFIRMTIME,100),7)) CONFIRMTIME1 FROM HC_PAYER_EFTFILE a WHERE PAYMENTTYPE='EFT' AND PAYERCODE=? " + searchquery + condquery;
            Gdt = new DataTable();
            Gdt = ObjEPaymentBAL.FillEFTFiles(searchquery, query_main, searchstr, entitycode);
            
            string Cachekey = "PayerEFTFileIbxHC_" + Session.SessionID;
            Cache.Insert(Cachekey, Gdt, null, DateTime.MaxValue, TimeSpan.FromMinutes(5));
            if (Gdt.Rows.Count < 1)
            {
                Lblmsg.Text = "There is no Item to Show !!";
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
            string Cachekey = "PayerEFTIbxHC_" + Session.SessionID;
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
        string entitycode = Session["entitycode"].ToString();
        string cachkey1 = "PaymentClaimFeesTypeHC_" + entitycode;
        string cachkey2 = "PaymentClaimFeeValueHC_" + entitycode;
        string cachkey3 = "PaymentSTEnableHC_" + entitycode;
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
        flag = ObjEPaymentBAL.CheckSTTDSCalc(entitycode, feetype, feevalue, feevalue1, STEnable);
        return flag;
    }

    public void ClaimProcessFeesMaster(string entitycode)
    {
        DataTable dt = null;
        string feetype = "N";
        string feevalue = "0";
        string STEnable = "N";
        string cachkey1 = "PaymentClaimFeesTypeHC_" + entitycode;
        string cachkey2 = "PaymentClaimFeeValueHC_" + entitycode;
        string cachkey3 = "PaymentSTEnableHC_" + entitycode;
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
            bool isShowBtnEFT = false;
            isShowBtnEFT = (bool)ViewState["isShowBtnEFT"];
            string searchquery = Convert.ToString(ViewState["searchquery"]);
            string entitytype = Session["entitytype"].ToString();
            string entitycode = Session["entitycode"].ToString();
            string Provider = DdlProvider.SelectedValue.Trim();
            string searchstr = Textsearch.Text.Trim().ToUpper();
            string condquery1 = Convert.ToString(ViewState["condquery"]);
            
            string cachkey = "PaymentClaimFeesTypeHC_" + entitycode;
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
            dt = objMemberClaimEPaymentBAL.CashLessFillPaymentData(searchquery, condquery1, entitycode, entitytype, Provider, searchstr, isShowBtnEFT);
            string Cachekey = "PayerEFTIbxHC_" + Session.SessionID;
            Cache.Insert(Cachekey, dt, null, DateTime.MaxValue, TimeSpan.FromMinutes(5));

            if (dt.Rows.Count < 1)
            {
                Lblmsg.Text = "There is no Item to Show !!";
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
    #endregion
}

