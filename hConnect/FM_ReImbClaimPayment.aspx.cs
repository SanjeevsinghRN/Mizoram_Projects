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
using System.Data.OleDb;
using System.Drawing;
using System.IO;
public partial class Payer_FM_ClaimPayment : System.Web.UI.Page
{
    ReImbursementClaimsBAL objReImbursementClaimsBAL = null;
    readonly string EFTFileLoc = ConfigurationManager.AppSettings["pgfilelocation"] + @"\";
    readonly NewEntityBAL objNewEntityBAL = new NewEntityBAL();
    readonly int inboxsize = 600;
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {

            if (Session["userid"] == null)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "popup_window=window.open('../hConnect/LoginPPN.aspx','_top','menubar=1,scrollbars=1,resizable=1');", true);
            }
            else
            {
                ObjectDataSource1.SelectMethod = "Select";
                ObjectDataSource1.TypeName = "PayerREMEFTIbx";
                GridEFTData.DataSourceID = "ObjectDataSource1";

                ObjectDataSource2.SelectMethod = "Select";
                ObjectDataSource2.TypeName = "PayerEFTREMBFileIbx";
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
                        objNewEntityBAL.getAffEntities(entitycode, entitytype);
                    }

                    DataTable hospDT = (DataTable)Cache[cachekey];
                    DdlProvider.DataSource = hospDT;
                    DdlProvider.DataTextField = Convert.ToString(hospDT.Columns[1]);
                    DdlProvider.DataValueField = Convert.ToString(hospDT.Columns[0]);
                    DdlProvider.DataBind();

                    if (entitytype == "H")
                    {
                        BtnEFT.Visible = false;
                        BtnShowEFTFile.Visible = false;
                        GridEFTData.Columns[0].Visible = false;
                        ViewState["condquery"] = " AND STATUS='PAID' ";
                        DdlProvider.Items.Insert(0, "Select Payer");
                        DdlProvider.Items[0].Value = "0";
                        GridEFTData.Columns[3].HeaderText = "Payer";
                    }
                    else
                    {
                        ViewState["condquery"] = " AND STATUS='UNPAID' order by CLAIMPROTIME asc";
                        DdlProvider.Items.Insert(0, "Select Provider");
                        DdlProvider.Items[0].Value = "0";
                    }
                    ViewState["searchquery"] = "";
                    FillPaymentData();
                }
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be Network Exception. Please inform the IT Team!!" + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. !!" + ex.Message;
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
            Lblmsg.Text = "There seems to be Network Exception. Please inform the IT Team!!" + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. !!" + ex.Message;
        }
    }

    protected void BtnEFT_Click(object sender, EventArgs e)
    {
        objReImbursementClaimsBAL = new ReImbursementClaimsBAL();
        Excel.Application oXL;
        Excel._Workbook oWB;
        Excel._Worksheet oSheet;
        Excel.Range oRng;
        string entitycode = Convert.ToString(Session["entitycode"]);
        string userid= Convert.ToString(Session["userid"]);
        DataTable EftFileDt = new DataTable();
        DataTable Gdt = new DataTable();
        try
        {
            Gdt = objReImbursementClaimsBAL.GetBankDetails(entitycode);
           
            EftFileDt=  objReImbursementClaimsBAL.FillEFTData();
            string eftrefid = "";
            string payeraccno = "";
            string bankmgrEmail = "";
            string FmEmail = "";
            string payerbank = "";
            if (Gdt.Rows.Count > 0)
            {
                eftrefid = entitycode + Gdt.Rows[0].ItemArray.GetValue(0).ToString() + "EFT";
                payeraccno = Gdt.Rows[0].ItemArray.GetValue(1).ToString();
                bankmgrEmail = Gdt.Rows[0].ItemArray.GetValue(2).ToString();
                FmEmail = Gdt.Rows[0].ItemArray.GetValue(3).ToString();
                payerbank = Gdt.Rows[0].ItemArray.GetValue(4).ToString();
                oXL = new Excel.Application();
                //Create Sheet 3
                oWB = (Excel._Workbook)(oXL.Workbooks.Add(Excel.XlWBATemplate.xlWBATWorksheet));
                oSheet = (Excel._Worksheet)oWB.ActiveSheet;
                oSheet.Name = "TRANSACTIONS";
                string[] Sheet3Header = new string[] { "SL_NO", "IFSC_CODE", "ACCOUNT_TYPE", "ACCOUNT_NO", "BENEFICIERY_NAME", "ADDRESS1", "ADDRESS2", "CITY", "ZIP_PIN", "NEFT_AMOUNT", "TRANSACTION_DETAILS", "RECORD_STATUS" };
                for (int i = 0; i < Sheet3Header.Length; i++)
                {
                    oSheet.Cells[1, i + 1] = Sheet3Header[i];
                }
                string refnos = "";
                CreateCheckedClaims();
                string Cachekey = "PayerreimbEFTIbx_" + Session.SessionID;
                DataTable dt = (DataTable)Cache[Cachekey];
                foreach (DataRow drow in dt.Rows)
                {
                    if (drow["CHKBOX"].ToString().Equals("Y"))
                    {
                        refnos += "'" + drow["REFNO"].ToString() + "',";
                    }
                }
                refnos = refnos.TrimEnd(',');
              
                DataTable EftdDt = new DataTable();
                EftdDt = objReImbursementClaimsBAL.FillClaimData(refnos, entitycode);

                int totalcount = EftdDt.Rows.Count;
                int createcount = 0;
                double result = 0;
                string appamt = "";
                double totalamt = 0;

                bool isDiscard = false;
                string message = "";
                if (totalcount > 0)
                {
                    oSheet.get_Range("B2", "B1000").NumberFormat = "@";
                    oSheet.get_Range("D2", "D1000").NumberFormat = "@";
                    DataRow FileRow = null;
                    int rowcount = 2;
                    foreach (DataRow grow in EftdDt.Rows)
                    {
                        if (grow["ACCNO"].ToString().Length > 3)
                        {
                            createcount++;
                            for (int i = 0; i < Sheet3Header.Length; i++)
                            {
                                oSheet.Cells[rowcount, i + 1] = grow[i].ToString();
                            }
                            rowcount++;
                            result = 0;
                            appamt = grow["CLAIMAPPAMOUNT"].ToString();
                            if (Double.TryParse(appamt, out result))
                            {
                                totalamt += result;
                            }
                            FileRow = EftFileDt.NewRow();
                            FileRow["REFNO"] = grow["REFNO"].ToString();
                            FileRow["EFTFILEID"] = eftrefid;
                            FileRow["PROVIDERCODE"] = grow["HOSPCODE"].ToString();
                            FileRow["BILLAMT"] = grow["BILLTOT"].ToString();
                            EftFileDt.Rows.Add(FileRow);
                        }
                        else
                        {
                            isDiscard = true;
                            message = "EFT File Cannot be created as Bank Account for " + grow["BENEFICIARY"].ToString() + " is not Updated...Please add Account Details for " + grow["BENEFICIARY"].ToString() + " and Try Again !! ";
                            break;
                        }
                    }
                }
                if (createcount < 1)
                {
                    Lblmsg.Text = "EFT File Cannot be created as Bank Account for Selected Patients are not Created !! ";
                }
                else
                {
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


                    oWB.Sheets.Add(Type.Missing, Type.Missing, 1, Type.Missing);
                    oSheet = (Excel._Worksheet)oWB.ActiveSheet;
                    oSheet.Name = "TERMS_AND_CONDTIONS";
                    Excel.Shape shape = oSheet.Shapes.AddTextbox(Microsoft.Office.Core.MsoTextOrientation.msoTextOrientationHorizontal, 20, 20, 600, 400);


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
                    string strFile = eftrefid + ".xls";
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
                    objReImbursementClaimsBAL.Insertreimbeftfile(eftrefid, entitycode, strFile, totalamt, createcount, userid, EftFileDt);
                    message = "EFT file " + strFile + "  has been created.<br>Total No. of Claims: " + createcount.ToString() + " And Total Amount: " + totalamt.ToString();
                    if (isDiscard)
                    {
                        message += "<br>" + Convert.ToString(totalcount - createcount) + " Claims has been Discarded as bank account for the same is not Created.";
                    }
                    Lblmsg.Text = message;
                    string Cachekey1 = "PayerreimbEFTIbx_" + Session.SessionID;
                    if (Cache[Cachekey1] != null)
                    {
                        Cache.Remove(Cachekey1);
                    }
                   
                    FillPaymentData();
                    if (bankmgrEmail.Length > 3)
                    {
                        ViewState["bankmgrEmail"] = bankmgrEmail;
                        ViewState["FmEmail"] = FmEmail;
                        ViewState["attachfilename"] = EFTFileLoc + strFile;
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
            Lblmsg.Text = "There seems to be Network Exception. Please inform the IT Team!!" + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. !!" + ex.Message;
        }
        finally
        {    
           if(Gdt!=null){Gdt.Dispose();}
           if (EftFileDt != null) { EftFileDt.Dispose(); }            
        }

    }
    
    protected void BtnCancelled_Click(object sender, EventArgs e)
    {
        ViewState["searchquery"] = "";
        try
        {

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
            Lblmsg.Text = "There seems to be Network Exception. Please inform the IT Team!!" + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. !!" + ex.Message;
        }

    }

    protected void BtnPaid_Click(object sender, EventArgs e)
    {
        ViewState["searchquery"] = "";
        try
        {           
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
            Lblmsg.Text = "There seems to be Network Exception. Please inform the IT Team!!" + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. !!" + ex.Message;
        }

    }

    protected void BtnUnPaid_Click(object sender, EventArgs e)
    {
        ViewState["searchquery"] = "";
        try
        {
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
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be Network Exception. Please inform the IT Team!!" + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. !!" + ex.Message;
        }
    }

    protected void Btnsearch_Click(object sender, EventArgs e)
    {
        ViewState["searchquery"] = "";
        ViewState["condquery"] = "";
        string searchstr = Textsearch.Text.Trim();

        try
        {
            if (searchstr.Length > 2)
            {
                bool isShowBtnEFT = (bool)ViewState["isShowBtnEFT"];
                if (isShowBtnEFT)
                {
                    ViewState["searchquery"] = " AND (UPPER(STATUS) LIKE '%'+?+'%' OR UPPER(EFTFILEID) LIKE '%'+?+'%' OR UPPER(EFTFILE) LIKE '%'+?+'%' OR UPPER(CONFIRMBY) LIKE '%'+?+'%' OR UPPER(CREATEDBY) LIKE '%'+?+'%' OR convert(varchar(10),CREATIONTIME,103) LIKE '%'+?+'%'  OR convert(varchar(10),CONFIRMTIME,103) LIKE '%'+?+'%' ) order by CREATIONTIME desc ";
                    FillEFTFiles();
                }
                else
                {
                    if ((searchstr.Length == 10) && searchstr.Contains("/"))
                    {
                        ViewState["searchquery"] = " AND (CLAIMPROTIME1 LIKE '%'+?+'%' OR CONFIRMTIME1 LIKE '%'+?+'%' OR CREATIONTIME1 LIKE '%'+?+'%') order by CLAIMPROTIME desc";
                    }
                    else
                    {
                        ViewState["searchquery"] = " AND (UPPER(REFNO) LIKE '%'+?+'%' OR UPPER(ENTITYNAME) LIKE '%'+?+'%' OR UPPER(PR_NAME) LIKE '%'+?+'%' OR UPPER(PR_TPAID) LIKE '%'+?+'%' OR UPPER(CLAIMSTATUS) LIKE '%'+?+'%' OR UPPER(STATUS) LIKE '%'+?+'%' OR UPPER(EFTFILEID) LIKE '%'+?+'%' OR UPPER(CREATEDBY) LIKE '%'+?+'%' OR UPPER(CONFIRMBY) LIKE '%'+?+'%') order by CLAIMPROTIME desc";
                    }

                    FillPaymentData();
                }
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be Network Exception. Please inform the IT Team!!" + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. !!" + ex.Message;
        }

    }

    protected void BtnCancelYes_Click(object sender, EventArgs e)
    {
        string Eftfileid = IfEFTFileChecked();
        string userid = Convert.ToString(Session["userid"]);
        string entitycode = Session["entitycode"].ToString();
        objReImbursementClaimsBAL = new ReImbursementClaimsBAL();

        try
        {
            if (Eftfileid.Length > 3)
            {
                try
                {
                    string confrem = TxtCancelremarks.Text.Trim();
                    if (confrem.Length > 100)
                    {
                        confrem = confrem.Substring(0, 100);
                    }
                    objReImbursementClaimsBAL.UpdateCancelYes(confrem, Eftfileid, userid, entitycode);
                    FillEFTFiles();
                    Lblmsg.Text = "Payment for EFT File " + Eftfileid + ".xls has been Cancelled !!";
                    TxtCancelremarks.Text = "";
                }
                catch (Exception ex)
                {
                    Lblmsg.Text = "There seems to be an Exception...Payment cannot be Cancelled !!" + ex.ToString();
                }
                finally
                {
                }
            }
            else
            {
                Lblmsg.Text = "Please select an EFT File!!";
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be Network Exception. Please inform the IT Team!!" + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. !!" + ex.Message;
        }
    }

    protected void BtnConfYes_Click(object sender, EventArgs e)
    {
        string Eftfileid = IfEFTFileChecked();
        string userid = Convert.ToString(Session["userid"]);
        string entitycode = Session["entitycode"].ToString();
        objReImbursementClaimsBAL = new ReImbursementClaimsBAL();

        try
        {
            if (Eftfileid.Length > 3)
            {
                try
                {
                    string confrem = TxtConfRem.Text.Trim();
                    if (confrem.Length > 500)
                    {
                        confrem = confrem.Substring(0, 500);
                    }
                    string informdate = txtFromDate.Value.Trim() + " " + ddlhour.SelectedValue + ":" + TxtMin.Text.Trim() + " " + ddlampm.SelectedItem.Text;

                    objReImbursementClaimsBAL.UpdateConfYes(confrem, informdate, Eftfileid, userid, entitycode);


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
                    Lblmsg.Text = "There seems to be an Exception...Payment cannot be confirmed !!" + ex.ToString();
                }
                finally
                {
                    objReImbursementClaimsBAL = null;
                }
            }
            else
            {
                Lblmsg.Text = "Please select an EFT File!!";
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be Network Exception. Please inform the IT Team!!" + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. !!" + ex.Message;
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
            Lblmsg.Text = "There seems to be Network Exception. Please inform the IT Team!!" + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. !!" + ex.Message;
        }
    }

    protected void GridEFTData_OnRowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                string eftid = e.Row.Cells[12].Text.Trim().Replace("&nbsp;", "");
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
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be Network Exception. Please inform the IT Team!!" + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. !!" + ex.Message;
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
            Lblmsg.Text = "There seems to be Network Exception. Please inform the IT Team!!" + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. !!" + ex.Message;
        }
    }

    protected void GridEFTFile_OnRowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                string eftid = e.Row.Cells[3].Text.Trim().Replace("&nbsp;", "");
                if (eftid.Length > 3)
                {
                    LinkButton btn = (LinkButton)e.Row.Cells[2].Controls[1];
                    btn.Text = eftid + ".xls";
                }
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be Network Exception. Please inform the IT Team!!" + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. !!" + ex.Message;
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
            Lblmsg.Text = "There seems to be Network Exception. Please inform the IT Team!!" + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. !!" + ex.Message;
        }
    }

    protected void GridEFTFile_SelectedIndexChanged(object sender, EventArgs e)
    {
        string fname = GridEFTFile.SelectedDataKey.Value.ToString();
        string path = EFTFileLoc + fname;
        System.IO.FileInfo file = new System.IO.FileInfo(path);
        try
        {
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
            Lblmsg.Text = "There seems to be Network Exception. Please inform the IT Team!!" + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. !!" + ex.Message;
        }
    }

    protected void BtnEmailYes_Click(object sender, EventArgs e)
    {
        SendEmailEft(true);
    }

    protected void BtnEmailNo_Click(object sender, EventArgs e)
    {
        try
        {
            SendEmailEft(false);
        }
           catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be Network Exception. Please inform the IT Team!!" + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. !!" + ex.Message;
        }
    }

    private void CreateCheckedClaims()
    {
        string Cachekey = "PayerreimbEFTIbx_" + Session.SessionID;
        if (Cache[Cachekey] == null)
        {
            FillPaymentData();
        }
        DataTable dt = (DataTable)Cache[Cachekey];
        string refno;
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

    private void SendEmailEft(bool isbankmgr)
    {
        HelperBAL objHelperBAL = new HelperBAL();
        string entityname = Convert.ToString(Session["entityname"]);
        string attachfilename = Convert.ToString(ViewState["attachfilename"]);
        string to;
        string cc=string.Empty;
        string sub;
        string msg;

        try
        {
            if (isbankmgr)
            {
                to = Convert.ToString(ViewState["bankmgrEmail"]);
                cc = Convert.ToString(ViewState["FmEmail"]);
                sub = "Claim Settlement Information for " + entityname + " on " + DateTime.Now.ToString("dd-MMM-yyyy");
                msg = "\n\nDear Bank Manager,\n\nPlease find the attached EFT Excel file for Claim Settlement Information for " + entityname + " on " + DateTime.Now.ToString("dd-MMM-yyyy") + "\n\n\n\nThanking You,\nFinance Manager\n" + entityname + "";

                Lblmsg.Text = "<br>EFT Excel file has been send to the bank manager.";
            }
            else
            {
                to = Convert.ToString(ViewState["FmEmail"]);
                sub = "Claim Settlement Information for " + entityname + " on " + DateTime.Now.ToString("dd-MMM-yyyy");
                msg = "\n\nDear Finance Manager,\n\nPlease find the attached EFT Excel file for Claim Settlement Information for " + entityname + " on " + DateTime.Now.ToString("dd-MMM-yyyy");
            }

            objHelperBAL.EmailAttachGenerator(to, cc, sub, msg, attachfilename);
        }
        catch (Exception ex)
        {
            Lblmsg.Text += "Email send Failed..." + ex.ToString();
        }        
    }
    
    protected void CheckBox_Load(object sender, EventArgs e)
    {
       ((System.Web.UI.WebControls.CheckBox)sender).Attributes.Add("onclick", "validate_checkbox(this)");
    }

    private string IfEFTFileChecked()
    {
        string eftFileid = "";
        bool isChecked;
        GridViewRow row;
        for (int i = 0; i < GridEFTFile.Rows.Count; i++)
        {
            row = GridEFTFile.Rows[i];
            isChecked = ((System.Web.UI.WebControls.CheckBox)row.FindControl("chkSelect")).Checked;
            if (isChecked)
            {
                Control c = row.Cells[1].Controls[0];
                HyperLink hl = (HyperLink)c;
                //hl = (HyperLink)c;
                eftFileid = hl.Text;
                break;
            }
        }
        return eftFileid;
    }

    private void FillPaymentData()
    {
        string entitycode = Session["entitycode"].ToString();
        objReImbursementClaimsBAL = new ReImbursementClaimsBAL();
        string searchquery = Convert.ToString(ViewState["searchquery"]);
        string condquery = "";
        //string query_main = "";
        string entitytype = Session["entitytype"].ToString();
        try
        {
            if (DdlProvider.SelectedIndex > 0)
            {
                condquery = " AND HOSPCODE=? ";
            }
            if (searchquery.Length < 5)
            {
                condquery += " AND CLAIMPROTIME>GETDATE()-" + inboxsize;
            }
            condquery += Convert.ToString(ViewState["condquery"]);
            string searchstr = Textsearch.Text.Trim().ToUpper();
            string hospcode =DdlProvider.SelectedItem.Value;
            DataTable Gdt = new DataTable();
            Gdt = objReImbursementClaimsBAL.FillPaymentData(searchquery, condquery, hospcode, searchstr, entitycode);
            string Cachekey = "PayerreimbEFTIbx_" + Session.SessionID;
            Cache.Insert(Cachekey, Gdt, null, DateTime.MaxValue, TimeSpan.FromMinutes(10));
            if (Gdt.Rows.Count < 1)
            {
                Lblmsg.Text = "There is no Item to Show !!";
            }
        }
        finally
        {
          objReImbursementClaimsBAL=null;
        
        }
    }

    private void FillEFTFiles()
    {
        objReImbursementClaimsBAL = new ReImbursementClaimsBAL();
        string searchquery = Convert.ToString(ViewState["searchquery"]);
        string condquery = Convert.ToString(ViewState["condquery"]);
        string entitycode = Session["entitycode"].ToString();
        DataTable dt = new DataTable();
        try
        {
            string searchstr = Textsearch.Text.Trim().ToUpper();
            dt = objReImbursementClaimsBAL.FillEFTFiles(searchquery, condquery, searchstr, entitycode);
            string Cachekey = "PayerreimbEFTfileIbx_" + Session.SessionID;
            Cache.Insert(Cachekey, dt, null, DateTime.MaxValue, TimeSpan.FromMinutes(10));
            if (dt.Rows.Count < 1)
            {
                Lblmsg.Text = "There is no Item to Show !!";
            }
        }
        finally
        {
            objReImbursementClaimsBAL=null;
            if(dt!=null)
            {
              dt.Dispose();
            }
        }
    }
}
