using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Globalization;
using System.Threading;

public partial class Payer_FM_PaymentFailure : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    EPaymentFailureBO objEPaymentFailureBO = null;
    EPaymentBAL objEPaymentBAL = null;
    string EFTFileLoc = ConfigurationManager.AppSettings["pgfilelocation"] + @"\";
    int cachexp = 10;
    NewEntityBAL EntityBAL = null;
    //Added by Karthick Hiding error log from user on 16/03/2016
    Err_Log appErr = new Err_Log();
    string Err_Text = ConfigurationManager.AppSettings["ERRORMSG"].ToString();
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    UserBAL objUserBAL = new UserBAL();

    PayerEFTBankCode objPayerEFTBankCode = null;
    EPaymentBAL ObjEPaymentBAL = new EPaymentBAL();
    MemberClaimEPaymentBAL objMemberClaimEPaymentBAL = new MemberClaimEPaymentBAL();
    PayerBankAccountBAL ObjPayerBankAccountBAL = new PayerBankAccountBAL();
    #endregion

    #region EVENT METHODS
    protected void Page_Load(object sender, EventArgs e)
    {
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
                ObjectDataSource1.TypeName = "Payer_paymentfail";
                GridEFTData.DataSourceID = "ObjectDataSource1";
                Lblmsg.Text = "";
                if (!IsPostBack)
                {
                    TxtMin.Attributes.Add("OnChange", "javascript:return ValidateMinute();");
                    string entitytype = Session["entitytype"].ToString();
                    ViewState["isShowBtnEFT"] = false;
                    string entitycode = Convert.ToString(Session["entitycode"]);
                    string userrole = Convert.ToString(Session["userRole"]);
                    string cachekey = entitycode + "_AFF";
                    EntityBAL = new NewEntityBAL();
                    if (Cache[cachekey] == null)
                    {
                        EntityBAL.getAffEntities(entitytype, entitycode);
                    }

                    DataTable hospDT = (DataTable)Cache[cachekey];
                    DdlProvider.DataSource = hospDT;
                    DdlProvider.DataTextField = Convert.ToString(hospDT.Columns[1]);
                    DdlProvider.DataValueField = Convert.ToString(hospDT.Columns[0]);
                    DdlProvider.DataBind();

                    if (entitytype == "H")
                    {
                        BtnEFT.Visible = false;
                        GridEFTData.Columns[0].Visible = false;
                        DdlProvider.Items.Insert(0, "Select Payer");
                        DdlProvider.Items[0].Value = "0";
                        GridEFTData.Columns[3].HeaderText = "Payer";
                    }
                    else
                    {
                        DdlProvider.Items.Insert(0, "Select Provider");
                        DdlProvider.Items[0].Value = "0";
                        if (userrole.Equals("Viewer"))
                        {
                            BtnEFT.Visible = false;
                            BtnCancelled.Visible = false;
                            GridEFTData.Columns[0].Visible = false;
                        }
                    }

                    FillPaymentData();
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
            EntityBAL = null;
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

    protected void Btnsearch_Click(object sender, EventArgs e)
    {
        string UserZoneGroupAffEnable = Convert.ToString(Session["UserZoneGroupAff"]);
        string userid = Convert.ToString(Session["userid"]);
        DataTable Gdt = null;
        objEPaymentBAL = new EPaymentBAL();
        string entitycode = Convert.ToString(Session["entitycode"]);
        int ProvoiderIndex = DdlProvider.SelectedIndex;
        string Provoider = DdlProvider.SelectedValue.Trim();
        string searchquery = "";
        string condquery = "";
        string searchstr = Textsearch.Text.Trim().ToUpper();
        try
        {
            if (UserZoneGroupAffEnable != "Y")
            {
                if (searchstr.Length > 2)
                {
                    searchquery = " AND (UPPER(up.REFNO) LIKE '%'+ ? +'%' OR UPPER(ENTITYNAME) LIKE '%'+ ? +'%' OR UPPER(PR_NAME) LIKE '%'+ ? +'%'  OR UPPER(up.EFTFILEID) LIKE '%'+ ? +'%' ) order by CLAIMPROTIME desc";
                }
            }
            else
            {
                if (searchstr.Length > 2)
                {
                    searchquery = " AND (UPPER(up.REFNO) LIKE '%'+ ? +'%' OR UPPER(ENTITYNAME) LIKE '%'+ ? +'%' OR UPPER(PR_NAME) LIKE '%'+ ? +'%'  OR UPPER(up.EFTFILEID) LIKE '%'+ ? +'%' ) ";
                }
            }
            if (DdlProvider.SelectedIndex > 0)
            {
                condquery = " AND HOSPCODE=? ";
            }
            Gdt = new DataTable();
            Gdt = objEPaymentBAL.FillSearchDetails(entitycode, condquery, searchquery, searchstr, ProvoiderIndex, Provoider, UserZoneGroupAffEnable, userid);
            string Cachekey = "PayerEFTFAILIbx_" + Session.SessionID;
            Cache.Insert(Cachekey, Gdt, null, DateTime.MaxValue, TimeSpan.FromMinutes(cachexp));
            if (Gdt.Rows.Count < 1)
            {
                Lblmsg.Text = "There is no Item to Show.";
            }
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
        finally
        {
            if (Gdt != null) { Gdt.Dispose(); }
            objEPaymentBAL = null;
        }
    }

    protected void BtnEFT_Click(object sender, EventArgs e)
    {
    }

    protected void BtnCancelled_Click(object sender, EventArgs e)
    {
        try
        {
            ViewState["condquery"] = " and FAILURE_CANCELTIME is null ";
            FillPaymentData();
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

    protected void DdlProvider_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            if (DdlProvider.SelectedIndex != 0)
            {
                FillPaymentData();
            }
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

    protected void BtnExcel_Click(object sender, EventArgs e)
    {

    }

    protected bool validateCancelPayment()
    {
        HelperBAL objHelperBAL = new HelperBAL();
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
        DataTable cnt = null;
        DataTable cnt2 = null;
        DataTable cnt1 = null;
        DataTable dt = null;
        objEPaymentBAL = new EPaymentBAL();

        try
        {
            if (validateCancelPayment())
            {
                string EFTid = "";
                string eftstatus = "";
                string refno = IfEFTFileChecked();
                string countquery = "";
                string net5 = "";
                string net4 = "";
                string net3 = "";
                string net2 = "";
                string net1 = "";
                string eftquery = "";
                string countquery1 = "";
                string EFT1 = "";
                string EFT2 = "";
                string EFT3 = "";
                string EFT4 = "";
                string EFT5 = "";
                string CancelledBy = Convert.ToString(Session["userid"]);
                dt = new DataTable();
                if (refno.Length > 3)
                {
                    dt = objEPaymentBAL.LoadPayerFailureData(refno);
                    string query = "";
                    string cancelremarks = TxtCancelremarks.Text.Trim();
                    if (cancelremarks.Length > 500)
                    {
                        cancelremarks = cancelremarks.Substring(0, 500);
                    }
                    try
                    {
                        if (dt.Rows.Count > 0)
                        {
                            DataRow gvrow = dt.Rows[0];
                            EFTid = gvrow["EFTFILEID"].ToString();
                            eftstatus = gvrow["EFTSTATUS"].ToString();
                            EFT1 = gvrow["EFTFILEID1"].ToString();
                            EFT2 = gvrow["EFTFILEID2"].ToString();
                            EFT3 = gvrow["EFTFILEID3"].ToString();
                            EFT4 = gvrow["EFTFILEID4"].ToString();
                            EFT5 = gvrow["EFTFILEID5"].ToString();
                            if (EFT5.ToString().Length > 3)
                            {
                                objEPaymentBAL.UpdateEFTDetails("EFT5", CancelledBy, cancelremarks, refno);
                            }
                            else if (EFT4.ToString().Length > 3)
                            {
                                objEPaymentBAL.UpdateEFTDetails("EFT4", CancelledBy, cancelremarks, refno);
                            }
                            else if (EFT3.ToString().Length > 3)
                            {
                                objEPaymentBAL.UpdateEFTDetails("EFT3", CancelledBy, cancelremarks, refno);
                            }
                            else if (EFT2.ToString().Length > 3)
                            {
                                objEPaymentBAL.UpdateEFTDetails("EFT2", CancelledBy, cancelremarks, refno);
                            }
                            else if (EFT1.ToString().Length > 3)
                            {
                                objEPaymentBAL.UpdateEFTDetails("EFT1", CancelledBy, cancelremarks, refno);
                            }

                            Lblmsg.Text = "Payment Cancel failure Data for refno: " + refno + " has been Updated.";
                        }
                        else
                        {
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('You have Not Enter Payment failure entry so you can not cancel.');", true);
                        }

                        cnt = new DataTable();
                        cnt = objEPaymentBAL.EFTMultipleCount(refno);

                        cnt2 = new DataTable();
                        cnt2 = objEPaymentBAL.EFTDataCount(refno);

                        cnt1 = new DataTable();
                        cnt1 = objEPaymentBAL.EFTAdvanceCount(refno);


                        if (cnt.Rows.Count > 0)
                        {
                            DataRow gvrow1 = cnt.Rows[0];
                            net5 = gvrow1["NETPAYABLE5"].ToString();
                            net4 = gvrow1["NETPAYABLE4"].ToString();
                            net3 = gvrow1["NETPAYABLE3"].ToString();
                            net2 = gvrow1["NETPAYABLE3"].ToString();
                            net1 = gvrow1["NETPAYABLE1"].ToString();
                            if (eftstatus.Contains("PAID"))
                            {
                                if (net5.ToString().Length > 3)
                                {
                                    objEPaymentBAL.UpdateNETDetails("NET5", refno, eftstatus);
                                }
                                else if (net4.ToString().Length > 3)
                                {
                                    objEPaymentBAL.UpdateNETDetails("NET4", refno, eftstatus);
                                }
                                else if (net3.ToString().Length > 3)
                                {
                                    objEPaymentBAL.UpdateNETDetails("NET3", refno, eftstatus);
                                }
                                else if (net2.ToString().Length > 3)
                                {
                                    objEPaymentBAL.UpdateNETDetails("NET2", refno, eftstatus);
                                }
                                else if (net1.ToString().Length > 3)
                                {
                                    objEPaymentBAL.UpdateNETDetails("NET1", refno, eftstatus);
                                }
                            }
                            else
                            {
                                if (net5.ToString().Length > 3)
                                {
                                    objEPaymentBAL.UpdateNETDetails("NET5", refno, eftstatus);
                                }
                                else if (net4.ToString().Length > 3)
                                {
                                    objEPaymentBAL.UpdateNETDetails("NET4", refno, eftstatus);
                                }
                                else if (net3.ToString().Length > 3)
                                {
                                    objEPaymentBAL.UpdateNETDetails("NET3", refno, eftstatus);
                                }
                                else if (net2.ToString().Length > 3)
                                {
                                    objEPaymentBAL.UpdateNETDetails("NET2", refno, eftstatus);
                                }
                                else if (net1.ToString().Length > 3)
                                {
                                    objEPaymentBAL.UpdateNETDetails("NET1", refno, eftstatus);
                                }
                            }
                        }

                        else if (cnt2.Rows.Count > 0)
                        {
                            objEPaymentBAL.UpdateEFTdataCount(EFTid, eftstatus, refno);
                        }
                        else if (cnt1.Rows.Count > 0)
                        {
                            DataRow gvrow2 = cnt1.Rows[0];
                            string advnet5 = gvrow2["NETPAYABLE5"].ToString();
                            string advnet4 = gvrow2["NETPAYABLE4"].ToString();
                            string advnet3 = gvrow2["NETPAYABLE3"].ToString();
                            string advnet2 = gvrow2["NETPAYABLE3"].ToString();
                            string advnet1 = gvrow2["NETPAYABLE1"].ToString();

                            if (eftstatus.Contains("PAID"))
                            {
                                if (advnet5.ToString().Length > 3)
                                {
                                    objEPaymentBAL.UpdateAdvanceDetails("ADV5", EFTid, eftstatus, refno);
                                }
                                else if (advnet4.ToString().Length > 3)
                                {
                                    objEPaymentBAL.UpdateAdvanceDetails("ADV4", EFTid, eftstatus, refno);
                                }
                                else if (advnet3.ToString().Length > 3)
                                {
                                    objEPaymentBAL.UpdateAdvanceDetails("ADV3", EFTid, eftstatus, refno);
                                }
                                else if (advnet2.ToString().Length > 3)
                                {
                                    objEPaymentBAL.UpdateAdvanceDetails("ADV2", EFTid, eftstatus, refno);
                                }
                                else if (advnet1.ToString().Length > 3)
                                {
                                    objEPaymentBAL.UpdateAdvanceDetails("ADV1", EFTid, eftstatus, refno);
                                }
                            }
                            else
                            {
                                if (advnet5.ToString().Length > 3)
                                {
                                    objEPaymentBAL.UpdateAdvanceDetails("ADV5", EFTid, eftstatus, refno);
                                }
                                else if (advnet4.ToString().Length > 3)
                                {
                                    objEPaymentBAL.UpdateAdvanceDetails("ADV4", EFTid, eftstatus, refno);
                                }
                                else if (advnet3.ToString().Length > 3)
                                {
                                    objEPaymentBAL.UpdateAdvanceDetails("ADV3", EFTid, eftstatus, refno);
                                }
                                else if (advnet2.ToString().Length > 3)
                                {
                                    objEPaymentBAL.UpdateAdvanceDetails("ADV2", EFTid, eftstatus, refno);
                                }
                                else if (advnet1.ToString().Length > 3)
                                {
                                    objEPaymentBAL.UpdateAdvanceDetails("ADV1", EFTid, eftstatus, refno);
                                }
                            }
                        }
                        FillPaymentData();
                        TxtCancelremarks.Text = "";
                    }
                    catch (Exception ex)
                    {
                        //Added by Karthick Hiding error log from user on 16/03/2016
                        Lblmsg.Text = Err_Text;
                        appErr.Err_Log_Write("BtnCancelYes_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
                    }
                }
                else
                {
                    Lblmsg.Text = "Not valid Refno.";
                }
            }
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
        finally
        {
            objEPaymentBAL = null;
            if (cnt2 != null) { cnt2.Dispose(); }
            if (cnt != null) { cnt.Dispose(); }
            if (cnt1 != null) { cnt1.Dispose(); }
            if (dt != null) dt.Dispose();
        }
    }

    private bool validateConfirmPayment()
    {
        HelperBAL objHelperBAL = new HelperBAL();
        string specialCharError = objHelperBAL.SpecialCharacterErrorMsg();

        if (TxtEFTID.Text.Trim().Length < 3)
        {
            Lblmsg.Text = "Please Enter Informed By.";
            return false;
        }

        if (TxtEFTID.Text.Trim().Length > 0)
        {
            if (!objHelperBAL.checkSpecialChar(TxtEFTID.Text.Trim()))
            {
                Lblmsg.Text = specialCharError + " in Informed By.";
                return false;
            }
        }

        if (txtFromDate.Value.Trim().Length < 3)
        {
            Lblmsg.Text = "Enter Information Date Time";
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
                Lblmsg.Text = "Information Date Time format is wrong.";
                return false;
            }
        }

        if (TxtConfRem.Text.Trim().Length < 3)
        {
            Lblmsg.Text = "Please Enter Payment Failure Reason.";
            return false;
        }

        if (TxtConfRem.Text.Trim().Length > 0)
        {
            if (!objHelperBAL.checkSpecialChar(TxtConfRem.Text.Trim()))
            {
                Lblmsg.Text = specialCharError + " in Payment Failure Reason.";
                return false;
            }
        }


        return true;
    }

    protected void BtnConfYes_Click(object sender, EventArgs e)
    {
        objEPaymentFailureBO = new EPaymentFailureBO();
        objEPaymentBAL = new EPaymentBAL();
        DataTable cnt = null;
        DataTable cnt2 = null;
        DataTable cnt1 = null;
        DataTable dt = null;

        try
        {
            if (validateConfirmPayment())
            {
                string refno = IfEFTFileChecked();
                string failst = "";
                string status = "";
                string status1 = "";
                string status2 = "";
                string status3 = "";
                string status4 = "";
                string status5 = "";
                string eftquery = "";
                string EFT1 = "";
                string EFT2 = "";
                string EFT3 = "";
                string EFT4 = "";
                string EFT5 = "";
                string countquery1 = "";
                string countquery = "";
                string query = "";
                string FnStatus = "";
                dt = new DataTable();
                string inform = TxtEFTID.Text.Trim();
                string Userid = Convert.ToString(Session["userid"]);
                if (inform.Length > 100)
                {
                    inform = inform.Substring(0, 100);
                }
                string informdate = txtFromDate.Value.Trim() + " " + ddlhour.SelectedValue + ":" + TxtMin.Text.Trim() + " " + ddlampm.SelectedItem.Text;
                string remarks = TxtConfRem.Text.Trim();
                if (remarks.Length > 500)
                {
                    remarks = inform.Substring(0, 500);
                }
                if (refno.Length > 3)
                {
                    string eftstatus = "";
                    dt = objEPaymentBAL.LoadPayerFailureData(refno);
                    DataRow gvrow = null;
                    if (dt.Rows.Count > 0)
                    {
                        gvrow = dt.Rows[0];
                        eftstatus = gvrow["failurestatus"].ToString();
                        EFT1 = gvrow["EFTFILEID1"].ToString();
                        EFT2 = gvrow["EFTFILEID2"].ToString();
                        EFT3 = gvrow["EFTFILEID3"].ToString();
                        EFT4 = gvrow["EFTFILEID4"].ToString();
                        EFT5 = gvrow["EFTFILEID5"].ToString();
                    }
                    if (eftstatus.Equals("FAILED"))
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('You have already add Payment failure so you can not add.');", true);
                    }
                    else
                    {
                        try
                        {
                            string FailStatus = "FAILED";
                            FnStatus = "Update";
                            if (dt.Rows.Count > 0)
                            {
                                objEPaymentFailureBO = new EPaymentFailureBO();
                                objEPaymentFailureBO.Eftfileid = Convert.ToString(ViewState["EFTFILEID1"]);
                                objEPaymentFailureBO.Netpayable = Convert.ToDouble(ViewState["netpayeble"].ToString());
                                objEPaymentFailureBO.Informby = inform;
                                objEPaymentFailureBO.Informtime = informdate;
                                objEPaymentFailureBO.Failureentryby = Userid;
                                objEPaymentFailureBO.Failurereason = remarks;
                                objEPaymentFailureBO.Failurestatus = FailStatus;
                                objEPaymentFailureBO.Eftfileid2 = Convert.ToString(ViewState["EFTFILEID1"]);
                                objEPaymentFailureBO.Netpayable2 = Convert.ToDouble(ViewState["netpayeble"].ToString());
                                objEPaymentFailureBO.Informby2 = inform;
                                objEPaymentFailureBO.Informtime2 = informdate;
                                objEPaymentFailureBO.Failureentryby2 = Userid;
                                objEPaymentFailureBO.Failurereason2 = remarks;
                                objEPaymentFailureBO.Failurestatus2 = FailStatus;
                                objEPaymentFailureBO.Refno = refno;

                                if (EFT1.ToString().Length < 3)
                                {
                                    objEPaymentBAL.UpdateConfirmEFTDetails("EFT1", objEPaymentFailureBO, FnStatus, "");
                                }
                                else if (EFT2.ToString().Length < 3)
                                {
                                    objEPaymentBAL.UpdateConfirmEFTDetails("EFT2", objEPaymentFailureBO, FnStatus, "");
                                }
                                else if (EFT3.ToString().Length < 3)
                                {
                                    objEPaymentBAL.UpdateConfirmEFTDetails("EFT3", objEPaymentFailureBO, FnStatus, "");
                                }
                                else if (EFT4.ToString().Length < 3)
                                {
                                    objEPaymentBAL.UpdateConfirmEFTDetails("EFT4", objEPaymentFailureBO, FnStatus, "");
                                }
                                else if (EFT5.ToString().Length < 3)
                                {
                                    objEPaymentBAL.UpdateConfirmEFTDetails("EFT5", objEPaymentFailureBO, FnStatus, "");
                                }

                            }
                            else
                            {
                                FnStatus = "Insert";
                                objEPaymentFailureBO.Refno = refno;
                                objEPaymentFailureBO.Billamt = Convert.ToDouble(ViewState["billamont"].ToString());
                                objEPaymentFailureBO.Historyid = 1;
                                objEPaymentFailureBO.Eftstatus = Convert.ToString(ViewState["EFTSTATUS"]);
                                objEPaymentFailureBO.Eftfileid = Convert.ToString(ViewState["EFTFILEID1"]);
                                objEPaymentFailureBO.Netpayable = Convert.ToDouble(ViewState["netpayeble"].ToString());
                                objEPaymentFailureBO.Informby = inform;
                                objEPaymentFailureBO.Informtime = informdate;
                                objEPaymentFailureBO.Failureentryby = Userid;
                                objEPaymentFailureBO.Failurereason = remarks;
                                objEPaymentFailureBO.Failurestatus = FailStatus;
                                objEPaymentFailureBO.Eftfileid1 = Convert.ToString(ViewState["EFTFILEID1"]);
                                objEPaymentFailureBO.Netpayable2 = Convert.ToDouble(ViewState["netpayeble"].ToString());
                                objEPaymentFailureBO.Informby2 = inform;
                                objEPaymentFailureBO.Informtime2 = informdate;
                                objEPaymentFailureBO.Failureentryby1 = Userid;
                                objEPaymentFailureBO.Failurereason1 = remarks;
                                objEPaymentFailureBO.Failurestatus2 = FailStatus;
                                string hospcode = Convert.ToString(ViewState["hospcode"]);
                                objEPaymentBAL.UpdateConfirmEFTDetails("", objEPaymentFailureBO, FnStatus, hospcode);
                            }
                            cnt = new DataTable();
                            cnt = objEPaymentBAL.EFTMultipleCount(refno);

                            cnt2 = new DataTable();
                            cnt2 = objEPaymentBAL.EFTDataCount(refno);

                            cnt1 = new DataTable();
                            cnt1 = objEPaymentBAL.EFTAdvanceCount(refno);

                            if (cnt.Rows.Count > 0)
                            {
                                DataRow gvrow1 = cnt.Rows[0];
                                status = gvrow1["LASTPAYMENTSTATUS"].ToString();
                                status1 = gvrow1["PAYMENTSTATUS1"].ToString();
                                status2 = gvrow1["PAYMENTSTATUS2"].ToString();
                                status3 = gvrow1["PAYMENTSTATUS3"].ToString();
                                status4 = gvrow1["PAYMENTSTATUS4"].ToString();
                                status5 = gvrow1["PAYMENTSTATUS5"].ToString();

                                if (status.Equals("PAID"))
                                {
                                    if (status5.ToString().Length > 2)
                                    {
                                        objEPaymentBAL.UpdateConfirmNETDetails("NET5", refno, eftstatus);
                                    }
                                    else if (status4.ToString().Length > 2)
                                    {
                                        objEPaymentBAL.UpdateConfirmNETDetails("NET4", refno, eftstatus);
                                    }
                                    else if (status3.ToString().Length > 2)
                                    {
                                        objEPaymentBAL.UpdateConfirmNETDetails("NET3", refno, eftstatus);
                                    }
                                    else if (status2.ToString().Length > 2)
                                    {
                                        objEPaymentBAL.UpdateConfirmNETDetails("NET2", refno, eftstatus);
                                    }
                                    else if (status1.ToString().Length > 2)
                                    {
                                        objEPaymentBAL.UpdateConfirmNETDetails("NET1", refno, eftstatus);
                                    }
                                }
                                else
                                {
                                    if (status5.ToString().Length > 2)
                                    {
                                        objEPaymentBAL.UpdateConfirmNETDetails("NET5", refno, eftstatus);
                                    }
                                    else if (status4.ToString().Length > 2)
                                    {
                                        objEPaymentBAL.UpdateConfirmNETDetails("NET4", refno, eftstatus);
                                    }
                                    else if (status3.ToString().Length > 2)
                                    {
                                        objEPaymentBAL.UpdateConfirmNETDetails("NET3", refno, eftstatus);
                                    }
                                    else if (status2.ToString().Length > 2)
                                    {
                                        objEPaymentBAL.UpdateConfirmNETDetails("NET2", refno, eftstatus);
                                    }
                                    else if (status1.ToString().Length > 2)
                                    {
                                        objEPaymentBAL.UpdateConfirmNETDetails("NET1", refno, eftstatus);
                                    }
                                }
                            }

                            else if (cnt2.Rows.Count > 0)
                            {
                                if (EFT5.ToString().Length < 3)
                                {
                                    objEPaymentBAL.UpdateEFTdataCount("", "CANCELLED", refno);
                                }
                                else
                                {
                                    Lblmsg.Text = "We Can Add Payment Faliure Max 5 time Only.";
                                }
                            }
                            else if (cnt1.Rows.Count > 0)
                            {
                                DataRow gvrow2 = cnt1.Rows[0];
                                string laststatus = gvrow2["LASTPAYMENTSTATUS"].ToString();
                                string laststatus1 = gvrow2["ADVSTATUS1"].ToString();
                                string laststatus2 = gvrow2["ADVSTATUS2"].ToString();
                                string laststatus3 = gvrow2["ADVSTATUS3"].ToString();
                                string laststatus4 = gvrow2["ADVSTATUS4"].ToString();
                                string laststatus5 = gvrow2["ADVSTATUS5"].ToString();

                                if (laststatus.Equals("PAID"))
                                {
                                    if (laststatus5.ToString().Length > 2)
                                    {
                                        objEPaymentBAL.UpdateConfirmLastPaymentDetails("ADV5", eftstatus, refno);
                                    }
                                    else if (laststatus4.ToString().Length > 2)
                                    {
                                        objEPaymentBAL.UpdateConfirmLastPaymentDetails("ADV4", eftstatus, refno);
                                    }
                                    else if (laststatus3.ToString().Length > 2)
                                    {
                                        objEPaymentBAL.UpdateConfirmLastPaymentDetails("ADV3", eftstatus, refno);
                                    }
                                    else if (laststatus2.ToString().Length > 2)
                                    {
                                        objEPaymentBAL.UpdateConfirmLastPaymentDetails("ADV2", eftstatus, refno);
                                    }
                                    else if (laststatus1.ToString().Length > 2)
                                    {
                                        objEPaymentBAL.UpdateConfirmLastPaymentDetails("ADV1", eftstatus, refno);
                                    }
                                }
                                else
                                {
                                    if (laststatus5.ToString().Length > 2)
                                    {
                                        objEPaymentBAL.UpdateConfirmLastPaymentDetails("ADV5", eftstatus, refno);
                                    }
                                    else if (laststatus4.ToString().Length > 2)
                                    {
                                        objEPaymentBAL.UpdateConfirmLastPaymentDetails("ADV4", eftstatus, refno);
                                    }
                                    else if (laststatus3.ToString().Length > 2)
                                    {
                                        objEPaymentBAL.UpdateConfirmLastPaymentDetails("ADV3", eftstatus, refno);
                                    }
                                    else if (laststatus2.ToString().Length > 2)
                                    {
                                        objEPaymentBAL.UpdateConfirmLastPaymentDetails("ADV2", eftstatus, refno);
                                    }
                                    else if (laststatus1.ToString().Length > 2)
                                    {
                                        objEPaymentBAL.UpdateConfirmLastPaymentDetails("ADV1", eftstatus, refno);
                                    }
                                }
                            }
                            FillPaymentData();
                            if (EFT5.ToString().Length < 3)
                            {
                                Lblmsg.Text = "Payment Failue Data for refid " + refno + " has been Updated.";
                            }
                            TxtConfRem.Text = "";
                            TxtEFTID.Text = "";
                            txtFromDate.Value = "";
                            TxtMin.Text = "";
                            ddlhour.ClearSelection();
                            ddlampm.ClearSelection();
                        }
                        catch (Exception ex)
                        {
                            //Added by Karthick Hiding error log from user on 16/03/2016
                            Lblmsg.Text = Err_Text;
                            appErr.Err_Log_Write("BtnConfYes_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
                        }
                    }
                }
                else
                {
                    Lblmsg.Text = " Not valid Refno.";
                }
            }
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
        finally
        {
            objEPaymentFailureBO = null;
            objEPaymentBAL = null;
            if (cnt2 != null) { cnt2.Dispose(); }
            if (cnt != null) { cnt.Dispose(); }
            if (cnt1 != null) { cnt1.Dispose(); }
            if (dt != null) dt.Dispose();
        }
    }

    protected void GridEFTData_OnRowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                //string refno = e.Row.Cells[1].Text.Trim().Replace("&nbsp;", "");

                //HyperLink hLink = (HyperLink)e.Row.Cells[2].Controls[0];
                //hLink.Attributes.Add("Onclick", "javascript:return LoadHistory('" + refno + "');");

                HyperLink hLink = (HyperLink)e.Row.Cells[6].Controls[0];
                hLink.NavigateUrl = QueryStringModule.Encrypt(hLink.NavigateUrl);
            }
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
    #endregion

    #region PRIVATE METHODS

    private void FillPaymentData()
    {
        objEPaymentBAL = new EPaymentBAL();
        DataTable Gdt = null;
        string entitycode = Convert.ToString(Session["entitycode"]);
        string condquery = "";
        int ProvoiderIndex = DdlProvider.SelectedIndex;
        string Provoider = DdlProvider.SelectedValue.Trim();
        string UserZoneGroupAffEnable = Convert.ToString(Session["UserZoneGroupAff"]);
        string userid = Convert.ToString(Session["userid"]);
        try
        {
            if (ProvoiderIndex > 0)
            {
                condquery = " AND HOSPCODE=? ";
            }
            condquery += Convert.ToString(ViewState["condquery"]);
            Gdt = new DataTable();
            if (UserZoneGroupAffEnable == "Y")
            {
                Gdt = objEPaymentBAL.CashlessEftFailureInbox(entitycode, userid, string.Empty, Provoider);
            }
            else
            {
                Gdt = objEPaymentBAL.FillPaymentData(entitycode, condquery, ProvoiderIndex, Provoider, UserZoneGroupAffEnable, userid);
            }
            string Cachekey = "PayerEFTFAILIbx_" + Session.SessionID;
            Cache.Insert(Cachekey, Gdt, null, DateTime.MaxValue, TimeSpan.FromMinutes(cachexp));
            if (Gdt.Rows.Count < 1)
            {
                Lblmsg.Text = "There is no Item to Show.";
            }
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("FillPaymentData ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
        finally
        {
            if (Gdt != null) { Gdt.Dispose(); }
            objEPaymentBAL = null;
        }
    }

    private string IfEFTFileChecked()
    {
        string refno = "";
        bool isChecked = false;
        GridViewRow row = null;
        for (int i = 0; i < GridEFTData.Rows.Count; i++)
        {
            row = GridEFTData.Rows[i];
            isChecked = ((System.Web.UI.WebControls.CheckBox)row.FindControl("chkSelect")).Checked;
            if (isChecked)
            {
                refno = row.Cells[1].Text.Trim();
                ViewState["billamont"] = row.Cells[5].Text.Trim();
                ViewState["hospcode"] = GridEFTData.DataKeys[i].Values[0];
                ViewState["netpayeble"] = row.Cells[7].Text.Trim();
                ViewState["EFTSTATUS"] = row.Cells[14].Text.Trim();
                Control c = row.Cells[6].Controls[0];
                HyperLink hl = new HyperLink();
                hl = (HyperLink)c;
                ViewState["EFTFILEID1"] = hl.Text;

                break;
            }
        }
        return refno;
    }

    private void CreateCheckedClaims()
    {
        DataTable dt = null;
        try
        {
            string Cachekey = "PayerEFTFAILIbx_" + Session.SessionID;
            if (Cache[Cachekey] == null)
            {
                FillPaymentData();
            }
            dt = new DataTable();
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
            if (dt != null) { dt.Dispose(); }
        }
    }

    protected void btnCashelessSearch_Click(object sender, EventArgs e)
    {

        DataTable dt = null;
        objEPaymentBAL = new EPaymentBAL();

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
        string failureStatus = ddlFailureStatus.SelectedValue.Trim();

        try
        {

            if (FinalValidation_Search())
            {
                dt = objEPaymentBAL.CashlessEftFailureSearch(entitytype, entitycode, userId, refno, userName, urnNo, eftFileId, eftFileName, createdBy, confirmBy, Zone, Provider, paymentStatus, failureStatus);
                string Cachekey = "PayerEFTFAILIbx_" + Session.SessionID;
                Cache.Insert(Cachekey, dt, null, DateTime.MaxValue, TimeSpan.FromMinutes(5));
                if (dt.Rows.Count < 1)
                {
                    Lblmsg.Text = "There is no Item to Show.";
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

    private bool FinalValidation_Search()
    {
        HelperBAL ObjHelperBAL = new HelperBAL();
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
        string failureStatus = ddlFailureStatus.SelectedValue.Trim();

        if (!((userName.Length > 2) || (refno.Length > 2) || (urnNo.Length > 2) || (eftFileId.Length > 2) || (eftFileName.Length > 2) || (createdBy.Length > 2) || (confirmBy.Length > 2) || (DdlProvider.SelectedIndex > 0) || (ddlZone.SelectedIndex > 0) || (paymentStatus.Length > 2) || (failureStatus.Length > 2)))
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

        return true;
    }

protected void BtnReprocess_Click(object sender, EventArgs e)
    {
        objEPaymentFailureBO = new EPaymentFailureBO();
        objEPaymentBAL = new EPaymentBAL();        
        DataTable dt = null;
        DataTable EftdDt = null;
        DataTable Gdt = null;
        DataTable Dt = null;
        string UserId = Convert.ToString(Session["userid"]);
        string[] attactFilesArr = null;
        int noOfEftfiles = 0;
        string massage = "";
        string message1 = "";
        int EftEntryCnt = 200;
        objPayerEFTBankCode = new PayerEFTBankCode();
        string strh2hmapping = "";
        try
        {
          
            string UserZoneGroupAffEnable = Convert.ToString(Session["UserZoneGroupAff"]);
            string entitycode = Session["entitycode"].ToString();
            Gdt = new DataTable();
            Gdt = ObjPayerBankAccountBAL.SelectMemberBankInformation(entitycode, UserId, UserZoneGroupAffEnable);

            if (Gdt.Rows.Count > 0)
            {
                string eftrefid = Convert.ToString(Session["entitycode"]) + Convert.ToString(Gdt.Rows[0].ItemArray.GetValue(0)) + "EFT";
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
                strh2hmapping = Convert.ToString(Gdt.Rows[0].ItemArray.GetValue(12));
                string refnos = "";
                CreateCheckedClaims();
                string Cachekey = "PayerEFTFAILIbx_" + Session.SessionID;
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
                EftdDt = objMemberClaimEPaymentBAL.FillMemberBankAccountInfo_KMB(entitycode, refnos, string.Empty);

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
                    string cur_paymentStatus = string.Empty;

                    attactFilesArr = objPayerEFTBankCode.EFTCreation_KMB("IP", "create", string.Empty, EftdDt, entitycode, EftEntryCnt, payeraccno, payerbank, payer_bankcode, Payer_IFSCCODE, "CP", UserId, TpaEmail, strh2hmapping, out massage);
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
                            ObjEPaymentBAL.TdsExemptionCalculation(arrRefno[i].ToString(), Convert.ToString(Session["entitycode"]), "");
                        }
                    }
                }
                if (isDiscard)
                {
                    message1 += "<br>" + Convert.ToString(totalcount - actualCreatecnt) + " Claims has been Discarded as bank account for the same is not Created.";
                }
                FillPaymentData();
                Lblmsg.Text = message1;
            }
            else
            {
                Lblmsg.Text = "Please Add the Payer Bank Account Details and Create the EFT File...";
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("BtnReprocess_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("BtnReprocess_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
        finally
        {
            objEPaymentFailureBO = null;
            objEPaymentBAL = null;

            if (dt != null) dt.Dispose();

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
    #endregion
}
