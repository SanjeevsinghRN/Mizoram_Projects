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

public partial class Payer_FM_INDV_EFT_CONF : System.Web.UI.Page
{
    #region PRIVATE FIELSD
    HelperBAL objHelperBAL = null;
    EPaymentBAL objEPaymentBAL = null;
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
                ObjectDataSource1.TypeName = "PayerIndividualEFTFileData";
                GridEFTData.DataSourceID = "ObjectDataSource1";

                LblEFTID_ProcessInfo.Text = "";
                if (!IsPostBack)
                {
                    string userrole = Convert.ToString(Session["userRole"]);
                    TxtMin.Attributes.Add("OnChange", "javascript:return ValidateMinute();");
                    if (Request.QueryString["EFTFILEID"] != null)
                    {
                        ViewState["DP_EFTFILEID"] = QueryStringModule.DecryptParam("EFTFILEID", Request.QueryString["EFTFILEID"].ToString());
                        EFTFILEID = ViewState["DP_EFTFILEID"] != null ? ViewState["DP_EFTFILEID"].ToString() : string.Empty;

                        //string pagetype = QueryStringModule.DecryptParam("PAGETYPE1", Request.QueryString["PAGETYPE1"].ToString());
                        if ((EFTFILEID.Length > 3) && (EFTFILEID.Length <= 30))
                        {
                            if (objHelperBAL.CheckBlackList(EFTFILEID))
                            {
                                Lblmsg.Text = "Invalid EFTFILE Id.";
                            }
                            else
                            {
                                FillEFTFILEIDDetails();
                            }
                        }
                        else
                        {
                            Lblmsg.Text = "Invalid EFTFILE Id.";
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
            Lblmsg.Text = "There seems to be network problem. Please try again." + ex.ToString();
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
                string EFTFileid = ViewState["DP_EFTFILEID"] != null ? ViewState["DP_EFTFILEID"].ToString() : string.Empty;
                string trandate = "";
                objEPaymentBAL = new EPaymentBAL();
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

                    objEPaymentBAL.IndConfirmClaimPayment(RefFileid, EFTFileid, UserId, trandate, EFTRefId, confrem, entitycode);

                    FillEFTFILEIDDetails();
                    Lblmsg.Text = "Payment for Claim RefNo :" + RefFileid + " has been confirmed.";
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
            Lblmsg.Text = "There seems to be network problem. Please try again.";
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
                objEPaymentBAL = new EPaymentBAL();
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

                    objEPaymentBAL.IndCancelClaimPayment(RefFileid, UserId, confrem);
                    FillEFTFILEIDDetails();
                    Lblmsg.Text = "Payment for Claim RefNo :" + RefFileid + " has been Cancelled.";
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
            Lblmsg.Text = ex.ToString() + " There seems to be network problem. Please try again.";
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
            Lblmsg.Text = ex.ToString() + " There seems to be network problem. Please try again.";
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
        objEPaymentBAL = new EPaymentBAL();
        string msg = "";
        try
        {
            string EFTFILEID = ViewState["DP_EFTFILEID"] != null ? ViewState["DP_EFTFILEID"].ToString() : string.Empty;
            string pagetype = Request.QueryString["PAGETYPE1"] !=null ?  QueryStringModule.DecryptParam("PAGETYPE1", Request.QueryString["PAGETYPE1"].ToString()) : string.Empty; 
            
            Gdt = new DataTable();
            Gdt = objEPaymentBAL.IndividualEFTFileDataHistory(EFTFILEID, pagetype);
            string Cachekey = "PayerIndividualEFTFileData_" + Session.SessionID;
            Cache.Insert(Cachekey, Gdt, null, DateTime.MaxValue, TimeSpan.FromMinutes(5));
            if (Gdt.Rows.Count < 1)
            {
                Lblmsg.Text = "There is no Item to Show.";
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
            objEPaymentBAL = null;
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
        PayerEFTBankCode objPayerEFTBankCode = new PayerEFTBankCode();
        string strh2hmapping = "";
        PayerBankAccountBAL ObjPayerBankAccountBAL = new PayerBankAccountBAL();
        MemberClaimEPaymentBAL objMemberClaimEPaymentBAL = new MemberClaimEPaymentBAL();
        int EftEntryCnt = 200;
        string eftfileid = QueryStringModule.DecryptParam("EFTFILEID", Request.QueryString["EFTFILEID"].ToString());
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
                string Cachekey = "PayerIndividualEFTFileData_" + Session.SessionID;
                dt = (DataTable)Cache[Cachekey];
                foreach (DataRow drow in dt.Rows)
                {
                    refnos += "'" + drow["REFNO"].ToString() + "',";
                }
                refnos = refnos.TrimEnd(',');
                EftdDt = new DataTable();
                EftdDt = objMemberClaimEPaymentBAL.FillMemberBankAccountInfo(entitycode, refnos, eftfileid);

                int totalcount = EftdDt.Rows.Count;
                int actualCreatecnt = 0;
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
                    attactFilesArr = objPayerEFTBankCode.EFTCreation("IP","recreate", eftfileid, EftdDt, entitycode, EftEntryCnt, payeraccno, payerbank, payer_bankcode, Payer_IFSCCODE, "CP", UserId, TpaEmail, strh2hmapping, out massage);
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
                }

                if (isDiscard)
                {
                    message1 += "<br>" + Convert.ToString(totalcount - actualCreatecnt) + " Claims has been Discarded as bank account for the same is not Created.";
                }
                Lblmsg.Text = message1;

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
            Lblmsg.Text = ex.ToString();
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

    #endregion
}
