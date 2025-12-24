using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web;
using System.Configuration;

public partial class Payer_FM_Refund : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    string EFTFileLoc = ConfigurationManager.AppSettings["pgfilelocation"] + @"\";
    int inboxsize = 50;
    int cachexp = 10;
    NewEntityBAL EntityBAL = null;
    EPaymentBAL objEPaymentBAL = null;
    EPaymentRefundBO RefundBO = null;
    BanksBAL BankBAL = null;
    #endregion

    #region EVENT METHODS
    protected void Page_Load(object sender, EventArgs e)
    {
        BankBAL = new BanksBAL();
        try
        {
            if (Session["userid"] == null)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "popup_window=window.open('../hConnect/LoginPPN.aspx','_top','menubar=1,scrollbars=1,resizable=1');", true);
            }
            else
            {
                ObjectDataSource1.SelectMethod = "Select";
                ObjectDataSource1.TypeName = "FM_RefundGV";
                GVRefundData.DataSourceID = "ObjectDataSource1";
                TxtReqRefund.Attributes.Add("OnKeyPress", "javascript:return txtvalidate(event);");
                TxtReqRefund.Attributes.Add("onpaste", "javascript:return txtvalidate(event);");
                TxtNetRefund.Attributes.Add("OnKeyPress", "javascript:return txtvalidate(event);");
                TxtNetRefund.Attributes.Add("onpaste", "javascript:return txtvalidate(event);");
                TxtRefundST.Attributes.Add("OnKeyPress", "javascript:return txtvalidate(event);");
                TxtRefundST.Attributes.Add("onpaste", "javascript:return txtvalidate(event);");
                Lblmsg.Text = "";
                if (!IsPostBack)
                {
                    TxtMin.Attributes.Add("OnChange", "javascript:return ValidateMinute();");
                    string entitytype = Session["entitytype"].ToString();
                    ViewState["isShowBtnEFT"] = false;

                    string entitycode = Convert.ToString(Session["entitycode"]);
                    string cachekey = entitycode + "_AFF";
                    if (Cache[cachekey] == null)
                    {
                        EntityBAL = new NewEntityBAL();
                        EntityBAL.getAffEntities(entitycode, entitytype);
                    }
                    DataTable hospDT = (DataTable)Cache[cachekey];
                    DdlProvider.DataSource = hospDT;
                    DdlProvider.DataTextField = Convert.ToString(hospDT.Columns[1]);
                    DdlProvider.DataValueField = Convert.ToString(hospDT.Columns[0]);
                    hospDT.DefaultView.Sort = Convert.ToString(hospDT.Columns[1].ColumnName);
                    DdlProvider.DataBind();
                    DdlProvider.Items.Insert(0, "Select Provider");
                    DdlProvider.Items[0].Value = "0";
                    if (Application["AllBank"] == null)
                    {
                        Application["AllBank"] = BankBAL.GetALLBank();
                    }
                    DataTable hospDT1 = (DataTable)Application["AllBank"];
                    DdlBank.DataSource = hospDT1;
                    DdlBank.DataTextField = Convert.ToString(hospDT1.Columns["ENTITYNAME"]);
                    DdlBank.DataValueField = Convert.ToString(hospDT1.Columns["ENTITYCODE"]);
                    DdlBank.DataBind();
                    DdlBank.Items.Insert(0, "Select Bank");
                    DdlBank.Items[0].Value = "0";

                    ViewState["searchquery"] = "";
                    ViewState["condquery"] = " AND STATUS='UNPAID' ";
                    FillRefundData();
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
            BankBAL = null;       
        }
    }   
    
    protected void Btnsearch_Click(object sender, EventArgs e)
    {
        DataTable dt = null;
        objEPaymentBAL = new EPaymentBAL();
        try
        {
            string searchstr = Textsearch.Text.Trim().ToUpper();
            if (searchstr.Length > 2)
            {
                string entitycode = Session["entitycode"].ToString();
                string entitytype = Session["entitytype"].ToString();
                string condquery = "";
                string refundsql = "";
                string datequery = "";
                string Provoider = DdlProvider.SelectedValue.Trim();
                int ProvoiderIndex = DdlProvider.SelectedIndex;
                string searchquery = "";

                if (ProvoiderIndex > 0)
                {
                    condquery = " AND HOSPCODE=? ";
                }

                if (searchstr.Length > 2)
                {
                    searchquery = " AND (UPPER(refnoadvance) LIKE '%'+?+'%' OR UPPER(refnomultiple) LIKE '%'+?+'%' OR UPPER(refno) LIKE '%'+?+'%'  OR UPPER(ENTITYNAME) LIKE '%'+?+'%' OR UPPER(PR_NAME) LIKE '%'+?+'%' OR UPPER(PR_TPAID) LIKE '%'+?+'%'  OR UPPER(status) LIKE '%'+?+'%' OR UPPER(paymentstatus) LIKE '%'+?+'%' OR UPPER(PAY_STATUS) LIKE '%'+?+'%' )";// order by CLAIMPROTIME desc";
                }
                dt = new DataTable();
                dt = objEPaymentBAL.FillRefundSearchDetails(entitycode, condquery, searchquery, searchstr, ProvoiderIndex, Provoider);
                try
                {
                    string Cachekey = "FM_RefundMIS_" + Session.SessionID;
                    Cache.Insert(Cachekey, dt, null, DateTime.MaxValue, TimeSpan.FromMinutes(cachexp));
                    if (dt.Rows.Count < 1)
                    {
                        Lblmsg.Text = "There is no Item to Show !!";
                    }
                }
                catch (Exception ex)
                {
                    Lblmsg.Text = "There seems to be an exception !!";
                }
            }
            else
            {
                Lblmsg.Text = "Please Enter Atleast 3 Characters to Start Search !!";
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
            if (dt != null)
            {
                dt.Dispose();
            }
        }
    }

    protected void GVRefundData_OnRowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                string refno = e.Row.Cells[1].Text.Trim().Replace("&nbsp;", "");
                HyperLink hLink = (HyperLink)e.Row.Cells[2].Controls[0];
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

    protected void GVRefundData_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        try
        {
            string cachkey = "FM_RefundMIS_" + Session.SessionID;
            if (Cache[cachkey] == null)
            {
                FillRefundData();
            }
            GVRefundData.PageIndex = e.NewPageIndex;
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

    protected void DdlProvider_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            ViewState["searchquery"] = "";
            ViewState["condquery"] = "";
            FillRefundData();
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

    protected void BtnCancelled_Click(object sender, EventArgs e)
    {
        try
        {
            ViewState["searchquery"] = "";
            ViewState["condquery"] = " AND STATUS='CANCELLED' ";
            FillRefundData();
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
            ViewState["condquery"] = " AND STATUS='PAID' ";
            FillRefundData();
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
            ViewState["condquery"] = " AND (STATUS='UNPAID') ";
            FillRefundData();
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

    protected void BtnConfirmPay_Click(object sender, EventArgs e)
    {
    }

    protected void BtnCancel_Click(object sender, EventArgs e)
    {
    }

    protected void BtnCancelYes_Click(object sender, EventArgs e)
    {
          objEPaymentBAL = new EPaymentBAL();
          DataTable dt = null;
        try
        {         
            string refno = IfMemeberselected();
            string pname = Convert.ToString(ViewState["pname"]);
            string refundconfrem = Convert.ToString(ViewState["refundconfrem"]);
            string hid = Convert.ToString(ViewState["hid"]);
            string refundcancelrem = Convert.ToString(ViewState["refundcancelrem"]);
            string reqrefundremarks = Convert.ToString(ViewState["reqremarks"]);
            string entitycode = Session["entitycode"].ToString();
            string countquery = "";
            if (refno.Length > 3)
            {
                string cancelremarks = TxtCancelremarks.Text.Trim();
                if (cancelremarks.Length > 500)
                {
                    cancelremarks = cancelremarks.Substring(0, 500);
                }
                string Status = "CANCELLED";
                string UserId = Convert.ToString(Session["userid"]);


                dt = new DataTable();
                dt = objEPaymentBAL.LoadPayerRefundData(refno);

                if (dt.Rows.Count > 0)
                {

                    if (hid == "1" && refundcancelrem.Length < 1 && refundconfrem.Length < 1)
                    {
                        objEPaymentBAL.BtnCancelYes(hid, UserId, cancelremarks, Status, refno);
                        FillRefundData();
                    }
                    else if (hid == "2" && refundcancelrem.Length < 1 && refundconfrem.Length < 1)
                    {
                        objEPaymentBAL.BtnCancelYes(hid, UserId, cancelremarks, Status, refno);
                        FillRefundData();
                    }
                    else if (hid == "3" && refundcancelrem.Length < 1 && refundconfrem.Length < 1)
                    {

                        objEPaymentBAL.BtnCancelYes(hid, UserId, cancelremarks, Status, refno);
                        FillRefundData();
                    }
                    else if (hid == "4" && refundcancelrem.Length < 1 && refundconfrem.Length < 1)
                    {

                        objEPaymentBAL.BtnCancelYes(hid, UserId, cancelremarks, Status, refno);
                        FillRefundData();
                    }
                    else if (hid == "5" && refundcancelrem.Length < 1 && refundconfrem.Length < 1)
                    {
                        objEPaymentBAL.BtnCancelYes(hid, UserId, cancelremarks, Status, refno);
                        FillRefundData();
                    }
                    else
                    {
                        Lblmsg.Text = "You cannot Cancel the Refund Amount for " + pname + " because the Refund Amount is already paid !!! ";
                    }
                    FillRefundData();
                }
                else
                {
                    Lblmsg.Text = "This Case is not yet Initiated for Refund!!!";
                }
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
        finally
        {
            if (dt != null)
            {
                dt.Dispose();
            }
             objEPaymentBAL = null;
        }
    }      
    
    protected void BtnConfirmRefundReq_Click(object sender, EventArgs e)
    {
        DataTable dt = null;
        try
        {
            string refno = IfMemeberselected();
            string countquery = "";
            string entitycode = Session["entitycode"].ToString();
            string paidamt = Convert.ToString(ViewState["PAIDAMT"]);
            string providercode = Convert.ToString(ViewState["provider"]);
            string chkrefnoexist = Convert.ToString(ViewState["chkrefnoexist"]);
            string laststatus = Convert.ToString(ViewState["status"]);
            string pname = Convert.ToString(ViewState["pname"]);
            string userid = Convert.ToString(Session["userid"]);
            if (refno.Length > 3)
            {
                objEPaymentBAL = new EPaymentBAL();
                dt = new DataTable();
                dt = objEPaymentBAL.LoadPayerRefundData(refno);
                string refundremarks = TxtRefundReason.Text.Trim();
                if (refundremarks.Length > 500)
                {
                    refundremarks = refundremarks.Substring(0, 500);
                }
                string sql = "";
                if (dt.Rows.Count > 0)
                {

                    RefundBO = new EPaymentRefundBO();
                    try
                    {
                        if (TxtReqRefund.Text.Trim() != "")
                        {
                            RefundBO.Refundreqamt = Convert.ToDouble(TxtReqRefund.Text.Trim());
                        }
                        else
                        {
                            RefundBO.Refundreqamt = 0;
                        }
                        RefundBO.Reqremarks = refundremarks;
                        if (paidamt != "")
                        {
                            RefundBO.Paidamt = Convert.ToDouble(paidamt); ;
                        }
                        else
                        {
                            RefundBO.Paidamt = 0;
                        }
                        RefundBO.Reqby = userid;
                        RefundBO.Bankcode = "";
                        RefundBO.Eftcheckno = "";
                        RefundBO.Eftchecktime = "";

                        if (RefundBO.Refundreqamt == null)
                        {
                            RefundBO.Refundreqamt = 0;
                        }
                        if (RefundBO.Refundedst == null)
                        {
                            RefundBO.Refundedst = 0;
                        }
                        RefundBO.Refundconfrem = "";
                        RefundBO.Refundconfby = "";
                        RefundBO.Refundconftime = "";
                        RefundBO.Refundtstatus = "UNPAID";
                        if (TxtReqRefund.Text.Trim() != "")
                        {
                            RefundBO.Refundreqamt2 = Convert.ToDouble(TxtReqRefund.Text.Trim());
                        }
                        else
                        {
                            RefundBO.Refundreqamt2 = 0;
                        }

                        RefundBO.Reqremarks2 = refundremarks;
                        RefundBO.Paidamt2 = RefundBO.Paidamt;
                        RefundBO.Reqby2 = userid;
                        RefundBO.Refno = refno;
                        DataRow gvrow = dt.Rows[0];
                        string HID = gvrow["HID"].ToString();
                        if (HID == "1" && laststatus == "PAID")
                        {

                            objEPaymentBAL.ConfirmRefundReq(HID, RefundBO);
                        }
                        else if (HID == "2" && laststatus == "PAID")
                        {
                            objEPaymentBAL.ConfirmRefundReq(HID, RefundBO);
                        }
                        else if (HID == "3" && laststatus == "PAID")
                        {
                            objEPaymentBAL.ConfirmRefundReq(HID, RefundBO);
                        }
                        else if (HID == "4" && laststatus == "PAID")
                        {
                            objEPaymentBAL.ConfirmRefundReq(HID, RefundBO);
                        }
                        else
                        {
                            Lblmsg.Text = "You cannot Request Refund for " + pname + " because earlier refund amount is not yet paid ";
                        }
                    }
                    catch (Exception Ex)
                    {
                        Lblmsg.Text = Ex.ToString();
                    }
                    finally
                    {
                        objEPaymentBAL = null;
                        RefundBO = null;
                    }
                }
                else
                {
                    objEPaymentBAL = new EPaymentBAL();
                    RefundBO = new EPaymentRefundBO();
                    string Status = "UNPAID";
                    try
                    {
                        RefundBO.Providercode = providercode;
                        RefundBO.Hid =1;
                        if (TxtReqRefund.Text.Trim() != "")
                        {
                            RefundBO.Refundreqamt = Convert.ToDouble(TxtReqRefund.Text.Trim());
                        }
                        else
                        {
                            RefundBO.Refundreqamt = 0;
                        }
                        RefundBO.Reqremarks = refundremarks;
                        if (paidamt != "")
                        {
                            RefundBO.Paidamt = Convert.ToDouble(paidamt); ;
                        }
                        else
                        {
                            RefundBO.Paidamt = 0;
                        }
                        RefundBO.Reqby = userid;
                        RefundBO.Refundtstatus = Status;
                        RefundBO.Refundreqamt1 = RefundBO.Refundreqamt;
                        RefundBO.Reqremarks1 = refundremarks;
                        RefundBO.Paidamt1 = RefundBO.Paidamt;
                        RefundBO.Reqby1 = userid;
                        RefundBO.Refundtstatus1 = Status;
                        RefundBO.Refno = refno;
                        objEPaymentBAL.InsertConfirmRefundReq(RefundBO);
                        Lblmsg.Text = "Refund Amount for " + pname + " has been Initiated !!! ";
                        FillRefundData();
                    }
                    catch (Exception Ex)
                    {
                        Lblmsg.Text = Ex.ToString();
                    }
                    finally
                    {
                        objEPaymentBAL = null;
                        RefundBO = null;
                    }
                }

            }
            else
            {
                Lblmsg.Text = "Please Select a Member !!";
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
        finally
        {
            if (dt != null)
            {
                dt.Dispose();
            }
        }

    }

    protected void BtnConfYes_Click(object sender, EventArgs e)
    {
        DataTable dt5 = null;
        DataTable dt1 = null;
        try
        {   long result = 0;
            double TDS = 0;
            string refno = IfMemeberselected();
            string countquery = "";
            double ST = 0;
            double CLAIMAPPAMOUNT = 0;
            double netpayble1 = 0;
            double refundconfamt = 0;
            if (Int64.TryParse(Convert.ToString(ViewState["ST"]), out result))
            {
                ST = Convert.ToDouble(ViewState["ST"]);
            }
            if (Int64.TryParse(Convert.ToString(ViewState["TDS"]), out result))
            {
                TDS = Convert.ToDouble(ViewState["TDS"]);
            }
            if (Int64.TryParse(Convert.ToString(ViewState["CLAIMAPPAMOUNT"]), out result))
            {
                CLAIMAPPAMOUNT = Convert.ToDouble(ViewState["CLAIMAPPAMOUNT"]);
            }
            if (Int64.TryParse(Convert.ToString(ViewState["PAIDAMT"]), out result))
            {
                netpayble1 = Convert.ToDouble(ViewState["PAIDAMT"]);
            }
            string paymentstatus = "";
            string pname = Convert.ToString(ViewState["pname"]);
            string hid = Convert.ToString(ViewState["hid"]);
            string refundedamt = Convert.ToString(ViewState["refundedamt"]);
            string userid = Convert.ToString(Session["userid"]);
            string flag = Convert.ToString(ViewState["FLAG"]);
            string PAY_STATUS = Convert.ToString(ViewState["PAY_STATUS"]);
            string refundstatus = Convert.ToString(ViewState["status"]);            
            double netpayble = 0;
            if (refno.Length > 3)
            {
                objEPaymentBAL = new EPaymentBAL();
                dt5 = new DataTable();
                dt5 = objEPaymentBAL.LoadPayerRefundData(refno);
                if (dt5.Rows.Count > 0)
                {
                    string eftdatetime = txtFromDate.Value.Trim() + " " + ddlhour.SelectedValue + ":" + TxtMin.Text.Trim() + " " + ddlampm.SelectedItem.Text;
                    string entitycode = Session["entitycode"].ToString();
                    if (Int64.TryParse(Convert.ToString(TxtNetRefund.Text.Trim()), out result))
                    {
                        refundconfamt = Convert.ToDouble(TxtNetRefund.Text.Trim());
                    }
                    if (refundconfamt < netpayble1)
                    {
                        netpayble = netpayble1 - refundconfamt;
                        paymentstatus = Convert.ToString(ViewState["PAY_STATUS"]);
                    }
                    else
                    {
                        netpayble = (CLAIMAPPAMOUNT + ST) - TDS;
                        paymentstatus = "UNPAID";
                    }

                    string confirmremarks = TxtConfRem.Text.Trim();
                    if (confirmremarks.Length > 500)
                    {
                        confirmremarks = confirmremarks.Substring(0, 500);
                    }
                    string sql = "";

                    double netamt = 0;
                    if (netpayble != null)
                    {
                        netamt = Convert.ToDouble(netpayble);
                    }
                    RefundBO = new EPaymentRefundBO();
                    RefundBO.Bankcode = DdlBank.SelectedValue.Trim();
                    RefundBO.Eftcheckno = TxtEFTID.Text.Trim();
                    RefundBO.Eftchecktime = eftdatetime;
                    if (TxtNetRefund.Text.Trim() != "")
                    {
                        RefundBO.Refundedamt = Convert.ToDouble(TxtNetRefund.Text.Trim());
                    }
                    else
                    {
                        RefundBO.Refundedamt = 0;
                    }

                    if (TxtRefundST.Text.Trim() != "")
                    {
                        RefundBO.Refundedst = Convert.ToDouble(TxtRefundST.Text.Trim());
                    }
                    else
                    {
                        RefundBO.Refundedst = 0;
                    }
                    RefundBO.Refundconfrem = confirmremarks;
                    RefundBO.Refundconfby = userid;
                    RefundBO.Refundconftime = eftdatetime;
                    RefundBO.Refundtstatus = "PAID";
                    RefundBO.Refno = refno;

                    if (hid == "1" && refundedamt.Length < 1)
                    {
                        if (refundconfamt <= netpayble1)
                        {

                            objEPaymentBAL.UpdatefundDetails(RefundBO);

                            if (flag == "1" && PAY_STATUS == "PAID")
                            {
                                objEPaymentBAL.UpdateEFTMultipleDetails(netamt, paymentstatus, refno);
                            }
                            else if (flag == "2" && PAY_STATUS == "PAID")
                            {
                                objEPaymentBAL.UpdateEFTDataDetails(netamt, paymentstatus, refno);
                            }

                            else if (flag == "3" && PAY_STATUS == "PAID")
                            {
                                objEPaymentBAL.UpdateEFTadvance(netamt, paymentstatus, refno);
                            }
                        }
                        else
                        {
                            Lblmsg.Text = "You cannot Request Refund for " + pname + " because Confirmed Refund Amount is greater than Netpayable ";

                        }
                    }
                    else if (hid == "2" && refundedamt.Length < 1)
                    {
                        if (refundconfamt <= netpayble1)
                        {
                            RefundBO.Bankcode2 = RefundBO.Bankcode;
                            RefundBO.Eftcheckno2 = RefundBO.Eftcheckno;
                            RefundBO.Eftchecktime2 = RefundBO.Eftchecktime;
                            RefundBO.Refundedamt2 = RefundBO.Refundedamt;
                            RefundBO.Refundedst2 = RefundBO.Refundedst;
                            RefundBO.Refundconfrem2 = RefundBO.Refundconfrem;
                            RefundBO.Refundconfby2 = RefundBO.Refundconfby;
                            RefundBO.Refundconftime2 = RefundBO.Refundconftime;
                            RefundBO.Refundtstatus2 = RefundBO.Refundtstatus;

                            objEPaymentBAL.UpdatefundDetails1(RefundBO);

                            if (flag == "1" && PAY_STATUS == "PAID")
                            {
                                objEPaymentBAL.UpdateEFTMultipleDetails(netamt, paymentstatus, refno);
                            }
                            else if (flag == "2" && PAY_STATUS == "PAID")
                            {
                                objEPaymentBAL.UpdateEFTDataDetails(netamt, paymentstatus, refno);
                            }

                            else if (flag == "3" && PAY_STATUS == "PAID")
                            {
                                objEPaymentBAL.UpdateEFTadvance(netamt, paymentstatus, refno);
                            }
                        }
                        else
                        {
                            Lblmsg.Text = "You cannot Request Refund for " + pname + " because Confirmed Refund Amount is greater than Netpayable ";
                        }
                    }
                    else if (hid == "3" && refundedamt.Length < 1)
                    {
                        if (refundconfamt <= netpayble1)
                        {

                            RefundBO.Bankcode3 = RefundBO.Bankcode;
                            RefundBO.Eftcheckno3 = RefundBO.Eftcheckno;
                            RefundBO.Eftchecktime3 = RefundBO.Eftchecktime;
                            RefundBO.Refundedamt3 = RefundBO.Refundedamt;
                            RefundBO.Refundedst3 = RefundBO.Refundedst;
                            RefundBO.Refundconfrem3 = RefundBO.Refundconfrem;
                            RefundBO.Refundconfby3 = RefundBO.Refundconfby;
                            RefundBO.Refundconftime3 = RefundBO.Refundconftime;
                            RefundBO.Refundtstatus3 = RefundBO.Refundtstatus;
                            objEPaymentBAL.UpdatefundDetails2(RefundBO);

                            if (flag == "1" && PAY_STATUS == "PAID")
                            {
                                objEPaymentBAL.UpdateEFTMultipleDetails(netamt, paymentstatus, refno);
                            }
                            else if (flag == "2" && PAY_STATUS == "PAID")
                            {
                                objEPaymentBAL.UpdateEFTDataDetails(netamt, paymentstatus, refno);
                            }

                            else if (flag == "3" && PAY_STATUS == "PAID")
                            {
                                objEPaymentBAL.UpdateEFTadvance(netamt, paymentstatus, refno);
                            }
                        }
                        else
                        {
                            Lblmsg.Text = "You cannot Request Refund for " + pname + " because Confirmed Refund Amount is greater than Netpayable ";
                        }
                    }
                    else if (hid == "4" && refundedamt.Length < 1)
                    {
                        if (refundconfamt <= netpayble1)
                        {

                            RefundBO.Bankcode4 = RefundBO.Bankcode;
                            RefundBO.Eftcheckno4 = RefundBO.Eftcheckno;
                            RefundBO.Eftchecktime4 = RefundBO.Eftchecktime;
                            RefundBO.Refundedamt4 = RefundBO.Refundedamt;
                            RefundBO.Refundedst4 = RefundBO.Refundedst;
                            RefundBO.Refundconfrem4 = RefundBO.Refundconfrem;
                            RefundBO.Refundconfby4 = RefundBO.Refundconfby;
                            RefundBO.Refundconftime4 = RefundBO.Refundconftime;
                            RefundBO.Refundtstatus4 = RefundBO.Refundtstatus;
                            objEPaymentBAL.UpdatefundDetails3(RefundBO);

                            if (flag == "1" && PAY_STATUS == "PAID")
                            {
                                objEPaymentBAL.UpdateEFTMultipleDetails(netamt, paymentstatus, refno);
                            }
                            else if (flag == "2" && PAY_STATUS == "PAID")
                            {
                                objEPaymentBAL.UpdateEFTDataDetails(netamt, paymentstatus, refno);
                            }

                            else if (flag == "3" && PAY_STATUS == "PAID")
                            {
                                objEPaymentBAL.UpdateEFTadvance(netamt, paymentstatus, refno);
                            }
                        }
                        else
                        {
                            Lblmsg.Text = "You cannot Request Refund for " + pname + " because Confirmed Refund Amount is greater than Netpayable ";
                        }
                    }
                    else if (hid == "5" && refundedamt.Length < 1)
                    {
                        if (refundconfamt <= netpayble1)
                        {
                            RefundBO.Bankcode5 = RefundBO.Bankcode;
                            RefundBO.Eftcheckno5 = RefundBO.Eftcheckno;
                            RefundBO.Eftchecktime5 = RefundBO.Eftchecktime;
                            RefundBO.Refundedamt5 = RefundBO.Refundedamt;
                            RefundBO.Refundedst5 = RefundBO.Refundedst;
                            RefundBO.Refundconfrem5 = RefundBO.Refundconfrem;
                            RefundBO.Refundconfby5 = RefundBO.Refundconfby;
                            RefundBO.Refundconftime5 = RefundBO.Refundconftime;
                            RefundBO.Refundtstatus5 = RefundBO.Refundtstatus;
                            objEPaymentBAL.UpdatefundDetails4(RefundBO);
                            if (flag == "1" && PAY_STATUS == "PAID")
                            {
                                objEPaymentBAL.UpdateEFTMultipleDetails(netamt, paymentstatus, refno);

                            }
                            else if (flag == "2" && PAY_STATUS == "PAID")
                            {
                                objEPaymentBAL.UpdateEFTDataDetails(netamt, paymentstatus, refno);
                            }

                            else if (flag == "3" && PAY_STATUS == "PAID")
                            {
                                objEPaymentBAL.UpdateEFTadvance(netamt, paymentstatus, refno);
                            }
                        }
                        else
                        {
                            Lblmsg.Text = "You cannot Request Refund for " + pname + " because Confirmed Refund Amount is greater than Netpayable ";
                        }
                    }
                    else
                    {
                        Lblmsg.Text = " First Initiate Refund for " + pname;
                    }
                    FillRefundData();
                }
                else
                {
                    Lblmsg.Text = " First Initiate Refund for " + pname;
                }
            }
            else
            {
                Lblmsg.Text = "Please Select a Member !!";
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
        finally
        {
            if (dt1 != null)
            {
                dt1.Dispose();
            }
            if (dt5 != null)
            {
                dt5.Dispose();
            }
        }

    }
    #endregion

    #region PUBLIC METHODS
    private void FillRefundData()
    {
        DataTable dt = null;
        objEPaymentBAL = new EPaymentBAL();
        string entitycode = Session["entitycode"].ToString();
        string entitytype = Session["entitytype"].ToString();
        string condquery = "";
        string searchstr = Textsearch.Text.Trim().ToLower();
        string searchquery = "";
        string Provoider = DdlProvider.SelectedValue.Trim();
        int ProvoiderIndex = DdlProvider.SelectedIndex;

        try
        {
            if (ProvoiderIndex > 0)
            {
                condquery = " AND HOSPCODE=? ";
            }
            condquery += Convert.ToString(ViewState["condquery"]);

            dt = new DataTable();
            dt = objEPaymentBAL.FillRefundData(entitycode, condquery, searchquery, ProvoiderIndex, Provoider);

            string Cachekey = "FM_RefundMIS_" + Session.SessionID;
            Cache.Insert(Cachekey, dt, null, DateTime.MaxValue, TimeSpan.FromMinutes(cachexp));
            if (dt.Rows.Count < 1)
            {
                Lblmsg.Text = "There is no Item to Show !!";
            }
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an exception !!";
        }
        finally
        {
            objEPaymentBAL = null;
            if (dt != null) { dt.Dispose(); }
        }
    }

    private string IfMemeberselected()
    {
        string refno = "";
        bool isChecked = false;
        GridViewRow row = null;
        string Cachekey = "FM_RefundMIS_" + Session.SessionID;
         DataTable dt = null;

        try
        {
            if (Cache[Cachekey] == null)
            {
                FillRefundData();
            }

            dt = new DataTable();
            dt = (DataTable)Cache[Cachekey];
            for (int i = 0; i < GVRefundData.Rows.Count; i++)
            {
                row = GVRefundData.Rows[i];
                isChecked = ((System.Web.UI.WebControls.CheckBox)row.FindControl("chkSelect")).Checked;
                if (isChecked)
                {
                    refno = row.Cells[1].Text.Trim();
                    foreach (DataRow frow in dt.Rows)
                    {
                        if (frow["REFNO"].ToString().Trim().Equals(refno))
                        {
                            ViewState["PAIDAMT"] = frow["netpayble"].ToString();
                            ViewState["chkrefnoexist"] = frow["condchkrefno"].ToString();
                            ViewState["provider"] = frow["HOSPCODE"].ToString();
                            ViewState["status"] = frow["STATUS"].ToString();//status from refund table
                            ViewState["pname"] = frow["pr_name"].ToString();
                            ViewState["hid"] = frow["hid"].ToString();
                            ViewState["refundedamt"] = frow["refundedamt"].ToString();
                            ViewState["paymentstatus"] = frow["paymentstatus"].ToString();//status from eftdata table
                            ViewState["ST"] = frow["ST"].ToString();
                            ViewState["TDS"] = frow["TDS"].ToString();
                            ViewState["CLAIMAPPAMOUNT"] = frow["CLAIMAPPAMOUNT"].ToString();
                            ViewState["refundcancelrem"] = frow["refundcancelrem"].ToString();
                            ViewState["reqremarks"] = frow["reqremarks"].ToString();
                            ViewState["refundconfrem"] = frow["refundconfrem"].ToString();
                            ViewState["FLAG"] = frow["FLAG"].ToString();//checking of the availability of refno in multiple n advance table
                            ViewState["PAY_STATUS"] = frow["PAY_STATUS"].ToString();//combination of status from eftdata,multiple n advance table
                            break;
                        }
                    }
                    break;
                }
            }
        }
        finally
        {
            if (dt != null) dt.Dispose();
        }
        return refno;
    }
    #endregion

}
