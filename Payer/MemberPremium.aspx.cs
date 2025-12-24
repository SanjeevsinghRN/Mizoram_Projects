/*'**************************************************************************************************
'   File Name			: MemberPremium.aspx.cs
'   Author Name		    :   
'   Date of creation	: 
'   Summary				: Member Premium 
'   Revision History
'   Date                Changed By              Summary
'--------------------------------------------------------------------------
'   [date changed]      [name]           		[summary of change made. You can place the 
'															Issue number if change is made against any
'															Issue else place a summary of change made.]
 * 20/05/2011           Shilpa.V                Payment record maintained on basis of transactions of premium paid.
 * 28/06/2011           SHYJITH.KV              Migrated to sql server 
' **************************************************************************************************/

using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using System.Globalization;

public partial class Payer_MemberPremium : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    PolicyBAL objPolicyBAL = null;
    BanksBAL objBankBAL = null;
    HelperBAL objHelperBAL = null;
    #endregion

    #region EVENT METHODS
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (Session["userid"] == null)
            {
                Response.Redirect("../hConnect/SessionExpiredhCon.htm");
            }
            else
            {
                LBLMessage.Text = "";
                TxtPremAmt.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                BtnSaveUpdate.Attributes.Add("OnClick", "javascript:return ValidateFields();");
                if (!IsPostBack)
                {
                    objHelperBAL = new HelperBAL();
                    string memberid="";
                    string policyno = "";
                    if ((Request.QueryString["memberid"] != null) )
                    {
                         memberid = Convert.ToString(Request.QueryString["memberid"]);
                         policyno=Convert.ToString(Request.QueryString["policyno"]);
                         if ((memberid.Length > 3) && (memberid.Length <= 30) )
                         {
                             if ((objHelperBAL.CheckBlackList(memberid)))
                             {
                                 LBLMessage.Text = "Invalid Data !!";
                             }
                             else
                             {
                                 DdlPayment.Items.AddRange(objHelperBAL.GetPaymentMethod());
                                 FillPremiumDetails();
                             }
                         }
                        else
                        {
                            LBLMessage.Text = "Invalid Data!!";
                        }
                    }
                    else if (Request.QueryString["policyno"] == null)
                    {
                        policyno = GetPolicyNo();
                    }
                    else
                    {
                        LBLMessage.Text = "Invalid Data !!";
                    }
                }
            }
        }
        catch (HttpException ex)
        {
            LBLMessage.Text = "There seems to be network problem !!";
        }
        catch (Exception ex)
        {
            LBLMessage.Text = "There Seems to be an Exception. Please Inform the IT Team !! " + ex.ToString();
        }
    }

    protected void BtnSaveUpdate_Click(object sender, EventArgs e)
    {
        PolicyMemberPremiumBO objPremiumBO = new PolicyMemberPremiumBO();
        objPolicyBAL = new PolicyBAL();
        string premamt = "";
        string predate = "";
        string chequeno = "";
        string micr = "";
        string paymethod = "";
        string bank = "";
        string cardexpiry = "";
        int flag = 0;

        string entitycode = Convert.ToString(Session["entitycode"]);
        string trid =HidTraID.Value.Trim();

        if (FinalValidation())
        {
            try
            {
                premamt = TxtPremAmt.Text.Trim();
                predate = txtFromDate.Value.Trim();
                chequeno = TxtCheque.Text.Trim();
                micr = TxtMICR.Text.Trim();
                paymethod = DdlPayment.SelectedItem.Text;
                bank = hidBank.Value.Trim();
                cardexpiry = txtToDate.Value.Trim();
                if (BtnSaveUpdate.Text.Equals("Save"))
                {
                    flag = 0;
                }
                if (BtnSaveUpdate.Text.Equals("Update"))
                {
                    flag = 1;
                }
              
               string memberid = Convert.ToString(Request.QueryString["memberid"]);
               string policyno = Convert.ToString(Request.QueryString["policyno"]);
           
                objPremiumBO.ENTITYCODE = entitycode;
                objPremiumBO.POLICYNO = policyno;
                objPremiumBO.MEMBERID = memberid;
                objPremiumBO.PREM_AMT = premamt;

                objPremiumBO.PREM_DATE = predate;
                objPremiumBO.PAY_METHOD = paymethod;
                objPremiumBO.CHEQUENO = chequeno;
                objPremiumBO.MICR = micr;

                objPremiumBO.BANKCODE = bank;
                objPremiumBO.PREM_DUEDATE = GetPremiumDueDates();
                if (cardexpiry.Trim().Length > 3)
                {
                    objPremiumBO.CARDEXPIRY =cardexpiry;
                }
                else
                {
                    objPremiumBO.CARDEXPIRY = "";
                }
                if (BtnSaveUpdate.Text == "Update")
                {
                    objPremiumBO.TRANSACTIONID= trid;
                }
                else
                {
                    objPremiumBO.TRANSACTIONID="";
                }
                objPolicyBAL = new PolicyBAL();
                objPolicyBAL.MemberPremiumInsertUpdate(objPremiumBO, flag);

                if (BtnSaveUpdate.Text == "Save")
                {
                    LBLMessage.Text = "Member Premium Payment Information is Saved !!";
                }
                else
                {
                    LBLMessage.Text = "Member Premium Payment Information is Updated !!";
                }

                BtnSaveUpdate.Text = "Save";
                FillPremiumDetails();
                resetfields();
                TR_ChequeCardData.Visible = false;
                TR_ChequeCardData1.Visible = false;
            }
            catch (HttpException ex)
            {
                LBLMessage.Text = "There seems to be network problem !!";
            }
            catch (Exception ex)
            {
                LBLMessage.Text = "There Seems to be an Exception. Please Inform the IT Team !! " + ex.ToString();
            }
            finally
            {
                objPremiumBO = null;
                objPolicyBAL= null;
            }
        }
    }

    protected void GVPremium_OnSelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            BtnSaveUpdate.Text = "Update";
            HidTraID.Value = Convert.ToString(GVPremium.SelectedDataKey["TRANSACTIONID"]);
            hidBank.Value = Convert.ToString(GVPremium.SelectedDataKey["BANKCODE"]);
            TxtPremAmt.Text = GVPremium.SelectedRow.Cells[0].Text.Trim().Replace("&nbsp;", ""); ;
            txtFromDate.Value = GVPremium.SelectedRow.Cells[1].Text.Replace("&nbsp;", "");

            string paymethod = GVPremium.SelectedRow.Cells[2].Text.Trim().Replace("&nbsp;", ""); ;
            if (DdlPayment.Items.FindByText(paymethod) != null && paymethod!="Cash")
            {
                DdlPayment.ClearSelection();
                DdlPayment.Items.FindByText(paymethod).Selected = true;
                TR_ChequeCardData.Visible = true;
                TR_ChequeCardData1.Visible = true;
            }

            TxtCheque.Text = GVPremium.SelectedRow.Cells[3].Text.Replace("&nbsp;", "");
            TxtMICR.Text = GVPremium.SelectedRow.Cells[4].Text.Replace("&nbsp;", "");
            txtToDate.Value = GVPremium.SelectedRow.Cells[5].Text.Replace("&nbsp;", "");
            TxtBank.Text = GVPremium.SelectedRow.Cells[6].Text.Replace("&nbsp;", "");
        }
        catch (HttpException ex)
        {
            LBLMessage.Text = "There seems to be network problem !!";
        }
        catch (Exception ex)
        {
            LBLMessage.Text = "There Seems to be an Exception. Please Inform the IT Team !! " + ex.ToString();
        }
    }

    protected void GVPremium_OnRowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        GridViewRow row = null;
        
        string entitycode = Convert.ToString(Session["entitycode"]);
        int index = Convert.ToInt32(e.RowIndex);
        HidTraID.Value = Convert.ToString(GVPremium.DataKeys[index].Values["TRANSACTIONID"]);

        try
        {
            objPolicyBAL = new PolicyBAL();
            objPolicyBAL.MemberPremiumDelete(HidTraID.Value);

            LBLMessage.Text = "Member Premium Payment Information on " + GVPremium.Rows[index].Cells[1].Text.Trim() + " is Removed !! ";

            FillPremiumDetails();
        }
        catch (HttpException ex)
        {
            LBLMessage.Text = "There seems to be network problem !!";
        }
        catch (Exception ex)
        {
            LBLMessage.Text = "There Seems to be an Exception. Please Inform the IT Team !! " + ex.ToString();
        }
        finally
        {
            objPolicyBAL = null;

        }
    }

    protected void GVPremium_OnRowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                LinkButton btn = (LinkButton)e.Row.Cells[8].Controls[0];
                string paydate = e.Row.Cells[1].Text.Trim();
                btn.Attributes.Add("onclick", "javascript:return confirm('Are you sure to delete the Premium Payment on " + paydate + " ?');");
            }
        }
        catch (HttpException ex)
        {
            LBLMessage.Text = "There seems to be network problem !!";
        }
        catch (Exception ex)
        {
            LBLMessage.Text = "There Seems to be an Exception. Please Inform the IT Team !! " + ex.ToString();
        }
    }

    protected void BtnCancel_Click(object sender, EventArgs e)
    {
        try
        {
            BtnSaveUpdate.Text = "Save";
            resetfields();
        }
        catch (HttpException ex)
        {
            LBLMessage.Text = "There seems to be network problem !!";
        }
        catch (Exception ex)
        {
            LBLMessage.Text = ex.ToString();
        }
    }

    protected void GVPremium_OnRowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {
            if (e.CommandName == "Receipt")
            {
                string memberid = Convert.ToString(Request.QueryString["memberid"]);
                string transactionid = e.CommandArgument.ToString();
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.open('PremiumReceipt.aspx?memberid=" + memberid + "&transactionid=" + transactionid + "','Form','menubar=1,scrollbars=1,resizable=1,height=800,width=900');", true);
            }
        }
        catch (HttpException ex)
        {
            LBLMessage.Text = "There seems to be network problem !!";
        }
        catch (Exception ex)
        {
            LBLMessage.Text = "There Seems to be an Exception. Please Inform the IT Team !! " + ex.ToString();
        }
    }

    protected void DdlPayment_OnSelectedIndexChanged(object sender,EventArgs e)
    {
        try
        {
            if (DdlPayment.SelectedItem.Text != "Cash")
            {
                TR_ChequeCardData.Visible = true;
                TR_ChequeCardData1.Visible = true;
            }
            else
            {
                TR_ChequeCardData.Visible = false;
                TR_ChequeCardData1.Visible = false;
                TxtCheque.Text = "";
                TxtMICR.Text = "";
                TxtBank.Text = "";
                hidBank.Value = "";
                txtToDate.Value = ""; 
            }
        }
        catch (HttpException ex)
        {
            LBLMessage.Text = "There seems to be network problem !!";
        }
        catch (Exception ex)
        {
            LBLMessage.Text = "There Seems to be an Exception. Please Inform the IT Team !! " + ex.ToString();
        }
    }
    #endregion

    #region PRIVATE METHODS
    private string GetPremiumDueDates()
    {
        objPolicyBAL = new PolicyBAL();
        DataTable dt =null;
        int rowid = 0;
        string result = "";
        try
        {
            if (BtnSaveUpdate.Text == "Save")
            {
                if (GVPremium.Rows.Count > 0)
                    rowid = GVPremium.Rows.Count;
            }
            else
            {
                if (GVPremium.Rows.Count > 0)
                    rowid = GVPremium.SelectedRow.RowIndex;
            }
            string frequency = "";
            
            string startdate = "";
            string enddate = "";
            string memberid = Request.QueryString["MEMBERID"].ToString();
            dt = new DataTable();

            dt = objPolicyBAL.GetPremiumDueDates(memberid);
            if (dt.Rows.Count > 0)
            {
                DataRow dr = dt.Rows[0];
                result = dr["POLICY_SDATE"].ToString().Trim();
                startdate = dr["POLICY_SDATE"].ToString().Trim();
                frequency = dr["PREM_FREQUENCY"].ToString().Trim();
                enddate = dr["POLICY_CLOSEDATE"].ToString().Trim();
            }


            CultureInfo culture = new CultureInfo("ru-RU");
            int cnt = 0;

            if (frequency.Equals("One Time"))
            {
                return result;
            }
            else if (frequency.Equals("Yearly"))
            {
                cnt = 12;
            }
            else if (frequency.Equals("Half Yearly"))
            {
                cnt = 6;
            }
            else if (frequency.Equals("Quarterly"))
            {
                cnt = 3;
            }
            else if (frequency.Equals("Monthly"))
            {
                cnt = 1;
            }

            DateTime sdate = Convert.ToDateTime(startdate, culture);
            DateTime edate = Convert.ToDateTime(enddate, culture);
            DateTime duedate;
            string[] premdue = new string[400];

            for (int i = 0; i < 400; i++)
            {
                duedate = sdate.AddMonths(cnt);
                sdate = duedate;

                if (DateTime.Compare(duedate, edate) <= 0)
                {
                    premdue[i] = duedate.ToString("dd/MM/yyyy");
                }
                else
                {
                    break;
                }
            }
            result = premdue[rowid];
        }
        finally
        {
            objPolicyBAL = null;
            if (dt != null) dt.Dispose();
        }
        return result;
    }

    private void FillPremiumDetails()
    {
        string memberid = Convert.ToString(Request.QueryString["memberid"]);
        DataTable MembDt = null;

        try
        {
            objPolicyBAL = new PolicyBAL();
            MembDt = new DataTable();
            MembDt = objPolicyBAL.FillPremiumDetails(memberid);
            if (MembDt.Rows.Count > 0)
            {
                GVPremium.DataSource = MembDt;
                GVPremium.DataBind();
            }
            else
            {
                GVPremium.DataSource = "";
                GVPremium.DataBind();
                LBLMessage.Text = "No Item To show !!";
            }
        }
        finally
        {
            objPolicyBAL = null;
        }
    }

    private bool FinalValidation()
    {
        double result;
        if (TxtPremAmt.Text.Trim().Length < 2)
        {
            LBLMessage.Text = "Please Enter Premium Amount !!";
            return false;
        }
        else if (!Double.TryParse(TxtPremAmt.Text.Trim(), out result))
        {
            LBLMessage.Text = "Please Enter Premium Amount in Numbers !!";
            return false;
        }
        else if (txtFromDate.Value.Trim().Length != 10)
        {
            LBLMessage.Text = "Please Select Payment Date !!";
            return false;
        }
        else if (DdlPayment.SelectedItem.Text != "Cash")
        {
            if (!ValidateBankName(TxtBank.Text.Trim()))
            {
                LBLMessage.Text = "Invalid Bank Name !!";
                TxtBank.Text = "";
                return false;
            }
            return true;
        }
        else
        {
            return true;
        }
    }

    private void resetfields()
    {
        TxtPremAmt.Text = "";
        txtFromDate.Value = "";
        TxtCheque.Text = "";
        TxtMICR.Text = "";
        TxtBank.Text = "";
        hidBank.Value = "";
        txtToDate.Value = "";
        DdlPayment.ClearSelection();
        TR_ChequeCardData.Visible = false;
        TR_ChequeCardData1.Visible = false;
    }

    private bool ValidateBankName(string bank)
    {
        bool bankexist = false;
        try
        {
            objBankBAL = new BanksBAL();
            bankexist = objBankBAL.ValidateBankName(bank);
        }
        finally
        {
            objBankBAL = null;
        }
        return bankexist;
    }

    private string GetPolicyNo()
    {
        string policyno = "";
        try
        {
            objPolicyBAL = new PolicyBAL();
            string memberid = Request.QueryString["memberid"].ToString();
            policyno = objPolicyBAL.GetPolicyNo(memberid);
        }
        finally
        {
            objPolicyBAL = null;
        }
        return policyno;

    }
    #endregion
}
