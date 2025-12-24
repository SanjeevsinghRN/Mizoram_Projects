using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Globalization;

public partial class Payer_MemberPolicy : System.Web.UI.Page
{
    #region PRIVATE FIELDS

    HelperBAL objHelperBAL = new HelperBAL();
    PolicyBAL objPolicyBAL = new PolicyBAL();
    ClaimsValidationRulesBAL objClaimsValidationRuleBAL = null;
    ZoneBAL objZoneBAL = null;

    #endregion

    #region EVENT METHODS
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["userid"] == null)
        {
            Response.Redirect("../hConnect/SessionExpiredhCon.htm");
        }
        else
        {
            if (!IsPostBack)
            {
                DataTable PolDt = null;
                try
                {
                    PolDt = new DataTable();

                    Txtpolsum.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                    Txtpolprem.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                    BtnPolicy.Attributes.Add("OnClick", "javascript:return FormFieldValidate();");
                    TxtTotalBonus.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");

                    TxtFloaterFamily.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                    TxtFloaterMember.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                    TxtFloaterPolicy.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                    TxtBufferFamily.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");

                    TxtBufferMember.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                    TxtBufferPolicy.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                    TxtCoPay1.Attributes.Add("OnKeyPress", "javascript:return FloatValidate(event);");
                    TxtCoPay2.Attributes.Add("OnKeyPress", "javascript:return FloatValidate(event);");

                    TxtRWperiod1.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                    TxtRWperiod2.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                    TxtAbsValue.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                    TxtPercValue.Attributes.Add("OnKeyPress", "javascript:return FloatValidate(event);");

                    DdlRelationEmp.Items.AddRange(objHelperBAL.GetRelation());
                    if (Request.QueryString["memberid"] != null)
                    {
                        FillMemberPolicyDeatails();
                        FillRuleDetails();
                        FillZone();

                        string cachekey = "MasterPayerVRules";
                        if (Cache[cachekey] == null)
                        {
                            objClaimsValidationRuleBAL.GetPayerValidationRules();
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
                catch (HttpException ex)
                {
                    LBLMessage.Text = "There seems to be Network Exception. Please inform the IT Team!!";
                }
                catch (Exception ex)
                {
                    LBLMessage.Text = "There seems to be an Exception. Please inform the IT Team!!" + ex.Message;
                }
                finally
                {
                    objClaimsValidationRuleBAL = null;
                    if (PolDt != null) PolDt.Dispose();
                }
            }
        }
    }

    protected void BtnPolicy_OnClick(object sender, EventArgs e)
    {
        string mainmembcheck = DdlRelationEmp.SelectedItem.Text.ToString();
        string mempol_sdate = txtFromDate.Value.ToString();
        string mempol_edate = txtToDate.Value.ToString();
        string mainmember_date = "";

        if (!mainmembcheck.Equals("Self/Employee"))
        {
            mainmemberpolicydate(mempol_sdate, mempol_edate);
        }
        mainmember_date = Convert.ToString(ViewState["mainmemb_policydate"]);
        if (mainmember_date.Equals("fail"))
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Dependent Policy Start/End Date Should be between the Main Member Policy Start/End Date !!');", true);
        }
        else
        {
            if (FinalValidation())
            {
                string poltype = "";
                string corporate = "", PremiumDueDates = "", isPrimary = "", relationEmp = "";
                PayerMembPolicyBO objPolicyBO = null;

                try
                {
                    objPolicyBO = new PayerMembPolicyBO();

                    string memberid = Convert.ToString(Request.QueryString["memberid"]);
                    objPolicyBO.MEMBERID = memberid;
                    objPolicyBO.APPNO = TxtAppno.Text.Trim();
                    objPolicyBO.APPDATE = TxtAppDate.Value.Trim();
                    objPolicyBO.POLICYNO = Txtpolno.Text.Trim();

                    if (Txtpolprem.Text.Trim().Length > 0)
                    {
                        objPolicyBO.POLICYPREMIUM = Convert.ToDouble(Txtpolprem.Text.Trim());
                    }
                    else
                    {
                        objPolicyBO.POLICYPREMIUM = 0;
                    }
                    if (ddlpolicytype.SelectedIndex > 0)
                    {
                        poltype = ddlpolicytype.SelectedValue.Trim();
                    }
                    objPolicyBO.POLICYTYPE = poltype;
                    if (Txtpolsum.Text.Trim().Length > 0)
                        objPolicyBO.POLSUMASSURED = Convert.ToDouble(Txtpolsum.Text.Trim());
                    else
                        objPolicyBO.POLSUMASSURED = 0;
                    objPolicyBO.MEMBTYPE = RadMembType.SelectedItem.Text.Trim();

                    if (ddlcorporate.SelectedIndex > 0)
                    {
                        corporate = ddlcorporate.SelectedValue.Trim();
                    }
                    objPolicyBO.CORPORATE = corporate;
                    objPolicyBO.POLICYSDATE = txtFromDate.Value.Trim();
                    objPolicyBO.POLICYCLOSEDATE = txtToDate.Value.Trim();
                    objPolicyBO.FIRSTPREMDATE = TxtFirstPremDate.Value.Trim();

                    string pol_rem = TxtPolRem.Text.Trim();
                    string relationcode = DdlRelationEmp.SelectedValue.Trim();
                    if (pol_rem.Length > 4000)
                    {
                        pol_rem = pol_rem.Substring(0, 4000);
                    }
                    string pol_terms = TxtSpTerms.Text.Trim();
                    if (pol_terms.Length > 4000)
                    {
                        pol_terms = pol_terms.Substring(0, 4000);
                    }
                    if (relationcode == "M")
                    {
                        isPrimary = "Y";
                    }
                    else
                    {
                        isPrimary = "N";
                    }
                    PremiumDueDates = GetPremiumDueDates();
                    relationEmp = DdlRelationEmp.SelectedItem.Text.Trim();

                    objPolicyBO.PREM_FREQUENCY = Ddlfrequency.SelectedItem.Text.Trim();
                    objPolicyBO.POLICY_REMARKS = pol_rem;
                    objPolicyBO.POLICY_SPTERMS = pol_terms;
                    objPolicyBO.EMP_NO = TxtEmpNo.Text.Trim();

                    if (LblBonus.Text.Trim().Length > 0)
                        objPolicyBO.NOCLAIMBONUS_PERC = Convert.ToDouble(LblBonus.Text.Trim());
                    else
                        objPolicyBO.NOCLAIMBONUS_PERC = 0;
                    if (TxtTotalBonus.Text.Trim().Length > 0)
                        objPolicyBO.TOTACCUREDBONUS = Convert.ToDouble(TxtTotalBonus.Text.Trim());
                    else
                        objPolicyBO.TOTACCUREDBONUS = 0;
                    if (TxtFloaterFamily.Text.Trim().Length > 0)
                        objPolicyBO.FLOATER_COVERAGE_FAMILY = Convert.ToDouble(TxtFloaterFamily.Text.Trim());
                    else
                        objPolicyBO.FLOATER_COVERAGE_FAMILY = 0;
                    if (TxtFloaterMember.Text.Trim().Length > 0)
                        objPolicyBO.FLOATER_COVERAGE_MEMBER = Convert.ToDouble(TxtFloaterMember.Text.Trim());
                    else
                        objPolicyBO.FLOATER_COVERAGE_MEMBER = 0;

                    if (TxtFloaterPolicy.Text.Trim().Length > 0)
                        objPolicyBO.FLOATER_COVERAGE_CORP = Convert.ToDouble(TxtFloaterPolicy.Text.Trim());
                    else
                        objPolicyBO.FLOATER_COVERAGE_CORP = 0;
                    objPolicyBO.FLOATER_REMARKS = TxtFloaterRemarks.Text.Trim();
                    if (TxtBufferFamily.Text.Trim().Length > 0)
                        objPolicyBO.BUFFER_COVERAGE_FAMILY = Convert.ToDouble(TxtBufferFamily.Text.Trim());
                    else
                        objPolicyBO.BUFFER_COVERAGE_FAMILY = 0;
                    if (TxtBufferMember.Text.Trim().Length > 0)
                        objPolicyBO.BUFFER_COVERAGE_MEMBER = Convert.ToDouble(TxtBufferMember.Text.Trim());
                    else
                        objPolicyBO.BUFFER_COVERAGE_MEMBER = 0;

                    if (TxtBufferPolicy.Text.Trim().Length > 0)
                        objPolicyBO.BUFFER_COVERAGE_CORP = Convert.ToDouble(TxtBufferPolicy.Text.Trim());
                    else
                        objPolicyBO.BUFFER_COVERAGE_CORP = 0;
                    objPolicyBO.BUFFER_REMARKS = TxtBufferRemarks.Text.Trim();

                    objPolicyBAL.payerPolicyUpdate(PremiumDueDates, relationcode, relationEmp, isPrimary, objPolicyBO);

                    string entitycode = Session["entitycode"].ToString();
                    string cachkey = entitycode + "_PayerAllMember";
                    Cache.Remove(cachkey);
                    LBLMessage.Text = "Member Policy Information is Updated !!";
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
                    objPolicyBAL = null;
                    objPolicyBO = null;
                }
            }
        }
    }

    protected void BTNUpdate_Click(object sender, EventArgs e)
    {
        PayerMemberPolicyRulesBO objPolRule = null;
        objClaimsValidationRuleBAL = new ClaimsValidationRulesBAL();
        DataTable secdt = null;
        if (FinalRuleValidation())
        {
            try
            {
                objPolRule = new PayerMemberPolicyRulesBO();

                string policyid = ddlpolicytype.SelectedValue;
                string isrulesadded = Convert.ToString(ViewState["isrulesadded"]);
                string INSCOMP_CODE = Convert.ToString(ViewState["INSCOMP_CODE"]);
                string sql = "", msg = "", status = "";

                if (isrulesadded == "yes")
                {
                    status = "Update";
                    msg = "Rule " + DdlRule.SelectedItem.Text + " for Member Premium Zone " + DdlMemPrmZone.SelectedItem.Text + " and Member Provider Zone " + DdlMemProvZone.SelectedItem.Text + " is Updated Successfully !!";
                }
                else
                {
                    status = "Insert";
                    msg = "Rule " + DdlRule.SelectedItem.Text + " for Member Premium Zone " + DdlMemPrmZone.SelectedItem.Text + " and Member Provider Zone " + DdlMemProvZone.SelectedItem.Text + " is added to this Policy !!";
                }

                string entitycode = Convert.ToString(Session["entitycode"]);
                string cachekey = entitycode + "_PayerAffRuleSection";
                if (Cache[cachekey] == null)
                {
                    objClaimsValidationRuleBAL.GetPayerAffRuleSection(entitycode);
                }
                string sectionid = "";
                string sectioncode = "";
                string ruleid = DdlRule.SelectedValue;
                if (Cache[cachekey] != null)
                {
                    secdt = (DataTable)Cache[cachekey];
                    foreach (DataRow drow in secdt.Rows)
                    {
                        if (Convert.ToString(drow["RULEID"]) == ruleid)
                        {
                            sectionid += "," + drow["SECTIONID"];
                            sectioncode += "," + drow["SECTIONCODE"];
                        }
                    }
                }
                sectioncode = sectioncode.Trim(',');
                sectionid = sectionid.Trim(',');

                objPolRule.ISCOVERAGE = RBCoverage.SelectedValue;
                objPolRule.COMPARERULE = DdlCompareRule.SelectedItem.Text;
                objPolRule.BASEVALUE = RBBaseValue.SelectedItem.Text;
                if (TxtPercValue.Text.Trim().Length > 0)
                    objPolRule.BVPERCENT = Convert.ToDouble(TxtPercValue.Text.Trim());
                else
                    objPolRule.BVPERCENT = 0;

                if (TxtAbsValue.Text.Trim().Length > 0)
                    objPolRule.BVABS = Convert.ToDouble(TxtAbsValue.Text.Trim());
                else
                    objPolRule.BVABS = 0;
                if (TxtRWperiod1.Text.Trim().Length > 0)
                    objPolRule.WPRINCEPTION = Convert.ToDouble(TxtRWperiod1.Text.Trim());
                else
                    objPolRule.WPRINCEPTION = 0;
                if (TxtRWperiod2.Text.Trim().Length > 0)
                    objPolRule.WPR = Convert.ToDouble(TxtRWperiod2.Text.Trim());
                else
                    objPolRule.WPR = 0;
                objPolRule.SECTIONCODE = sectioncode;

                objPolRule.SECTIONID = sectionid;
                objPolRule.RULE_REMARKS = TxtRWperiodRem.Text.Trim();
                objPolRule.MEMB_PREM_ZONE = DdlMemPrmZone.SelectedItem.Text;
                objPolRule.MEMB_PROVIDER_ZONE = DdlMemProvZone.SelectedItem.Text;

                if (TxtCoPay1.Text.Trim().Length > 0)
                    objPolRule.COPAY_NETWORK = Convert.ToDouble(TxtCoPay1.Text.Trim());
                else
                    objPolRule.COPAY_NETWORK = 0;
                if (TxtCoPay2.Text.Trim().Length > 0)
                    objPolRule.COPAY_NON_NETWORK = Convert.ToDouble(TxtCoPay2.Text.Trim());
                else
                    objPolRule.COPAY_NON_NETWORK = 0;
                if (ruleid.Length > 0)
                    objPolRule.RULEID = Convert.ToDouble(ruleid);
                else
                    objPolRule.RULEID = 0;
                objPolRule.PolicyNo = Txtpolno.Text.Trim();

                objPolRule.InsCompCode = INSCOMP_CODE;
                objPolRule.PolicyId = policyid;
                objPolicyBAL.MemberPolicyRules(status, objPolRule);

                Label1.Text = msg;
                ViewState["isrulesadded"] = "";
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
                TR_RuleUpdate.Visible = false;

                FillRuleDetails();
                GVRules.SelectedIndex = -1;
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "setTimeout('onUpdated()',1000);", true);
            }
            catch (HttpException ex)
            {
                Label1.Text = "There seems to be Network Exception. Please inform the IT Team!!";
            }
            catch (Exception ex)
            {
                Label1.Text = "There seems to be an Exception. Please inform the IT Team!!" + ex.ToString();
            }
            finally
            {
                objPolicyBAL = null;
                objPolRule = null;
                if (secdt != null) secdt.Dispose();
            }
        }

    }

    protected void GVRules_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            DdlRule.Enabled = false;
            DdlMemPrmZone.Enabled = false;
            DdlMemProvZone.Enabled = false;

            TR_RuleUpdate.Visible = true;

            //BTNUpdate.Text = "Update Rules";
            //BTNUpdate.Visible = true;
            string ruleid = GVRules.SelectedDataKey.Values[2].ToString();
            ViewState["oldruleid"] = ruleid;
            string polno = GVRules.SelectedDataKey.Values[3].ToString();
            if (polno.Length > 2)
            {
                ViewState["isrulesadded"] = "yes";
            }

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

            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "setTimeout('onUpdated()',1000);", true);
        }
        catch (HttpException ex)
        {
            Label1.Text = "There seems to be Network Exception. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            Label1.Text = "There seems to be an Exception. Please inform the IT Team!!" + ex.Message;
        }

    }
    #endregion

    #region PRIVATE METHODS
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

    private void FillMemberPolicyDeatails()
    {

        DataTable MembDt = null;
        DataTable dt = null;
        try
        {

            MembDt = new DataTable();
            string memberid = Convert.ToString(Request.QueryString["memberid"]);
            MembDt = objPolicyBAL.FillMemberPolicyDeatails(memberid);
            if (MembDt.Rows.Count > 0)
            {
                DataRow membrow = MembDt.Rows[0];

                ViewState["INSCOMP_CODE"] = membrow["INSCOMPCODE"].ToString();
                TxtAppno.Text = membrow["APPNO"].ToString();
                TxtAppDate.Value = membrow["APPDATE1"].ToString();
                Txtpolno.Text = membrow["POLICYNO"].ToString();
                Txtpolprem.Text = membrow["POLICYPREMIUM"].ToString();
                Txtpolsum.Text = membrow["POLSUM_ASSURED"].ToString();

                FillPolicy(membrow["INSCOMPCODE"].ToString());

                if (ddlpolicytype.Items.FindByValue(membrow["POLICYTYPE"].ToString()) != null)
                {
                    ddlpolicytype.Items.FindByValue(membrow["POLICYTYPE"].ToString()).Selected = true;
                }

                //dt = (DataTable)Helper.GetALLCorporate();
                //ddlcorporate.DataSource = dt;
                //ddlcorporate.DataValueField = dt.Columns[0].ToString();
                //ddlcorporate.DataTextField = dt.Columns[1].ToString();
                //ddlcorporate.DataBind();
                //ddlcorporate.Items.Insert(0, "Select Corporate");
                //ddlcorporate.Items[0].Value = "0";
                //if (ddlcorporate.Items.FindByValue(membrow["CORPORATE"].ToString()) != null)
                //{
                //    ddlcorporate.Items.FindByValue(membrow["CORPORATE"].ToString()).Selected = true;
                //}

                if (RadMembType.Items.FindByText(membrow["MEMBTYPE"].ToString()) != null)
                {
                    RadMembType.Items.FindByText(membrow["MEMBTYPE"].ToString()).Selected = true;
                }

                if (DdlRelationEmp.Items.FindByText(membrow["RELATION_EMP"].ToString()) != null)
                {
                    DdlRelationEmp.Items.FindByText(membrow["RELATION_EMP"].ToString()).Selected = true;
                }
                else if (DdlRelationEmp.Items.FindByValue(membrow["RELATIONID_EMP"].ToString()) != null)
                {
                    DdlRelationEmp.Items.FindByValue(membrow["RELATIONID_EMP"].ToString()).Selected = true;
                }

                TxtEmpNo.Text = Convert.ToString(membrow["EMP_NO"]);

                if (Ddlfrequency.Items.FindByText(membrow["PREM_FREQUENCY"].ToString()) != null)
                {
                    Ddlfrequency.Items.FindByText(membrow["PREM_FREQUENCY"].ToString()).Selected = true;
                }

                txtFromDate.Value = membrow["POLICY_SDATE1"].ToString();
                txtToDate.Value = membrow["POLICY_CLOSEDATE1"].ToString();
                TxtFirstPremDate.Value = membrow["FIRST_PREMDATE1"].ToString();
                TxtPolRem.Text = membrow["POLICY_REMARKS"].ToString();
                TxtSpTerms.Text = membrow["POLICY_SPTERMS"].ToString();

                LblWaitInception.Text = membrow["WPINCEPTION"].ToString();
                LblWaitPeriod.Text = membrow["WP"].ToString();
                LblRemarks.Text = membrow["WPREM"].ToString();
                LblBonus.Text = membrow["NOCLAIMBONUS"].ToString();


                TxtTotalBonus.Text = membrow["TOTACCUREDBONUS"].ToString();
                LblUpdateTime.Text = membrow["LASTUPDATETIME1"].ToString();

                TxtFloaterFamily.Text = Convert.ToString(membrow["FLOATER_COVERAGE_FAMILY1"]);

                TxtFloaterMember.Text = Convert.ToString(membrow["FLOATER_COVERAGE_MEMBER1"]);
                TxtFloaterPolicy.Text = Convert.ToString(membrow["FLOATER_COVERAGE_CORP1"]);
                TxtFloaterRemarks.Text = Convert.ToString(membrow["FLOATER_REMARKS"]);
                TxtBufferFamily.Text = Convert.ToString(membrow["BUFFER_COVERAGE_FAMILY1"]);
                TxtBufferMember.Text = Convert.ToString(membrow["BUFFER_COVERAGE_MEMBER1"]);
                TxtBufferPolicy.Text = Convert.ToString(membrow["BUFFER_COVERAGE_CORP1"]);
                TxtBufferRemarks.Text = Convert.ToString(membrow["BUFFER_REMARKS"]);

                bool result = IsMainMemberAvail(Convert.ToString(membrow["POLICYNO"]));
                if (result == false)
                {
                    BtnPolicy.Visible = false;
                }
                else
                {
                    //DdlRelationEmp.Items.Remove(new ListItem("Self/Employee", "M"));
                }

                fillpolicyenddate();
            }
        }
        finally
        {
            objPolicyBAL = null;
            if (MembDt != null) MembDt.Dispose();
            if (dt != null) dt.Dispose();
        }
    }

    private void FillRuleDetails()
    {
        objClaimsValidationRuleBAL = new ClaimsValidationRulesBAL();
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            objPolicyBAL = new PolicyBAL();
            string policyid = ddlpolicytype.SelectedValue;
            string INSCOMP_CODE = Convert.ToString(ViewState["INSCOMP_CODE"]);
            dt = objClaimsValidationRuleBAL.FillRuleDetails(policyid, Txtpolno.Text.Trim(), INSCOMP_CODE);
            if (dt.Rows.Count > 0)
            {
                GVRules.DataSource = dt;
                GVRules.DataBind();
            }
        }
        finally
        {
            objPolicyBAL = null;
            if (dt != null) dt.Dispose();
        }

    }

    private void FillZone()
    {

        DataTable zonedt = null;
        try
        {
            objZoneBAL = new ZoneBAL();
            string entitycode = Session["entitycode"].ToString();
            if (Cache["AffZone"] == null)
            {
                objZoneBAL.GetAffZone();
            }
            zonedt = (DataTable)Cache["AffZone"];
            bool flag = false;
            int i = 0;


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

                DdlMemPrmZone.DataSource = zonedt;
                DdlMemPrmZone.DataTextField = Convert.ToString(zonedt.Columns[0]);
                DdlMemPrmZone.DataBind();

                DdlMemProvZone.DataSource = zonedt;
                DdlMemProvZone.DataTextField = Convert.ToString(zonedt.Columns[0]);
                DdlMemProvZone.DataBind();


                DdlMemPrmZone.Items.Insert(0, "All");
                DdlMemPrmZone.Items[0].Value = "All";

                DdlMemProvZone.Items.Insert(0, "All");
                DdlMemProvZone.Items[0].Value = "All";
            }
        }
        finally
        {
            objZoneBAL = null;
            if (zonedt != null) zonedt.Dispose();
        }
    }

    private void FillPolicy(String InsuranceCompCode)
    {

        DataTable poldt = null;
        string entitycode = Convert.ToString(Session["entitycode"]);
        try
        {
            poldt = new DataTable();
            objPolicyBAL = new PolicyBAL();
            if (InsuranceCompCode.Length > 2)
            {
                poldt = objPolicyBAL.FillPolicy(entitycode, InsuranceCompCode);
                ddlpolicytype.Items.Clear();
                ddlpolicytype.DataSource = poldt;
                ddlpolicytype.DataTextField = poldt.Columns[1].ToString();
                ddlpolicytype.DataValueField = poldt.Columns[0].ToString();
                ddlpolicytype.DataBind();

                ddlpolicytype.Items.Insert(0, "Select Policy");
                ddlpolicytype.Items[0].Value = "0";
            }
            else
            {
                ddlpolicytype.Items.Clear();
                ddlpolicytype.Items.Insert(0, "Select Policy");
                ddlpolicytype.Items[0].Value = "0";
            }
        }
        finally
        {
            objPolicyBAL = null;
            if (poldt != null) poldt.Dispose();
        }
    }

    private string GetPremiumDueDates()
    {
        string frequency = Ddlfrequency.SelectedItem.Text.Trim();
        string result = txtFromDate.Value.Trim();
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
        string startdate = txtFromDate.Value.Trim();
        string enddate = txtToDate.Value.Trim();

        DateTime sdate = Convert.ToDateTime(startdate, culture);
        DateTime edate = Convert.ToDateTime(enddate, culture);
        DateTime duedate;

        for (int i = 0; i < 400; i++)
        {
            duedate = sdate.AddMonths(cnt);
            sdate = duedate;

            if (DateTime.Compare(duedate, edate) <= 0)
            {
                result = result + "|" + duedate.ToString("dd/MM/yyyy");
            }
            else
            {
                break;
            }
        }

        if (result.Length > 4000)
        {
            result = result.Substring(0, 4000);
        }
        return result;
    }

    private bool FinalValidation()
    {
        long result = 0;
        DateTime dt;
        CultureInfo culture = new CultureInfo("ru-RU");

        if (TxtAppno.Text.Trim().Length < 1)
        {
            LBLMessage.Text = "Please Enter Application No. !!";
            return false;
        }
        else if (TxtAppDate.Value.Trim().Length < 10)
        {
            LBLMessage.Text = "Please Select Valid Application Date !!";
            return false;
        }
        else if (Txtpolno.Text.Trim().Length < 1)
        {
            LBLMessage.Text = "Please Enter Policy No. !!";
            return false;
        }
        else if (Txtpolprem.Text.Trim().Length < 1)
        {
            LBLMessage.Text = "Please Enter Policy Premium !!";
            return false;
        }
        else if (ddlpolicytype.SelectedIndex < 1)
        {
            LBLMessage.Text = "Please Select Policy Type !!";
            return false;
        }
        else if (Txtpolsum.Text.Trim().Length < 1)
        {
            LBLMessage.Text = "Please Enter Policy Sum Assured !!";
            return false;
        }
        else if (txtFromDate.Value.Trim().Length < 10)
        {
            LBLMessage.Text = "Please Select Valid Policy Start Date !!";
            return false;
        }
        else if (txtToDate.Value.Trim().Length < 10)
        {
            LBLMessage.Text = "Please Select Valid Policy Closure Date !!";
            return false;
        }
        else if (TxtFirstPremDate.Value.Trim().Length < 10)
        {
            LBLMessage.Text = "Please Select Valid First Premium Paid Date !!";
            return false;
        }
        else if (!DateTime.TryParse(TxtAppDate.Value.Trim(), culture, DateTimeStyles.None, out dt))
        {
            LBLMessage.Text = "Please Enter Valid Application Date [ Format: DD/MM/YYYY ] !!";
            return false;
        }
        else if (!Int64.TryParse(Txtpolprem.Text.Trim(), out result))
        {
            LBLMessage.Text = "Please Enter Valid Policy Premium [ in Numbers ] !!";
            return false;
        }
        else if (!Int64.TryParse(Txtpolsum.Text.Trim(), out result))
        {
            LBLMessage.Text = "Please Enter Valid Policy Sum Assured [ in Numbers ] !!";
            return false;
        }
        else if (!DateTime.TryParse(txtFromDate.Value.Trim(), culture, DateTimeStyles.None, out dt))
        {
            LBLMessage.Text = "Please Enter Valid Policy Start Date [ Format: DD/MM/YYYY ] !!";
            return false;
        }
        else if (!DateTime.TryParse(txtToDate.Value.Trim(), culture, DateTimeStyles.None, out dt))
        {
            LBLMessage.Text = "Please Enter Valid Policy Closure Date [ Format: DD/MM/YYYY ] !!";
            return false;
        }
        else if (!DateTime.TryParse(TxtFirstPremDate.Value.Trim(), culture, DateTimeStyles.None, out dt))
        {
            LBLMessage.Text = "Please Enter Valid First Premium Paid Date [ Format: DD/MM/YYYY ] !!";
            return false;
        }

        else if (TxtFloaterFamily.Text.Trim().Length > 0 && !Int64.TryParse(TxtFloaterFamily.Text.Trim(), out result))
        {
            LBLMessage.Text = "Please Enter a Valid Floater Coverage/Family [ in Numbers ] !!";
            return false;
        }
        else if (TxtFloaterMember.Text.Trim().Length > 0 && !Int64.TryParse(TxtFloaterMember.Text.Trim(), out result))
        {
            LBLMessage.Text = "Please Enter a Valid Floater Coverage/Member [ in Numbers ] !!";
            return false;
        }

        else if (TxtFloaterPolicy.Text.Trim().Length > 0 && !Int64.TryParse(TxtFloaterPolicy.Text.Trim(), out result))
        {
            LBLMessage.Text = "Please Enter a Valid Floater Coverage/Corporate Policy  [ in Numbers ] !!";
            return false;
        }

        else if (TxtBufferFamily.Text.Trim().Length > 0 && !Int64.TryParse(TxtBufferFamily.Text.Trim(), out result))
        {
            LBLMessage.Text = "Please Enter a Valid Buffer Coverage/Family  [ in Numbers ] !!";
            return false;
        }

        else if (TxtBufferMember.Text.Trim().Length > 0 && !Int64.TryParse(TxtBufferMember.Text.Trim(), out result))
        {
            LBLMessage.Text = "Please Enter a Valid Buffer Coverage/Member  [ in Numbers ] !!";
            return false;
        }
        else if (TxtBufferPolicy.Text.Trim().Length > 0 && !Int64.TryParse(TxtBufferPolicy.Text.Trim(), out result))
        {
            LBLMessage.Text = "Please Enter a Valid Buffer Coverage/Corporate Policy  [ in Numbers ] !!";
            return false;
        }

        return true;
    }



    private bool IsMainMemberAvail(string policyno)
    {
        string entitycode = Session["entitycode"].ToString();
        bool result = false;
        objPolicyBAL = new PolicyBAL();
        try
        {
            result = objPolicyBAL.IsMainMemberAvail(policyno, entitycode);
        }
        catch (Exception ex)
        {
            Label1.Text = "There seems to be an Exception !!" + ex.ToString();
        }
        return result;
    }

    private void fillpolicyenddate()
    {
        string entitycode = Convert.ToString(Session["entitycode"]);
        string policy_startdateval = "";
        string policy_enddateval = "";
        ViewState["policystart"] = "";
        string mempol_sdate = txtFromDate.Value.ToString();
        string mempol_edate = txtToDate.Value.ToString();
        DateTime startdate = new DateTime();
        DateTime enddateval = new DateTime();

        DataTable dt = null;

        try
        {
            objPolicyBAL = new PolicyBAL();
            if (mempol_sdate != "")
            {
                startdate = DateTime.ParseExact(mempol_sdate, "dd/MM/yyyy", null);
            }
            if (mempol_edate != "")
            {
                enddateval = DateTime.ParseExact(mempol_edate, "dd/MM/yyyy", null);
            }
            string policy_no = ddlpolicytype.SelectedValue.ToString();

            dt = new DataTable();
            dt = objPolicyBAL.fillpolicyenddate(entitycode, policy_no);

            if (dt.Rows.Count > 0)
            {
                DataRow dr = dt.Rows[0];
                policy_enddateval = dr["POLICY_EDATE"].ToString();
                policy_startdateval = dr["POLICY_SDATE"].ToString();
                txtexpired.Value = policy_enddateval;



                DateTime policy_startdate = DateTime.ParseExact(policy_startdateval, "dd/MM/yyyy", null);
                DateTime policy_enddate1 = DateTime.ParseExact(policy_enddateval, "dd/MM/yyyy", null);

                // DateTime.TryParse(policy_startdateval, out policy_startdate);
                // DateTime.TryParse(policy_enddateval, out policy_enddate1);

                if (startdate < policy_startdate || startdate > policy_enddate1)
                {
                    ViewState["policystart"] = "fail";
                }
            }
        }
        catch (Exception ex)
        {
            Label1.Text = "There seems to be an Exception !!" + ex.ToString();
        }
        finally
        {
            if (dt != null) dt.Dispose();
        }
    }

    private void mainmemberpolicydate(string mempol_sdate, string mempol_edate)
    {
        string entitycode = Convert.ToString(Session["entitycode"]);
        string policy_startdateval = "";
        string policy_enddateval = "";
        ViewState["mainmemb_policydate"] = "";
        DateTime startdate = new DateTime();
        DateTime enddateval = new DateTime();

        DataTable dt = null;

        try
        {
            if (mempol_sdate != "")
            {
                startdate = DateTime.ParseExact(mempol_sdate, "dd/MM/yyyy", null);
            }
            if (mempol_edate != "")
            {
                enddateval = DateTime.ParseExact(mempol_edate, "dd/MM/yyyy", null);
            }
            string policy_no = Txtpolno.Text.ToString();

            dt = new DataTable();
            dt = objPolicyBAL.mainmemberpolicydate(entitycode, policy_no);

            if (dt.Rows.Count > 0)
            {
                DataRow dr = dt.Rows[0];
                policy_enddateval = dr["POLICY_CLOSEDATE1"].ToString();
                policy_startdateval = dr["POLICY_SDATE1"].ToString();
                txtexpired.Value = policy_enddateval;

                DateTime policy_startdate = DateTime.ParseExact(policy_startdateval, "dd/MM/yyyy", null);
                DateTime policy_enddate1 = DateTime.ParseExact(policy_enddateval, "dd/MM/yyyy", null);


                if (startdate < policy_startdate || startdate > policy_enddate1 || enddateval > policy_enddate1)
                {
                    ViewState["mainmemb_policydate"] = "fail";
                }
            }
        }
        catch (Exception)
        {
            
            throw;
        }

      
    }


    #endregion
}
