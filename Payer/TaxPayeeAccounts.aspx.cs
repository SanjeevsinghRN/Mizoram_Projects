/*'**************************************************************************************************
'   File Name			: TaxPayeeAccounts.aspx.cs
'   Author Name		    : Raj Kumar Sharma  
'   Date of creation	: 19/02/2013  
'   Summary				: Tax Payee Accounts Page
'   Revision History    : 1
'   Date                Changed By              Summary
'--------------------------------------------------------------------------
' [date changed]        [name]           		[summary of change made. You can place the 
'												 Issue number if change is made against any
'												 Issue else place a summary of change made.]
 * 19/02/2013            Raj Kumar Sharma        Page design and technical design and develop  
 * ' **************************************************************************************************/


using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Payer_TaxPayeeAccounts : System.Web.UI.Page
{

    #region PRIVATE FIELD
    BanksBAL ObjBankBAL = new BanksBAL();
    HelperBAL ObjHealperBAL = new HelperBAL();
    TaxPayeeAccBO ObjTaxPayeeAccBO = new TaxPayeeAccBO();
    TaxPayeeAccBAL ObjTaxPayeeAccBAL = new TaxPayeeAccBAL();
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
                Lblmsg.Text = "";
                if (!IsPostBack)
                {
                    string userrole = Convert.ToString(Session["userrole"]);
                    ViewState["insert_update"] = "insert";
                    if (userrole.Contains("Claims"))
                    {
                        GridProviderAcc.Columns[8].Visible = false;
                    }

                    Getbankname();
                    DdlAccType1.Items.AddRange(ObjHealperBAL.GetAccType());
                    FillProviderBankAcc();
                    BtnUpdate.Text = "Save";
                }
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = " There seems to be network problem. Please try again. " + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an exception. " + ex.ToString();
        }
    }

    protected void GridProviderAcc_SelectedIndexChanged(object sender, EventArgs e)
    {

        string entitycode = string.Empty;

        try
        {
            entitycode = Session["entitycode"].ToString();
            ClearFields();
            TabProviderAcc.Visible = true;
            string Cachekey = "TaxPayeeAccIbx_" + Session.SessionID;
            if (Cache[Cachekey] == null)
            {
                FillProviderBankAcc();
            }
            txtPayee.Text = GridProviderAcc.SelectedRow.Cells[0].Text;

            ViewState["payee"] = GridProviderAcc.SelectedRow.Cells[0].Text.Replace("&nbsp", " ");
            ViewState["bankid"] = GridProviderAcc.SelectedDataKey.Values[2].ToString().Trim();
            ViewState["accno"] = GridProviderAcc.SelectedRow.Cells[4].Text.Replace("&nbsp", " ");
            string payee = Convert.ToString(ViewState["payee"]);
            string bankid = Convert.ToString(ViewState["bankid"]);
            string accno = Convert.ToString( ViewState["accno"]);
            ViewState["insert_update"] = "update";
            BtnUpdate.Text = "Update";

           
            if (DdlBank1.Items.FindByValue(bankid) != null)
            {
                DdlBank1.ClearSelection();
                DdlBank1.Items.FindByValue(bankid).Selected = true;
            }
            TxtAccNo.Text = accno;
            TxtBeneHospital.Text = GridProviderAcc.SelectedRow.Cells[5].Text.Replace("&nbsp", " "); 
            TxtIFSC1.Text = GridProviderAcc.SelectedRow.Cells[2].Text.Replace("&nbsp", "");
            string acctype = GridProviderAcc.SelectedDataKey.Values[4].ToString().Trim();
            if (DdlAccType1.Items.FindByValue(acctype) != null)
            {
                DdlAccType1.ClearSelection();
                DdlAccType1.Items.FindByValue(acctype).Selected = true;
            }
            //DdlBank1.Enabled = false;
            //TxtAccNo.ReadOnly = true;

        }
        catch (HttpException ex)
        {
            Lblmsg.Text = " There seems to be network problem. Please try again. " + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an exception. " + ex.ToString();
        }
    }

    protected void GridPageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        DataTable dt = null;
        try
        {
            string Cachekey = "TaxPayeeAccIbx_" + Session.SessionID;
            if (Cache[Cachekey] == null)
            {
                FillProviderBankAcc();
            }
            dt = (DataTable)Cache[Cachekey];
            GridProviderAcc.PageIndex = e.NewPageIndex;
            if (dt.Rows.Count > 0)
            {
                GridProviderAcc.DataSource = dt;
                GridProviderAcc.DataBind();
            }

        }
        catch (HttpException ex)
        {
            Lblmsg.Text = " There seems to be network problem. Please try again. " + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an exception. " + ex.ToString();
        }
        finally
        {
            if (dt != null)
            {
                dt.Dispose();
            }
        }
    }

    protected void BtnUpdate_Click(object sender, EventArgs e)
    {
        string entitycode = Session["entitycode"].ToString();
        string userid = Convert.ToString(Session["userid"]);
        try
        {
            if (FinalValidation())
            {

                ObjTaxPayeeAccBO.Payee = txtPayee.Text.ToString().Trim();
                ObjTaxPayeeAccBO.BankCode = DdlBank1.SelectedValue.Trim();
                ObjTaxPayeeAccBO.AccoNo = TxtAccNo.Text.Trim();
                ObjTaxPayeeAccBO.IfscCode = TxtIFSC1.Text.Trim();
                ObjTaxPayeeAccBO.Beneficiary = TxtBeneHospital.Text.Trim();
                ObjTaxPayeeAccBO.AccType = DdlAccType1.SelectedItem.Text.Trim();
                ObjTaxPayeeAccBO.AccTypeId = DdlAccType1.SelectedValue.Trim();
                ObjTaxPayeeAccBO.PayerCode = Convert.ToString(entitycode);
                ObjTaxPayeeAccBO.PrimaryBank = "";
                ObjTaxPayeeAccBO.PlatForm = "";
                ObjTaxPayeeAccBO.UpdatedBy = userid;

                string payee = Convert.ToString(ViewState["payee"]);
                string bankid = Convert.ToString(ViewState["bankid"]);
                string accno = Convert.ToString(ViewState["accno"]);

                string insert_update = string.Empty;
                
                if (BtnUpdate.Text.ToString().Equals("Update"))
                {

                    insert_update = "update";
                    ObjTaxPayeeAccBAL.SaveUpdatePayeeDetail(ObjTaxPayeeAccBO,payee,bankid,accno, insert_update);
                    Lblmsg.Text = "Tax payee account details have been " + ViewState["insert_update"] + "d !!";
                    ViewState["insert_update"] = "insert";
                    BtnUpdate.Text = "Save";
                    ClearFields();
                }
                else
                {
                    
                    bool isExistPayee = ObjTaxPayeeAccBAL.IsExistPayee(entitycode, ObjTaxPayeeAccBO.BankCode, ObjTaxPayeeAccBO.AccoNo,"","");
                    if (isExistPayee)
                    {
                        Lblmsg.Text = "Tax payee account detail already is there.";
                    }
                    else
                    {
                        //insert_update = Convert.ToString(ViewState["insert_update"]);
                        insert_update = "insert";
                        ObjTaxPayeeAccBAL.SaveUpdatePayeeDetail(ObjTaxPayeeAccBO, "", "", "", insert_update);
                        Lblmsg.Text = "Tax payee account details have been " + ViewState["insert_update"] + "ed !!";
                        ClearFields();
                    }

                }
                
                FillProviderBankAcc();
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = " There seems to be network problem. Please try again. " + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an exception. " + ex.ToString();
        }
    }

    protected void btnCancel_Click(object sender, EventArgs e)
    {
        ClearFields();
        ViewState["insert_update"] = "insert";
        BtnUpdate.Text = "Save";
    }
    #endregion

    #region PRIVATE METHODS
    private void ClearFields()
    {
        DdlAccType1.ClearSelection();
        DdlBank1.ClearSelection();
        TxtAccNo.Text = "";
        TxtBeneHospital.Text = "";
        TxtIFSC1.Text = "";
        txtPayee.Text = "";
        //DdlBank1.Enabled = true;
        //TxtAccNo.ReadOnly = false;
        ViewState["insert_update"] = "";
    }

    private bool FinalValidation()
    {
        #region ACCOUNT NO AND IFS CODE VALIDATION (FOR "000")
        bool ifsc =false;
        if (TxtIFSC1.Text.Length>0)
        {
            char[] ifsc1 = Convert.ToString(TxtIFSC1.Text).ToCharArray();
            int invalidIfsc =0;
            foreach (char temp in ifsc1)
            {
                if (temp.Equals('0'))
                    invalidIfsc++;
            }
            
            if(invalidIfsc.Equals(TxtIFSC1.Text.Length))
                ifsc = true;

        }

        bool accno = false;
        if (TxtAccNo.Text.Length > 0)
        {
            char[] accno1 = Convert.ToString(TxtAccNo.Text).ToCharArray();
            int invalidAccno = 0;
            foreach (char temp in accno1)
            {
                if (temp.Equals('0'))
                    invalidAccno++;
            }

            if (invalidAccno.Equals(TxtAccNo.Text.Length))
                accno = true;

        }
        #endregion

        //Checking Duplicate Account against Bank
        ObjTaxPayeeAccBAL = new TaxPayeeAccBAL();
        string entitycode = Convert.ToString(Session["entitycode"]);
        bool isExistPayee = false;
        string bankidtemp = string.Empty;
        string accnotemp = string.Empty;
        if (ViewState["insert_update"] != null)
        {
            if (Convert.ToString(ViewState["insert_update"]).Trim() == "update")
            {
                bankidtemp = Convert.ToString(ViewState["bankid"]);
                accnotemp = Convert.ToString(ViewState["accno"]);

                isExistPayee = ObjTaxPayeeAccBAL.IsExistPayee(entitycode, Convert.ToString(DdlBank1.SelectedValue.Trim()), Convert.ToString(TxtAccNo.Text.Trim()), bankidtemp,accnotemp);
            }
            else
            {
                isExistPayee = ObjTaxPayeeAccBAL.IsExistPayee(entitycode, Convert.ToString(DdlBank1.SelectedValue.Trim()), Convert.ToString(TxtAccNo.Text.Trim()),"","");
            }
        }
        //End

        if (DdlBank1.SelectedIndex < 1)
        {
            Lblmsg.Text = "Please select bank.";
            return false;
        }
        else if (TxtIFSC1.Text.Trim().Length < 3)
        {
            Lblmsg.Text = "Please enter IFSC code.";
            return false;
        }
        else if (txtPayee.Text.Trim().Length < 3)
        {
            Lblmsg.Text = "Please enter payee name.";
            return false;
        }
        else if (DdlAccType1.SelectedIndex < 1)
        {
            Lblmsg.Text = "Please select account type.";
            return false;
        }
        else if (TxtAccNo.Text.Trim().Length < 3)
        {
            Lblmsg.Text = "Please enter account no.";
            return false;
        }
       
        else if (TxtBeneHospital.Text.Trim().Length < 3)
        {
            Lblmsg.Text = "Please enter beneficiary name.";
            return false;
        }
        else if (ifsc)
        {
            Lblmsg.Text = "Invalid IFSC code.";
            return false;
        }
        else if (accno)
        {
            Lblmsg.Text = "Invalid Account no.";
            return false;
        }
       
        else if (isExistPayee)
        {
            Lblmsg.Text = "Tax payee account detail is already exist.";
            return false;
        }
        else
        {
            return true;
        }
    }

    private void FillProviderBankAcc()
    {
        DataTable Gdt = null;
        try
        {
            Gdt = new DataTable();
            string entitycode = Session["entitycode"].ToString();
            Gdt = ObjTaxPayeeAccBAL.FillPayeeAcc(Convert.ToString(entitycode));

            string Cachekey = "TaxPayeeAccIbx_" + Session.SessionID;
            
            if (Gdt.Rows.Count > 0)
            {
                HttpRuntime.Cache.Insert(Cachekey, Gdt, null, DateTime.MaxValue, TimeSpan.FromMinutes(5));

                GridProviderAcc.DataSource = Gdt;
                GridProviderAcc.DataBind();
            }

        }

        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (Gdt != null)
            {
                Gdt.Dispose();
            }
        }
    }

    private void Getbankname()
    {
        DataTable hospDT = null;
        try
        {
            if (Application["AllBank"] == null)
            {
                Application["AllBank"] = ObjBankBAL.GetALLBank();
            }
            hospDT = (DataTable)Application["AllBank"];
            DdlBank1.DataSource = hospDT;
            DdlBank1.DataTextField = Convert.ToString(hospDT.Columns["ENTITYNAME"]);
            DdlBank1.DataValueField = Convert.ToString(hospDT.Columns["ENTITYCODE"]);
            DdlBank1.DataBind();
            DdlBank1.Items.Insert(0, "Select Bank");
            DdlBank1.Items[0].Value = "0";
        }
        catch (Exception ex)
        {
            throw ex; 
        }

        finally
        {
            if (hospDT != null)
            { hospDT.Dispose(); }
        }
    }
    #endregion
    
}
