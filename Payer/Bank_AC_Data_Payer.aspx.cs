using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;

public partial class Payer_Bank_AC_Data : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    PayerBankAccountBAL BankBAL = null;
    PayerBankAccountBO BankBO = null;
    BanksBAL GetBankBAL = null;
    HelperBAL HelpBAL = null;
    ZoneGroupBAL objZoneGroupBAL = null;
    //Added by Karthick Hiding error log from user on 16/03/2016
    Err_Log appErr = new Err_Log();
    string Err_Text = ConfigurationManager.AppSettings["ERRORMSG"].ToString();
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    UserBAL objUserBAL = new UserBAL();
    #endregion

    #region EVENT METHODS
    protected void Page_Load(object sender, EventArgs e)
    {
        bool flag1 = false;
        bool flag2= false;
        bool flag3 = false;
        bool flag4 = false;
        bool flag5 = false;
        DataTable gdt = null;
        GetBankBAL = new BanksBAL();
        BankBAL = new PayerBankAccountBAL();
        objZoneGroupBAL = new ZoneGroupBAL();
        HelpBAL = new HelperBAL();
        DataTable dt = null;
        DataTable dt1 = null;
        DataTable dt2 = null;
        DataTable dt3 = null;
        DataTable dt4 = null;
        DataTable DtZoneGroup = null;
        string StrZoneGroup1 = "";
        string StrZoneGroup2 = "";
        string StrZoneGroup3 = "";
        string StrZoneGroup4 = "";
        string StrZoneGroup = "";
        string userrole = Convert.ToString(Session["userrole"]);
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
                string entitycode = Convert.ToString(Session["entitycode"]);
                if (!IsPostBack)
                {
                    string ZoneAff = Convert.ToString(Session["UserZoneGroupAff"]);
                    if (ZoneAff.Equals("Y"))
                    {
                        TDzoneGrouptxt.Visible = true;
                        TDzoneGroupControl.Visible = true;

                        TDzoneGroup1txt.Visible = true;
                        TDzoneGroup1Control.Visible = true;

                        TDzoneGroup2txt.Visible = true;
                        TDzoneGroup2Control.Visible = true;

                        TDzoneGroup3txt.Visible = true;
                        TDzoneGroup3Control.Visible = true;

                        TDzoneGroup4txt.Visible = true;
                        TDzoneGroup4Control.Visible = true;
                    }
                    else
                    {
                        TDzoneGrouptxt.Visible = false;
                        TDzoneGroupControl.Visible = false;
                        TDzoneGroup1txt.Visible = false;
                        TDzoneGroup1Control.Visible = false;
                        TDzoneGroup2txt.Visible = false;
                        TDzoneGroup2Control.Visible = false;
                        TDzoneGroup3txt.Visible = false;
                        TDzoneGroup3Control.Visible = false;
                        TDzoneGroup4txt.Visible = false;
                        TDzoneGroup4Control.Visible = false;
                    }
                    if (userrole.Contains("Claims"))
                    {
                        BtnSaveUpdate.Visible = false;
                        Button1.Visible = false;
                        Button2.Visible = false;
                        Button3.Visible = false;
                        Button4.Visible = false;
                    }
                    TextBox[] AccNos = new TextBox[] { TxtAcNo, TxtAcNo2, TxtAcNo3, TxtAcNo4, TxtAcNo5 };
                    TextBox[] BankPhones = new TextBox[] { TxtBankPhone, TxtBankPhone2, TxtBankPhone3, TxtBankPhone4, TxtBankPhone5 };
                    TextBox[] IFCCodes = new TextBox[] { TxtIFSC, TxtIFSC2, TxtIFSC3, TxtIFSC4, TxtIFSC5 };
                    TextBox[] FMMobs = new TextBox[] { TxtFMMobile, TxtFMMobile2, TxtFMMobile3, TxtFMMobile4, TxtFMMobile5 };
                    DropDownList[] BankDdls = new DropDownList[] { DdlBank, DdlBank2, DdlBank3, DdlBank4, DdlBank5 };
                    DropDownList[] AccTypes = new DropDownList[] { DdlAcctype, DdlAcctype2, DdlAcctype3, DdlAcctype4, DdlAcctype5 };
                    DropDownList[] ZoneGroup = new DropDownList[] { DdlZoneGroup, DdlZoneGroup1, DdlZoneGroup2, DdlZoneGroup3, DdlZoneGroup4 };

                    for (int i = 0; i < AccNos.Length; i++)
                    {
                        AccNos[i].Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                        BankPhones[i].Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                        //IFCCodes[i].Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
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


                   
                    string Cachekey = entitycode + "ZoneGroupMaster";
                    if (Cache[Cachekey] == null)
                    {
                        objZoneGroupBAL.LoadZoneGroup(entitycode);
                    }
                    DtZoneGroup = (DataTable)Cache[Cachekey];

                    for (int i = 0; i < BankDdls.Length; i++)
                    {

                        BankDdls[i].DataSource = hospDT;
                        BankDdls[i].DataTextField = Convert.ToString(hospDT.Columns["ENTITYNAME"]);
                        BankDdls[i].DataValueField = Convert.ToString(hospDT.Columns["ENTITYCODE"]);
                        BankDdls[i].DataBind();

                        BankDdls[i].Items.Insert(0, "Select Bank");
                        BankDdls[i].Items[0].Value = "0";
                        AccTypes[i].Items.AddRange(HelpBAL.GetAccType());

                        ZoneGroup[i].DataSource = DtZoneGroup;
                        ZoneGroup[i].DataTextField = Convert.ToString(DtZoneGroup.Columns["ZONEGROUPNAME"]);
                        ZoneGroup[i].DataValueField = Convert.ToString(DtZoneGroup.Columns["ZONEGROUPID"]);
                        ZoneGroup[i].DataBind();
                        ZoneGroup[i].Items.Insert(0, "Select Zone Group");
                        ZoneGroup[i].Items[0].Value = "0";
                    }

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
                        dt = BankBAL.GetPayerBankExtraInfo(entitycode, bankcode, grow["ACCNO"].ToString());
                        if (dt.Rows.Count > 0)
                        {
                            TxtCountryCode.Text = dt.Rows[0]["DebitACCountryCode"].ToString();
                            TxtCityCode.Text = dt.Rows[0]["DebitACCityCode"].ToString();
                            TxtCurrency.Text = dt.Rows[0]["PaymentCurrency"].ToString();
                            TxtRecordType.Text = dt.Rows[0]["RecordType"].ToString();

                            StrZoneGroup = dt.Rows[0]["ZONEGROUPID"].ToString();
                            if (DdlZoneGroup.Items.FindByValue(StrZoneGroup) != null)
                            {
                                DdlZoneGroup.ClearSelection();
                                DdlZoneGroup.Items.FindByValue(StrZoneGroup).Selected = true;
                            }
                            flag1=ChkUserZoneGroup(DdlZoneGroup.SelectedItem.Text);
                            if (flag1 == true)
                            {
                                BtnSaveUpdate.Visible = true;
                                DdlBank.Enabled = false;
                                TxtIFSC.Enabled = false;
                                DdlAcctype.Enabled = false;
                                TxtAcNo.Enabled = false;
                                TxtBeneficiary.Enabled = false;
                                TxtBankManager.Enabled = false;
                                TxtBankPhone.Enabled = false;
                                TxtBankEmail.Enabled = false;
                                TxtFMMobile.Enabled = false;
                                TxtFMEmail.Enabled = false;
                                TxtEmail1.Enabled = false;
                                TxtEmail2.Enabled = false;
                                TxtEmail3.Enabled = false;
                                TxtEmail4.Enabled = false;
                                ChkConf.Enabled = false;
                                TxtRecordType.Enabled = false;
                                TxtCountryCode.Enabled = false;
                                TxtCityCode.Enabled = false;
                                TxtCurrency.Enabled = false;
                                DdlZoneGroup.Enabled = false;
                            }                          
                        }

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
                        if (grow["IndPymtConf"].ToString().Equals("1"))
                        {
                            ChkConf.Checked = true;
                            chkind1.Checked = true;
                            Chkind2.Checked = true;
                            Chkind3.Checked = true;
                            Chkind4.Checked = true;
                        }
                        if (grow["h2hmapping"].ToString().Equals("1"))
                        {
                            Chkh2hM.Checked = true;
                        }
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
                        dt1 = BankBAL.GetPayerBankExtraInfo(entitycode, bankcode2, grow["ACCNO2"].ToString());//added datatable
                        if (dt1.Rows.Count > 0)
                        {
                            TxtCountryCode1.Text = dt1.Rows[0]["DebitACCountryCode"].ToString();
                            TxtCityCode1.Text = dt1.Rows[0]["DebitACCityCode"].ToString();
                            TxtCurrency1.Text = dt1.Rows[0]["PaymentCurrency"].ToString();
                            TxtRecordType1.Text = dt1.Rows[0]["RecordType"].ToString();

                            StrZoneGroup1 = dt1.Rows[0]["ZONEGROUPID"].ToString();
                            if (DdlZoneGroup1.Items.FindByValue(StrZoneGroup1) != null)
                            {
                                DdlZoneGroup1.ClearSelection();
                                DdlZoneGroup1.Items.FindByValue(StrZoneGroup1).Selected = true;
                            }
                            flag2 = ChkUserZoneGroup(DdlZoneGroup1.SelectedItem.Text);
                            if (flag2==true)
                            {
                                Button1.Visible = true;
                                DdlBank2.Enabled = false;
                                TxtIFSC2.Enabled = false;
                                DdlAcctype2.Enabled = false;
                                TxtAcNo2.Enabled = false;
                                TxtBeneficiary2.Enabled = false;
                                TxtBankManager2.Enabled = false;
                                TxtBankPhone2.Enabled = false;
                                TxtBankEmail2.Enabled = false;
                                TxtFMMobile2.Enabled = false;
                                TxtFMEmail2.Enabled = false;
                                TxtEmail21.Enabled = false;
                                TxtEmail22.Enabled = false;
                                TxtEmail23.Enabled = false;
                                TxtEmail24.Enabled = false;
                                chkind1.Enabled = false;
                                TxtRecordType1.Enabled = false;
                                TxtCountryCode1.Enabled = false;
                                TxtCityCode1.Enabled = false;
                                TxtCurrency1.Enabled = false;
                                DdlZoneGroup1.Enabled = false;
                            }
                        }

                        //dt = BankBAL.GetPayerBankExtraInfo(entitycode, bankcode2,Convert.ToString(grow["ACCNO2"]));
                        TxtBankEmail2.Text = grow["MGREMAIL2"].ToString();
                        TxtBankManager2.Text = grow["BANKMGR2"].ToString();
                        TxtBankPhone2.Text = grow["MGRPHONE2"].ToString();
                        TxtBeneficiary2.Text = grow["BENEFICIARY2"].ToString();
                        TxtFMEmail2.Text = grow["FM2EMAIL2"].ToString();
                        TxtFMMobile2.Text = grow["FM2PHONE2"].ToString();
                        TxtEmail21.Text = grow["FM2EMAIL22"].ToString();
                        TxtEmail22.Text = grow["FM2EMAIL23"].ToString();
                        TxtEmail23.Text = grow["FM2EMAIL24"].ToString();
                        TxtEmail24.Text = grow["FM2EMAIL25"].ToString();
                        if (grow["h2hmapping1"].ToString().Equals("1"))
                        {
                            Chkh2hM1.Checked = true;
                        }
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
                        dt2 = BankBAL.GetPayerBankExtraInfo(entitycode, bankcode3, grow["ACCNO3"].ToString());//added datatable
                        if (dt2.Rows.Count > 0)
                        {
                            TxtCountryCode2.Text = dt2.Rows[0]["DebitACCountryCode"].ToString();
                            TxtCityCode2.Text = dt2.Rows[0]["DebitACCityCode"].ToString();
                            TxtCurrency2.Text = dt2.Rows[0]["PaymentCurrency"].ToString();
                            TxtRecordType2.Text = dt2.Rows[0]["RecordType"].ToString();

                            StrZoneGroup2 = dt2.Rows[0]["ZONEGROUPID"].ToString();
                            if (DdlZoneGroup2.Items.FindByValue(StrZoneGroup2) != null)
                            {
                                DdlZoneGroup2.ClearSelection();
                                DdlZoneGroup2.Items.FindByValue(StrZoneGroup2).Selected = true;
                            }
                            flag3 = ChkUserZoneGroup(DdlZoneGroup2.SelectedItem.Text);
                            if (flag3 == true)
                            {
                                Button2.Visible = true;
                                DdlBank3.Enabled = false;
                                TxtIFSC3.Enabled = false;
                                DdlAcctype3.Enabled = false;
                                TxtAcNo3.Enabled = false;
                                TxtBeneficiary3.Enabled = false;
                                TxtBankManager3.Enabled = false;
                                TxtBankPhone3.Enabled = false;
                                TxtBankEmail3.Enabled = false;
                                TxtFMMobile3.Enabled = false;
                                TxtFMEmail3.Enabled = false;
                                TxtEmail31.Enabled = false;
                                TxtEmail32.Enabled = false;
                                TxtEmail33.Enabled = false;
                                TxtEmail34.Enabled = false;
                                Chkind2.Enabled = false;
                                TxtRecordType2.Enabled = false;
                                TxtCountryCode2.Enabled = false;
                                TxtCityCode2.Enabled = false;
                                TxtCurrency2.Enabled = false;
                                DdlZoneGroup2.Enabled = false;
                            }
                        }

                        //dt = BankBAL.GetPayerBankExtraInfo(entitycode, bankcode3, Convert.ToString(grow["ACCNO3"]));
                        TxtBankEmail3.Text = grow["MGREMAIL3"].ToString();
                        TxtBankManager3.Text = grow["BANKMGR3"].ToString();
                        TxtBankPhone3.Text = grow["MGRPHONE3"].ToString();
                        TxtBeneficiary3.Text = grow["BENEFICIARY3"].ToString();
                        TxtFMEmail3.Text = grow["FM3EMAIL3"].ToString();
                        TxtFMMobile3.Text = grow["FM3PHONE3"].ToString();
                        TxtEmail31.Text = grow["FM3EMAIL32"].ToString();
                        TxtEmail32.Text = grow["FM3EMAIL33"].ToString();
                        TxtEmail33.Text = grow["FM3EMAIL34"].ToString();
                        TxtEmail34.Text = grow["FM3EMAIL35"].ToString();
                        if (grow["h2hmapping2"].ToString().Equals("1"))
                        {
                            Chkh2hM2.Checked = true;
                        }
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
                        dt3 = BankBAL.GetPayerBankExtraInfo(entitycode, bankcode4, grow["ACCNO4"].ToString());//added datatable
                        if (dt3.Rows.Count > 0)
                        {
                            TxtCountryCode3.Text = dt3.Rows[0]["DebitACCountryCode"].ToString();
                            TxtCityCode3.Text = dt3.Rows[0]["DebitACCityCode"].ToString();
                            TxtCurrency3.Text = dt3.Rows[0]["PaymentCurrency"].ToString();
                            TxtRecordType3.Text = dt3.Rows[0]["RecordType"].ToString();

                            StrZoneGroup3 = dt3.Rows[0]["ZONEGROUPID"].ToString();
                            if (DdlZoneGroup3.Items.FindByValue(StrZoneGroup3) != null)
                            {
                                DdlZoneGroup3.ClearSelection();
                                DdlZoneGroup3.Items.FindByValue(StrZoneGroup3).Selected = true;
                            }
                            flag4 = ChkUserZoneGroup(DdlZoneGroup3.SelectedItem.Text);
                            if (flag4 == true)
                            {
                                Button3.Visible = true;
                                DdlBank4.Enabled = false;
                                TxtIFSC4.Enabled = false;
                                DdlAcctype4.Enabled = false;
                                TxtAcNo4.Enabled = false;
                                TxtBeneficiary4.Enabled = false;
                                TxtBankManager4.Enabled = false;
                                TxtBankPhone4.Enabled = false;
                                TxtBankEmail4.Enabled = false;
                                TxtFMMobile4.Enabled = false;
                                TxtFMEmail4.Enabled = false;
                                TxtEmail41.Enabled = false;
                                TxtEmail42.Enabled = false;
                                TxtEmail43.Enabled = false;
                                TxtEmail44.Enabled = false;
                                Chkind3.Enabled = false;
                                TxtRecordType3.Enabled = false;
                                TxtCountryCode3.Enabled = false;
                                TxtCityCode3.Enabled = false;
                                TxtCurrency3.Enabled = false;
                                DdlZoneGroup3.Enabled = false;
                            }
                        }

                        // dt = BankBAL.GetPayerBankExtraInfo(entitycode, bankcode4, Convert.ToString(grow["ACCNO4"]));
                        TxtBankEmail4.Text = grow["MGREMAIL4"].ToString();
                        TxtBankManager4.Text = grow["BANKMGR4"].ToString();
                        TxtBankPhone4.Text = grow["MGRPHONE4"].ToString();
                        TxtBeneficiary4.Text = grow["BENEFICIARY4"].ToString();
                        TxtFMEmail4.Text = grow["FM4EMAIL4"].ToString();
                        TxtFMMobile4.Text = grow["FM4PHONE4"].ToString();
                        TxtEmail41.Text = grow["FM4EMAIL42"].ToString();
                        TxtEmail42.Text = grow["FM4EMAIL43"].ToString();
                        TxtEmail43.Text = grow["FM4EMAIL44"].ToString();
                        TxtEmail44.Text = grow["FM4EMAIL45"].ToString();
                        if (grow["h2hmapping3"].ToString().Equals("1"))
                        {
                            Chkh2hM3.Checked = true;
                        }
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
                        dt4 = BankBAL.GetPayerBankExtraInfo(entitycode, bankcode5, grow["ACCNO5"].ToString());//added datatable
                        if (dt4.Rows.Count > 0)
                        {
                            TxtCountryCode4.Text = dt4.Rows[0]["DebitACCountryCode"].ToString();
                            TxtCityCode4.Text = dt4.Rows[0]["DebitACCityCode"].ToString();
                            TxtCurrency4.Text = dt4.Rows[0]["PaymentCurrency"].ToString();
                            TxtRecordType4.Text = dt4.Rows[0]["RecordType"].ToString();

                            StrZoneGroup4 = dt4.Rows[0]["ZONEGROUPID"].ToString();
                            if (DdlZoneGroup4.Items.FindByValue(StrZoneGroup4) != null)
                            {
                                DdlZoneGroup4.ClearSelection();
                                DdlZoneGroup4.Items.FindByValue(StrZoneGroup4).Selected = true;
                            }
                            flag5 = ChkUserZoneGroup(DdlZoneGroup4.SelectedItem.Text);
                            if (flag5 == true)
                            {
                                Button4.Visible = true;
                                DdlBank5.Enabled = false;
                                TxtIFSC5.Enabled = false;
                                DdlAcctype5.Enabled = false;
                                TxtAcNo5.Enabled = false;
                                TxtBeneficiary5.Enabled = false;
                                TxtBankManager5.Enabled = false;
                                TxtBankPhone5.Enabled = false;
                                TxtBankEmail5.Enabled = false;
                                TxtFMMobile5.Enabled = false;
                                TxtFMEmail5.Enabled = false;
                                TxtEmail51.Enabled = false;
                                TxtEmail52.Enabled = false;
                                TxtEmail53.Enabled = false;
                                TxtEmail54.Enabled = false;
                                Chkind4.Enabled = false;
                                TxtRecordType4.Enabled = false;
                                TxtCountryCode4.Enabled = false;
                                TxtCityCode4.Enabled = false;
                                TxtCurrency4.Enabled = false;
                                DdlZoneGroup4.Enabled = false;
                            }
                          
                        }

                        // dt = BankBAL.GetPayerBankExtraInfo(entitycode, bankcode5, Convert.ToString(grow["ACCNO5"]));
                        TxtBankEmail5.Text = grow["MGREMAIL5"].ToString();
                        TxtBankManager5.Text = grow["BANKMGR5"].ToString();
                        TxtBankPhone5.Text = grow["MGRPHONE5"].ToString();
                        TxtBeneficiary5.Text = grow["BENEFICIARY5"].ToString();
                        TxtFMEmail5.Text = grow["FM5EMAIL5"].ToString();
                        TxtFMMobile5.Text = grow["FM5PHONE5"].ToString();
                        TxtEmail51.Text = grow["FM5EMAIL52"].ToString();
                        TxtEmail52.Text = grow["FM5EMAIL53"].ToString();
                        TxtEmail53.Text = grow["FM5EMAIL54"].ToString();
                        TxtEmail54.Text = grow["FM5EMAIL55"].ToString();
                        if (grow["h2hmapping4"].ToString().Equals("1"))
                        {
                            Chkh2hM4.Checked = true;
                        }
                    }
                    else
                    {
                        ViewState["insert_update"] = "insert";
                        ViewState["BANKCODE1"] = "";
                        ViewState["BANKCODE2"] = "";
                        ViewState["BANKCODE3"] = "";
                        ViewState["BANKCODE4"] = "";
                    }

                    if (userrole.Equals("Viewer"))
                    {
                        BtnSaveUpdate.Visible = false;
                        Button1.Visible = false;
                        Button2.Visible = false;
                        Button3.Visible = false;
                        Button4.Visible = false;
                        DisableFields();
                    }
                }
            }
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            LblMessage.Text = Err_Text;
            appErr.Err_Log_Write("Page_Load ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            LblMessage.Text = Err_Text;
            appErr.Err_Log_Write("Page_Load ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
        finally
        {
            if (gdt != null)
            {
                gdt.Dispose();
            }
            if (dt != null)
            {
                dt.Dispose();
            }
            if (dt1 != null)
            {
                dt1.Dispose();
            }
            if (dt2 != null)
            {
                dt2.Dispose();
            }
            if (dt3 != null)
            {
                dt3.Dispose();
            }
            if (dt4 != null)
            {
                dt4.Dispose();
            }
            GetBankBAL = null;
            BankBAL = null;
            HelpBAL = null;
        }
    }

    protected void BtnSaveUpdate_Click(object sender, EventArgs e)
    {
        BankBO = new PayerBankAccountBO();
        BankBAL = new PayerBankAccountBAL();
        int h2hm = 0;
        try
        {
            if (FinalValidation(0))
            {
                string entitycode = Convert.ToString(Session["entitycode"]);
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
                BankBO.RecordType = TxtRecordType.Text.Trim().ToUpper();
                BankBO.CountryCode = TxtCountryCode.Text.Trim().ToUpper();
                BankBO.CityCode = TxtCityCode.Text.Trim().ToUpper();
                BankBO.Currency = TxtCurrency.Text.Trim().ToUpper();
                if (DdlZoneGroup.SelectedItem.Value.Length > 1)
                {
                    BankBO.FmZoneZroup = Convert.ToInt64(DdlZoneGroup.SelectedItem.Value);
                }
                else
                {
                    BankBO.FmZoneZroup = 0;
                }
                if (Chkh2hM.Checked)
                {
                    h2hm = 1;
                }
                else
                {
                    h2hm = 0;
                }
                if (ChkConf.Checked)
                {
                    BankBO.IndPymtConf = 1;
                }
                else
                {
                    BankBO.IndPymtConf = 0;
                }
                string insert_update = Convert.ToString(ViewState["insert_update"]);
                if (!EftInformationExits(BankBO.Accno, BankBO.Bankcode, BankBO.Payercode, 1))
                {
                    if (!CheckzonGroupDubli(BankBO.Payercode, BankBO.FmZoneZroup, 1))
                    {
                        if (insert_update.Equals("insert"))
                        {
                            BankBAL.InsertPayerAccDetails(BankBO, h2hm, "insert");
                        }
                        else
                        {
                            BankBAL.InsertPayerAccDetails(BankBO, h2hm, "Update");
                        }
                        LblMessage.Text = "Payer Bank Account Details has been " + insert_update + "d.";
                        ViewState["insert_update"] = "update";
                        ViewState["BANKCODE1"] = Convert.ToString(DdlBank.SelectedValue);
                    }
                    else
                    {
                        LblMessage.Text = "Payer/Zone Group Used To other Payer Finance Manager.";
                    }
                }
                else
                {
                    LblMessage.Text = "Payer Payer/Bank/Bank Account Combination Allready Used.";
                }
            }
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            LblMessage.Text = Err_Text;
            appErr.Err_Log_Write("BtnSaveUpdate_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            LblMessage.Text = Err_Text;
            appErr.Err_Log_Write("BtnSaveUpdate_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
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
        BankBAL = new PayerBankAccountBAL();
        int h2hm1 = 0;
        try
        {
            if (Convert.ToString(ViewState["BANKCODE1"]).Length > 3)
            {
                if (FinalValidation(1))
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
                    BankBO.Fmemail21 = TxtEmail21.Text.Trim();
                    BankBO.Fmemail22 = TxtEmail22.Text.Trim();
                    BankBO.Fmemail23 = TxtEmail23.Text.Trim();
                    BankBO.Fmemail24 = TxtEmail24.Text.Trim();
                    BankBO.Payercode = entitycode;
                    BankBO.RecordType = TxtRecordType1.Text.Trim().ToUpper();
                    BankBO.CountryCode = TxtCountryCode1.Text.Trim().ToUpper();
                    BankBO.CityCode = TxtCityCode1.Text.Trim().ToUpper();
                    BankBO.Currency = TxtCurrency1.Text.Trim().ToUpper();
                    if (DdlZoneGroup1.SelectedItem.Value.Length > 1)
                    {
                        BankBO.FmZoneZroup = Convert.ToInt64(DdlZoneGroup1.SelectedItem.Value);
                    }
                    else
                    {
                        BankBO.FmZoneZroup = 0;
                    }
                    if (Chkh2hM1.Checked)
                    {
                        h2hm1 = 1;
                    }
                    else
                    {
                        h2hm1 = 0;
                    }
                    string insert_update = Convert.ToString(ViewState["insert_update"]);
                    if (!EftInformationExits(BankBO.Accno2, BankBO.Bankcode2, BankBO.Payercode, 2))
                    {
                        if (!CheckzonGroupDubli(BankBO.Payercode, BankBO.FmZoneZroup, 2))
                        {
                            if (insert_update.Equals("insert"))
                            {
                                BankBAL.InsertPayerAccDetails2(BankBO, h2hm1, "insert");
                            }
                            else
                            {
                                BankBAL.InsertPayerAccDetails2(BankBO, h2hm1, "Update");
                            }
                            LblMessage.Text = "Payer Bank Account Details has been " + insert_update + "d.";
                            ViewState["insert_update"] = "update";
                            ViewState["BANKCODE2"] = Convert.ToString(DdlBank2.SelectedValue);
                        }
                        else
                        {
                            LblMessage.Text = "Payer/Zone Group Used To other Payer Finance Manager. ";
                        }
                    }
                    else
                    {
                        LblMessage.Text = "Payer Payer/Bank/Bank Account Combination Allready Used.";
                    }
                }
            }
            else
            {
                LblMessage.Text = "Please add First Bank A/C Information before adding Second Bank A/C.";
            }
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            LblMessage.Text = Err_Text;
            appErr.Err_Log_Write("Button1_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            LblMessage.Text = Err_Text;
            appErr.Err_Log_Write("Button1_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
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
        BankBAL = new PayerBankAccountBAL();
        int h2hm2 = 0;
        try
        {
            if (Convert.ToString(ViewState["BANKCODE2"]).Length > 3)
            {
                if (FinalValidation(2))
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
                    BankBO.Fmemail31 = TxtEmail31.Text.Trim();
                    BankBO.Fmemail32 = TxtEmail32.Text.Trim();
                    BankBO.Fmemail33 = TxtEmail33.Text.Trim();
                    BankBO.Fmemail34 = TxtEmail34.Text.Trim();
                    BankBO.Payercode = entitycode;
                    BankBO.RecordType = TxtRecordType2.Text.Trim().ToUpper();
                    BankBO.CountryCode = TxtCountryCode2.Text.Trim().ToUpper();
                    BankBO.CityCode = TxtCityCode2.Text.Trim().ToUpper();
                    BankBO.Currency = TxtCurrency2.Text.Trim().ToUpper();
                    if (DdlZoneGroup2.SelectedItem.Value.Length > 1)
                    {
                        BankBO.FmZoneZroup = Convert.ToInt64(DdlZoneGroup2.SelectedItem.Value);
                    }
                    else
                    {
                        BankBO.FmZoneZroup = 0;
                    }
                    if (Chkh2hM2.Checked)
                    {
                        h2hm2 = 1;
                    }
                    else
                    {
                        h2hm2 = 0;
                    }
                    if (!EftInformationExits(BankBO.Accno3, BankBO.Bankcode3, BankBO.Payercode, 3))
                    {
                        if (!CheckzonGroupDubli(BankBO.Payercode, BankBO.FmZoneZroup, 3))
                        {
                            if (insert_update.Equals("insert"))
                            {
                                BankBAL.InsertPayerAccDetails3(BankBO, h2hm2, "insert");
                            }
                            else
                            {
                                BankBAL.InsertPayerAccDetails3(BankBO, h2hm2, "Update");
                            }
                            LblMessage.Text = "Payer Bank Account Details has been " + insert_update + "d.";
                            ViewState["insert_update"] = "update";
                            ViewState["BANKCODE3"] = Convert.ToString(DdlBank3.SelectedValue);
                        }
                        else
                        {
                            LblMessage.Text = "Payer/Zone Group Used To other Payer Finance Manager.";
                        }
                    }
                    else
                    {
                        LblMessage.Text = "Payer Payer/Bank/Bank Account Combination Allready Used.";
                    }

                }
            }
            else
            {
                LblMessage.Text = "Please add Second Bank A/C Information before adding Third Bank A/C.";
            }
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            LblMessage.Text = Err_Text;
            appErr.Err_Log_Write("Button2_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            LblMessage.Text = Err_Text;
            appErr.Err_Log_Write("Button2_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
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
        BankBAL = new PayerBankAccountBAL();
        int h2hm3 = 0;
        try
        {
            if (Convert.ToString(ViewState["BANKCODE3"]).Length > 3)
            {
                if (FinalValidation(3))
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
                    BankBO.Fmemail41 = TxtEmail41.Text.Trim();
                    BankBO.Fmemail42 = TxtEmail42.Text.Trim();
                    BankBO.Fmemail43 = TxtEmail43.Text.Trim();
                    BankBO.Fmemail44 = TxtEmail44.Text.Trim();
                    BankBO.Payercode = entitycode;
                    BankBO.RecordType = TxtRecordType3.Text.Trim().ToUpper();
                    BankBO.CountryCode = TxtCountryCode3.Text.Trim().ToUpper();
                    BankBO.CityCode = TxtCityCode3.Text.Trim().ToUpper();
                    BankBO.Currency = TxtCurrency3.Text.Trim().ToUpper();
                    if (DdlZoneGroup3.SelectedItem.Value.Length > 1)
                    {
                        BankBO.FmZoneZroup = Convert.ToInt64(DdlZoneGroup3.SelectedItem.Value);
                    }
                    else
                    {
                        BankBO.FmZoneZroup = 0;
                    }
                    if (Chkh2hM3.Checked)
                    {
                        h2hm3 = 1;
                    }
                    else
                    {
                        h2hm3 = 0;
                    }
                    if (!EftInformationExits(BankBO.Accno4, BankBO.Bankcode4, BankBO.Payercode, 4))
                    {
                        if (!CheckzonGroupDubli(BankBO.Payercode, BankBO.FmZoneZroup, 4))
                        {
                            if (insert_update.Equals("insert"))
                            {
                                BankBAL.InsertPayerAccDetails4(BankBO, h2hm3, "insert");
                            }
                            else
                            {
                                BankBAL.InsertPayerAccDetails4(BankBO, h2hm3, "Update");
                            }
                            LblMessage.Text = "Payer Bank Account Details has been " + insert_update + "d.";
                            ViewState["insert_update"] = "update";
                            ViewState["BANKCODE4"] = Convert.ToString(DdlBank4.SelectedValue);
                        }
                        else
                        {
                            LblMessage.Text = "Payer/Zone Group Used To other Payer Finance Manager.";
                        }
                    }
                    else
                    {
                        LblMessage.Text = "Payer Payer/Bank/Bank Account Combination Allready Used.";
                    }
                }
            }
            else
            {
                LblMessage.Text = "Please add Third Bank A/C Information before adding Fourth Bank A/C.";
            }
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            LblMessage.Text = Err_Text;
            appErr.Err_Log_Write("Button3_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            LblMessage.Text = Err_Text;
            appErr.Err_Log_Write("Button3_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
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
        BankBAL = new PayerBankAccountBAL();
        int h2hm4 = 0;
        try
        {
            if (Convert.ToString(ViewState["BANKCODE4"]).Length > 3)
            {
                if (FinalValidation(4))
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
                    BankBO.Fmemail51 = TxtEmail51.Text.Trim();
                    BankBO.Fmemail52 = TxtEmail52.Text.Trim();
                    BankBO.Fmemail53 = TxtEmail53.Text.Trim();
                    BankBO.Fmemail54 = TxtEmail54.Text.Trim();
                    BankBO.Payercode = entitycode;
                    BankBO.RecordType = TxtRecordType4.Text.Trim().ToUpper();
                    BankBO.CountryCode = TxtCountryCode4.Text.Trim().ToUpper();
                    BankBO.CityCode = TxtCityCode4.Text.Trim().ToUpper();
                    BankBO.Currency = TxtCurrency4.Text.Trim().ToUpper();
                    if (DdlZoneGroup4.SelectedItem.Value.Length > 1)
                    {
                        BankBO.FmZoneZroup = Convert.ToInt64(DdlZoneGroup4.SelectedItem.Value);
                    }
                    else
                    {
                        BankBO.FmZoneZroup = 0;
                    }
                    if (Chkh2hM4.Checked)
                    {
                        h2hm4 = 1;
                    }
                    else
                    {
                        h2hm4 = 0;
                    }
                    if (!EftInformationExits(BankBO.Accno5, BankBO.Bankcode5, BankBO.Payercode, 5))
                    {
                        if (!CheckzonGroupDubli(BankBO.Payercode, BankBO.FmZoneZroup, 5))
                        {
                            if (insert_update.Equals("insert"))
                            {
                                BankBAL.InsertPayerAccDetails5(BankBO,h2hm4, "insert");
                            }
                            else
                            {
                                BankBAL.InsertPayerAccDetails5(BankBO,h2hm4, "Update");
                            }
                            LblMessage.Text = "Payer Bank Account Details has been " + insert_update + "d.";

                            ViewState["insert_update"] = "update";
                        }
                        else
                        {
                            LblMessage.Text = "Payer/Zone Group Used To other Payer Finance Manager.";
                        }
                    }
                    else
                    {
                        LblMessage.Text = "Payer Payer/Bank/Bank Account Combination Allready Used.";
                    }
                }
            }
            else
            {
                LblMessage.Text = "Please add Fourth Bank A/C Information before adding Fifth Bank A/C.";
            }
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            LblMessage.Text = Err_Text;
            appErr.Err_Log_Write("Button4_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            LblMessage.Text = Err_Text;
            appErr.Err_Log_Write("Button4_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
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
        HelpBAL = new HelperBAL();
        string specialCharError = HelpBAL.SpecialCharacterErrorMsg();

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
            LblMessage.Text = "Please Select Bank.";
            return false;
        }
        if (IFCCodes[val].Text.Trim().Length < 3)
        {
            LblMessage.Text = "Please Enter IFSC Code.";
            return false;
        }

        if (IFCCodes[val].Text.Trim().Length > 0)
        {
            if (!HelpBAL.checkSpecialChar(IFCCodes[val].Text.Trim()))
            {
                LblMessage.Text = specialCharError + " in IFSC Code.";
                return false;
            }
        }

        if (AccTypes[val].SelectedIndex < 1)
        {
            LblMessage.Text = "Please Select Account Type.";
            return false;
        }
        if (AccNos[val].Text.Trim().Length < 3)
        {
            LblMessage.Text = "Please Enter Account No.";
            return false;
        }
        if (Beneficiery[val].Text.Trim().Length < 3)
        {
            LblMessage.Text = "Please Enter Beneficiary Name.";
            return false;
        }
        if (Beneficiery[val].Text.Trim().Length > 0)
        {
            if (!HelpBAL.checkSpecialChar(Beneficiery[val].Text.Trim()))
            {
                LblMessage.Text = specialCharError + " in Beneficiary Name.";
                return false;
            }
        }

        if (BankManager[val].Text.Trim().Length < 3)
        {
            LblMessage.Text = "Please Enter Bank Manager.";
            return false;
        }
        if (BankManager[val].Text.Trim().Length > 0)
        {
            if (!HelpBAL.checkSpecialChar(BankManager[val].Text.Trim()))
            {
                LblMessage.Text = specialCharError + " in Bank Manager.";
                return false;
            }
        }

        if (BankPhones[val].Text.Trim().Length < 3)
        {
            LblMessage.Text = "Please Enter Bank Manager Contact No.";
            return false;
        }
        if (BankPhones[val].Text.Trim().Length > 0)
        {
            if (!HelpBAL.checkNumeric(BankPhones[val].Text.Trim()))
            {
                LblMessage.Text = specialCharError + " in Bank Manager Contact No.";
                return false;
            }
        }

        if (BankRmail[val].Text.Trim().Length < 3)
        {
            LblMessage.Text = "Please Enter Bank Manager Email.";
            return false;
        }
        if (BankRmail[val].Text.Trim().Length > 0)
        {
            if (!HelpBAL.checkSpecialChar(BankRmail[val].Text.Trim()))
            {
                LblMessage.Text = specialCharError + " in Bank Manager Email.";
                return false;
            }
        }

        if (FMMobs[val].Text.Trim().Length < 3)
        {
            LblMessage.Text = "Please Enter Finance Manager Contact No.";
            return false;
        }
        if (FMMobs[val].Text.Trim().Length > 0)
        {
            if (!HelpBAL.checkNumeric(FMMobs[val].Text.Trim()))
            {
                LblMessage.Text = specialCharError + " in Finance Manager Contact No.";
                return false;
            }
        }

        if (FMEmail[val].Text.Trim().Length < 3)
        {
            LblMessage.Text = "Please Enter Finance Manager Email Address.";
            return false;
        }
        if (FMEmail[val].Text.Trim().Length > 0)
        {
            if (!HelpBAL.checkSpecialChar(FMEmail[val].Text.Trim()))
            {
                LblMessage.Text = specialCharError + " in Finance Manager Email.";
                return false;
            }
        }


        if (val == 0)
        {
            TextBox[] spRemarks = new TextBox[] { TxtEmail1, TxtEmail2, TxtEmail3, TxtEmail4 };
            string[] spRemarksText = new string[] { "Senior FM Email", "AGM Finance Email", "GM Finance Email", "Finance Head Email" };
            for (int i = 0; i < spRemarks.Length; i++)
            {
                if (spRemarks[i].Text.Trim().Length > 0)
                {
                    if (!HelpBAL.checkSpecialChar(spRemarks[i].Text.Trim()))
                    {
                        LblMessage.Text = specialCharError + " in " + spRemarksText + ".";
                        return false;
                    }
                }
            }
        }

        if (val == 1)
        {
            TextBox[] spRemarks = new TextBox[] { TxtEmail21, TxtEmail22, TxtEmail23, TxtEmail24 };
            string[] spRemarksText = new string[] { "Senior FM Email", "AGM Finance Email", "GM Finance Email", "Finance Head Email" };
            for (int i = 0; i < spRemarks.Length; i++)
            {
                if (spRemarks[i].Text.Trim().Length > 0)
                {
                    if (!HelpBAL.checkSpecialChar(spRemarks[i].Text.Trim()))
                    {
                        LblMessage.Text = specialCharError + " in " + spRemarksText + ".";
                        return false;
                    }
                }
            }
        }

        if (val == 2)
        {
            TextBox[] spRemarks = new TextBox[] { TxtEmail31, TxtEmail32, TxtEmail33, TxtEmail34 };
            string[] spRemarksText = new string[] { "Senior FM Email", "AGM Finance Email", "GM Finance Email", "Finance Head Email" };
            for (int i = 0; i < spRemarks.Length; i++)
            {
                if (spRemarks[i].Text.Trim().Length > 0)
                {
                    if (!HelpBAL.checkSpecialChar(spRemarks[i].Text.Trim()))
                    {
                        LblMessage.Text = specialCharError + " in " + spRemarksText + ".";
                        return false;
                    }
                }
            }
        }

        if (val == 3)
        {
            TextBox[] spRemarks = new TextBox[] { TxtEmail41, TxtEmail42, TxtEmail43, TxtEmail44 };
            string[] spRemarksText = new string[] { "Senior FM Email", "AGM Finance Email", "GM Finance Email", "Finance Head Email" };
            for (int i = 0; i < spRemarks.Length; i++)
            {
                if (spRemarks[i].Text.Trim().Length > 0)
                {
                    if (!HelpBAL.checkSpecialChar(spRemarks[i].Text.Trim()))
                    {
                        LblMessage.Text = specialCharError + " in " + spRemarksText + ".";
                        return false;
                    }
                }
            }
        }

        if (val == 4)
        {
            TextBox[] spRemarks = new TextBox[] { TxtEmail51, TxtEmail52, TxtEmail53, TxtEmail54 };
            string[] spRemarksText = new string[] { "Senior FM Email", "AGM Finance Email", "GM Finance Email", "Finance Head Email" };
            for (int i = 0; i < spRemarks.Length; i++)
            {
                if (spRemarks[i].Text.Trim().Length > 0)
                {
                    if (!HelpBAL.checkSpecialChar(spRemarks[i].Text.Trim()))
                    {
                        LblMessage.Text = specialCharError + " in " + spRemarksText + ".";
                        return false;
                    }
                }
            }
        }

        return true;

    }

    public bool EftInformationExits(string accountno, string bankCode, string EntityCode, int tabno)
    {
        bool isenable = false;
        BankBAL = new PayerBankAccountBAL();
        try
        {
            isenable = BankBAL.EftInformationExits(accountno, bankCode, EntityCode, tabno);
        }
        finally
        {
        }
        return isenable;
    }

    public bool CheckzonGroupDubli(string EntityCode, Int64 zonegroupid, int tabno)
    {
        bool isenable = false;
        BankBAL = new PayerBankAccountBAL();
        try
        {
            if (Convert.ToString(Session["UserZoneGroupAff"]).Equals("Y"))
            {
                isenable = BankBAL.CheckzonGroupDubli(EntityCode, zonegroupid, tabno);
            }
            else
            {
                isenable = false;
            }
        }
        finally
        {
        }
        return isenable;
    }

    private bool ChkUserZoneGroup(string Zonegroup)
    {
        string userrole = Convert.ToString(Session["userrole"]);
        string entitycode = Convert.ToString(Session["entitycode"]);
        DataTable userZoneDt = new DataTable();
        bool flag = false;
        try
        {
            if (userrole.Equals("FinanceManager Claims"))
            {
                string userid = Convert.ToString(Session["userid"]);
                BankBAL = new PayerBankAccountBAL();
                userZoneDt = BankBAL.CheckBankkUserZineGruop(userid, entitycode, Zonegroup);
                if (userZoneDt.Rows.Count > 0)
                {
                    flag = true;                   
                }               
            }
        }
        finally
        { 
        
        
        }
        return flag;
    }

    private void DisableFields()
    {
        DdlBank.Enabled = false;
        TxtIFSC.Enabled = false;
        DdlAcctype.Enabled = false;
        TxtAcNo.Enabled = false;
        TxtBeneficiary.Enabled = false;
        TxtBankManager.Enabled = false;
        TxtBankPhone.Enabled = false;
        TxtBankEmail.Enabled = false;
        TxtFMMobile.Enabled = false;
        TxtFMEmail.Enabled = false;
        TxtEmail1.Enabled = false;
        TxtEmail2.Enabled = false;
        TxtEmail3.Enabled = false;
        TxtEmail4.Enabled = false;
        Chkh2hM.Enabled = false;
        ChkConf.Enabled = false;
        TxtRecordType.Enabled = false;
        TxtCountryCode.Enabled = false;
        TxtCityCode.Enabled = false;
        TxtCurrency.Enabled = false;
        DdlZoneGroup.Enabled = false;

        DdlBank2.Enabled = false;
        TxtIFSC2.Enabled = false;
        DdlAcctype2.Enabled = false;
        TxtAcNo2.Enabled = false;
        TxtBeneficiary2.Enabled = false;
        TxtBankManager2.Enabled = false;
        TxtBankPhone2.Enabled = false;
        TxtBankEmail2.Enabled = false;
        TxtFMMobile2.Enabled = false;
        TxtFMEmail2.Enabled = false;
        TxtEmail21.Enabled = false;
        TxtEmail22.Enabled = false;
        TxtEmail23.Enabled = false;
        TxtEmail24.Enabled = false;
        Chkh2hM1.Enabled = false;
        chkind1.Enabled = false;
        TxtRecordType1.Enabled = false;
        TxtCountryCode1.Enabled = false;
        TxtCityCode1.Enabled = false;
        TxtCurrency1.Enabled = false;
        DdlZoneGroup1.Enabled = false;

        DdlBank3.Enabled = false;
        TxtIFSC3.Enabled = false;
        DdlAcctype3.Enabled = false;
        TxtAcNo3.Enabled = false;
        TxtBeneficiary3.Enabled = false;
        TxtBankManager3.Enabled = false;
        TxtBankPhone3.Enabled = false;
        TxtBankEmail3.Enabled = false;
        TxtFMMobile3.Enabled = false;
        TxtFMEmail3.Enabled = false;
        TxtEmail31.Enabled = false;
        TxtEmail32.Enabled = false;
        TxtEmail33.Enabled = false;
        TxtEmail34.Enabled = false;
        Chkh2hM2.Enabled = false;
        Chkind2.Enabled = false;
        TxtRecordType2.Enabled = false;
        TxtCountryCode2.Enabled = false;
        TxtCityCode2.Enabled = false;
        TxtCurrency2.Enabled = false;
        DdlZoneGroup2.Enabled = false;

        DdlBank4.Enabled = false;
        TxtIFSC4.Enabled = false;
        DdlAcctype4.Enabled = false;
        TxtAcNo4.Enabled = false;
        TxtBeneficiary4.Enabled = false;
        TxtBankManager4.Enabled = false;
        TxtBankPhone4.Enabled = false;
        TxtBankEmail4.Enabled = false;
        TxtFMMobile4.Enabled = false;
        TxtFMEmail4.Enabled = false;
        TxtEmail41.Enabled = false;
        TxtEmail42.Enabled = false;
        TxtEmail43.Enabled = false;
        TxtEmail44.Enabled = false;
        Chkh2hM3.Enabled = false;
        Chkind3.Enabled = false;
        TxtRecordType3.Enabled = false;
        TxtCountryCode3.Enabled = false;
        TxtCityCode3.Enabled = false;
        TxtCurrency3.Enabled = false;
        DdlZoneGroup3.Enabled = false;

        DdlBank5.Enabled = false;
        TxtIFSC5.Enabled = false;
        DdlAcctype5.Enabled = false;
        TxtAcNo5.Enabled = false;
        TxtBeneficiary5.Enabled = false;
        TxtBankManager5.Enabled = false;
        TxtBankPhone5.Enabled = false;
        TxtBankEmail5.Enabled = false;
        TxtFMMobile5.Enabled = false;
        TxtFMEmail5.Enabled = false;
        TxtEmail51.Enabled = false;
        TxtEmail52.Enabled = false;
        TxtEmail53.Enabled = false;
        TxtEmail54.Enabled = false;
        Chkh2hM4.Enabled = false;
        Chkind4.Enabled = false;
        TxtRecordType4.Enabled = false;
        TxtCountryCode4.Enabled = false;
        TxtCityCode4.Enabled = false;
        TxtCurrency4.Enabled = false;
        DdlZoneGroup4.Enabled = false;
    }
    #endregion
}
