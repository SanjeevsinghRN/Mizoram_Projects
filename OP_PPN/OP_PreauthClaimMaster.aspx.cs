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

public partial class OP_PPN_OP_PreauthClaimInbox : System.Web.UI.Page
{
    #region PRIVATE VARIABLES
    MasterTypeBAL objMasterTypeBAL = new MasterTypeBAL();
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    UserBAL objUserBAL = new UserBAL();
    #endregion

    #region EVENT METHODS
    protected void Page_Load(object sender, EventArgs e)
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
            string entitytype = Convert.ToString(Session["entitytype"]);
            LblUserName.Text = Session["userid"].ToString();
            string userrole=Convert.ToString(Session["userrole"]);
            string mastertypecode = "DCPRE";
            string masterentitycode = "HSPRINT";
            string IsDcPreauthEnable = objMasterTypeBAL.GetMasterTypeDataSet(mastertypecode, masterentitycode);
            a_editPreauth.Visible = false;
            if (entitytype == "D" || entitytype == "H")
            { 
                if(entitytype == "H")
                {
                    Session["hospLoc"] = "";
                    Session["hospOwnertype"] = "";
                    Session["hospService"] = "";
                    Session["hospDepartment"] = "";
                    Session["hospGroupid"] = "";

                    ExpenditureBAL objExpenBAL = new ExpenditureBAL();
                    DataTable dtHosp = objExpenBAL.getHospital(Convert.ToString(Session["entitycode"]));
                    if (dtHosp.Rows.Count > 0)
                    {
                        Session["hospOwnertype"] = dtHosp.Rows[0]["OWNERTYPE"].ToString();
                        Session["hospLoc"] = dtHosp.Rows[0]["LOC"].ToString();
                        Session["hospService"] = dtHosp.Rows[0]["SERVICETYPE"].ToString();
                        Session["hospDepartment"] = dtHosp.Rows[0]["DEPARTMENT"].ToString();
                        Session["hospGroupid"] = dtHosp.Rows[0]["GROUPID"].ToString();
                    }

                    if (Session["hospOwnertype"].ToString().ToLower() == "government")
                    {
                        a_expenditure.Visible = true;
                    }
                }

                TimeSpan time = DateTime.Now.TimeOfDay;
                TimeSpan start = new TimeSpan(10, 00, 00);
                TimeSpan end = new TimeSpan(17, 00, 00);

                if (userrole.Equals("OP PayerCoordinator"))
                {
                    if (IsDcPreauthEnable.Equals("NO"))
                    {
                        if (time > new TimeSpan(10, 00, 00) && time < new TimeSpan(17, 00, 00))
                        {
                            a_NewPreAuthDraftBulk.Visible = true;
                        }
                        else
                        {
                            a_NewPreAuthDraftBulk.Visible = true;
                        }

                        a_DraftInbox.Visible = true;
                        a_NewPreAuthDraft.Visible = true;
                        a_claims.Visible = true;
                        a_claims_rtpcr.Visible = false;
                        a_claims_inward.Visible = false;
                    }
                    else
                    {
                        if (time > new TimeSpan(10, 00, 00) && time < new TimeSpan(17, 00, 00))
                        {
                            a_NewPreAuthDraftBulk.Visible = true;
                        }
                        else
                        {
                            a_NewPreAuthDraftBulk.Visible = true;
                        }
                        a_NewPreAuthDraft.Visible = true;
                        a_DraftInbox.Visible = true;
                        a_PayerPackages.Visible = true;
                        a_preauth.Visible = true;
                        a_preauth_rtpcr.Visible = false;
                        a_preauth_inward.Visible = false;
                    }
                    a_smartdraft.Visible = true;
                    a_AadhaarValidation.Visible = true;
                }
                else if (userrole.ToLower().Contains("preauth"))
                {
                    if (IsDcPreauthEnable.Equals("NO"))
                    {
                        a_DraftInbox.Visible = true;
                        a_claims.Visible = true;
                        a_claims_rtpcr.Visible = false;
                        a_claims_inward.Visible = false;
                        a_search.Visible = true;
                        a_iSprintMis.Visible = true;
                        a_PayerPackages.Visible = true;
                    }
                    else
                    {
                        a_PayerPackages.Visible = true;
                        a_claims.Visible = true;
                        a_claims_rtpcr.Visible = false;
                        a_claims_inward.Visible = false;
                        a_search.Visible = true;
                        a_iSprintMis.Visible = true;
                        a_DraftInbox.Visible = true;
                        a1_NewPreAuth.Visible = false;
                        a_preauth.Visible = true;
                        a_preauth_rtpcr.Visible = false;
                        a_preauth_inward.Visible = false;
                    }
                    a_dc_fm_mis.Visible = true;
                }
            }
            //else if (entitytype == "H")
            //{
            //    a_PayerPackages.Visible = true;
            //    a_DraftInbox.Visible = true;
            //    a_preauth.Visible = true;
            //    a_claims.Visible = true;
            //    a_search.Visible = true;
            //    a_iSprintMis.Visible = true;
            //}
            else if (entitytype == "T")
            {
                a_HistoryMis.Visible = true;
                if (IsDcPreauthEnable.Equals("NO"))
                {
                    a_TransactionTrail.Visible = true;
                    a_claims.Visible = true;
                    a_claims_rtpcr.Visible = true;
                    a_claims_inward.Visible = true;
                    a_iSprintMis.Visible = true;
                    a_search.Visible = true;
                }
                else
                {
                    a_TransactionTrail.Visible = true;
                    a_preauth.Visible = true;
                    a_preauth_rtpcr.Visible = true;
                    a_preauth_inward.Visible = true;
                    a_claims.Visible = true;
                    a_claims_rtpcr.Visible = true;
                    a_claims_inward.Visible = true;
                    a_iSprintMis.Visible = true;
                    a_search.Visible = true;
                }
                
                if (userrole.Contains("Payer FinanceManager") || userrole.Contains("FinanceManager") || userrole.Contains("Payer Master Manager"))
                {
                    a_PackageRateMgr.Visible = true;
                    a_NewPacakge.Visible = true;
                    a_BulkPackageImport.Visible = true;
                    a_PackageExcelTemplate.Visible = true;
                    //a_opEpayment.Visible = true;
                }
                else if (userrole.Equals("OP PayerCoordinatorViewer"))
                {
                    a_DraftInbox.Visible = true;
                    a_claims.Visible = false;
                    a_claims_rtpcr.Visible = false;
                    a_claims_inward.Visible = false;
                    a_iSprintMis.Visible = false;
                    a_search.Visible = false;
                    a_TransactionTrail.Visible = false;
                }
                else if (userrole.Equals("Hospital Power User Viewer"))
                {
                    a_PackageRateMgr.Visible = true;
                    a_NewPacakge.Visible = false;
                    a_BulkPackageImport.Visible = false;

                    a_TransactionTrail.Visible = false;
                    a_claims.Visible = false;
                    a_claims_rtpcr.Visible = false;
                    a_claims_inward.Visible = false;
                    a_iSprintMis.Visible = false;
                    a_search.Visible = false;
                }
                else if (userrole.ToLower().Contains("power user"))
                {
                    a_PackageRateMgr.Visible = true;
                    a_NewPacakge.Visible = true;
                    a_BulkPackageImport.Visible = true;

                    a_TransactionTrail.Visible = false;
                    a_claims.Visible = false;
                    a_claims_rtpcr.Visible = false;
                    a_iSprintMis.Visible = false;
                    a_search.Visible = false;
                }
                else if (userrole.Contains("Head"))
                {
                    a_editPreauth.Visible = true;
                    a_dcResetClaimsFile.Visible = true;
                    a_resettlementClaims.Visible = true;
                }
                else if (userrole.Contains("Validator"))
                {
                    a_editPreauth.Visible = true;
                }

                if (userrole.ToLower().Contains("rtpcr"))
                {
                    a_TransactionTrail.Visible = false;
                    a_preauth.Visible = false;
                    a_preauth_rtpcr.Visible = true;
                    a_preauth_inward.Visible = true;
                    a_claims.Visible = false;
                    a_claims_rtpcr.Visible = true;
                    a_claims_inward.Visible = true;
                    a_iSprintMis.Visible = false;
                    a_search.Visible = false;
                    a_editPreauth.Visible = false;
                    a_HistoryMis.Visible = false;
                }                

                if(userrole.ToLower().Equals("tnmsc viewer"))
                {
                    a_HistoryMis.Visible = false;
                    a_search.Visible = false;
		    a_preauth_rtpcr.Visible = false;
                    a_preauth_inward.Visible = false;
                    a_claims_rtpcr.Visible = false;
                    a_claims_inward.Visible = false;
                }
            }
            a_TransactionTrail.Visible = false;
        }
    }
    #endregion

    #region PRIVATE METHODS
    
    #endregion
}
