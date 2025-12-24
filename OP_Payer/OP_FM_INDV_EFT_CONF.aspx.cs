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
using System.Globalization;
using System.Threading;

public partial class OP_Payer_OP_FM_INDV_EFT_CONF : System.Web.UI.Page
{
    #region PRIVATE FIELSD
    HelperBAL objHelperBAL = null;
    OPEPaymentBAL objOPEPaymentBAL = null;
    HelperDateUI objHelperDateUI = null;
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    UserBAL objUserBAL = new UserBAL();
    #endregion

    #region EVENT METHODS
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            string EFTFILEID = "";
            objHelperBAL = new HelperBAL();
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
                ObjectDataSource1.TypeName = "OPPayerIndividualEFTFileData";
                GridEFTData.DataSourceID = "ObjectDataSource1";

                LblEFTID_ProcessInfo.Text = "";
                if (!IsPostBack)
                {
                    string userrole = Convert.ToString(Session["userRole"]);
                    TxtMin.Attributes.Add("OnChange", "javascript:return ValidateMinute();");
                    if (Request.QueryString["EFTFILEID"] != null)
                    {
                        EFTFILEID = QueryStringModule.DecryptParam("EFTFILEID", Request.QueryString["EFTFILEID"].ToString());
                        string pagetype = Request.QueryString["PAGETYPE1"] != null ? QueryStringModule.DecryptParam("PAGETYPE1", Request.QueryString["PAGETYPE1"].ToString()) : string.Empty;
                        if ((EFTFILEID.Length > 3) && (EFTFILEID.Length <= 30))
                        {
                            if (objHelperBAL.CheckBlackList(EFTFILEID))
                            {
                                Lblmsg.Text = "Invalid EFTFILE Id";
                            }
                            else
                            {
                                FillEFTFILEIDDetails();
                            }
                        }
                        else
                        {
                            Lblmsg.Text = "Invalid EFTFILE Id";
                        }
                    }
                    if (userrole.Equals("Viewer"))
                    {
                        BtnConfirmPay.Visible = false;
                        BtnCancel.Visible = false;
                        GridEFTData.Columns[0].Visible = false;
                    }
                }
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be network problem. Please try again " + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString();
        }
    }

    private bool validateConfirmPayment()
    {
        objHelperBAL = new HelperBAL();
        string specialCharError = objHelperBAL.SpecialCharacterErrorMsg();

        string EFTRefId = TxtEFTID.Text.Trim();
        string confrem = TxtConfRem.Text.Trim();

        if (EFTRefId.Length < 3)
        {
            Lblmsg.Text = "Enter Bank EFT Ref Id";
            return false;
        }

        if (EFTRefId.Length > 0)
        {
            if (!objHelperBAL.checkSpecialChar(EFTRefId))
            {
                Lblmsg.Text = specialCharError + " in Bank EFT Ref Id.";
                return false;
            }
        }


        if (txtFromDate.Value.Trim().Length < 3)
        {
            Lblmsg.Text = "Enter Online EFT Date Time";
            return false;
        }
        if (txtFromDate.Value.Trim().Length > 0)
        {
            DateTime Sdate;
            string dformat = "dd/MM/yyyy h:m tt";

            TxtMin.Text = TxtMin.Text.Trim().Length == 0 ? "0" : TxtMin.Text.Trim();
            TxtMin.Text = Convert.ToInt32(TxtMin.Text) < 0 ? "0" : TxtMin.Text;
            TxtMin.Text = Convert.ToInt32(TxtMin.Text) > 59 ? "59" : TxtMin.Text;
            string ddDate = txtFromDate.Value.Trim() + " " + ddlhour.SelectedValue + ":" + TxtMin.Text.Trim() + " " + ddlampm.SelectedItem.Text;
            if (DateTime.TryParseExact(ddDate, dformat, CultureInfo.InvariantCulture, DateTimeStyles.None, out Sdate))
            {
            }
            else
            {
                Lblmsg.Text = "Online EFT Date Time format is wrong.";
                return false;
            }
        }

        if (confrem.Length < 3)
        {
            Lblmsg.Text = "Enter Confirmation Remarks";
            return false;
        }

        if (confrem.Length > 0)
        {
            if (!objHelperBAL.checkSpecialChar(confrem))
            {
                Lblmsg.Text = specialCharError + " in Confirmation Remarks.";
                return false;
            }
        }

        return true;
    }
    protected void BtnConfYes_Click(object sender, EventArgs e)
    {
        try
        {
            if (validateConfirmPayment())
            {
                string RefFileid = IfEFTFileRefnoChecked();
                string entitycode = Session["entitycode"].ToString();
                string UserId = Convert.ToString(Session["userid"]);
                string EFTFileid = QueryStringModule.DecryptParam("EFTFILEID", Request.QueryString["EFTFILEID"].ToString());
                string trandate = "";
                objOPEPaymentBAL = new OPEPaymentBAL();
                if (RefFileid.Length > 3)
                {
                    string EFTRefId = TxtEFTID.Text.Trim();
                    string confrem = TxtConfRem.Text.Trim();
                    // trandate = txtFromDate.Value.Trim();
                    if (confrem.Length > 1000)
                    {
                        confrem = confrem.Substring(0, 1000);
                    }
                    objHelperDateUI = new HelperDateUI();
                    trandate = Convert.ToString(objHelperDateUI.IndiaToUS(txtFromDate.Value.Trim()));

                    objOPEPaymentBAL.IndConfirmClaimPayment(RefFileid, EFTFileid, UserId, trandate, EFTRefId, confrem, entitycode);

                    FillEFTFILEIDDetails();
                    Lblmsg.Text = "Payment for Claim RefNo :" + RefFileid + " has been confirmed";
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
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be network problem. Please try again";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString();
        }
    }

    private bool validateCancelPayment()
    {
        objHelperBAL = new HelperBAL();
        string specialCharError = objHelperBAL.SpecialCharacterErrorMsg();

        string cancelfrem = TxtCancelremarks.Text.Trim();

        if (cancelfrem.Length < 3)
        {
            Lblmsg.Text = "Enter Cancellation Remarks";
            return false;
        }

        if (cancelfrem.Length > 0)
        {
            if (!objHelperBAL.checkSpecialChar(cancelfrem))
            {
                Lblmsg.Text = specialCharError + " in Cancellation Remarks.";
                return false;
            }
        }

        return true;
    }
    protected void BtnCancelYes_Click(object sender, EventArgs e)
    {
        try
        {
            if (validateCancelPayment())
            {
                objOPEPaymentBAL = new OPEPaymentBAL();
                string RefFileid = IfEFTFileRefnoChecked();
                string entitycode = Session["entitycode"].ToString();
                string UserId = Convert.ToString(Session["userid"]);
                if (RefFileid.Length > 3)
                {
                    string confrem = TxtCancelremarks.Text.Trim();
                    if (confrem.Length > 1000)
                    {
                        confrem = confrem.Substring(0, 1000);
                    }

                    objOPEPaymentBAL.IndCancelClaimPayment(RefFileid, UserId, confrem);
                    string pagetype = Convert.ToString(Request.QueryString["PAGETYPE1"]);
                    if (pagetype == null)
                    {
                        objOPEPaymentBAL.TdsExemptionCalculation(RefFileid, entitycode, "CANCELLED");
                    }
                    else
                    {
                        //objOPEPaymentBAL.ResettleTdsExemptionCalculation(RefFileid, entitycode, "CANCELLED");
                    }
                    FillEFTFILEIDDetails();
                    Lblmsg.Text = "Payment for Claim RefNo :" + RefFileid + " has been Cancelled";
                    TxtCancelremarks.Text = "";
                }
                else
                {
                    Lblmsg.Text = "Please select an EFT File.";
                }
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = ex.ToString() + " There seems to be network problem. Please try again";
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
            Lblmsg.Text = ex.ToString() + " There seems to be network problem. Please try again";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString();
        }
    }
    #endregion

    #region PRIVATE METHODS
    private void FillEFTFILEIDDetails()
    {
        DataTable Gdt = null;
        objOPEPaymentBAL = new OPEPaymentBAL();
        string msg = "";
        try
        {
            string EFTFILEID = QueryStringModule.DecryptParam("EFTFILEID", Request.QueryString["EFTFILEID"].ToString());
            string pagetype = Request.QueryString["PAGETYPE1"] != null ? QueryStringModule.DecryptParam("PAGETYPE1", Request.QueryString["PAGETYPE1"].ToString()) : string.Empty; 
            Gdt = new DataTable();
            Gdt = objOPEPaymentBAL.IndividualEFTFileDataHistory(EFTFILEID, pagetype);
            string Cachekey = "OPPayerIndividualEFTFileData_" + Session.SessionID;
            Cache.Insert(Cachekey, Gdt, null, DateTime.MaxValue, TimeSpan.FromMinutes(5));
            if (Gdt.Rows.Count < 1)
            {
                Lblmsg.Text = "There is no Item to Show";
            }
            else
            {
                DataRow grow = Gdt.Rows[0];
                msg = EFTFILEID + ";" + "  EFT File Creation Time: " + grow["CREATIONTIME"].ToString();
                msg += ";  Over All Payment Status: " + grow["STATUS"].ToString();
                LblEFTID_ProcessInfo.Text = msg;
            }
        }
        finally
        {
            if (Gdt != null)
            {
                Gdt.Dispose();
            }
            objOPEPaymentBAL = null;
        }

    }

    private string IfEFTFileRefnoChecked()
    {
        string RefFileid = "";
        bool isChecked = false;
        GridViewRow row = null;
        for (int i = 0; i < GridEFTData.Rows.Count; i++)
        {
            row = GridEFTData.Rows[i];
            isChecked = ((System.Web.UI.WebControls.CheckBox)row.FindControl("chkSelect")).Checked;
            if (isChecked)
            {
                // Control c = row.Cells[1].Controls[0];
                // HyperLink hl = new HyperLink();
                // hl = (HyperLink)c;
                RefFileid = row.Cells[1].Text;
                break;
            }
        }
        return RefFileid;
    }
    #endregion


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
        OPPayerEFTBankCode objPayerEFTBankCode = new OPPayerEFTBankCode();
        OPEPaymentBAL ObjOPEPaymentBAL = new OPEPaymentBAL();
        PayerBankAccountBAL ObjPayerBankAccountBAL = new PayerBankAccountBAL();
        OPMemberClaimEPaymentBAL objMemberClaimEPaymentBAL = new OPMemberClaimEPaymentBAL();
        int EftEntryCnt = 200;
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
                //CreateCheckedClaims();
                string Cachekey = "OPPayerIndividualEFTFileData_" + Session.SessionID;
                dt = (DataTable)Cache[Cachekey];
                foreach (DataRow drow in dt.Rows)
                {
                    refnos += "'" + drow["REFNO"].ToString() + "',";
                }
                refnos = refnos.TrimEnd(',');
                EftdDt = new DataTable();
                string EFTFILEID = QueryStringModule.DecryptParam("EFTFILEID", Request.QueryString["EFTFILEID"].ToString());
                EftdDt = objMemberClaimEPaymentBAL.FillMemberBankAccountInfo(entitycode, refnos, EFTFILEID);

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
                    attactFilesArr = objPayerEFTBankCode.EFTCreation("OP", "recreate", EFTFILEID, EftdDt, entitycode, EftEntryCnt, payeraccno, payerbank, payer_bankcode, Payer_IFSCCODE, "CP", UserId, TpaEmail, strh2hmapping, out massage);
                    if (attactFilesArr != null)
                    {
                        noOfEftfiles = attactFilesArr.Length;
                        message1 = Convert.ToString(noOfEftfiles) + massage;
                        DowloadEftFile();
                    }
                    else
                    {
                        message1 = massage;
                    }

                    refnos = refnos.Replace("'", "");
                    //if (refnos.Contains(",") || refnos.Length > 3)
                    //{
                    //    String[] arrRefno = refnos.Split(',');
                    //    //if (arrRefno.Length > 0)
                    //    //{
                    //    for (int i = 0; i < arrRefno.Length; i++)
                    //    {
                    //        ObjOPEPaymentBAL.TdsExemptionCalculation(arrRefno[i].ToString(), entitycode, ""); //  Third parameter indicates Payment Status is PAID
                    //    }
                    //    //}
                    //    //else
                    //    //{
                    //    //    ObjEPaymentBAL.TdsExemptionCalculation(refnos, entitycode, ""); //  Third parameter indicates Payment Status is PAID
                    //    //}
                    //}
                }

                if (isDiscard)
                {
                    message1 += "<br>" + Convert.ToString(totalcount - actualCreatecnt) + " Claims has been Discarded as bank account for the same is not Created.";
                }
                Lblmsg.Text = message1;
                //FillPaymentData();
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
                    //if (attactFilesArr != null)
                    //{
                    //    ModalPopupExtender3.Show();
                    //}
                }

                //DowloadEftFile();   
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
                Lblmsg.Text = "There seems to be network problem. Please try again";
            }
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

    private void DowloadEftFile()
    {
        DownloadBAL fBAL = new DownloadBAL();
        try
        {
            if (Request.QueryString["EFTFILEID"] != null)
            {
                string EFTFILEID = QueryStringModule.DecryptParam("EFTFILEID", Request.QueryString["EFTFILEID"].ToString());
                string fname = "RE_" + EFTFILEID + ".csv";
                byte[] returnFile = fBAL.downloadFiles("PG", fname);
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
            }
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString() + " There seems to be an Exception. Please inform the IT Team.";
        }
    }
}
