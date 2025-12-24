/*'**************************************************************************************************
'   File Name			: PayerMemberInfo.aspx.cs
'   Author Name		    :   
'   Date of creation	: 
'   Summary				: Payer Member Info
'   Revision History
'   Date                Changed By              Summary
'--------------------------------------------------------------------------
'   [date changed]      [name]           		[summary of change made. You can place the 
'															Issue number if change is made against any
'															Issue else place a summary of change made.]
* 23/05/2011           Shilpa.V                Audit trailing the status of the member in new table and
                                               then updating the status in centralized member table. 
* 21/06/2011           Shyjith.KV                migrated to sql server
' **************************************************************************************************/

using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.UI;
using System.IO;

public partial class Payer_PayerMemberInfo : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    double policymebupdatedur = 3; //Cache Duration in Minutes
    MemberBAL objMemberBAL = new MemberBAL();
    EmployeeGradeMasterBAL objBAL = null;
    #endregion

    #region PRIVATE METHODS
    private void FillMemberDetails()
    {
        string memberid = Convert.ToString(Request.QueryString["memberid"]);
        string entitycode = Convert.ToString(Session["entitycode"]);
        DataTable MembDt = null;

        try
        {
            MembDt = new DataTable();
            MembDt = objMemberBAL.fillMemberDetails(memberid, entitycode);

            if (MembDt.Rows.Count > 0)
            {
                DataRow membrow = MembDt.Rows[0];
                string payercard = "Payercard_" + entitycode + ".aspx";
                LblPolNo.InnerHtml = membrow["POLICYNO"].ToString();
                string policyno= LblPolNo.InnerHtml;
                if (File.Exists(Server.MapPath(payercard).ToString()))
                {
                    a_card.HRef = payercard + "?memberid=" + memberid;
                }
                else
                {
                    a_card.HRef = "PayerCard.aspx?memberid=" + memberid + "&urnno=" + policyno;
                }

                LblMembName.Text = membrow["MEMBERNAME"].ToString();
                LblMembName_V.Text = membrow["APPLICANTNAME_V"].ToString();
                if (LblMembName_V.Text.Trim().Length > 2)
                {
                    LblMembName_V.Visible = true;
                    if (LblMembName.Text.Trim().Equals("*"))
                    {
                        LblMembName.Text = "";
                    }
                }
                LblMembMob.Text = membrow["MEMB_MOB"].ToString();
                LblBranch.Text = membrow["BRANCHNAME"].ToString();
                LblZone.Text = membrow["BRANCHZONE"].ToString();
                LblMembId.Text = memberid;
                LblDob.Text = membrow["DOB"].ToString();
                LblGender.Text = membrow["GENDER"].ToString();
                LblIdcard.Text = membrow["IDCARD_TYPE"].ToString();
                
                //LblPolNo.HRef = "PayerPolicyInfo.aspx?POLICYNO=" + membrow["POLICYNO"].ToString();

                LblPolPremium.Text = membrow["POLICYPREMIUM"].ToString();
                LblPolType.Text = membrow["POLICYNAME"].ToString();
                lblAadharCardNo.Text = membrow["AADHARNO"].ToString();
                lblOther.Text = membrow["OTHERS"].ToString();
                lblEid.Text = membrow["EID"].ToString();
                lblMemberCount.Text = membrow["DEPENDANTS_NO"].ToString();



                double POLSUM_ASSURED;
                double out_remamt;
                if (IsDouble(membrow["POLSUM_ASSURED"].ToString()))
                {
                    POLSUM_ASSURED = Convert.ToDouble(membrow["POLSUM_ASSURED"].ToString());
                }
                else
                {
                    POLSUM_ASSURED = 0;
                }
                if (IsDouble(membrow["REMAMT"].ToString()))
                {
                    out_remamt = Convert.ToDouble(membrow["REMAMT"].ToString());
                }
                else
                {
                    out_remamt = 0;
                }
                LblPolSumAssured.Text = Convert.ToString(POLSUM_ASSURED) + "(" + Convert.ToString(out_remamt) + ")";
                LblmembType.Text = membrow["MEMBTYPE"].ToString();
                LblMembStatus.Text = membrow["STATUS"].ToString();
                lblinsurance.Text = membrow["INSCOMPNAME"].ToString();

                //NPSN & Grade
                objBAL = new EmployeeGradeMasterBAL();
                String NPS_NO = "", GradeName = "";
                NPS_NO = (membrow["NPS_NO"] != DBNull.Value ? membrow["NPS_NO"].ToString() : "");
                GradeName = (membrow["GRADE"] != DBNull.Value ? membrow["GRADE"].ToString() : "");

                if (NPS_NO.Length > 0 || GradeName.Length > 0)
                {
                    TR_EmpNPSNo.Visible = true;
                    LblNPSNo.Text = NPS_NO;
                    LblEmpGrade.Text = GradeName;
                }
                else
                {
                    TR_EmpNPSNo.Visible = false;
                }
                //End NPSN & Grade

                string[] memeberidsrr = Convert.ToString(membrow["MEMBERIDS"].ToString()).Split('|');
                string membClaimedamt = "0";
                string membpreauthCnt = "0";
                string membOpenpreauthCnt = "0";
                string membClaimcnt = "0";
                string membOpenClaimcnt = "0";
                string membReImbCnt = "0";
                string membOpenReImbCnt = "0";
                string membAskedamt = "0";
                if (memeberidsrr.Length > 0)
                {
                    for (int i = 0; i < memeberidsrr.Length; i++)
                    {
                        string[] TemptArr = null;
                        if (memberid == memeberidsrr[i])
                        {
                            if (membrow["CLAIMEDAMT"].ToString().Contains("|"))
                            {
                                TemptArr = Convert.ToString(membrow["CLAIMEDAMT"].ToString()).Split('|');
                                membClaimedamt = TemptArr[i];
                            }

                            if (membrow["PREAUTH"].ToString().Contains("|"))
                            {
                                TemptArr = Convert.ToString(membrow["PREAUTH"].ToString()).Split('|');
                                membpreauthCnt = TemptArr[i];
                            }
                            if (membrow["PREAUTHOPEN"].ToString().Contains("|"))
                            {
                                TemptArr = Convert.ToString(membrow["PREAUTHOPEN"].ToString()).Split('|');
                                membOpenpreauthCnt = TemptArr[i];
                            }

                            if (membrow["CLAIM"].ToString().Contains("|"))
                            {
                                TemptArr = Convert.ToString(membrow["CLAIM"].ToString()).Split('|');
                                membClaimcnt = TemptArr[i];
                            }

                            if (membrow["CLAIMOPEN"].ToString().Contains("|"))
                            {
                                TemptArr = Convert.ToString(membrow["CLAIMOPEN"].ToString()).Split('|');
                                membOpenClaimcnt = TemptArr[i];
                            }

                            if (membrow["REIMBURSE"].ToString().Contains("|"))
                            {
                                TemptArr = Convert.ToString(membrow["REIMBURSE"].ToString()).Split('|');
                                membReImbCnt = TemptArr[i];
                            }

                            if (membrow["REIMBURSEOPEN"].ToString().Contains("|"))
                            {
                                TemptArr = Convert.ToString(membrow["REIMBURSEOPEN"].ToString()).Split('|');
                                membOpenReImbCnt = TemptArr[i];
                            }

                            if (membrow["ASKAMT"].ToString().Contains("|"))
                            {
                                TemptArr = Convert.ToString(membrow["ASKAMT"].ToString()).Split('|');
                                membAskedamt = TemptArr[i];
                            }
                            break;
                        }
                    }
                }
                double totclaimed_amount;
                double TOTALASKAMT;
                //LblClaimedAmt.Text = membClaimedamt + " (" + membrow["TOTALCLAIMAMT"].ToString() + ")";
                if (IsDouble(membrow["TOTALCLAIMAMT"].ToString()))
                {
                    totclaimed_amount = Convert.ToDouble(membrow["TOTALCLAIMAMT"].ToString());
                }
                else
                {
                    totclaimed_amount = 0;
                }
                LblClaimedAmt.Text = membClaimedamt + "(" + Convert.ToString(totclaimed_amount) + ")";
                LblnoPreauth.Text = membpreauthCnt + " (" + membOpenpreauthCnt + ")/" + Convert.ToString(membrow["TOTALPREAUTH"].ToString()) + " (" + Convert.ToString(membrow["TOTALPREAUTHOPEN"].ToString()) + ")";
                LblnoClaim.Text = membClaimcnt + " (" + membOpenClaimcnt + ")/" + Convert.ToString(membrow["TOTALCLAIM"].ToString()) + " (" + Convert.ToString(membrow["TOTALCLAIMOPEN"].ToString()) + ")";
                LblnoReimbclaim.Text = membReImbCnt + " (" + membOpenReImbCnt + ")";
                //LblPreauthAskedamt.Text = membAskedamt + " (" + membrow["TOTALASKAMT"].ToString() + ")";
                if (IsDouble(membrow["TOTALASKAMT"].ToString()))
                {
                    TOTALASKAMT = Convert.ToDouble(membrow["TOTALASKAMT"].ToString());
                }
                else
                {
                    TOTALASKAMT = 0;
                }
                LblPreauthAskedamt.Text = membAskedamt + "(" + Convert.ToString(TOTALASKAMT) + ")";
                string familytype = membrow["FAMILYTYPE"].ToString();
                string Cardtype = membrow["CARDTYPE"].ToString();
                if ((familytype.Length > 1) || (Cardtype.Length > 1))
                {
                    TR_FamilyType.Visible = true;
                    LblCardType.Text = Cardtype;
                    LblfamilyType.Text = familytype;
                }
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Invalid Member ID !!');window.close();", true);
            }
        }
        finally
        {
            objBAL = null;
            if (MembDt != null) MembDt.Dispose();

            memberid = null;
            entitycode = null;
        }
    }

    private void UpdatePolicyMemberTabData()
    {
        DataTable cntDt = null;

        try
        {
            cntDt = new DataTable();
            string entitycode = Convert.ToString(Session["entitycode"]);
            string policyno = Convert.ToString(Request.QueryString["POLICYNO"]);
            long newcaseCnt = 0;

            cntDt = objMemberBAL.SelectPolicyMemberTabData(policyno, entitycode);

            if (cntDt.Rows.Count > 0)
            {
                newcaseCnt = Convert.ToInt64(cntDt.Rows[0].ItemArray.GetValue(0));
            }

            if (newcaseCnt > 0) //Case Count is > 0 if New Preauth/Claim/Reimburse Request Created after the Balance SA Computation 
            {
                string cachekey = entitycode + policyno + "_PolMembUpdateTime";
                objMemberBAL.UpdatePolicyMemberTabData(policyno, entitycode);
                HttpRuntime.Cache.Insert(cachekey, DateTime.Now, null, DateTime.Now.AddMinutes(policymebupdatedur), TimeSpan.Zero);
                cachekey = null;
            }
        }
        finally
        {
            if (cntDt != null) cntDt.Dispose();
        }
    }

    private bool IsDouble(String text)
    {

        double result;
        return (Double.TryParse(text, out result));
    }
    #endregion

    #region EVENT METHODS
    protected void Page_Load(object sender, EventArgs e)
    {
        HelperBAL objHelperBAL = new HelperBAL();
        try
        {
            if (Session["userid"] == null)
            {
                Response.Redirect("~/hConnect/LoginPPN.aspx");
            }
            else
            {
                LblMsg.Text = "";

                if (!IsPostBack)
                {
                    if (Session["msg"] != null)
                    {
                        LblMsg.Text = Convert.ToString(Session["msg"]);
                        Session["msg"] = "";
                    }

                    LblUserName.Text = Convert.ToString(Session["userid"]);
                    string userrole = Convert.ToString(Session["userrole"]);
                    string entitytype = Convert.ToString(Session["entitytype"]);

                    if ((entitytype != "I") && (entitytype != "T"))
                    {
                        Response.Redirect("~/hConnect/LoginPPN.aspx");
                    }
                    else
                    {
                        if (Request.QueryString["memberid"] != null)
                        {
                            string memberid = Convert.ToString(Request.QueryString["memberid"]);
                            string policyno = Convert.ToString(Request.QueryString["POLICYNO"]);
                            if ((memberid.Length > 3) && (memberid.Length <= 30))
                            {
                                if (objHelperBAL.CheckBlackList(memberid))
                                {
                                    LblMsg.Text = "Invalid Member Id !!";
                                }
                                else
                                {
                                    if (Request.QueryString["sid"] != null)
                                    {
                                        a_ppnhome.Visible = false;
                                    }
                                    if (!userrole.Contains("Payer"))
                                    {
                                        a_ppnhome.Visible = false;
                                        BtnEnable.Visible = false;
                                    }
                                    a_ppnhome.HRef = "PayerInbox.aspx";
                                    if (userrole.Equals("Enrollment"))
                                    {
                                        a_ppnhome.Visible = true;
                                        a_ppnhome.HRef = "EnrollmentInbox.aspx";
                                    }
                                    a_demographic.HRef = "MemberDemographic.aspx?memberid=" + memberid;
                                    a_premium.HRef = "MemberPremium.aspx?memberid=" + memberid + "&policyno=" + policyno;
                                    if (Request.QueryString["view"] != null)
                                    {
                                        if (Convert.ToString(Request.QueryString["view"]).Equals("premium"))
                                        {
                                            a_demographic.Attributes.Add("class", "");
                                            a_premium.Attributes.Add("class", "selected");
                                        }
                                    }

                                    if (Request.QueryString["POLICYNO"] != null)
                                    {
                                        string entitycode = Convert.ToString(Session["entitycode"]);
                                        string cachekeyFlag = "PISEnable_" + entitycode;
                                        if (Cache[cachekeyFlag] == null)
                                        {
                                            new EnablePayerValidatorRoleBAL().isPayerPlatformEnable(entitycode);
                                        }
                                        bool isPISEnable = (bool)Cache[cachekeyFlag];
                                        if (isPISEnable)
                                        {
                                            if (policyno.Length > 2)
                                            {
                                                string cachekey = entitycode + policyno + "_PolMembUpdateTime";
                                                if (Cache[cachekey] == null)
                                                {
                                                    UpdatePolicyMemberTabData(); // Policy Balance Sum Assured Computation if Cache is Null (Cache Duration: 3 minutes absolute)
                                                }
                                            }
                                        }
                                        entitycode = null;
                                        policyno = null;
                                    }

                                    FillMemberDetails();
                                    string status = LblMembStatus.Text.Trim();
                                    if (status.Equals("Active"))
                                    {
                                        BtnEnable.Text = "Disable";
                                    }
                                    else
                                    {
                                        BtnEnable.Text = "Enable";
                                    }
                                }
                            }
                            else
                            {
                                LblMsg.Text = "Invalid Member Id !!";
                            }
                        }
                    }
                    entitytype = null;
                    userrole = null;
                }
                //a_ReImbursement.Visible = false;
            }
            //Tr_Reimburseent.Visible = false;
        }
        catch (HttpException ex)
        {
            LblMsg.Text = "There seems to be network problem !!";
        }
        catch (Exception ex)
        {
            LblMsg.Text = ex.ToString();
        }
    }

    protected void BtnAdd_Click(object sender, EventArgs e)
    {
        string memberid = LblMembId.Text.Trim();
        string zone = LblZone.Text.Trim();
        try
        {
            //Server.Transfer("PayerNewMember.aspx?memberid=" + memberid + "&zone=" + zone);
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "redirect", "window.open('PayerNewMember.aspx?memberid=" + memberid + "&zone=" + zone + "')", true);
        }
        catch (HttpException ex)
        {
            LblMsg.Text = "There seems to be Network Exception. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            LblMsg.Text = "There seems to be an Exception. Please inform the IT Team!!" + ex.Message;
        }
    }

    protected void BtnPreauth_Click(object sender, EventArgs e)
    {
        try
        {
            string memberid = LblMembId.Text.Trim();
            Server.Transfer("PreAuthPayer.aspx?memberid=" + memberid);
            // Response.Redirect("PreAuthPayer.aspx?memberid=" + memberid);
        }
        catch (HttpException ex)
        {
            LblMsg.Text = "There seems to be Network Exception. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            LblMsg.Text = "There seems to be an Exception. Please inform the IT Team!!" + ex.Message;
        }
    }

    protected void BtnIPClaim_Click(object sender, EventArgs e)
    {
        try
        {
            string memberid = LblMembId.Text.Trim();
            //Server.Transfer("ReImburseClaims.aspx?memberid=" + memberid + "&ctype=IP");
            Response.Redirect("ReImburseClaims.aspx?memberid=" + memberid + "&ctype=IP", false);
        }
        catch (HttpException ex)
        {
            LblMsg.Text = "There seems to be Network Exception. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            LblMsg.Text = "There seems to be an Exception. Please inform the IT Team!!" + ex.Message;
        }
    }

    protected void BtnOPClaim_Click(object sender, EventArgs e)
    {
        try
        {
            string memberid = LblMembId.Text.Trim();
            Server.Transfer("ReImburseClaims.aspx?memberid=" + memberid + "&ctype=OP");
        }
        catch (HttpException ex)
        {
            LblMsg.Text = "There seems to be Network Exception. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            LblMsg.Text = "There seems to be an Exception. Please inform the IT Team!!" + ex.Message;
        }
    }

    protected void BtnSpecial_Click(object sender, EventArgs e)
    {
        try
        {
            string memberid = LblMembId.Text.Trim();
            Server.Transfer("ReImburseClaims.aspx?memberid=" + memberid + "&ctype=SP");
        }
        catch (HttpException ex)
        {
            LblMsg.Text = "There seems to be Network Exception. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            LblMsg.Text = "There seems to be an Exception. Please inform the IT Team!!" + ex.Message;
        }
    }

    protected void BtnActiveYes_Click(object sender, EventArgs e)
    {
        try
        {
            string entitycode = Convert.ToString(Session["entitycode"]);
            string entryisby = Convert.ToString(Session["userid"]);
            string memberid = Request.QueryString["MEMBERID"].ToString();

            string status = LblMembStatus.Text.Trim();
            string remarks = TxtCancelremarks.Text.Trim();
            if (remarks.Length > 500)
            {
                remarks = remarks.Substring(0, 500);
            }

            string newstatus = "";
            string btntext = "";
            string loginstatus = "";
            if (status.Equals("Active"))
            {
                newstatus = "Inactive";
                btntext = "Enable";
                loginstatus = "D";
            }
            else
            {
                newstatus = "Active";
                btntext = "Disable";
                loginstatus = "E";
            }

            objMemberBAL.InsertMemberStatusAuditTrail(memberid, loginstatus, remarks, entryisby);
            objMemberBAL.UpdateMemberDemogStatus(memberid, newstatus);

            LblMembStatus.Text = newstatus;
            BtnEnable.Text = btntext;

            TxtCancelremarks.Text = "";
            ModalPopupExtender1.Hide();
        }
        catch (HttpException ex)
        {
            LblMsg.Text = "There seems to be Network Exception. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            LblMsg.Text = "There seems to be an Exception. Please inform the IT Team!!" + ex.Message;
        }

    }

    #endregion
}