/*'**************************************************************************************************
'   File Name			: MemberOnlineAccess.aspx.cs
'   Author Name		    :   
'   Date of creation	: 
'   Summary				: Member Online Access 
'   Revision History
'   Date                Changed By              Summary
'--------------------------------------------------------------------------
'   [date changed]      [name]           		[summary of change made. You can place the 
'															Issue number if change is made against any
'															Issue else place a summary of change made.]
 * 21/05/2011           Shilpa.V                Payment record maintained on basis of transactions of premium paid.
 * 07/09/2011           Shilpa.V                Policy Sum assured and remaining amt data display in label corrected.
 *                                              Print Card and SMS card option in policy members grid view.
 *                                              Premium data display query corrected.
 * 19/12/2011           SHYJITH.KV              Migrated to sqlserver.
' **************************************************************************************************/

using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using System.Data.OleDb;
using System.IO;
using System.Globalization;

public partial class Payer_MemberOnlineAccess : System.Web.UI.Page
{

    #region PRIVATE FIELDS
   // OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);

    MemberBAL objMemberBAL = null;
    PreAuthBAL objPreAuthBAL = null;
    ClaimsBAL objClaimsBAL = null;
    ReImbursementClaimsBAL objReImbursementClaimsBAL = null;
    PolicyBAL objPolicyBAL = new PolicyBAL();

    IdCardTemplateBAL objIdCardTemplateBAL = null;
    NewEntityBAL objNewEntityBAL = null;
    SMSEmailFooterMsgBAL objSMSEmailFooterMsgBAL = null;

    CultureInfo culture = new CultureInfo("ru-RU");
    #endregion

