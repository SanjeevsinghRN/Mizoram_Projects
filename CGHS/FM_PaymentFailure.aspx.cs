using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.IO;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Payer_FM_PaymentFailure : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    EPaymentFailureBO objEPaymentFailureBO = null;
    EPaymentHCBAL objEPaymentHCBAL = null;
    string EFTFileLoc = ConfigurationManager.AppSettings["pgfilelocation"] + @"\";
    int cachexp = 10;
    NewEntityBAL EntityBAL = null;
    HelperBAL objHelperBAL = null;
    #endregion

    #region EVENT METHODS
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
                ObjectDataSource1.TypeName = "Payer_paymentfailHC";
                GridEFTData.DataSourceID = "ObjectDataSource1";
                Lblmsg.Text = "";
                if (!IsPostBack)
                {
                    TxtMin.Attributes.Add("OnChange", "javascript:return ValidateMinute();");
                    string entitytype = Session["entitytype"].ToString();
                    ViewState["isShowBtnEFT"] = false;
                    string entitycode = Convert.ToString(Session["entitycode"]);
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
                    }

                    FillPaymentData();
                }
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be Network Problem !!";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString();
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
            Lblmsg.Text = "There seems to be Network Problem !!";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString();
        }
    }

    protected void Btnsearch_Click(object sender, EventArgs e)
    {
        DataTable Gdt = null;
        objEPaymentHCBAL = new EPaymentHCBAL();
        string entitycode = Convert.ToString(Session["entitycode"]);
        int ProvoiderIndex = DdlProvider.SelectedIndex;
        string Provoider = DdlProvider.SelectedValue.Trim();
        string searchquery = "";
        string condquery = "";
        string searchstr = Textsearch.Text.Trim().ToUpper();
        try
        {

            if (searchstr.Length > 2)
            {
                searchquery = " AND (UPPER(up.REFNO) LIKE '%'+ ? +'%' OR UPPER(up.EFTFILEID) LIKE '%'+ ? +'%' ) order by APPROVE_TIME desc";
            }
            if (DdlProvider.SelectedIndex > 0)
            {
                condquery = " AND HOSPITAL_CODE=? ";
            }
            Gdt = new DataTable();
            Gdt = objEPaymentHCBAL.FillSearchDetails(entitycode, condquery, searchquery, searchstr, ProvoiderIndex, Provoider);
            string Cachekey = "PayerEFTFAILIbxHC_" + Session.SessionID;
            Cache.Insert(Cachekey, Gdt, null, DateTime.MaxValue, TimeSpan.FromMinutes(cachexp));
            if (Gdt.Rows.Count < 1)
            {
                Lblmsg.Text = "There is no Item to Show !!";
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be Network Problem !!";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString();
        }
        finally
        {
            if (Gdt != null) { Gdt.Dispose(); }
            objEPaymentHCBAL = null;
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
            Lblmsg.Text = "There seems to be Network Problem !!";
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
            if (DdlProvider.SelectedIndex != 0)
            {
                FillPaymentData();
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be Network Problem !!";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString();
        }
    }

    protected void BtnExcel_Click(object sender, EventArgs e)
    {
        DataTable oDt = null;
        DataTable soDt = null;
        string entitytype = "";
        string cachkey = "";
        string strBody = "";
        try
        {
            cachkey = "PayerEFTFAILIbxHC_" + Session.SessionID;
            entitytype = Convert.ToString(Session["entitytype"]);
            objHelperBAL = new HelperBAL();
            if (Cache[cachkey] == null)
            {
                FillPaymentData();
            }
            soDt = (DataTable)Cache[cachkey];
            if (soDt.Rows.Count > 0)
            {
                oDt = soDt.Copy();
                oDt.Columns["REFNO"].ColumnName = "Ref No";
                oDt.Columns["HISTORYID"].ColumnName = "History Id";
                oDt.Columns["HOSPNAME"].ColumnName = "Hospital";
                oDt.Columns["APPROVED_AMOUNT"].ColumnName = "Approved Amt.";
                oDt.Columns["BILLTOT"].ColumnName = "District";
                //oDt.Columns["PR_TPAID"].ColumnName = "Patient Payer Id";
                oDt.Columns["INFORMBY"].ColumnName = "Informed By";
                oDt.Columns["INFORMTIME"].ColumnName = "Information Time";
                oDt.Columns["FAILURE_REASON"].ColumnName = "Payment Failure Reason";
                oDt.Columns["FAILURECANCELREM"].ColumnName = "Failure Cancellation Reason";
                oDt.Columns["FAILURE_ENTRYBY"].ColumnName = "Entered By";
                oDt.Columns["FAILURE_ENTRYBYTIME"].ColumnName = "Entry Time";
                oDt.Columns["FAILURESTATUS"].ColumnName = "Status";

                oDt.Columns.Remove("APPROVE_TIME");
                oDt.Columns.Remove("HOSPITAL_CODE");
                oDt.Columns.Remove("PAYER_CODE");
                oDt.Columns.Remove("EFTFILEID");
                oDt.Columns.Remove("INFORMTIME1");
                oDt.Columns.Remove("FAILURE_ENTRYBYTIME1");
                oDt.Columns.Remove("CHKBOX");
                strBody = objHelperBAL.DataTable2ExcelString(oDt);
            }
            Response.Clear();
            Response.AppendHeader("Content-Type", "application/vnd.ms-excel");
            Response.AppendHeader("Content-disposition", "attachment; filename=FM_PaymentFailure.xls");
            Response.Write(strBody);
            Response.End();
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception.  !!" + ex.ToString();
        }
        finally
        {
            if (oDt != null) oDt.Dispose();
            if (soDt != null) soDt.Dispose();
        }
    }

    protected void BtnCancelYes_Click(object sender, EventArgs e)
    {
        DataTable cnt = null;
        DataTable cnt2 = null;
        DataTable cnt1 = null;
        DataTable dt = null;
        objEPaymentHCBAL = new EPaymentHCBAL();

        try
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
                dt = objEPaymentHCBAL.LoadPayerFailureData(refno);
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
                            objEPaymentHCBAL.UpdateEFTDetails("EFT5", CancelledBy, cancelremarks, refno);
                        }
                        else if (EFT4.ToString().Length > 3)
                        {
                            objEPaymentHCBAL.UpdateEFTDetails("EFT4", CancelledBy, cancelremarks, refno);
                        }
                        else if (EFT3.ToString().Length > 3)
                        {
                            objEPaymentHCBAL.UpdateEFTDetails("EFT3", CancelledBy, cancelremarks, refno);
                        }
                        else if (EFT2.ToString().Length > 3)
                        {
                            objEPaymentHCBAL.UpdateEFTDetails("EFT2", CancelledBy, cancelremarks, refno);
                        }
                        else if (EFT1.ToString().Length > 3)
                        {
                            objEPaymentHCBAL.UpdateEFTDetails("EFT1", CancelledBy, cancelremarks, refno);
                        }

                        Lblmsg.Text = "Payment Cancel failure Data for refno: " + refno + " has been Updated !!";
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('You haven't entered payment failure entry, so you can not cancel!!');", true);
                    }

                    cnt = new DataTable();
                    cnt = objEPaymentHCBAL.EFTMultipleCount(refno);

                    cnt2 = new DataTable();
                    cnt2 = objEPaymentHCBAL.EFTDataCount(refno);

                    cnt1 = new DataTable();
                    cnt1 = objEPaymentHCBAL.EFTAdvanceCount(refno);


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
                                objEPaymentHCBAL.UpdateNETDetails("NET5", refno, eftstatus);
                            }
                            else if (net4.ToString().Length > 3)
                            {
                                objEPaymentHCBAL.UpdateNETDetails("NET4", refno, eftstatus);
                            }
                            else if (net3.ToString().Length > 3)
                            {
                                objEPaymentHCBAL.UpdateNETDetails("NET3", refno, eftstatus);
                            }
                            else if (net2.ToString().Length > 3)
                            {
                                objEPaymentHCBAL.UpdateNETDetails("NET2", refno, eftstatus);
                            }
                            else if (net1.ToString().Length > 3)
                            {
                                objEPaymentHCBAL.UpdateNETDetails("NET1", refno, eftstatus);
                            }
                        }
                        else
                        {
                            if (net5.ToString().Length > 3)
                            {
                                objEPaymentHCBAL.UpdateNETDetails("NET5", refno, eftstatus);
                            }
                            else if (net4.ToString().Length > 3)
                            {
                                objEPaymentHCBAL.UpdateNETDetails("NET4", refno, eftstatus);
                            }
                            else if (net3.ToString().Length > 3)
                            {
                                objEPaymentHCBAL.UpdateNETDetails("NET3", refno, eftstatus);
                            }
                            else if (net2.ToString().Length > 3)
                            {
                                objEPaymentHCBAL.UpdateNETDetails("NET2", refno, eftstatus);
                            }
                            else if (net1.ToString().Length > 3)
                            {
                                objEPaymentHCBAL.UpdateNETDetails("NET1", refno, eftstatus);
                            }
                        }
                    }

                    else if (cnt2.Rows.Count > 0)
                    {
                        objEPaymentHCBAL.UpdateEFTdataCount(EFTid, eftstatus, refno);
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
                                objEPaymentHCBAL.UpdateAdvanceDetails("ADV5", EFTid, eftstatus, refno);
                            }
                            else if (advnet4.ToString().Length > 3)
                            {
                                objEPaymentHCBAL.UpdateAdvanceDetails("ADV4", EFTid, eftstatus, refno);
                            }
                            else if (advnet3.ToString().Length > 3)
                            {
                                objEPaymentHCBAL.UpdateAdvanceDetails("ADV3", EFTid, eftstatus, refno);
                            }
                            else if (advnet2.ToString().Length > 3)
                            {
                                objEPaymentHCBAL.UpdateAdvanceDetails("ADV2", EFTid, eftstatus, refno);
                            }
                            else if (advnet1.ToString().Length > 3)
                            {
                                objEPaymentHCBAL.UpdateAdvanceDetails("ADV1", EFTid, eftstatus, refno);
                            }
                        }
                        else
                        {
                            if (advnet5.ToString().Length > 3)
                            {
                                objEPaymentHCBAL.UpdateAdvanceDetails("ADV5", EFTid, eftstatus, refno);
                            }
                            else if (advnet4.ToString().Length > 3)
                            {
                                objEPaymentHCBAL.UpdateAdvanceDetails("ADV4", EFTid, eftstatus, refno);
                            }
                            else if (advnet3.ToString().Length > 3)
                            {
                                objEPaymentHCBAL.UpdateAdvanceDetails("ADV3", EFTid, eftstatus, refno);
                            }
                            else if (advnet2.ToString().Length > 3)
                            {
                                objEPaymentHCBAL.UpdateAdvanceDetails("ADV2", EFTid, eftstatus, refno);
                            }
                            else if (advnet1.ToString().Length > 3)
                            {
                                objEPaymentHCBAL.UpdateAdvanceDetails("ADV1", EFTid, eftstatus, refno);
                            }
                        }
                    }
                    FillPaymentData();
                    TxtCancelremarks.Text = "";
                }
                catch (Exception ex)
                {
                    Lblmsg.Text = "There seems to be an Exception !!";
                }
            }
            else
            {
                Lblmsg.Text = "Not valid Refno.!!";
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be Network Problem !!";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString();
        }
        finally
        {
            objEPaymentHCBAL = null;
            if (cnt2 != null) { cnt2.Dispose(); }
            if (cnt != null) { cnt.Dispose(); }
            if (cnt1 != null) { cnt1.Dispose(); }
            if (dt != null) dt.Dispose();
        }
    }

    protected void BtnConfYes_Click(object sender, EventArgs e)
    {
        objEPaymentFailureBO = new EPaymentFailureBO();
        objEPaymentHCBAL = new EPaymentHCBAL();
        DataTable cnt = null;
        DataTable cnt2 = null;
        DataTable cnt1 = null;
        DataTable dt = null;

        try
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
                dt = objEPaymentHCBAL.LoadPayerFailureData(refno);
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
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('You have already added payment failure, so you can not add  !!');", true);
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
                                objEPaymentHCBAL.UpdateConfirmEFTDetails("EFT1", objEPaymentFailureBO, FnStatus, "");
                            }
                            else if (EFT2.ToString().Length < 3)
                            {
                                objEPaymentHCBAL.UpdateConfirmEFTDetails("EFT2", objEPaymentFailureBO, FnStatus, "");
                            }
                            else if (EFT3.ToString().Length < 3)
                            {
                                objEPaymentHCBAL.UpdateConfirmEFTDetails("EFT3", objEPaymentFailureBO, FnStatus, "");
                            }
                            else if (EFT4.ToString().Length < 3)
                            {
                                objEPaymentHCBAL.UpdateConfirmEFTDetails("EFT4", objEPaymentFailureBO, FnStatus, "");
                            }
                            else if (EFT5.ToString().Length < 3)
                            {
                                objEPaymentHCBAL.UpdateConfirmEFTDetails("EFT5", objEPaymentFailureBO, FnStatus, "");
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
                            objEPaymentHCBAL.UpdateConfirmEFTDetails("", objEPaymentFailureBO, FnStatus, hospcode);
                        }
                        cnt = new DataTable();
                        cnt = objEPaymentHCBAL.EFTMultipleCount(refno);

                        cnt2 = new DataTable();
                        cnt2 = objEPaymentHCBAL.EFTDataCount(refno);

                        cnt1 = new DataTable();
                        cnt1 = objEPaymentHCBAL.EFTAdvanceCount(refno);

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
                                    objEPaymentHCBAL.UpdateConfirmNETDetails("NET5", refno, eftstatus);
                                }
                                else if (status4.ToString().Length > 2)
                                {
                                    objEPaymentHCBAL.UpdateConfirmNETDetails("NET4", refno, eftstatus);
                                }
                                else if (status3.ToString().Length > 2)
                                {
                                    objEPaymentHCBAL.UpdateConfirmNETDetails("NET3", refno, eftstatus);
                                }
                                else if (status2.ToString().Length > 2)
                                {
                                    objEPaymentHCBAL.UpdateConfirmNETDetails("NET2", refno, eftstatus);
                                }
                                else if (status1.ToString().Length > 2)
                                {
                                    objEPaymentHCBAL.UpdateConfirmNETDetails("NET1", refno, eftstatus);
                                }
                            }
                            else
                            {
                                if (status5.ToString().Length > 2)
                                {
                                    objEPaymentHCBAL.UpdateConfirmNETDetails("NET5", refno, eftstatus);
                                }
                                else if (status4.ToString().Length > 2)
                                {
                                    objEPaymentHCBAL.UpdateConfirmNETDetails("NET4", refno, eftstatus);
                                }
                                else if (status3.ToString().Length > 2)
                                {
                                    objEPaymentHCBAL.UpdateConfirmNETDetails("NET3", refno, eftstatus);
                                }
                                else if (status2.ToString().Length > 2)
                                {
                                    objEPaymentHCBAL.UpdateConfirmNETDetails("NET2", refno, eftstatus);
                                }
                                else if (status1.ToString().Length > 2)
                                {
                                    objEPaymentHCBAL.UpdateConfirmNETDetails("NET1", refno, eftstatus);
                                }
                            }
                        }

                        else if (cnt2.Rows.Count > 0)
                        {
                            objEPaymentHCBAL.UpdateEFTdataCount("", "CANCELLED", refno);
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
                                    objEPaymentHCBAL.UpdateConfirmLastPaymentDetails("ADV5", eftstatus, refno);
                                }
                                else if (laststatus4.ToString().Length > 2)
                                {
                                    objEPaymentHCBAL.UpdateConfirmLastPaymentDetails("ADV4", eftstatus, refno);
                                }
                                else if (laststatus3.ToString().Length > 2)
                                {
                                    objEPaymentHCBAL.UpdateConfirmLastPaymentDetails("ADV3", eftstatus, refno);
                                }
                                else if (laststatus2.ToString().Length > 2)
                                {
                                    objEPaymentHCBAL.UpdateConfirmLastPaymentDetails("ADV2", eftstatus, refno);
                                }
                                else if (laststatus1.ToString().Length > 2)
                                {
                                    objEPaymentHCBAL.UpdateConfirmLastPaymentDetails("ADV1", eftstatus, refno);
                                }
                            }
                            else
                            {
                                if (laststatus5.ToString().Length > 2)
                                {
                                    objEPaymentHCBAL.UpdateConfirmLastPaymentDetails("ADV5", eftstatus, refno);
                                }
                                else if (laststatus4.ToString().Length > 2)
                                {
                                    objEPaymentHCBAL.UpdateConfirmLastPaymentDetails("ADV4", eftstatus, refno);
                                }
                                else if (laststatus3.ToString().Length > 2)
                                {
                                    objEPaymentHCBAL.UpdateConfirmLastPaymentDetails("ADV3", eftstatus, refno);
                                }
                                else if (laststatus2.ToString().Length > 2)
                                {
                                    objEPaymentHCBAL.UpdateConfirmLastPaymentDetails("ADV2", eftstatus, refno);
                                }
                                else if (laststatus1.ToString().Length > 2)
                                {
                                    objEPaymentHCBAL.UpdateConfirmLastPaymentDetails("ADV1", eftstatus, refno);
                                }
                            }
                        }
                        FillPaymentData();
                        Lblmsg.Text = "Payment Failue Data for refid " + refno + " has been Updated !!";
                        TxtConfRem.Text = "";
                        TxtEFTID.Text = "";
                        txtFromDate.Value = "";
                        TxtMin.Text = "";
                        ddlhour.ClearSelection();
                        ddlampm.ClearSelection();
                    }
                    catch (Exception ex)
                    {
                        Lblmsg.Text = "There seems to be an Exception !!";
                    }
                }
            }
            else
            {
                Lblmsg.Text = " Not valid Refno.!!";
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be Network Problem !!";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString();
        }
        finally
        {
            objEPaymentFailureBO = null;
            objEPaymentHCBAL = null;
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
                string refno = e.Row.Cells[1].Text.Trim().Replace("&nbsp;", "");

                //COMMENTED BECAUSE PR_NAME IS NOT PRESENT IN HEALTH CAMP. 
                ////HyperLink hLink = (HyperLink)e.Row.Cells[2].Controls[0];
                ////hLink.Attributes.Add("Onclick", "javascript:return LoadHistory('" + refno + "');");
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be Network Problem !!";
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
        objEPaymentHCBAL = new EPaymentHCBAL();
        DataTable Gdt = null;
        string entitycode = Convert.ToString(Session["entitycode"]);
        string condquery = "";
        int ProvoiderIndex = DdlProvider.SelectedIndex;
        string Provoider = DdlProvider.SelectedValue.Trim();
        try
        {
            if (ProvoiderIndex > 0)
            {
                condquery = " AND HOSPITAL_CODE=? ";
            }
            condquery += Convert.ToString(ViewState["condquery"]);
            Gdt = new DataTable();
            Gdt = objEPaymentHCBAL.FillPaymentData(entitycode, condquery, ProvoiderIndex, Provoider);

            string Cachekey = "PayerEFTFAILIbxHC_" + Session.SessionID;
            Cache.Insert(Cachekey, Gdt, null, DateTime.MaxValue, TimeSpan.FromMinutes(cachexp));
            if (Gdt.Rows.Count < 1)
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
            if (Gdt != null) { Gdt.Dispose(); }
            objEPaymentHCBAL = null;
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
                ViewState["billamont"] = row.Cells[3].Text.Trim();
                ViewState["hospcode"] = GridEFTData.DataKeys[i].Values[0];
                ViewState["netpayeble"] = row.Cells[5].Text.Trim();
                ViewState["EFTSTATUS"] = row.Cells[12].Text.Trim();
                Control c = row.Cells[4].Controls[0];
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
            string Cachekey = "PayerEFTFAILIbxHC_" + Session.SessionID;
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
    #endregion
}
