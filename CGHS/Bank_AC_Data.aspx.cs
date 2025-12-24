using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Payer_Bank_AC_Data : System.Web.UI.Page
{
    #region PRIVATE FIELD
    BanksBAL ObjBankBAL = new BanksBAL();
    HelperBAL ObjHealperBAL = new HelperBAL();
    ProviderBankBO ObjProBankBO = new ProviderBankBO();
    ProviderBankAccountHCBAL ObjBankACBAL = new ProviderBankAccountHCBAL();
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
                    TxtAccNo.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                    TxtIFSC1.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                    TxtIFSC1.Attributes.Add("onpaste", "JavaScript:return false;");
                    TxtAccNo.Attributes.Add("onpaste", "JavaScript:return false;");
                    if (Application["AllBank"] == null)
                    {
                        Application["AllBank"] = ObjBankBAL.GetALLBank();
                    }
                    DataTable hospDT = (DataTable)Application["AllBank"];
                    DdlBank1.DataSource = hospDT;
                    DdlBank1.DataTextField = Convert.ToString(hospDT.Columns["ENTITYNAME"]);
                    DdlBank1.DataValueField = Convert.ToString(hospDT.Columns["ENTITYCODE"]);
                    DdlBank1.DataBind();
                    DdlBank1.Items.Insert(0, "Select Bank");
                    DdlBank1.Items[0].Value = "0";
                    DdlAccType1.Items.AddRange(ObjHealperBAL.GetAccType());
                    FillProviderBankAcc();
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

    protected void GridProviderAcc_SelectedIndexChanged(object sender, EventArgs e)
    {
        string[] StrArray = new string[6];
        string entitycode = Session["entitycode"].ToString();
        try
        {
            ClearFields();
            TabProviderAcc.Visible = true;
            string Cachekey = "ProviderBanAccIbx_" + Session.SessionID;
            if (Cache[Cachekey] == null)
            {
                FillProviderBankAcc();
            }
            LblHospital.Text = GridProviderAcc.SelectedRow.Cells[0].Text;

            ViewState["providerid"] = GridProviderAcc.SelectedDataKey.Values[0].ToString().Trim();
            ViewState["bankid"] = GridProviderAcc.SelectedRow.Cells[1].Text.Replace("&nbsp", "");
            if (ViewState["bankid"].ToString().Length > 3)
            {
                ViewState["insert_update"] = "update";
            }
            else
            {
                ViewState["insert_update"] = "insert";
            }
            string provider = ViewState["providerid"].ToString();
            StrArray = ObjBankACBAL.FillBankDetail(entitycode, provider);
            if (StrArray[0].Equals("Exist"))
            {

                string bankcode = StrArray[1].ToString();
                if (DdlBank1.Items.FindByValue(bankcode) != null)
                {
                    DdlBank1.ClearSelection();
                    DdlBank1.Items.FindByValue(bankcode).Selected = true;
                }
                TxtAccNo.Text = StrArray[2].ToString();
                TxtBeneHospital.Text = StrArray[3].ToString();
                TxtIFSC1.Text = StrArray[4].ToString();
                string acctype = StrArray[5].ToString();
                if (DdlAccType1.Items.FindByValue(acctype) != null)
                {
                    DdlAccType1.ClearSelection();
                    DdlAccType1.Items.FindByValue(acctype).Selected = true;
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

    protected void GridPageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        DataTable dt = null;
        try
        {
            string Cachekey = "ProviderBanAccIbx_" + Session.SessionID;
            if (Cache[Cachekey] == null)
            {
                FillProviderBankAcc();
            }
            dt = (DataTable)Cache[Cachekey];
            GridProviderAcc.PageIndex = e.NewPageIndex;
            GridProviderAcc.DataSource = dt;
            GridProviderAcc.DataBind();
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
            if (dt != null)
            {
                dt.Dispose();
            }
        }
    }

    protected void BtnUpdate_Click(object sender, EventArgs e)
    {
        string entitycode = Session["entitycode"].ToString();
        try
        {
            if (FinalValidation())
            {
                string insert_update = Convert.ToString(ViewState["insert_update"]);
                string provider = ViewState["providerid"].ToString();

                ObjProBankBO.BankCode = DdlBank1.SelectedValue.Trim();
                ObjProBankBO.AccoNo = TxtAccNo.Text.Trim();
                ObjProBankBO.IfscCode = TxtIFSC1.Text.Trim();
                ObjProBankBO.Beneficiary = TxtBeneHospital.Text.Trim();
                ObjProBankBO.AccType = DdlAccType1.SelectedItem.Text.Trim();
                ObjProBankBO.AccTypeId = DdlAccType1.SelectedValue.Trim();
                ObjProBankBO.PayerCode = entitycode;
                ObjProBankBO.ProviderCode = provider;
                ObjProBankBO.PrimaryBank = "";
                ObjProBankBO.PlatForm = "";

                ObjBankACBAL.SaveUpdateBankDetail(ObjProBankBO, insert_update);

                Lblmsg.Text = "Provider Bank Account Details has been " + ViewState["insert_update"] + "d !!";
                ViewState["insert_update"] = "update";
                ClearFields();
                FillProviderBankAcc();
                TabProviderAcc.Visible = false;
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
    #endregion

    #region PRIVATE METHODS
    private void ClearFields()
    {
        ViewState["providerid"] = "";
        DdlAccType1.ClearSelection();
        DdlBank1.ClearSelection();
        TxtAccNo.Text = "";
        TxtBeneHospital.Text = "";
        TxtIFSC1.Text = "";
    }

    private bool FinalValidation()
    {
        double num;
        if (DdlBank1.SelectedIndex < 1)
        {
            Lblmsg.Text = "Please Select Bank !!";
            return false;
        }
        else if (TxtIFSC1.Text.Trim().Length < 3)
        {
            Lblmsg.Text = "Please Enter IFSC Code !!";
            return false;
        }
        else if (!double.TryParse(TxtIFSC1.Text.Trim(), out num))
        {
            Lblmsg.Text = "Please Enter IFSC No. In Numbers!!";
            return false;
        }
        else if (DdlAccType1.SelectedIndex < 1)
        {
            Lblmsg.Text = "Please Select Account Type !!";
            return false;
        }
        else if (TxtAccNo.Text.Trim().Length < 3)
        {
            Lblmsg.Text = "Please Enter Account No.!!";
            return false;
        }
        else if (!double.TryParse(TxtAccNo.Text.Trim(), out num))
        {
            Lblmsg.Text = "Please Enter Account No. In Numbers!!";
            return false;
        }
        else if (TxtBeneHospital.Text.Trim().Length < 3)
        {
            Lblmsg.Text = "Please Enter Beneficiary Name!!";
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
            Gdt = ObjBankACBAL.FillProviderBankAcc(entitycode);

            string Cachekey = "ProviderBanAccIbx_" + Session.SessionID;
            HttpRuntime.Cache.Insert(Cachekey, Gdt, null, DateTime.MaxValue, TimeSpan.FromMinutes(5));
            GridProviderAcc.DataSource = Gdt;
            GridProviderAcc.DataBind();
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
    #endregion
}