    #region PRIVATE METHODS
    private void FillPolicyData()
    {
        DataTable dt = null;
        //OleDbCommand cmd = null;
        //OleDbDataAdapter da = null;
        objMemberBAL = new MemberBAL();
        objPreAuthBAL = new PreAuthBAL();
        objClaimsBAL = new ClaimsBAL();
        objReImbursementClaimsBAL = new ReImbursementClaimsBAL();

        string policyno = Convert.ToString(ViewState["policyno"]);
        string tpacode = Convert.ToString(ViewState["tpacode"]);
        string memberid = TxtApptId.Text.Trim();
        try
        {
            dt = new DataTable();
            dt = objMemberBAL.FillPolicyMemberInfo(policyno);

            GVPolicyMember.DataSource = dt;
            GVPolicyMember.DataBind();

            double result = 0;
            double claimedamt = 0;
            string polsumassured = "";

            foreach (DataRow drow in dt.Rows)
            {
                double.TryParse(Convert.ToString(drow["CLAIMAMT"]), out result);
                claimedamt += result;
                polsumassured = Convert.ToString(drow["POLSUM_ASSURED"]);
            }

            Lblmsg.Text = "Policy Members Information for Policy No: " + policyno + "<br>" +
              "Policy Sum Assured: " + polsumassured + "; Total Claimed Amount: " + Convert.ToString(claimedamt);

            dt = new DataTable();
            dt = objPreAuthBAL.GetMemberPreauthOnlineAccess(policyno);
            GVPreAuth.DataSource = dt;
            GVPreAuth.DataBind();
            int totalpreauthOpen = 0;

            foreach (DataRow drow in dt.Rows)
            {
                if (Convert.ToString(drow["AUTHORIZEDTIME"]).Length < 5)
                {
                    totalpreauthOpen++;
                }
            }

            Label1.Text = "Preauth Information for Policy No: " + policyno + "<br>" +
                "Total Preauth: " + dt.Rows.Count.ToString() + "; Total Preauth Open: " + totalpreauthOpen.ToString();

            if (dt.Rows.Count < 1)
            {
                Label1.Text = "There Is No Item to Show !!";
            }

            dt = new DataTable();

            dt = objClaimsBAL.FillMemberClaimOnlineAccess(policyno);
            GVClaim.DataSource = dt;
            GVClaim.DataBind();
            totalpreauthOpen = 0;

            foreach (DataRow drow in dt.Rows)
            {
                if (Convert.ToString(drow["CLAIMPROTIME"]).Length < 5)
                {
                    totalpreauthOpen++;
                }
            }

            Label2.Text = "Claim Information for Policy No: " + policyno + "<br>" +
                "Total Claims: " + dt.Rows.Count.ToString() + "; Total Claims Open: " + totalpreauthOpen.ToString();

            if (dt.Rows.Count < 1)
            {
                Label2.Text = "There Is No Item to Show !!";
            }


            dt = new DataTable();
            dt = objReImbursementClaimsBAL.FillReImbursementOnlineAccesss(policyno);
            GVReimburse.DataSource = dt;
            GVReimburse.DataBind();

            if (dt.Rows.Count < 1)
            {
                Label3.Text = "There Is No Item to Show !!";
            }


            dt = new DataTable();
            dt = objPolicyBAL.FillPremiumOnlineAccesss(memberid);

            if (dt.Rows.Count > 0)
            {
                GVPremium.DataSource = dt;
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
            if (dt != null) dt.Dispose();
            //if (cmd != null) cmd.Dispose();
            //if (da != null) da.Dispose();
        }
    }

    private bool FinalValidation()
    {
        string tpacode = DdlTpa.SelectedValue.ToString();
        string memberid = TxtApptId.Text.Trim();
        string membername = Txtcustomer.Text.Trim();
        string policyno = TxtPolicyNo.Text.Trim().ToUpper();
        string dob = txtdob.Value.Trim();
        DateTime dt;
        if (memberid.Length < 5)
        {
            Lblmsg2.Text = "Please Enter a Valid Member ID !!";
            return false;
        }
        else if (tpacode.Length < 3)
        {
            Lblmsg2.Text = "Please Enter TPA/Payer Name !!";
            return false;
        }
        else if (policyno.Length < 3)
        {
            Lblmsg2.Text = "Please Enter Policy No. !!";
            return false;
        }
        else if (!DateTime.TryParse(dob, culture, DateTimeStyles.None, out dt))
        {
            Lblmsg2.Text = "Please Enter Valid Sale Date[ Format: DD/MM/YYYY ] !!";
            return false;
        }
        return true;
    }

    private void FillAllTPA()
    {
        objNewEntityBAL = new NewEntityBAL();
        DataTable dtTPA = null;

        try
        {
            if (Application["AllTPA"] == null)
            {
                Application["AllTPA"] = objNewEntityBAL.GetALLTPA();
            }

            dtTPA = (DataTable)Application["AllTPA"];
            DdlTpa.Items.Clear();

            if (dtTPA.Rows.Count > 0)
            {
                DdlTpa.DataSource = dtTPA;
                DdlTpa.DataTextField = Convert.ToString(dtTPA.Columns[1]);
                DdlTpa.DataValueField = Convert.ToString(dtTPA.Columns[0]);
                DdlTpa.DataBind();
            }

            DdlTpa.Items.Insert(0, "Select TPA");
            DdlTpa.Items[0].Value = "0";
        }
        finally
        {
            if (dtTPA != null) dtTPA.Dispose();
        }
    }

    public void CreateSMS(String memId)
    {
        memId = memId.Trim();
        objMemberBAL = new MemberBAL();
        objSMSEmailFooterMsgBAL = new SMSEmailFooterMsgBAL();

        DataTable carddt = new DataTable();
        carddt = objMemberBAL.SelectMemberInfoSMS(memId);
        string membName = "";
        string payer = "";
        string dob = "";
        string father = "";
        string mob = "";
        string smssender = "";
        if (carddt.Rows.Count > 0)
        {
            DataRow membrow = carddt.Rows[0];
            membName = Convert.ToString(membrow["MEMBERNAME"]);
            payer = Convert.ToString(membrow["ENTITYNAME"]);
            dob = Convert.ToString(membrow["DOB"]);
            //father = Convert.ToString(membrow["FATHER"]);
            mob = Convert.ToString(membrow["MEMB_MOB"]);

            if (mob.Length > 8)
            {
                string smsmessage = "";

                smsmessage = "\nPayer Name: " + payer +
                     "\nMember Name: " + membName +
                     "\nMember ID: " + memId +
                     "\nDate Of Birth: " + dob +
                    //"\nFathers Name: " + father +
                     "\nPOWERED BY www.remedinet.com";

                //Helper.SMSGenerator(mob, smsmessage);
                objSMSEmailFooterMsgBAL.SMSGen(mob, smsmessage, smssender);

                Lblmsg.Text = "Member SMS Card has been Sent to " + mob + " !!";
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Member SMS Card has been Sent to " + mob + " !!');", true);
            }
        }
    }

    private Boolean selectMasterTemplate(string strMemberId)
    {
        Boolean memberAvailability = false;
        try
        {
            objIdCardTemplateBAL = new IdCardTemplateBAL();
            string tpacode = Convert.ToString(ViewState["tpacode"]);
            memberAvailability = objIdCardTemplateBAL.selectMasterTemplate(strMemberId, tpacode);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return memberAvailability;
    }

    private void ENableGridLinks()
    {
        foreach (GridViewRow Gr in GVPolicyMember.Rows)
        {
            if (Gr.Cells[6].Text == "Inactive")
            {
                Gr.Cells[7].Text = "";
            }
            if (Gr.Cells[2].Text.Length >= 10)
            {
                GVPolicyMember.Columns[8].Visible = true;
            }
            else
            {
                Gr.Cells[8].Text = "";
            }
        }
    }

    #endregion

    #region EVENT METHODS
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!IsPostBack)
            {
                FillAllTPA();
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
    }

    protected void BtnShow_Click(object sender, EventArgs e)
    {
        DataTable Gdt = null;
        try
        {
            objMemberBAL = new MemberBAL();
            Lblmsg2.Text = "";
            string tpacode = DdlTpa.SelectedValue.ToString();
            string memberid = TxtApptId.Text.Trim();
            string membername = Txtcustomer.Text.Trim();
            string policyno = TxtPolicyNo.Text.Trim();
            string dob = txtdob.Value.Trim();

            if (FinalValidation())
            {
                Gdt = new DataTable();
                Gdt = objMemberBAL.FillMemberOnlineAccess(memberid, policyno, dob, tpacode);
                ViewState["policyno"] = policyno;
                ViewState["memeberid"] = memberid;
                ViewState["tpacode"] = tpacode;

                if (Gdt.Rows.Count > 0)
                {
                    bool ispolicydata = true;
                    if (Session["entitytype"] != null)
                    {
                        string entityType = Convert.ToString(Session["entitytype"]);
                        if (entityType != "HS")
                        {
                        }
                    }

                    if (ispolicydata)
                    {
                        FillPolicyData();
                    }

                    Tab_MemberData.Visible = true;
                    DataRow gvrow = Gdt.Rows[0];
                    LblMembName.Text = gvrow["MEMBERNAME"].ToString();
                    LblMembMob.Text = gvrow["MEMB_MOB"].ToString();
                    LblZone.Text = gvrow["BRANCHZONE"].ToString();
                    LblBranch.Text = gvrow["BRANCHNAME"].ToString();
                    LblMembId.Text = gvrow["MEMBERID"].ToString();
                    LblMembName.Text = gvrow["MEMBERNAME"].ToString();
                    LblDob.Text = gvrow["DOB"].ToString();
                    LblGender.Text = gvrow["GENDER"].ToString();
                    LblIdcard.Text = gvrow["IDCARD_TYPE"].ToString();
                    LblPolNo.Text = gvrow["POLICYNO"].ToString();
                    LblPolPremium.Text = gvrow["POLICYPREMIUM"].ToString();
                    LblPolType.Text = gvrow["POLICYNAME"].ToString();
                    //LblPolSumAssured.Text = gvrow["POLSUM_ASSURED"].ToString();
                    LblPolSumAssured.Text = Convert.ToString(gvrow["SUMASSURED"] + " (" + gvrow["REMAMT"] + ")");
                    LblmembType.Text = gvrow["MEMBTYPE"].ToString();
                    LblMembStatus.Text = gvrow["STATUS"].ToString();

                    string[] memeberidsrr = Convert.ToString(gvrow["MEMBERIDS"].ToString()).Split('|');
                    string membClaimedamt = "";
                    string membpreauthCnt = "";
                    string membOpenpreauthCnt = "";
                    string membClaimcnt = "";
                    string membOpenClaimcnt = "";
                    string membReImbCnt = "";
                    string membOpenReImbCnt = "";
                    string membAskedamt = "";

                    if (memeberidsrr.Length > 0)
                    {
                        for (int i = 0; i < memeberidsrr.Length; i++)
                        {
                            if (memberid == memeberidsrr[i])
                            {
                                string[] TemptArr = Convert.ToString(gvrow["CLAIMEDAMT"].ToString()).Split('|');
                                membClaimedamt = TemptArr[i];
                                TemptArr = Convert.ToString(gvrow["PREAUTH"].ToString()).Split('|');
                                membpreauthCnt = TemptArr[i];
                                TemptArr = Convert.ToString(gvrow["PREAUTHOPEN"].ToString()).Split('|');
                                membOpenpreauthCnt = TemptArr[i];
                                TemptArr = Convert.ToString(gvrow["CLAIM"].ToString()).Split('|');
                                membClaimcnt = TemptArr[i];
                                TemptArr = Convert.ToString(gvrow["CLAIMOPEN"].ToString()).Split('|');
                                membOpenClaimcnt = TemptArr[i];
                                TemptArr = Convert.ToString(gvrow["REIMBURSE"].ToString()).Split('|');
                                membReImbCnt = TemptArr[i];
                                TemptArr = Convert.ToString(gvrow["REIMBURSEOPEN"].ToString()).Split('|');
                                membOpenReImbCnt = TemptArr[i];
                                TemptArr = Convert.ToString(gvrow["ASKAMT"].ToString()).Split('|');
                                membAskedamt = TemptArr[i];
                                break;
                            }
                        }
                    }

                    LblClaimedAmt.Text = membClaimedamt + " (" + gvrow["TOTALCLAIMAMT"].ToString() + ")";
                    LblnoPreauth.Text = membpreauthCnt + " (" + membOpenpreauthCnt + ")/" + Convert.ToString(gvrow["TOTALPREAUTH"].ToString()) + " (" + Convert.ToString(gvrow["TOTALPREAUTHOPEN"].ToString()) + ")";
                    LblnoClaim.Text = membClaimcnt + " (" + membOpenClaimcnt + ")/" + Convert.ToString(gvrow["TOTALCLAIM"].ToString()) + " (" + Convert.ToString(gvrow["TOTALCLAIMOPEN"].ToString()) + ")";
                    LblnoReimbclaim.Text = membReImbCnt + " (" + membOpenReImbCnt + ")";
                    LblPreauthAskedamt.Text = membAskedamt + " (" + gvrow["TOTALASKAMT"].ToString() + ")";
                    string familytype = gvrow["FAMILYTYPE"].ToString();
                    string Cardtype = gvrow["CARDTYPE"].ToString();

                    if ((familytype.Length > 1) || (Cardtype.Length > 1))
                    {
                        TR_FamilyType.Visible = true;
                        LblCardType.Text = Cardtype;
                        LblfamilyType.Text = familytype;
                    }

                    string cardstatus = gvrow["CARDPRINTDATE"].ToString();
                    string ecardstatus = gvrow["ECARDDATE"].ToString();

                    if ((cardstatus.Length > 1) || (ecardstatus.Length > 1))
                    {
                        TR_cardprint.Visible = true;
                        lblprint.Text = cardstatus;
                        lblecard.Text = ecardstatus;
                    }
                }
                else
                {
                    Lblmsg2.Text = "The Information you have entered is not Authenticated !!";
                    Tab_MemberData.Visible = false;
                }
            }
            else
            {
                Lblmsg2.Text = "The Information you have entered is not Authenticated !!";
                Tab_MemberData.Visible = false;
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
            if (Gdt != null) Gdt.Dispose();
        }
    }

    protected void GVPremium_OnRowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {
            if (e.CommandName == "Receipt")
            {
                string memberid = Convert.ToString(ViewState["memeberid"]);
                string traID = e.CommandArgument.ToString();
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.open('PremiumReceipt.aspx?memberid=" + memberid + "&transactionid=" + traID + "','Form','menubar=1,scrollbars=1,resizable=1,height=800,width=900');onUpdated();", true);
            }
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

    protected void GVPolicyMember_OnRowCommand(object sender, GridViewCommandEventArgs e)
    {
        int index = 0;
        string trialtype = "";
        string UpdateQuery = "";
        try
        {
            objMemberBAL = new MemberBAL();
            string tpacode = Convert.ToString(ViewState["tpacode"]);
            string memberid = Convert.ToString(GVPolicyMember.DataKeys[index].Values[0]);

            string userid = Convert.ToString(Session["userid"]);
            if (e.CommandName.ToString().Equals("Print"))
            {
                index = Convert.ToInt32(e.CommandArgument);
                ModalPopupExtender1.Show();
            }
            else if (e.CommandName.ToString().Equals("SMS"))
            {
                index = Convert.ToInt32(e.CommandArgument);
                if (e.CommandName.ToString().Equals("SMS"))
                {
                    trialtype = "SMS";
                }

                objMemberBAL.UpdateMemberdemographicSMS(userid, memberid);
                if (e.CommandName.ToString().Equals("SMS"))
                {
                    CreateSMS(memberid);
                }
            }
            ENableGridLinks();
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

    protected void btnPrintCard_Click(object sender, EventArgs e)
    {
        objMemberBAL = new MemberBAL();
        string trialtype = "";
        string UpdateQuery = "";
        trialtype = "Print";
        string memberid = Convert.ToString(ViewState["memeberid"]);
        string userid = Convert.ToString(Session["userid"]);
        string tpacode = Convert.ToString(ViewState["tpacode"]);

        try
        {
            objMemberBAL.UpadteCardPrintDate(memberid, userid);
            objMemberBAL.InsertPayerECardTrail(memberid, userid, tpacode, trialtype);

            ENableGridLinks();
        }
        catch (Exception ex)
        {
        }
        string strParameters = string.Empty;
        strParameters = strParameters + "&PrinterType=" + rbtPrinter.SelectedValue;
        strParameters = strParameters + "&PrintMode=" + rbtMode.SelectedValue;
        strParameters = strParameters + "&TPACODE=" + tpacode;
        strParameters = memberid + strParameters;
        string payercard = "Payercard_" + tpacode + ".aspx";
        Boolean memberAvailability = false;
        memberAvailability = selectMasterTemplate(memberid);
        if (memberAvailability == true)
        {
            ModalPopupExtender1.Hide();
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "newWindow", "window.open(\"PayerCard_MasterDriven.aspx?memberid=" + strParameters + "\",'popup_window','width=900,height=1200,scrollbars=yes,resizable=yes,menubar=yes','popup_window.focus()');", true);
        }
        else if (File.Exists(Server.MapPath(payercard).ToString()))
        {
            ModalPopupExtender1.Hide();
            //ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "popup_window=window.open('" + payercard + "?memberid=" + memberid + " ','_blank','menubar=1,scrollbars=1,resizable=1');popup_window.focus();", true);
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "newWindow", "window.open('" + payercard + "?memberid=" + memberid + " ','popup_window','width=900,height=1200,scrollbars=yes,resizable=yes,menubar=yes','popup_window.focus()');", true);
        }
        else
        {
            ModalPopupExtender1.Hide();
            //ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "popup_window=window.open('PayerCard.aspx?memberid=" + memberid + " ','_blank','fullscreen=1,menubar=1,scrollbars=1,resizable=1');popup_window.focus();", true);
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "newWindow", "window.open('PayerCard.aspx?memberid=" + memberid + " ','popup_window','width=900,height=1200,scrollbars=yes,resizable=yes,menubar=yes','popup_window.focus()');", true);
        }
    }

    protected void GVPolicyMember_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            if (e.Row.Cells[6].Text == "Inactive")
            {
                e.Row.Cells[7].Text = "";
            }
            if (e.Row.Cells[2].Text.Length >= 10)
            {
                GVPolicyMember.Columns[8].Visible = true;
            }
            else
            {
                e.Row.Cells[8].Text = "";
            }
        }
    }


    #endregion
}
