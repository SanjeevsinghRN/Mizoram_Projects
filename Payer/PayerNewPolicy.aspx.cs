using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using System.Globalization;

public partial class Payer_PayerNewPolicy : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    HelperBAL objHelpBAL = new HelperBAL();
    ClaimsValidationRulesBAL objValRuleBAL = new ClaimsValidationRulesBAL();
    NewEntityBAL objEntityBAL = new NewEntityBAL();
    PolicyBAL objPolcyBAL = new PolicyBAL();
    #endregion

    #region EVENT METHODS
    protected void Page_Load(object sender, EventArgs e)
    {
        DataTable PolDt = null;
        DataTable dt =null;
        try
        {
            if (Session["userid"] == null)
            {
                Response.Redirect("../hConnect/SessionExpiredhCon.htm");
            }
            else
            {
                Lblmsg.Text = "";
                if (!IsPostBack)
                {
                    TxtYear.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                    TxtHalfYear.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                    TxtQuarter.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                    TxtMonth.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");

                    TxtOneTime.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                    TxtAgeGrpFr.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                    TxtAgeGrpTo.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                    TxtSumFrom.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");

                    TxtSumTo.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                    TxtDesMob.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                    BtnSaveEdit.Attributes.Add("OnClick", "return FormFieldValidate();");
                    TxtWPeriod1.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");

                    TxtWPeriod2.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                    TxtRWperiod1.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                    TxtRWperiod2.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                    TxtAbsValue.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");

                    TxtPercValue.Attributes.Add("OnKeyPress", "javascript:return FloatValidate(event);");
                    TxtYear1.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                    TxtHalfYear1.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                    TxtQuarter1.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");

                    TxtMonth1.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                    TxtOneTime1.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                    TxtNoClaimBonus.Attributes.Add("OnKeyPress", "javascript:return FloatValidate(event);");
                    TxtFloaterFamily.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");

                    TxtFloaterFamily1.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                    TxtFloaterMember.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                    TxtFloaterMember1.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                    TxtFloaterPolicy.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");

                    TxtFloaterPolicy1.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                    TxtBufferFamily.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                    TxtBufferFamily1.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                    TxtBufferMember.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");

                    TxtBufferMember1.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                    TxtBufferPolicy.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                    TxtBufferPolicy1.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                    TxtCoPay1.Attributes.Add("OnKeyPress", "javascript:return FloatValidate(event);");

                    TxtCoPay2.Attributes.Add("OnKeyPress", "javascript:return FloatValidate(event);");

                    FillZone();
                    FillPolicies();
                    string entityCode = Convert.ToString(Session["entitycode"]);
                    string entitytype = Convert.ToString(Session["entitytype"]);
                    string cachekey = "";

                    
                    if (entitytype == "T")
                    {
                        lblInscomp.Visible = true;
                        DdlInscomp.Visible = true;
                        cachekey = entityCode + "EnablePayerInsuranceAff";
                        if (Cache[cachekey] == null)
                        {
                            objEntityBAL.GetPayerInsuranceAff(entityCode);
                        }
                        string iscompenable = Convert.ToString(Cache[cachekey]);
                        if (iscompenable == "Y")
                        {
                            cachekey = entityCode + "_PayerInsuranceAff";
                            if (Cache[cachekey] == null)
                            {
                                objEntityBAL.GetPayerInsuranceAff(entityCode);
                            }
                            dt = (DataTable)Cache[cachekey];
                            DdlInscomp.DataSource = dt;
                            DdlInscomp.DataTextField = Convert.ToString(dt.Columns[1]);
                            DdlInscomp.DataValueField = Convert.ToString(dt.Columns[0]);
                            DdlInscomp.DataBind();
                        }
                        DdlInscomp.Items.Insert(0, "Select Insurance");
                        DdlInscomp.Items[0].Value = "0";
                    }

                    if (Request.QueryString["policyid"] != null)
                    {
                        string policyid = Convert.ToString(Request.QueryString["policyid"]).Trim();
                        if (policyid.Length > 2 && policyid.Length < 50)
                        {
                            if (objHelpBAL.CheckBlackList(policyid))
                            {
                                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Invalid Policy ID !!');window.close();", true);
                            }
                            else
                            {
                                FillPolicyDetails(policyid);
                                FillRuleDetails(policyid);
                                BtnActivate.Attributes.Add("OnClick", "return confirm('Are You Sure to " + BtnActivate.Text + " the Policy ?');");
                                TR_RuleUpdate.Visible = true;
                                BTNUpdate.Visible = true;
                                BtnRulesCopy.Visible = true;
                            }
                        }
                    }


                    cachekey = "MasterPayerVRules";
                    if (Cache[cachekey] == null)
                    {
                        objValRuleBAL.GetPayerValidationRules();
                    }
                    PolDt = new DataTable();

                    if (Cache[cachekey] != null)
                    {
                        PolDt = (DataTable)Cache[cachekey];
                        DdlRule.DataSource = PolDt;
                        DdlRule.DataTextField = Convert.ToString(PolDt.Columns[1]);
                        DdlRule.DataValueField = Convert.ToString(PolDt.Columns[0]);
                        DdlRule.DataBind();
                        DdlRule.Items.Insert(0, "Select Rule Name");
                        DdlRule.Items[0].Value = "0";
                    }
                }
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be Network Exception. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. Please inform the IT Team!!" + ex.Message;
        }
        finally
        {
            if (PolDt != null) PolDt.Dispose();
            if (dt != null) dt.Dispose();
        }
    }

    protected void BtnSaveEdit_OnClick(object sender, EventArgs e)
    {
        PayerPolicyBO objPolicyBO = new PayerPolicyBO();
        if (FinalValidation())
        {
            string policyname = TxtPolName.Text.Trim();
            bool emailsend = false;
            int flag = 0;
            string relpolicies = "";
            string policyid = "";
            string msg = "";

            try
            {
                if (BtnSaveEdit.Text == "Save")
                {
                    flag = 1;
                    policyid = "";
                    msg = "Policy " + policyname + " has been Created. Please affiliate the Rules !!";
                }
                else
                {
                    flag = 2;
                    policyid = Convert.ToString(Request.QueryString["policyid"]);
                    msg = "Policy " + policyname + " details has been Updated !!";
                }

                for (int i = 0; i < LboxPolicy.Items.Count; i++)
                {
                    if (LboxPolicy.Items[i].Selected)
                    {
                        relpolicies = relpolicies + "|" + LboxPolicy.Items[i].Value;
                    }
                }
                relpolicies = relpolicies.Trim('|');

                string desc = TxtDesc.Text.Trim();
                if (desc.Length > 4000)
                {
                    desc = desc.Substring(0, 4000);
                }
                string risk = TxtLineRisks.Text.Trim();
                if (risk.Length > 4000)
                {
                    risk = risk.Substring(0, 4000);
                }
                string insobj = TxtInsuredObj.Text.Trim();
                if (insobj.Length > 4000)
                {
                    insobj = insobj.Substring(0, 4000);
                }
                string term = TxtTerms.Text.Trim();
                if (term.Length > 4000)
                {
                    term = term.Substring(0, 4000);
                }

                objPolicyBO.POLICYID = policyid;
                objPolicyBO.POLICYNAME = TxtPolName.Text.Trim();
                objPolicyBO.REL_POLICY = relpolicies;
                objPolicyBO.PAYER_ZONE = DDLtpaZone.SelectedItem.Text.Trim();

                objPolicyBO.MEM_TYPE = RblMemType.SelectedItem.Text.Trim();
                objPolicyBO.MEM_GENDER = RblGender.SelectedItem.Text.Trim();
                objPolicyBO.MEM_AGEGROUP = TxtAgeGrpFr.Text.Trim() + "-" + TxtAgeGrpTo.Text.Trim();
                objPolicyBO.SUM_ASSURED = TxtSumFrom.Text.Trim() + "-" + TxtSumTo.Text.Trim();

                objPolicyBO.PREM_FREQUENCY = DdlPremFreq.SelectedItem.Text.Trim();
                objPolicyBO.PREM_YEARLY = (TxtYear.Text.Trim().Length>0)? Convert.ToDouble( TxtYear.Text.Trim()):0;
                objPolicyBO.PREM_HALFYEARLY =(TxtHalfYear.Text.Trim().Length>0) ?Convert.ToDouble(TxtHalfYear.Text.Trim()):0;
                objPolicyBO.PREM_QUARTERLY = (TxtQuarter.Text.Trim().Length>0)?Convert.ToDouble(TxtQuarter.Text.Trim()):0;

                objPolicyBO.PREM_MONTHLY = (TxtMonth.Text.Trim().Length>0)?Convert.ToDouble(TxtMonth.Text.Trim()):0;
                objPolicyBO.PREM_ONETIME = (TxtOneTime.Text.Trim().Length>0)?Convert.ToDouble(TxtOneTime.Text.Trim()):0;
                objPolicyBO.POLICY_SDATE = txtFromDate.Value.Trim();
                objPolicyBO.POLICY_EDATE = txtToDate.Value.Trim();

                objPolicyBO.POLICY_DES_NAME = TxtDesName.Text.Trim();
                objPolicyBO.POLICY_DES_MOB = (TxtDesMob.Text.Trim().Length>0)? Convert.ToDouble(TxtDesMob.Text.Trim()):0;
                objPolicyBO.POLICY_DES_EMAIL = TxtDesEmail.Text.Trim();
                objPolicyBO.POLICY_DES_PHONE = TxtDesPhone.Text.Trim();

                objPolicyBO.POLICY_DESC = desc;
                objPolicyBO.POLICY_LINERISK = risk;
                objPolicyBO.POLICY_OBJ = insobj;
                objPolicyBO.SP_TERMS_CLAUSER = term;

                objPolicyBO.STATUS = "Active";
                objPolicyBO.CREATEBY = Convert.ToString(Session["userid"]);
                objPolicyBO.ENTITYCODE = Convert.ToString(Session["entitycode"]);
                string entitytype = Convert.ToString(Session["entitytype"]);
                if (entitytype == "T")
                {
                    objPolicyBO.INSCOMP_CODE = DdlInscomp.SelectedValue;
                }
                else
                {
                    objPolicyBO.INSCOMP_CODE = Convert.ToString(Session["entitycode"]);
                }

                objPolicyBO.IRDANO = TxtIRDANo.Text.Trim();
                objPolicyBO.WPINCEPTION = (TxtWPeriod1.Text.Trim().Length>0)? Convert.ToDouble(TxtWPeriod1.Text.Trim()):0;
                objPolicyBO.WP = (TxtWPeriod2.Text.Trim().Length>0)? Convert.ToDouble(TxtWPeriod2.Text.Trim()):0;
                objPolicyBO.WPREM = TxtWPeriodRem.Text.Trim();

                objPolicyBO.PREM_YEARLY1 = (TxtYear1.Text.Trim().Length>0)?Convert.ToDouble(TxtYear1.Text.Trim()):0;
                objPolicyBO.PREM_HALFYEARLY1 = (TxtHalfYear1.Text.Trim().Length>0)?Convert.ToDouble(TxtHalfYear1.Text.Trim()):0;
                objPolicyBO.PREM_QUARTERLY1 = (TxtQuarter1.Text.Trim().Length>0)?Convert.ToDouble(TxtQuarter1.Text.Trim()):0;
                objPolicyBO.PREM_MONTHLY1 = (TxtMonth1.Text.Trim().Length>0)?Convert.ToDouble(TxtMonth1.Text.Trim()):0;

                objPolicyBO.PREM_ONETIME1 = (TxtOneTime1.Text.Trim().Length>0)?Convert.ToDouble(TxtOneTime1.Text.Trim()):0;
                objPolicyBO.NOCLAIMBONUS =(TxtNoClaimBonus.Text.Trim().Length>0)?Convert.ToDouble( TxtNoClaimBonus.Text.Trim()):0;
                objPolicyBO.FLOATER_COVERAGE_FAMILY1 = (TxtFloaterFamily.Text.Trim().Length>0)?Convert.ToDouble(TxtFloaterFamily.Text.Trim()):0;
                objPolicyBO.FLOATER_COVERAGE_FAMILY2 = (TxtFloaterFamily1.Text.Trim().Length>0)?Convert.ToDouble(TxtFloaterFamily1.Text.Trim()):0;

                objPolicyBO.FLOATER_COVERAGE_MEMBER1 =(TxtFloaterMember.Text.Trim().Length>0)?Convert.ToDouble(TxtFloaterMember.Text.Trim()):0;
                objPolicyBO.FLOATER_COVERAGE_MEMBER2 =(TxtFloaterMember1.Text.Trim().Length>0)?Convert.ToDouble(TxtFloaterMember1.Text.Trim()):0;
                objPolicyBO.FLOATER_COVERAGE_CORP1 = (TxtFloaterPolicy.Text.Trim().Length>0)?Convert.ToDouble(TxtFloaterPolicy.Text.Trim()):0;
                objPolicyBO.FLOATER_COVERAGE_CORP2 = (TxtFloaterPolicy1.Text.Trim().Length>0)?Convert.ToDouble(TxtFloaterPolicy1.Text.Trim()):0;

                objPolicyBO.FLOATER_REMARKS = TxtFloaterRemarks.Text.Trim();
                objPolicyBO.BUFFER_COVERAGE_FAMILY1 = (TxtBufferFamily.Text.Trim().Length>0)?Convert.ToDouble(TxtBufferFamily.Text.Trim()):0;
                objPolicyBO.BUFFER_COVERAGE_FAMILY2 = (TxtBufferFamily1.Text.Trim().Length>0)?Convert.ToDouble(TxtBufferFamily1.Text.Trim()):0;
                objPolicyBO.BUFFER_COVERAGE_MEMBER1 = (TxtBufferMember.Text.Trim().Length>0)?Convert.ToDouble(TxtBufferMember.Text.Trim()):0;

                objPolicyBO.BUFFER_COVERAGE_MEMBER2 = (TxtBufferMember1.Text.Trim().Length>0)?Convert.ToDouble(TxtBufferMember1.Text.Trim()):0;
                objPolicyBO.BUFFER_COVERAGE_CORP1 = (TxtBufferPolicy.Text.Trim().Length>0)?Convert.ToDouble(TxtBufferPolicy.Text.Trim()):0;
                objPolicyBO.BUFFER_COVERAGE_CORP2 = (TxtBufferPolicy1.Text.Trim().Length>0)?Convert.ToDouble(TxtBufferPolicy1.Text.Trim()):0;
                objPolicyBO.BUFFER_REMARKS = TxtBufferRemarks.Text.Trim();

                objPolcyBAL.policyProductInsertUpdate(objPolicyBO, flag);
                emailsend = true;
                if (flag == 1)
                {
                    if (objPolicyBO.POLICYID.Length == 3)
                    {
                        ViewState["policyid"] = objPolicyBO.POLICYID;
                    }
                    TR_RuleUpdate.Visible = true;
                    BTNUpdate.Visible = true;
                    BtnSaveEdit.Visible = false;

                }
            }
            catch (HttpException ex)
            {
                Lblmsg.Text = "There seems to be Network Exception. Please inform the IT Team!!";
            }
            catch(Exception ex)
            {
                Lblmsg.Text = "There seems to be an Exception !!" + ex.ToString() ;
            }
            finally
            {
                if (emailsend)
                {                   
                    Lblmsg.Text = msg;
                    objPolcyBAL.GetPayerPolicy();
                    objPolcyBAL.GetInsuranceCompanyPolicy(Convert.ToString(Session["entitycode"]), DdlInscomp.SelectedValue);
                    Session["msg"] = msg;
                    string Cachekey = "PayerPolIbx_" + Session.SessionID;
                    Cache.Remove(Cachekey);
                 string cachekey1 = Convert.ToString(Session["entitycode"]) + "_PayerPolicy";
                    if (Cache[cachekey1] != null)
                    {
                        Cache.Remove(cachekey1);
                    }          
          Response.Redirect("PayerPolicy.aspx");
                }
            }
        }
    }
    
    protected void BtnActivate_OnClick(object sender, EventArgs e)
    {
        if (Request.QueryString["policyid"] != null)
        {
            string policyid = Convert.ToString(Request.QueryString["policyid"]);
            string msg = "";
            if (policyid.Length > 2 && policyid.Length < 50)
            {
                bool emailsend = false;
                
                try
                {
                    string policyname = TxtPolName.Text.Trim();
                    string status = "";

                    if (BtnActivate.Text == "Enable")
                    {
                        status = "Active";
                        msg = "Policy " + policyname + " has been Enabled !!";
                    }
                    else
                    {
                        status = "Inactive";
                        msg = "Policy " + policyname + " has been Disabled !!";
                    }

                
                     string userid=Convert.ToString(Session["userid"]);
                     objPolcyBAL.UpdatePolicyStatus(status, userid, policyid);
                     emailsend = true;
                }
                catch (HttpException ex)
                {
                    Lblmsg.Text = "There seems to be Network Exception. Please inform the IT Team!!";
                }
                catch (Exception ex)
                {
                    Lblmsg.Text = "There seems to be an Exception. Please inform the IT Team!!" + ex.Message;
                }
                finally
                {
                    if (emailsend)
                    {
                        objPolcyBAL.GetPayerPolicy();
                        Session["msg"] = msg;
                        string Cachekey = "PayerPolIbx_" + Session.SessionID;
                        Cache.Remove(Cachekey);
                        Response.Redirect("PayerPolicy.aspx");
                    }
                }
            }
        }
    }

    protected void BTNUpdate_Click(object sender, EventArgs e)
    {
        PayerPolicyRulesBO objPolRulesBO = new PayerPolicyRulesBO();
        DataTable secdt = null;
        if (FinalRuleValidation())
        {
            string msg = "";
            try
            {
                string policyid = Convert.ToString(ViewState["policyid"]);
                string isrulesadded = Convert.ToString(ViewState["isrulesadded"]);
                string sql = "";

                
                if (isrulesadded == "yes")
                {
                    msg = "Rule " + DdlRule.SelectedItem.Text + " for Member Premium Zone " + DdlMemPrmZone.SelectedItem.Text + " and Member Provider Zone " + DdlMemProvZone.SelectedItem.Text + " is Updated Successfully !!";
                }
                else
                {
                    msg = "Rule " + DdlRule.SelectedItem.Text + " for Member Premium Zone " + DdlMemPrmZone.SelectedItem.Text + " and Member Provider Zone " + DdlMemProvZone.SelectedItem.Text + " is added to this Policy !!";
                }           

                string entitycode = Convert.ToString(Session["entitycode"]);
                string cachekey = entitycode + "_PayerAffRuleSection";
                if (Cache[cachekey] == null)
                {
                    objValRuleBAL.GetPayerAffRuleSection(entitycode);
                }
                string sectionid = "";
                string sectioncode = "";
                string ruleid=DdlRule.SelectedValue;
                if (Cache[cachekey] != null)
                {
                    secdt = (DataTable)Cache[cachekey];
                    foreach (DataRow drow in secdt.Rows)
                    {
                        if(Convert.ToString(drow["RULEID"])==ruleid)
                        {
                            sectionid += "," + drow["SECTIONID"];
                            sectioncode += "," + drow["SECTIONCODE"];
                        }
                    }
                }
                sectioncode = sectioncode.Trim(',');
                sectionid = sectionid.Trim(',');

                objPolRulesBO.ISCOVERAGE = RBCoverage.SelectedValue;
                objPolRulesBO.COMPARERULE = RBCoverage.SelectedValue;
                objPolRulesBO.BASEVALUE = RBBaseValue.SelectedItem.Text;
                if (IsDouble(TxtPercValue.Text.Trim()))
                {
                    objPolRulesBO.BVPERCENT =Convert.ToDouble( TxtPercValue.Text.Trim());
                }
                else
                { 
                    objPolRulesBO.BVPERCENT  =0;
                }

                if (IsInteger(TxtAbsValue.Text.Trim()))
                {
                    objPolRulesBO.BVABS =Convert.ToInt64( TxtAbsValue.Text.Trim());
                }
                else
                {
                    objPolRulesBO.BVABS = 0;
                }
                if (IsInteger(TxtRWperiod1.Text.Trim()))
                {
                    objPolRulesBO.WPRINCEPTION = Convert.ToInt64(TxtRWperiod1.Text.Trim());
                }
                else
                {
                    objPolRulesBO.WPRINCEPTION = 0;
                }
                if(IsInteger(TxtRWperiod2.Text.Trim()))
                {
                    objPolRulesBO.WPR = Convert.ToInt64(TxtRWperiod2.Text.Trim());
                }
                else
                {
                    objPolRulesBO.WPR = 0;
                }
                objPolRulesBO.SECTIONCODE = sectioncode;

                objPolRulesBO.SECTIONID = sectionid;
                objPolRulesBO.RULE_REMARKS = TxtRWperiodRem.Text.Trim();
                objPolRulesBO.MEMB_PREM_ZONE = DdlMemPrmZone.SelectedItem.Text;
                objPolRulesBO.MEMB_PROVIDER_ZONE = DdlMemProvZone.SelectedItem.Text;

                if (IsDouble(TxtCoPay1.Text.Trim()))
                {
                    objPolRulesBO.COPAY_NETWORK =Convert.ToDouble(TxtCoPay1.Text.Trim());
                }
                else
                {
                    objPolRulesBO.COPAY_NETWORK = 0;
                }
                if (IsDouble(TxtCoPay2.Text.Trim()))
                {
                    objPolRulesBO.COPAY_NON_NETWORK = Convert.ToDouble(TxtCoPay2.Text.Trim());
                }
                else
                {
                    objPolRulesBO.COPAY_NON_NETWORK = 0;
                }
                if (IsInteger(ruleid))
                {
                    objPolRulesBO.RULEID =Convert.ToInt64( ruleid);
                }
                else
                {
                    objPolRulesBO.RULEID = 0;
                }
                objPolRulesBO.POLICYID = policyid;

                string oldruleid = string.Empty;
                string oldmembzone = string.Empty;
                string oldproviderzone = string.Empty;
                if (isrulesadded == "yes")
                {
                    oldruleid = Convert.ToString(ViewState["oldruleid"]);
                    oldmembzone = Convert.ToString(ViewState["oldmembzone"]);
                    oldproviderzone = Convert.ToString(ViewState["oldproviderzone"]);
                }

                objValRuleBAL.payerPolicyRulesInsertUpdate(objPolRulesBO, isrulesadded, oldruleid, oldmembzone, oldproviderzone);
                FillRuleDetails(policyid);
                Label1.Text = msg;
                ViewState["isrulesadded"] = "";

                BTNUpdate.Text = "Add Rules";
                DdlRule.ClearSelection();
                TxtPercValue.Text = "";
                TxtAbsValue.Text = "";

                DdlCompareRule.ClearSelection();
                TxtRWperiod1.Text = "";
                TxtRWperiod2.Text = "";
                TxtRWperiodRem.Text = "";

                DdlMemPrmZone.ClearSelection();
                DdlMemProvZone.ClearSelection();
                TxtCoPay1.Text = "";
                TxtCoPay2.Text = "";
            }
            catch (HttpException ex)
            {
                Label1.Text = "There seems to be Network Exception. Please inform the IT Team!!";
            }
            catch (Exception ex)
            {
                Label1.Text = "There seems to be an Exception. Please inform the IT Team!!" + ex.Message;
            }
            finally   
            {
                GVRules.SelectedIndex = -1;
                Session["msg"] = msg;
                string Cachekey = "PayerPolIbx_" + Session.SessionID;
                Cache.Remove(Cachekey);
                Response.Redirect("PayerPolicy.aspx");
            }
            if (secdt != null) secdt.Dispose();
        }

    }
    
    protected void GVRules_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            ViewState["isrulesadded"] = "yes";
            BTNUpdate.Text = "Update Rules";

            string ruleid = GVRules.SelectedDataKey.Values[2].ToString();
            ViewState["oldruleid"] = ruleid;
            ViewState["oldmembzone"] = GVRules.SelectedRow.Cells[2].Text;
            ViewState["oldproviderzone"] = GVRules.SelectedRow.Cells[3].Text;

            if (DdlRule.Items.FindByValue(ruleid) != null)
            {
                DdlRule.ClearSelection();
                DdlRule.Items.FindByValue(ruleid).Selected = true;
            }

            if (DdlMemPrmZone.Items.FindByText(GVRules.SelectedRow.Cells[2].Text) != null)
            {
                DdlMemPrmZone.ClearSelection();
                DdlMemPrmZone.Items.FindByText(GVRules.SelectedRow.Cells[2].Text).Selected = true;
            }
            if (DdlMemProvZone.Items.FindByText(GVRules.SelectedRow.Cells[3].Text) != null)
            {
                DdlMemProvZone.ClearSelection();
                DdlMemProvZone.Items.FindByText(GVRules.SelectedRow.Cells[3].Text).Selected = true;
            }
            TxtCoPay1.Text = GVRules.SelectedRow.Cells[4].Text.Replace("&nbsp;", "");
            TxtCoPay2.Text = GVRules.SelectedRow.Cells[5].Text.Replace("&nbsp;", "");

            string coverage = GVRules.SelectedRow.Cells[6].Text;
            if (RBCoverage.Items.FindByValue(coverage) != null)
            {
                RBCoverage.ClearSelection();
                RBCoverage.Items.FindByValue(coverage).Selected = true;
            }
            string comprule = GVRules.SelectedRow.Cells[7].Text.Replace("&lt;", "<").Replace("&gt;", ">"); 
     
            if (DdlCompareRule.Items.FindByText(comprule) != null)
            {
                DdlCompareRule.ClearSelection();
                DdlCompareRule.Items.FindByText(comprule).Selected = true;
            }
            string basevalue = GVRules.SelectedRow.Cells[8].Text;
            if (RBBaseValue.Items.FindByText(basevalue) != null)
            {
                RBBaseValue.ClearSelection();
                RBBaseValue.Items.FindByText(basevalue).Selected = true;
            }
           
            TxtPercValue.Text = GVRules.SelectedRow.Cells[9].Text.Replace("&nbsp;", "");
            TxtAbsValue.Text = GVRules.SelectedRow.Cells[10].Text.Replace("&nbsp;", "");
            TxtRWperiod1.Text = GVRules.SelectedRow.Cells[11].Text.Replace("&nbsp;", "");
            TxtRWperiod2.Text = GVRules.SelectedRow.Cells[12].Text.Replace("&nbsp;", "");
            TxtRWperiodRem.Text = GVRules.SelectedRow.Cells[14].Text.Replace("&nbsp;", "");

            string polid = GVRules.SelectedDataKey.Values[0].ToString();
            string secid = GVRules.SelectedDataKey.Values[1].ToString();
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be Network Exception. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. Please inform the IT Team!!" + ex.Message;
        }

    }
    
    protected void BtnRulesCopy_Click(object sender, EventArgs e)
    {
        string relpolicies = "";
        string policyid = "";
        DataTable CurrentDt =null;
        DataTable Newdt =null;
       
            if (Request.QueryString["policyid"] != null)
            {
                policyid = Convert.ToString(Request.QueryString["policyid"]).Trim();
            }
            for (int i = 0; i < LboxPolicy.Items.Count; i++)
            {
                if (LboxPolicy.Items[i].Selected)
                {
                    relpolicies += "'" + LboxPolicy.Items[i].Value + "',";               
                }
            }
            relpolicies = relpolicies.Trim(',');
            if (relpolicies.Length > 3)
            {
             try
             {
                CurrentDt = new DataTable();
                CurrentDt = objValRuleBAL.selectPayerPolicyRule(policyid);
                Newdt = new DataTable();
                Newdt = objValRuleBAL.selectRelatedPayerPolicyRule(relpolicies);

                bool isExist = false;
                DataTable NewRuleDt = Newdt.Clone();
                DataRow NewRule = null;

                string copy_policyid = "";
                string copy_ruleid = "";
                string copy_mebzoneid = "";
                string copy_providerzone = "";

                int counter = 0;
                foreach (DataRow NewRow in Newdt.Rows)
                {
                    isExist = false;
                    foreach (DataRow currentRow in CurrentDt.Rows)
                    {
                        if (Convert.ToString(currentRow["RULEID"]) == Convert.ToString(NewRow["RULEID"]) && Convert.ToString(currentRow["MEMB_PREM_ZONE"]) == Convert.ToString(NewRow["MEMB_PREM_ZONE"]) && Convert.ToString(currentRow["MEMB_PROVIDER_ZONE"]) == Convert.ToString(NewRow["MEMB_PROVIDER_ZONE"]))
                        {
                            isExist = true;
                            break;
                        }
                    }
                    if (!isExist)
                    {
                        copy_policyid = Convert.ToString(NewRow["POLICYID"]);
                        copy_ruleid = Convert.ToString(NewRow["RULEID"]);
                        copy_mebzoneid = Convert.ToString(NewRow["MEMB_PREM_ZONE"]);
                        copy_providerzone = Convert.ToString(NewRow["MEMB_PROVIDER_ZONE"]);

                        objValRuleBAL.insertPayerPolicyRule(policyid, copy_policyid, copy_ruleid, copy_mebzoneid, copy_providerzone);
                        counter++;
                    }
                }
                if (counter > 0)
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('" + counter + " Benefit-Rules has been Copied from the Related Policies ! !!');", true);
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('There is no Benefit-Rules available to copy !!');", true);
                }
            }
            catch
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('There seems to be an Exception !!');", true);

            }
            finally
            {
                FillRuleDetails(policyid);
                if (CurrentDt != null) CurrentDt.Dispose();
                if (Newdt != null) CurrentDt.Dispose();
            }
        }
        else
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Select Related Policies !!');", true);           
        }

    }
    
    protected void DdlInscomp_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            FillPolicies();
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be Network Exception. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. Please inform the IT Team!!" + ex.Message;
        }

    }
    #endregion

    #region PRIVATE MOTHODS
    private void FillPolicyDetails(string policyid)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objPolcyBAL.FillPolicyDetails(policyid);
            if (dt.Rows.Count > 0)
            {
                DataRow dr = dt.Rows[0];
                TxtPolName.Text = Convert.ToString(dr["POLICYNAME"]);
                if (DdlInscomp.Items.FindByValue(Convert.ToString(dr["INSCOMP_CODE"])) != null)
                {
                    DdlInscomp.ClearSelection();
                    DdlInscomp.Items.FindByValue(Convert.ToString(dr["INSCOMP_CODE"])).Selected = true;
                    DdlInscomp.Enabled = false;
                }
                FillPolicies();

                string relpolicies = Convert.ToString(dr["REL_POLICY"]);
                string[] policies = relpolicies.Split('|');
                if (policies.Length > 0)
                {
                    for (int i = 0; i < policies.Length; i++)
                    {
                        for (int j = 0; j < LboxPolicy.Items.Count; j++)
                        {
                            if (policies[i].Equals(LboxPolicy.Items[j].Value))
                            {
                                LboxPolicy.Items[j].Selected = true;
                                break;
                            }
                        }
                    }
                }
                //Remove the selected policy from related policies list
                for (int k = 0; k < LboxPolicy.Items.Count; k++)
                {
                    if (policyid.Equals(LboxPolicy.Items[k].Value))
                    {
                        LboxPolicy.Items[k].Enabled = false;
                        break;
                    }
                }

                string zone = Convert.ToString(dr["PAYER_ZONE"]);
                if (DDLtpaZone.Items.FindByText(zone) != null)
                {
                    DDLtpaZone.ClearSelection();
                    DDLtpaZone.Items.FindByText(zone).Selected = true;
                }
                string memtype = Convert.ToString(dr["MEM_TYPE"]);
                if (RblMemType.Items.FindByText(memtype) != null)
                {
                    RblMemType.Items.FindByText(memtype).Selected = true;
                }
                string gender = Convert.ToString(dr["MEM_GENDER"]);
                if (RblGender.Items.FindByText(gender) != null)
                {
                    RblGender.Items.FindByText(gender).Selected = true;
                }

                string agegroup = Convert.ToString(dr["MEM_AGEGROUP"]);
                string[] agegrp = agegroup.Split('-');
                if (agegrp.Length == 2)
                {
                    TxtAgeGrpFr.Text = agegrp[0];
                    TxtAgeGrpTo.Text = agegrp[1];
                }

                string sumassured = Convert.ToString(dr["SUM_ASSURED"]);
                string[] sumassure = sumassured.Split('-');
                if (sumassure.Length == 2)
                {
                    TxtSumFrom.Text = sumassure[0];
                    TxtSumTo.Text = sumassure[1];
                }

                TxtYear.Text = Convert.ToString(dr["PREM_YEARLY"]);
                TxtHalfYear.Text = Convert.ToString(dr["PREM_HALFYEARLY"]);
                TxtQuarter.Text = Convert.ToString(dr["PREM_QUARTERLY"]);
                TxtMonth.Text = Convert.ToString(dr["PREM_MONTHLY"]);
                TxtOneTime.Text = Convert.ToString(dr["PREM_ONETIME"]);

                string frequency = Convert.ToString(dr["PREM_FREQUENCY"]);
                if (DdlPremFreq.Items.FindByText(frequency) != null)
                {
                    DdlPremFreq.ClearSelection();
                    DdlPremFreq.Items.FindByText(frequency).Selected = true;
                }

                txtFromDate.Value = Convert.ToString(dr["POLICY_SDATE"]);
                txtToDate.Value = Convert.ToString(dr["POLICY_EDATE"]);
                TxtDesName.Text = Convert.ToString(dr["POLICY_DES_NAME"]);
                TxtDesMob.Text = Convert.ToString(dr["POLICY_DES_MOB"]);
                TxtDesEmail.Text = Convert.ToString(dr["POLICY_DES_EMAIL"]);
                TxtDesPhone.Text = Convert.ToString(dr["POLICY_DES_PHONE"]);

                TxtDesc.Text = Convert.ToString(dr["POLICY_DESC"]);
                TxtLineRisks.Text = Convert.ToString(dr["POLICY_LINERISK"]);
                TxtInsuredObj.Text = Convert.ToString(dr["POLICY_OBJ"]);
                TxtTerms.Text = Convert.ToString(dr["SP_TERMS_CLAUSER"]);

                string status = Convert.ToString(dr["STATUS"]);
                LblPolicyStatus.Text = status;
                BtnActivate.Visible = true;
                BtnSaveEdit.Text = "Update";
                if (status.Equals("Active"))
                {
                    BtnActivate.Text = "Disable";
                }
                else
                {
                    BtnActivate.Text = "Enable";
                }

                TxtWPeriod1.Text = Convert.ToString(dr["WPINCEPTION"]);
                TxtWPeriod2.Text = Convert.ToString(dr["WP"]);
                TxtWPeriodRem.Text = Convert.ToString(dr["WPREM"]);


                TxtYear1.Text = Convert.ToString(dr["PREM_YEARLY1"]);
                TxtHalfYear1.Text = Convert.ToString(dr["PREM_HALFYEARLY1"]);
                TxtQuarter1.Text = Convert.ToString(dr["PREM_QUARTERLY1"]);
                TxtMonth1.Text = Convert.ToString(dr["PREM_MONTHLY1"]);
                TxtOneTime1.Text = Convert.ToString(dr["PREM_ONETIME1"]);
                TxtNoClaimBonus.Text = Convert.ToString(dr["NOCLAIMBONUS"]);


                TxtIRDANo.Text = Convert.ToString(dr["IRDANO"]);



                TxtFloaterFamily.Text = Convert.ToString(dr["FLOATER_COVERAGE_FAMILY1"]);
                TxtFloaterFamily1.Text = Convert.ToString(dr["FLOATER_COVERAGE_FAMILY2"]);
                TxtFloaterMember.Text = Convert.ToString(dr["FLOATER_COVERAGE_MEMBER1"]);
                TxtFloaterMember1.Text = Convert.ToString(dr["FLOATER_COVERAGE_MEMBER2"]);
                TxtFloaterPolicy.Text = Convert.ToString(dr["FLOATER_COVERAGE_CORP1"]);
                TxtFloaterPolicy1.Text = Convert.ToString(dr["FLOATER_COVERAGE_CORP2"]);
                TxtFloaterRemarks.Text = Convert.ToString(dr["FLOATER_REMARKS"]);

                TxtBufferFamily.Text = Convert.ToString(dr["BUFFER_COVERAGE_FAMILY1"]);
                TxtBufferFamily1.Text = Convert.ToString(dr["BUFFER_COVERAGE_FAMILY2"]);
                TxtBufferMember.Text = Convert.ToString(dr["BUFFER_COVERAGE_MEMBER1"]);
                TxtBufferMember1.Text = Convert.ToString(dr["BUFFER_COVERAGE_MEMBER2"]);
                TxtBufferPolicy.Text = Convert.ToString(dr["BUFFER_COVERAGE_CORP1"]);
                TxtBufferPolicy1.Text = Convert.ToString(dr["BUFFER_COVERAGE_CORP2"]);
                TxtBufferRemarks.Text = Convert.ToString(dr["BUFFER_REMARKS"]);

                ViewState["policyid"] = policyid;
            }
        }
        finally
        {
            if (dt != null) dt.Dispose();
        }
    }

    private void FillRuleDetails(string policyid)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objValRuleBAL.FillRuleDetails(policyid);
            if (dt.Rows.Count > 0)
            {
                GVRules.DataSource = dt;
                GVRules.DataBind();
            }
            ViewState["policyid"] = policyid;
        }
        finally
        {
            if (dt != null) dt.Dispose();
        }
    }

    private void FillZone()
    {
        ZoneBAL objZoneBAL = new ZoneBAL();
        DataTable zonedt = null;
        try
        {
            string entitycode = Session["entitycode"].ToString();
            if (Cache["AffZone"] == null)
            {
                objZoneBAL.GetAffZone();
            }
            zonedt = (DataTable)Cache["AffZone"];
            bool flag = false;
            int i = 0;

            DDLtpaZone.Items.Insert(0, "All");
            DDLtpaZone.Items[0].Value = "All";

            DdlMemPrmZone.Items.Insert(0, "All");
            DdlMemPrmZone.Items[0].Value = "All";

            DdlMemProvZone.Items.Insert(0, "All");
            DdlMemProvZone.Items[0].Value = "All";

            foreach (DataRow row in zonedt.Rows)
            {
                if (row["PAYERCODE"].ToString().Equals(entitycode))
                {
                    flag = true;
                    string[] Zonename = row["ZONENAME"].ToString().Split('|');
                    for (i = 0; i < Zonename.Length; i++)
                    {
                        DDLtpaZone.Items.Insert(i + 1, Zonename[i]);
                        DDLtpaZone.Items[i + 1].Value = Zonename[i];

                        DdlMemPrmZone.Items.Insert(i + 1, Zonename[i]);
                        DdlMemPrmZone.Items[i + 1].Value = Zonename[i];

                        DdlMemProvZone.Items.Insert(i + 1, Zonename[i]);
                        DdlMemProvZone.Items[i + 1].Value = Zonename[i];
                    }
                    break;
                }
            }
            if (!flag)
            {
                if (Application["TPAZONE"] == null)
                {
                    Application["TPAZONE"] = objZoneBAL.GetTPAZone();
                }
                zonedt = (DataTable)Application["TPAZONE"];
                DDLtpaZone.DataSource = zonedt;
                DDLtpaZone.DataTextField = Convert.ToString(zonedt.Columns[0]);
                DDLtpaZone.DataBind();

                DdlMemPrmZone.DataSource = zonedt;
                DdlMemPrmZone.DataTextField = Convert.ToString(zonedt.Columns[0]);
                DdlMemPrmZone.DataBind();

                DdlMemProvZone.DataSource = zonedt;
                DdlMemProvZone.DataTextField = Convert.ToString(zonedt.Columns[0]);
                DdlMemProvZone.DataBind();

                DDLtpaZone.Items.Insert(0, "All");
                DDLtpaZone.Items[0].Value = "All";

                DdlMemPrmZone.Items.Insert(0, "All");
                DdlMemPrmZone.Items[0].Value = "All";

                DdlMemProvZone.Items.Insert(0, "All");
                DdlMemProvZone.Items[0].Value = "All";
            }
        }
        finally
        {
            if (zonedt != null) zonedt.Dispose();
        }
    }
    
    private void FillPolicies()
    {
        DataTable poldt = null;
        try
        {
            poldt = new DataTable();
            string entitycode = string.Empty;
            string InsComp = string.Empty;
            entitycode = Convert.ToString(Session["entitycode"]);
            InsComp = DdlInscomp.SelectedValue;
            poldt = objPolcyBAL.FillPolicies(entitycode, InsComp);
            LboxPolicy.Items.Clear();
            LboxPolicy.DataSource = poldt;
            LboxPolicy.DataTextField = poldt.Columns[1].ToString();
            LboxPolicy.DataValueField = poldt.Columns[0].ToString();
            LboxPolicy.DataBind();
        }

        finally
        {
            if (poldt != null) poldt.Dispose();
        }
    }

    private bool FinalValidation()
    {
        string freq = DdlPremFreq.SelectedItem.Text.Trim();
        CultureInfo culture = new CultureInfo("ru-RU");
        long result = 0;
        DateTime dt;

        decimal dec_result = 0;
        if (TxtPolName.Text.Trim().Length < 3)
        {
            Lblmsg.Text = "Please Enter Policy Name !!";
            return false;
        }
        if (TxtAgeGrpFr.Text.Trim().Length > 0 && !Int64.TryParse(TxtAgeGrpFr.Text.Trim(), out result))
        {
            Lblmsg.Text = "Please Enter Valid Member Age Group [ in Numbers ] !!";
            return false;
        }
        if (TxtAgeGrpTo.Text.Trim().Length > 0 && !Int64.TryParse(TxtAgeGrpTo.Text.Trim(), out result))
        {
            Lblmsg.Text = "Please Enter Valid Member Age Group [ in Numbers ] !!";
            return false;
        }
        if (TxtSumFrom.Text.Trim().Length > 0 && !Int64.TryParse(TxtSumFrom.Text.Trim(), out result))
        {
            Lblmsg.Text = "Please Enter Valid Sum Assured From [ in Numbers ] !!";
            return false;
        }
        if (TxtSumTo.Text.Trim().Length > 0 && !Int64.TryParse(TxtSumTo.Text.Trim(), out result))
        {
            Lblmsg.Text = "Please Enter Valid Sum Assured To [ in Numbers ] !!";
            return false;
        }

        if (freq.Equals("Monthly") && TxtMonth.Text.Trim().Length < 1)
        {
            Lblmsg.Text = "Please Enter Monthly Premium Amount !!";
            return false;
        }
        else if (freq.Equals("Quarterly") && TxtQuarter.Text.Trim().Length < 1)
        {
            Lblmsg.Text = "Please Enter Quarterly Premium Amount !!";
            return false;
        }
        else if (freq.Equals("Half Yearly") && TxtHalfYear.Text.Trim().Length < 1)
        {
            Lblmsg.Text = "Please Enter Half Yearly Premium Amount !!";
            return false;
        }
        else if (freq.Equals("Yearly") && TxtYear.Text.Trim().Length < 1)
        {
            Lblmsg.Text = "Please Enter Yearly Premium Amount !!";
            return false;
        }
        else if (freq.Equals("One Time") && TxtOneTime.Text.Trim().Length < 1)
        {
            Lblmsg.Text = "Please Enter One Time Premium Amount !!";
            return false;
        }

        if (TxtMonth.Text.Trim().Length > 0 && !Int64.TryParse(TxtMonth.Text.Trim(), out result))
        {
            Lblmsg.Text = "Please Enter Valid Monthly Premium Amount [ in Numbers ] !!";
            return false;
        }
        if (TxtQuarter.Text.Trim().Length > 0 && !Int64.TryParse(TxtQuarter.Text.Trim(), out result))
        {
            Lblmsg.Text = "Please Enter Valid Quarterly Premium Amount [ in Numbers ] !!";
            return false;
        }
        if (TxtHalfYear.Text.Trim().Length > 0 && !Int64.TryParse(TxtHalfYear.Text.Trim(), out result))
        {
            Lblmsg.Text = "Please Enter Valid Half Yearly Premium Amount [ in Numbers ] !!";
            return false;
        }
        if (TxtYear.Text.Trim().Length > 0 && !Int64.TryParse(TxtYear.Text.Trim(), out result))
        {
            Lblmsg.Text = "Please Enter Valid Yearly Premium Amount [ in Numbers ] !!";
            return false;
        }
        if (TxtOneTime.Text.Trim().Length > 0 && !Int64.TryParse(TxtOneTime.Text.Trim(), out result))
        {
            Lblmsg.Text = "Please Enter Valid One Time Premium Amount [ in Numbers ] !!";
            return false;
        }

        if (txtFromDate.Value.Trim().Length < 10)
        {
            Lblmsg.Text = "Please Select Policy Start Date !!";
            return false;
        }
        else if (!DateTime.TryParse(txtFromDate.Value.Trim(), culture, DateTimeStyles.None, out dt))
        {
            Lblmsg.Text = "Please Enter Valid Policy Start Date [DD/MM/YYYY] !!";
            return false;
        }

        if (txtToDate.Value.Trim().Length < 10)
        {
            Lblmsg.Text = "Please Select Policy End Date !!";
            return false;
        }
        else if (!DateTime.TryParse(txtToDate.Value.Trim(), culture, DateTimeStyles.None, out dt))
        {
            Lblmsg.Text = "Please Enter Valid Policy End Date [DD/MM/YYYY] !!";
            return false;
        }

        if (TxtDesMob.Text.Trim().Length > 0 && !Int64.TryParse(TxtDesMob.Text.Trim(), out result))
        {
            Lblmsg.Text = "Please Enter Valid Policy Designer Mobile [ in Numbers ] !!";
            return false;
        }

        if (TxtDesName.Text.Trim().Length < 3)
        {
            Lblmsg.Text = "Please Enter Policy Designer Name !!";
            return false;
        }
        else if (TxtDesc.Text.Trim().Length < 3)
        {
            Lblmsg.Text = "Please Enter Policy Description !!";
            return false;
        }
        else if (TxtLineRisks.Text.Trim().Length < 3)
        {
            Lblmsg.Text = "Please Enter Policy Line and Risks !!";
            return false;
        }
        else if (TxtInsuredObj.Text.Trim().Length < 3)
        {
            Lblmsg.Text = "Please Enter Policy Insured Objects !!";
            return false;
        }
        else if (TxtTerms.Text.Trim().Length < 3)
        {
            Lblmsg.Text = "Please Enter Policy Special Terms and Clauses !!";
            return false;
        }
        else if (TxtNoClaimBonus.Text.Trim().Length < 1)
        {
            Lblmsg.Text = "Please Enter No Claim Bonus(%)!!";
            return false;
        }
        else if (TxtWPeriod1.Text.Trim().Length < 1)
        {
            Lblmsg.Text = "Please Enter Waiting Period at Inception!!";
            return false;
        }
        else if (TxtWPeriod2.Text.Trim().Length < 1)
        {
            Lblmsg.Text = "Please Enter Waiting Period !!";
            return false;
        }
        else if (TxtNoClaimBonus.Text.Trim().Length > 0 && !Decimal.TryParse(TxtNoClaimBonus.Text.Trim(), out dec_result))
        {
            Lblmsg.Text = "Please Enter a Valid No Claim Bonus(%) [ in Numbers ] !!";
            return false;
        }
        else if (TxtWPeriod1.Text.Trim().Length > 0 && !Int64.TryParse(TxtWPeriod1.Text.Trim(), out result))
        {
            Lblmsg.Text = "Please Enter a Valid Waiting Period at Inception [ in Numbers ] !!";
            return false;
        }
        else if (TxtWPeriod2.Text.Trim().Length > 0 && !Int64.TryParse(TxtWPeriod2.Text.Trim(), out result))
        {
            Lblmsg.Text = "Please Enter a Valid Waiting Period [ in Numbers ] !!";
            return false;
        }
        else if (TxtFloaterFamily.Text.Trim().Length > 0 && !Int64.TryParse(TxtFloaterFamily.Text.Trim(), out result))
        {
            Lblmsg.Text = "Please Enter a Valid Floater Coverage/Family [ in Numbers ] !!";
            return false;
        }
        else if (TxtFloaterFamily1.Text.Trim().Length > 0 && !Int64.TryParse(TxtFloaterFamily1.Text.Trim(), out result))
        {
            Lblmsg.Text = "Please Enter a Valid Floater Coverage/Family [ in Numbers ] !!";
            return false;
        }
        else if (TxtFloaterMember.Text.Trim().Length > 0 && !Int64.TryParse(TxtFloaterMember.Text.Trim(), out result))
        {
            Lblmsg.Text = "Please Enter a Valid Floater Coverage/Member [ in Numbers ] !!";
            return false;
        }
        else if (TxtFloaterMember1.Text.Trim().Length > 0 && !Int64.TryParse(TxtFloaterMember1.Text.Trim(), out result))
        {
            Lblmsg.Text = "Please Enter a Valid Floater Coverage/Member[ in Numbers ] !!";
            return false;
        }
        else if (TxtFloaterPolicy.Text.Trim().Length > 0 && !Int64.TryParse(TxtFloaterPolicy.Text.Trim(), out result))
        {
            Lblmsg.Text = "Please Enter a Valid Floater Coverage/Corporate Policy  [ in Numbers ] !!";
            return false;
        }
        else if (TxtFloaterPolicy1.Text.Trim().Length > 0 && !Int64.TryParse(TxtFloaterPolicy1.Text.Trim(), out result))
        {
            Lblmsg.Text = "Please Enter a Valid Floater Coverage/Corporate Policy [ in Numbers ] !!";
            return false;
        }

        else if (TxtBufferFamily.Text.Trim().Length > 0 && !Int64.TryParse(TxtBufferFamily.Text.Trim(), out result))
        {
            Lblmsg.Text = "Please Enter a Valid Buffer Coverage/Family  [ in Numbers ] !!";
            return false;
        }
        else if (TxtBufferFamily1.Text.Trim().Length > 0 && !Int64.TryParse(TxtBufferFamily1.Text.Trim(), out result))
        {
            Lblmsg.Text = "Please Enter a Valid Buffer Coverage/Family  [ in Numbers ] !!";
            return false;
        }

        else if (TxtBufferMember.Text.Trim().Length > 0 && !Int64.TryParse(TxtBufferMember.Text.Trim(), out result))
        {
            Lblmsg.Text = "Please Enter a Valid Buffer Coverage/Member  [ in Numbers ] !!";
            return false;
        }
        else if (TxtBufferMember1.Text.Trim().Length > 0 && !Int64.TryParse(TxtBufferMember1.Text.Trim(), out result))
        {
            Lblmsg.Text = "Please Enter a Valid Buffer Coverage/Member  [ in Numbers ] !!";
            return false;
        }

        else if (TxtBufferPolicy.Text.Trim().Length > 0 && !Int64.TryParse(TxtBufferPolicy.Text.Trim(), out result))
        {
            Lblmsg.Text = "Please Enter a Valid Buffer Coverage/Corporate Policy  [ in Numbers ] !!";
            return false;
        }
        else if (TxtBufferPolicy1.Text.Trim().Length > 0 && !Int64.TryParse(TxtBufferPolicy1.Text.Trim(), out result))
        {
            Lblmsg.Text = "Please Enter a Valid Buffer Coverage/Corporate Policy  [ in Numbers ] !!";
            return false;
        }

        return true;
    }

    private bool FinalRuleValidation()
    {

        if (DdlRule.SelectedIndex < 1)
        {
            Label1.Text = "Please Select a Rule";
            return false;
        }
        decimal result = 0;
        if (TxtCoPay1.Text.Trim().Length > 0 && !Decimal.TryParse(TxtCoPay1.Text.Trim(), out result))
        {
            Label1.Text = "Please Enter Valid Co-Pay % (Network Provider) [ in Numbers ] !!";
            return false;
        }
        if (TxtCoPay2.Text.Trim().Length > 0 && !Decimal.TryParse(TxtCoPay2.Text.Trim(), out result))
        {
            Label1.Text = "Please Enter Valid Co-Pay % (Non-Network Provider) [ in Numbers ] !!";
            return false;
        }

        if ((TxtAbsValue.Text.Trim().Length < 1) && (TxtPercValue.Text.Trim().Length < 1))
        {
            Label1.Text = "Please Enter either % Absolute Value !!";
            return false;
        }
        if (TxtAbsValue.Text.Trim().Length > 0 && !Decimal.TryParse(TxtAbsValue.Text.Trim(), out result))
        {
            Label1.Text = "Please Enter Valid Absolute Value [ in Numbers ] !!";
            return false;
        }

        if (TxtPercValue.Text.Trim().Length > 0 && !Decimal.TryParse(TxtPercValue.Text.Trim(), out result))
        {
            Label1.Text = "Please Enter Valid % Value [ in Numbers ] !!";
            return false;
        }

        int rowindex = GVRules.SelectedIndex;
        foreach (GridViewRow gvrow in GVRules.Rows)
        {
            if (gvrow.RowIndex != rowindex)
            {
                if (DdlRule.SelectedValue == GVRules.DataKeys[gvrow.RowIndex].Values[2].ToString() && DdlMemPrmZone.SelectedItem.Text == gvrow.Cells[2].Text && DdlMemProvZone.SelectedItem.Text == gvrow.Cells[3].Text)
                {
                    Label1.Text = "Rule " + DdlRule.SelectedItem.Text + " for Member Premium Zone " + DdlMemPrmZone.SelectedItem.Text + " and Member Provider Zone " + DdlMemProvZone.SelectedItem.Text + " is already added to this Policy !!";
                    return false;
                }
            }

        }
        return true;

    }

    private bool IsDouble(String text)
    {

        double result;
        return (Double.TryParse(text, out result));
    }
    
    private bool IsInteger(String text)
    {

        Int64 result;
        return (Int64.TryParse(text, out result));
    }
    #endregion
}
