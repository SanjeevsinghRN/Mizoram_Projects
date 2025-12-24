using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;

public partial class Payer_PayerInbox : System.Web.UI.Page
{
    ClaimsBAL objClaimsBAL = new ClaimsBAL();

    protected void Page_Load(object sender, EventArgs e)
    {

        if (Session["userid"] == null)
        {
            Response.Redirect("~/hConnect/LoginPPN.aspx");
        }
        else
        {
            if (!IsPostBack)
            {
                LblUserName.Text = Session["userid"].ToString();
                string userrole = Session["userrole"].ToString().Trim();
                string entitytype = Session["entitytype"].ToString();
                string entitycode = Convert.ToString(Session["entitycode"]);
                if (userrole.Contains("Finance"))
                {
                    string cachekey = "AgentRoleEnable_" + entitycode;
                    if (Cache[cachekey] == null)
                    {
                        AgentRoleEnable.AgentroleEnable_Entity(entitycode);
                    }
                    a_fm.Visible = true;
                    if (Convert.ToBoolean(Cache[cachekey]))
                    {
                        a_agentpay.Visible = true;
                        a_agentpayrules.Visible = true;
                        a_agentcard.Visible = true;
                    }
                    a_emergencyDraftinbx.Visible = false;
                    a_emergencyMis.Visible = false;
					a_PreauthData.Visible = true;
					a_SMSMIS.Visible = true;
                    a_MailMIS.Visible = false;
                }
                if (userrole.Contains("Manager") || userrole.Contains("Admin") || userrole.Contains("Power"))
                {                   
                    a_policyno.Visible = true;
                    a_master.Visible = true;
                    a_policy.Visible = true;
                    a_Account.Visible = true;

                    a_branch.Visible = true;
                    a_agent.Visible = true;
                    a_pkgrule.Visible = true;
                    a_bulk.Visible = true;
                    a_bulkCancel.Visible = true;
                    //a_polSec.Visible = true;
                    //a_rulesecaff.Visible = true;
                    //a_score.Visible = true;
                    //a_villagecard.Visible = true;
                    //a_tpaAff.Visible = true;
                    //a_groupmaster.Visible = true;
                    a_claimmis.Visible = true;
                    a_pkgruledata.Visible = true;
                    a_emergencyDraftinbx.Visible = false;
                    a_emergencyMis.Visible = false;
                    //a_special.Visible = true;
                    //a_pkgicd.Visible = true;
                    //a_aging.Visible = true;
                    
                    //a_zone.Visible = true;
                    //a_roomtype.Visible = true;
                    //a_corp.Visible = true;
                    if (userrole.Equals("Payer Master Manager"))
                    {
                        a_fm.Visible = false;
                    }
                }
                else if (userrole.Equals("Payer Viewer"))
                {
                    a_emergencyDraftinbx.Visible = true;
                    a_emergencyMis.Visible = true;
                    a_newpreauth.Visible = true;

                    a_emergencyDraftinbx_dc.Visible = true;
                    a_emergencyMis_dc.Visible = true;
                    a_newpreauth_dc.Visible = true;

                    a_payermem.Visible = false;
                    a_policyno.Visible = false;
                    a_policy.Visible = false;
                    a_Account.Visible = false;
                    a_branch.Visible = false;
                    a_agent.Visible = false;
                    a_agentcard.Visible = false;
                    a_agentpay.Visible = false;
                    a_agentpayrules.Visible = false;
                    a_preauthsearch.Visible = false;
                    a_newclaim.Visible = false;
                    a_newReImb.Visible = false;
                    a_OP.Visible = false;
                    a_SP.Visible = false;
                    a_Reimb.Visible = false;
                    a_fm.Visible = false;
                    //a_OPepayment.Visible = false;
                    a_policyUpload.Visible = false;
                    a_membupload.Visible = false;
                    a_claimupload.Visible = false;
                    a_bulkCancel.Visible = false;
                    a_pkgrule.Visible = false;
                    a_pkgruledata.Visible = false;
                    a_bulk.Visible = false;
                    a_polSec.Visible = false;
                    a_rulesecaff.Visible = false;
                    a_score.Visible = false;
                    a_villagecard.Visible = false;
                    a_groupmaster.Visible = false;
                    a_special.Visible = false;
                    a_zone.Visible = false;
                    a_roomtype.Visible = false;
                    a_tpaAff.Visible = false;
                    a_corp.Visible = false;
                    a_ecard.Visible = false;
                    a_aging.Visible = false;
                    a_pkgicd.Visible = false;
                    a_mis.Visible = false;
                    a_claimmis.Visible = false;
                    a_master.Visible = false;
                    a_smartdraft.Visible = true;
                    a_preauth.Visible = false;
                    a_claim.Visible = false;
					a_PreauthData.Visible = false;
					a_SMSMIS.Visible = false;
                    a_MailMIS.Visible = false;
                }
                else if (userrole.Contains("Viewer") || userrole.Contains("Data"))
                {
                    a_newReImb.Visible = true;
                    a_OP.Visible = true;
                    a_emergencyDraftinbx.Visible = false;
                    a_emergencyMis.Visible = false;
                   // string entitycode = Session["entitycode"].ToString();
                    string cachekey = entitycode + "_EnablePayerSpecialClaimType";
                    if (Cache[cachekey] == null)
                    {
                        objClaimsBAL.GetPayerSpecialClaimType(entitycode);
                    }
                    if (Convert.ToString(Cache[cachekey]) == "Y")
                    {
                        a_SP.Visible = true;
                    }
                }
               

                if (entitytype.Equals("I"))
                {
                    a_preauth.HRef = "InsPreAuthInbox.aspx";
                    a_claim.HRef = "InsClaimInbox.aspx";
                    a_membupload.Visible = false;
                    a_Account.Visible = false;
                    a_fm.Visible = false;
                    a_Reimb.HRef = "../hConnect/ClaimsMIS.aspx";
                    a_claimmis.Visible = false;
                    a_claimupload.Visible = false;
                    a_policyUpload.Visible = false;
                    //a_bulkCancel.Visible = false;
                    a_preauthsearch.Visible = false;
                    a_newclaim.Visible = false;
                    a_emergencyDraftinbx.Visible = false;
                    a_emergencyMis.Visible = false;
                }

                //Start: While SQL Server Migration
                a_Account.Visible = false;
                a_agentpay.Visible = false;
                a_agentpayrules.Visible = false;
                a_agentcard.Visible = false;
                //a_Reimb.Visible = false;
                a_policyUpload.Visible = false;
                a_bulkCancel.Visible = false;
                a_claimupload.Visible = false;
                a_ecard.Visible = false;
                a_pkgruledata.Visible = false;
                //a_membupload.Visible = false;
                a_bulk.Visible = false;
                //a_newReImb.Visible = false;
                //End: While SQL Server Migration
            }

        }
    }

}
