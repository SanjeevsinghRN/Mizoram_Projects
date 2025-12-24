using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Payer_Bank_AC_Data : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    PayerBankAccountHCBAL BankBAL = null;
    PayerBankAccountBO BankBO = null;
    BanksBAL GetBankBAL = null;
    HelperBAL HelpBAL = null;
    #endregion

    #region EVENT METHODS
    protected void Page_Load(object sender, EventArgs e)
    {
        DataTable gdt = null;
        GetBankBAL = new BanksBAL();
        BankBAL = new PayerBankAccountHCBAL();
        HelpBAL = new HelperBAL();
        try
        {
            if (Session["userid"] == null)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "popup_window=window.open('../hConnect/LoginPPN.aspx','_top','menubar=1,scrollbars=1,resizable=1');", true);
            }
            else
            {
                if (!IsPostBack)
                {
                    TextBox[] AccNos = new TextBox[] { TxtAcNo, TxtAcNo2, TxtAcNo3, TxtAcNo4, TxtAcNo5 };
                    TextBox[] BankPhones = new TextBox[] { TxtBankPhone, TxtBankPhone2, TxtBankPhone3, TxtBankPhone4, TxtBankPhone5 };
                    TextBox[] IFCCodes = new TextBox[] { TxtIFSC, TxtIFSC2, TxtIFSC3, TxtIFSC4, TxtIFSC5 };
                    TextBox[] FMMobs = new TextBox[] { TxtFMMobile, TxtFMMobile2, TxtFMMobile3, TxtFMMobile4, TxtFMMobile5 };
                    DropDownList[] BankDdls = new DropDownList[] { DdlBank, DdlBank2, DdlBank3, DdlBank4, DdlBank5 };
                    DropDownList[] AccTypes = new DropDownList[] { DdlAcctype, DdlAcctype2, DdlAcctype3, DdlAcctype4, DdlAcctype5 };

                    for (int i = 0; i < AccNos.Length; i++)
                    {
                        AccNos[i].Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                        BankPhones[i].Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                        IFCCodes[i].Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                        FMMobs[i].Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                        
                        AccNos[i].Attributes.Add("onpaste", "javascript:return false;");
                        BankPhones[i].Attributes.Add("onpaste", "javascript:return false;");
                        IFCCodes[i].Attributes.Add("onpaste", "javascript:return false;");
                        FMMobs[i].Attributes.Add("onpaste", "javascript:return false;");
                    }
                    if (Application["AllBank"] == null)
                    {
                        Application["AllBank"] = GetBankBAL.GetALLBank();
                    }
                    DataTable hospDT = (DataTable)Application["AllBank"];

                    for (int i = 0; i < BankDdls.Length; i++)
                    {

                        BankDdls[i].DataSource = hospDT;
                        BankDdls[i].DataTextField = Convert.ToString(hospDT.Columns["ENTITYNAME"]);
                        BankDdls[i].DataValueField = Convert.ToString(hospDT.Columns["ENTITYCODE"]);
                        BankDdls[i].DataBind();
                        BankDdls[i].Items.Insert(0, "Select Bank");
                        BankDdls[i].Items[0].Value = "0";
                        AccTypes[i].Items.AddRange(HelpBAL.GetAccType());
                    }

                    string entitycode = Session["entitycode"].ToString();
                    gdt = new DataTable();
                    gdt = BankBAL.GetBankAccountDetails(entitycode);

                    if (gdt.Rows.Count > 0)
                    {
                        ViewState["insert_update"] = "update";
                        DataRow grow = gdt.Rows[0];
                        //first Bank
                        string bankcode = grow["BANKCODE"].ToString();
                        if (DdlBank.Items.FindByValue(bankcode) != null)
                        {
                            DdlBank.ClearSelection();
                            DdlBank.Items.FindByValue(bankcode).Selected = true;
                        }
                        ViewState["BANKCODE1"] = Convert.ToString(bankcode);
                        TxtAcNo.Text = grow["ACCNO"].ToString();
                        TxtBankEmail.Text = grow["MGREMAIL"].ToString();
                        TxtBankManager.Text = grow["BANKMGR"].ToString();
                        TxtBankPhone.Text = grow["MGRPHONE"].ToString();
                        TxtBeneficiary.Text = grow["BENEFICIARY"].ToString();
                        TxtFMEmail.Text = grow["FMEMAIL"].ToString();
                        TxtFMMobile.Text = grow["FMPHONE"].ToString();
                        TxtIFSC.Text = grow["IFSCCODE"].ToString();
                        string acctype = grow["ACCTYPE"].ToString();
                        if (DdlAcctype.Items.FindByValue(acctype) != null)
                        {
                            DdlAcctype.ClearSelection();
                            DdlAcctype.Items.FindByValue(acctype).Selected = true;
                        }
                        TxtEmail1.Text = grow["FMEMAIL1"].ToString();
                        TxtEmail2.Text = grow["FMEMAIL2"].ToString();
                        TxtEmail3.Text = grow["FMEMAIL3"].ToString();
                        TxtEmail4.Text = grow["FMEMAIL4"].ToString();
                        //Second Bank
                        string bankcode2 = grow["BANKCODE2"].ToString();
                        if (DdlBank2.Items.FindByValue(bankcode2) != null)
                        {
                            DdlBank2.ClearSelection();
                            DdlBank2.Items.FindByValue(bankcode2).Selected = true;
                        }
                        ViewState["BANKCODE2"] = Convert.ToString(bankcode2);
                        TxtIFSC2.Text = grow["IFSCCODE2"].ToString();
                        string acctype2 = grow["ACCTYPE2"].ToString();
                        if (DdlAcctype2.Items.FindByValue(acctype2) != null)
                        {
                            DdlAcctype2.ClearSelection();
                            DdlAcctype2.Items.FindByValue(acctype2).Selected = true;
                        }
                        TxtAcNo2.Text = grow["ACCNO2"].ToString();
                        TxtBankEmail2.Text = grow["MGREMAIL2"].ToString();
                        TxtBankManager2.Text = grow["BANKMGR2"].ToString();
                        TxtBankPhone2.Text = grow["MGRPHONE2"].ToString();
                        TxtBeneficiary2.Text = grow["BENEFICIARY2"].ToString();
                        TxtFMEmail2.Text = grow["FM2EMAIL2"].ToString();
                        TxtFMMobile2.Text = grow["FM2PHONE2"].ToString();
                        //Third Bank
                        string bankcode3 = grow["BANKCODE3"].ToString();
                        if (DdlBank3.Items.FindByValue(bankcode3) != null)
                        {
                            DdlBank3.ClearSelection();
                            DdlBank3.Items.FindByValue(bankcode3).Selected = true;
                        }
                        ViewState["BANKCODE3"] = Convert.ToString(bankcode3);
                        TxtIFSC3.Text = grow["IFSCCODE3"].ToString();
                        string acctype3 = grow["ACCTYPE3"].ToString();
                        if (DdlAcctype3.Items.FindByValue(acctype3) != null)
                        {
                            DdlAcctype3.ClearSelection();
                            DdlAcctype3.Items.FindByValue(acctype3).Selected = true;
                        }
                        TxtAcNo3.Text = grow["ACCNO3"].ToString();
                        TxtBankEmail3.Text = grow["MGREMAIL3"].ToString();
                        TxtBankManager3.Text = grow["BANKMGR3"].ToString();
                        TxtBankPhone3.Text = grow["MGRPHONE3"].ToString();
                        TxtBeneficiary3.Text = grow["BENEFICIARY3"].ToString();
                        TxtFMEmail3.Text = grow["FM3EMAIL3"].ToString();
                        TxtFMMobile3.Text = grow["FM3PHONE3"].ToString();
                        //Fourth Bank
                        string bankcode4 = grow["BANKCODE4"].ToString();
                        if (DdlBank4.Items.FindByValue(bankcode4) != null)
                        {
                            DdlBank4.ClearSelection();
                            DdlBank4.Items.FindByValue(bankcode4).Selected = true;
                        }
                        ViewState["BANKCODE4"] = Convert.ToString(bankcode4);
                        TxtIFSC4.Text = grow["IFSCCODE4"].ToString();
                        string acctype4 = grow["ACCTYPE4"].ToString();
                        if (DdlAcctype4.Items.FindByValue(acctype4) != null)
                        {
                            DdlAcctype4.ClearSelection();
                            DdlAcctype4.Items.FindByValue(acctype4).Selected = true;
                        }
                        TxtAcNo4.Text = grow["ACCNO4"].ToString();
                        TxtBankEmail4.Text = grow["MGREMAIL4"].ToString();
                        TxtBankManager4.Text = grow["BANKMGR4"].ToString();
                        TxtBankPhone4.Text = grow["MGRPHONE4"].ToString();
                        TxtBeneficiary4.Text = grow["BENEFICIARY4"].ToString();
                        TxtFMEmail4.Text = grow["FM4EMAIL4"].ToString();
                        TxtFMMobile4.Text = grow["FM4PHONE4"].ToString();
                        //Fifth Bank
                        string bankcode5 = grow["BANKCODE5"].ToString();
                        if (DdlBank5.Items.FindByValue(bankcode5) != null)
                        {
                            DdlBank5.ClearSelection();
                            DdlBank5.Items.FindByValue(bankcode5).Selected = true;
                        }

                        TxtIFSC5.Text = grow["IFSCCODE5"].ToString();
                        string acctype5 = grow["ACCTYPE5"].ToString();
                        if (DdlAcctype5.Items.FindByValue(acctype5) != null)
                        {
                            DdlAcctype5.ClearSelection();
                            DdlAcctype5.Items.FindByValue(acctype5).Selected = true;
                        }
                        TxtAcNo5.Text = grow["ACCNO5"].ToString();
                        TxtBankEmail5.Text = grow["MGREMAIL5"].ToString();
                        TxtBankManager5.Text = grow["BANKMGR5"].ToString();
                        TxtBankPhone5.Text = grow["MGRPHONE5"].ToString();
                        TxtBeneficiary5.Text = grow["BENEFICIARY5"].ToString();
                        TxtFMEmail5.Text = grow["FM5EMAIL5"].ToString();
                        TxtFMMobile5.Text = grow["FM5PHONE5"].ToString();
                    }
                    else
                    {
                        ViewState["insert_update"] = "insert";
                        ViewState["BANKCODE1"] = "";
                        ViewState["BANKCODE2"] = "";
                        ViewState["BANKCODE3"] = "";
                        ViewState["BANKCODE4"] = "";
                    }
                }
            }
        }
        catch (HttpException ex)
        {
            LblMessage.Text = ex.ToString() + "There seems to be a Network Problem !!";
        }
        catch (Exception ex)
        {
            LblMessage.Text = ex.ToString();
        }
        finally
        {
            if (gdt != null)
            {
                gdt.Dispose();
            }           
            GetBankBAL = null;
            BankBAL = null;
            HelpBAL = null;
        }
    }

    protected void BtnSaveUpdate_Click(object sender, EventArgs e)
    {
        BankBO = new PayerBankAccountBO();
        BankBAL = new PayerBankAccountHCBAL();
        try
        {
            if (FinalValidation(0))
            {
                string entitycode = Session["entitycode"].ToString();
                BankBO.Bankcode = DdlBank.SelectedValue;
                BankBO.Ifsccode = TxtIFSC.Text.Trim();
                BankBO.Acctype = DdlAcctype.SelectedValue;
                BankBO.Accno = TxtAcNo.Text.Trim();
                BankBO.Beneficiary = TxtBeneficiary.Text.Trim();
                BankBO.Bankmgr = TxtBankManager.Text.Trim();
                BankBO.Mgrphone = TxtBankPhone.Text.Trim();
                BankBO.Mgremail = TxtBankEmail.Text.Trim();
                BankBO.Fmphone = TxtFMMobile.Text.Trim();
                BankBO.Fmemail = TxtFMEmail.Text.Trim();
                BankBO.Fmemail1 = TxtEmail1.Text.Trim();
                BankBO.Fmemail2 = TxtEmail2.Text.Trim();
                BankBO.Fmemail3 = TxtEmail3.Text.Trim();
                BankBO.Fmemail4 = TxtEmail4.Text.Trim();
                BankBO.Payercode = entitycode;
                string insert_update = Convert.ToString(ViewState["insert_update"]);
                if (insert_update.Equals("insert"))
                {
                    BankBAL.InsertPayerAccDetails(BankBO, "insert");
                }
                else
                {
                    BankBAL.InsertPayerAccDetails(BankBO, "Update");
                }

                LblMessage.Text = "Payer Bank Account Details has been " + insert_update + "d!!";
                ViewState["insert_update"] = "update";
                ViewState["BANKCODE1"] = Convert.ToString(DdlBank.SelectedValue);

            }
        }
        catch (HttpException ex)
        {
            LblMessage.Text = ex.ToString() + "There seems to be a Network Problem !!";
        }
        catch (Exception ex)
        {
            LblMessage.Text = ex.ToString();
        }
        finally
        {
            BankBAL = null;
            BankBO = null;
        }

    }

    protected void Button1_Click(object sender, EventArgs e)
    {
        BankBO = new PayerBankAccountBO();
        BankBAL = new PayerBankAccountHCBAL();
        try
        {
            if (Convert.ToString(ViewState["BANKCODE1"]).Length > 3)
            {
                if (FinalValidation(0))
                {
                    string entitycode = Session["entitycode"].ToString();
                    BankBO.Bankcode2 = DdlBank2.SelectedValue;
                    BankBO.Ifsccode2 = TxtIFSC2.Text.Trim();
                    BankBO.Acctype2 = DdlAcctype2.SelectedValue;
                    BankBO.Accno2 = TxtAcNo2.Text.Trim();
                    BankBO.Beneficiary2 = TxtBeneficiary2.Text.Trim();
                    BankBO.Bankmgr2 = TxtBankManager2.Text.Trim();
                    BankBO.Mgrphone = TxtBankPhone2.Text.Trim();
                    BankBO.Mgremail2 = TxtBankEmail2.Text.Trim();
                    BankBO.Fm2phone2 = TxtFMMobile2.Text.Trim();
                    BankBO.Fm2email2 = TxtFMEmail2.Text.Trim();
                    BankBO.Payercode = entitycode;
                    string insert_update = Convert.ToString(ViewState["insert_update"]);
                    if (insert_update.Equals("insert"))
                    {
                        BankBAL.InsertPayerAccDetails2(BankBO, "insert");
                    }
                    else
                    {
                        BankBAL.InsertPayerAccDetails2(BankBO, "Update");
                    }
                    LblMessage.Text = "Payer Bank Account Details has been " + insert_update + "d !!!";
                    ViewState["insert_update"] = "update";
                    ViewState["BANKCODE2"] = Convert.ToString(DdlBank2.SelectedValue);
                }
            }
            else
            {
                LblMessage.Text = "Please add First Bank A/C Information before adding Second Bank A/C !!";
            }
        }
        catch (HttpException ex)
        {
            LblMessage.Text = ex.ToString() + "There seems to be a Network Problem !!";
        }
        catch (Exception ex)
        {
            LblMessage.Text = ex.ToString();
        }
        finally
        {
            BankBAL = null;
            BankBO = null;
        }
    }

    protected void Button2_Click(object sender, EventArgs e)
    {
        BankBO = new PayerBankAccountBO();
        BankBAL = new PayerBankAccountHCBAL();
        try
        {
            if (Convert.ToString(ViewState["BANKCODE2"]).Length > 3)
            {
                if (FinalValidation(0))
                {
                    string insert_update = Convert.ToString(ViewState["insert_update"]);


                    string entitycode = Session["entitycode"].ToString();
                    BankBO.Bankcode3 = DdlBank3.SelectedValue;
                    BankBO.Ifsccode3 = TxtIFSC3.Text.Trim();
                    BankBO.Acctype3 = DdlAcctype3.SelectedValue;
                    BankBO.Accno3 = TxtAcNo3.Text.Trim();
                    BankBO.Beneficiary3 = TxtBeneficiary3.Text.Trim();
                    BankBO.Bankmgr3 = TxtBankManager3.Text.Trim();
                    BankBO.Mgrphone = TxtBankPhone3.Text.Trim();
                    BankBO.Mgremail3 = TxtBankEmail3.Text.Trim();
                    BankBO.Fm3phone3 = TxtFMMobile3.Text.Trim();
                    BankBO.Fm3email3 = TxtFMEmail3.Text.Trim();
                    BankBO.Payercode = entitycode;
                    if (insert_update.Equals("insert"))
                    {
                        BankBAL.InsertPayerAccDetails3(BankBO, "insert");
                    }
                    else
                    {
                        BankBAL.InsertPayerAccDetails3(BankBO, "Update");
                    }
                    LblMessage.Text = "Payer Bank Account Details has been " + insert_update + "d !!!";
                    ViewState["insert_update"] = "update";
                    ViewState["BANKCODE3"] = Convert.ToString(DdlBank3.SelectedValue);
                }


            }
            else
            {
                LblMessage.Text = "Please add Second Bank A/C Information before adding Third Bank A/C !!";
            }
        }
        catch (HttpException ex)
        {
            LblMessage.Text = ex.ToString() + "There seems to be a Network Problem !!";
        }
        catch (Exception ex)
        {
            LblMessage.Text = ex.ToString();
        }
        finally
        {
            BankBAL = null;
            BankBO = null;
        }

    }

    protected void Button3_Click(object sender, EventArgs e)
    {
        BankBO = new PayerBankAccountBO();
        BankBAL = new PayerBankAccountHCBAL();
        try
        {
            if (Convert.ToString(ViewState["BANKCODE3"]).Length > 3)
            {
                if (FinalValidation(0))
                {
                    string insert_update = Convert.ToString(ViewState["insert_update"]);

                    string entitycode = Session["entitycode"].ToString();
                    BankBO.Bankcode4 = DdlBank4.SelectedValue;
                    BankBO.Ifsccode4 = TxtIFSC4.Text.Trim();
                    BankBO.Acctype4 = DdlAcctype4.SelectedValue;
                    BankBO.Accno4 = TxtAcNo4.Text.Trim();
                    BankBO.Beneficiary4 = TxtBeneficiary4.Text.Trim();
                    BankBO.Bankmgr4 = TxtBankManager4.Text.Trim();
                    BankBO.Mgrphone = TxtBankPhone4.Text.Trim();
                    BankBO.Mgremail4 = TxtBankEmail4.Text.Trim();
                    BankBO.Fm4phone4 = TxtFMMobile4.Text.Trim();
                    BankBO.Fm4email4 = TxtFMEmail4.Text.Trim();
                    BankBO.Payercode = entitycode;
                    if (insert_update.Equals("insert"))
                    {
                        BankBAL.InsertPayerAccDetails4(BankBO, "insert");
                    }
                    else
                    {
                        BankBAL.InsertPayerAccDetails4(BankBO, "Update");
                    }
                    LblMessage.Text = "Payer Bank Account Details has been " + insert_update + "d !!!";
                    ViewState["insert_update"] = "update";
                    ViewState["BANKCODE4"] = Convert.ToString(DdlBank4.SelectedValue);
                }
            }
            else
            {
                LblMessage.Text = "Please add Third Bank A/C Information before adding Fourth Bank A/C !!";
            }
        }
        catch (HttpException ex)
        {
            LblMessage.Text = ex.ToString() + "There seems to be a Network Problem !!";
        }
        catch (Exception ex)
        {
            LblMessage.Text = ex.ToString();
        }
        finally
        {
            BankBAL = null;
            BankBO = null;
        }

    }

    protected void Button4_Click(object sender, EventArgs e)
    {
        BankBO = new PayerBankAccountBO();
        BankBAL = new PayerBankAccountHCBAL();
        try
        {
            if (Convert.ToString(ViewState["BANKCODE4"]).Length > 3)
            {
                if (FinalValidation(0))
                {
                    string insert_update = Convert.ToString(ViewState["insert_update"]);
                    string entitycode = Session["entitycode"].ToString();
                    BankBO.Bankcode5 = DdlBank5.SelectedValue;
                    BankBO.Ifsccode5 = TxtIFSC5.Text.Trim();
                    BankBO.Acctype5 = DdlAcctype5.SelectedValue;
                    BankBO.Accno5 = TxtAcNo5.Text.Trim();
                    BankBO.Beneficiary5 = TxtBeneficiary5.Text.Trim();
                    BankBO.Bankmgr5 = TxtBankManager5.Text.Trim();
                    BankBO.Mgrphone = TxtBankPhone5.Text.Trim();
                    BankBO.Mgremail5 = TxtBankEmail5.Text.Trim();
                    BankBO.Fm5phone5 = TxtFMMobile5.Text.Trim();
                    BankBO.Fm5email5 = TxtFMEmail5.Text.Trim();
                    BankBO.Payercode = entitycode;
                    if (insert_update.Equals("insert"))
                    {
                        BankBAL.InsertPayerAccDetails5(BankBO, "insert");
                    }
                    else
                    {
                        BankBAL.InsertPayerAccDetails5(BankBO, "Update");
                    }
                    LblMessage.Text = "Payer Bank Account Details has been " + insert_update + "d !!!";

                    ViewState["insert_update"] = "update";
                }
            }
            else
            {
                LblMessage.Text = "Please add Fourth Bank A/C Information before adding Fifth Bank A/C !!";
            }
        }
        catch (HttpException ex)
        {
            LblMessage.Text = ex.ToString() + "There seems to be a Network Problem !!";
        }
        catch (Exception ex)
        {
            LblMessage.Text = ex.ToString();
        }
        finally
        {
            BankBAL = null;
            BankBO = null;
        }
    }

    #endregion

    #region Private Methods
    private bool FinalValidation(int val)
    {
        DropDownList[] BankDdls = new DropDownList[] { DdlBank, DdlBank2, DdlBank3, DdlBank4, DdlBank5 };
        TextBox[] IFCCodes = new TextBox[] { TxtIFSC, TxtIFSC2, TxtIFSC3, TxtIFSC4, TxtIFSC5 };
        DropDownList[] AccTypes = new DropDownList[] { DdlAcctype, DdlAcctype2, DdlAcctype3, DdlAcctype4, DdlAcctype5 };
        TextBox[] AccNos = new TextBox[] { TxtAcNo, TxtAcNo2, TxtAcNo3, TxtAcNo4, TxtAcNo5 };
        TextBox[] Beneficiery = new TextBox[] { TxtBeneficiary, TxtBeneficiary2, TxtBeneficiary3, TxtBeneficiary4, TxtBeneficiary5 };
        TextBox[] BankManager = new TextBox[] { TxtBankManager, TxtBankManager2, TxtBankManager3, TxtBankManager4, TxtBankManager5 };
        TextBox[] BankPhones = new TextBox[] { TxtBankPhone, TxtBankPhone2, TxtBankPhone3, TxtBankPhone4, TxtBankPhone5 };
        TextBox[] BankRmail = new TextBox[] { TxtBankEmail, TxtBankEmail2, TxtBankEmail3, TxtBankEmail4, TxtBankEmail5 };
        TextBox[] FMMobs = new TextBox[] { TxtFMMobile, TxtFMMobile2, TxtFMMobile3, TxtFMMobile4, TxtFMMobile5 };
        TextBox[] FMEmail = new TextBox[] { TxtFMEmail, TxtFMEmail2, TxtFMEmail3, TxtFMEmail4, TxtFMEmail5 };

        if (BankDdls[val].SelectedIndex < 1)
        {
            LblMessage.Text = "Please Select Bank !!";
            return false;
        }
        else if (IFCCodes[val].Text.Trim().Length < 3)
        {
            LblMessage.Text = "Please Enter IFSC Code !!";
            return false;
        }
        else if (AccTypes[val].SelectedIndex < 1)
        {
            LblMessage.Text = "Please Select Account Type !!";
            return false;
        }
        else if (AccNos[val].Text.Trim().Length < 3)
        {
            LblMessage.Text = "Please Enter Account No.!!";
            return false;
        }
        else if (Beneficiery[val].Text.Trim().Length < 3)
        {
            LblMessage.Text = "Please Enter Beneficiary Name!!";
            return false;
        }


        else if (BankManager[val].Text.Trim().Length < 3)
        {
            LblMessage.Text = "Please Enter Bank Manager !!";
            return false;
        }
        else if (BankPhones[val].Text.Trim().Length < 3)
        {
            LblMessage.Text = "Please Enter Bank Manager Contact No. !!";
            return false;
        }
        else if (BankRmail[val].Text.Trim().Length < 3)
        {
            LblMessage.Text = "Please Enter Bank Manager Email!!";
            return false;
        }
        else if (FMMobs[val].Text.Trim().Length < 3)
        {
            LblMessage.Text = "Please Enter Finance Manager Contact No.!!";
            return false;
        }
        else if (FMEmail[val].Text.Trim().Length < 3)
        {
            LblMessage.Text = "Please Enter Finance Manager Email Address!!";
            return false;
        }
     
        else
        {
            return true;
        }
    }
    #endregion
}
