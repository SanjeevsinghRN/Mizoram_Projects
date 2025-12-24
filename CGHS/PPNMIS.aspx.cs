using System;
using System.Data;
using System.Collections;
using System.Web;
using System.Web.UI;

public partial class CGHS_PPNMIS : System.Web.UI.Page
{

    #region EVENT METHODS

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
                string userrole = Session["userrole"].ToString().Trim();

                if (userrole.Contains("Finance") || userrole.Contains("Admin") || userrole.Contains("Power"))
                {
                    a_fm_mis.Visible = true;
                    a_UserAttendance.Visible = true;
					//a_dc_fm_mis.Visible = true;
                }
                else
                {
                    a_UserAttendance.Visible = false;
                }

                string entitytype = Session["entitytype"].ToString();

                //Notifiable Disease - Trigger 52
                if (!Request.Url.AbsoluteUri.ToString().Contains("NotifiableDisease.aspx") && entitytype.Equals("H"))
                {
                    string hospCode = Session["entitycode"].ToString();
                    if (userrole.ToLower().Equals("preauthorizer"))
                    {
                        PreAuthBAL objpreAuth = new PreAuthBAL();
                        string triggerMsg = objpreAuth.Trigger_Validation("masterpageload", string.Empty, userrole, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, hospCode);

                        if (!String.IsNullOrEmpty(triggerMsg))
                        {
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('" + triggerMsg + "');window.location ='../PPN/Hospital/UI/NotifiableDisease.aspx';", true);
                        }
                    }
                }

                switch (entitytype)
                {
                    case "H":
                        a_ppnhome.HRef = "../PPN/Hospital/UI/HospitalPreauthInbox.aspx";
                        if (userrole.Equals("PreAuthorizer"))
                        {
                            a_fm_mis.Visible = true;
                            InOutDetails.Visible = false;
                        }
                        break;
                    case "T":
                        a_ppnhome.HRef = "../PPN/TPA/UI/TPAInbox.aspx";
                        a_histMIS.Visible = false;
                        a_Statistics.Visible = false;
                        //a_penalty.Visible = false; 
                        if (userrole.Contains("Manager") || userrole.Contains("Admin") || userrole.Contains("Power") || userrole.Contains("Viewer"))
                        {
                            a1_SpecialMIS.Visible = false;
                        }
                        if (userrole.Equals("Viewer"))
                        {
			    			a_mm_Mis.Visible = true;
                            HealthCampMIS.Visible = true;
                            NCDCampMIS.Visible = true;
                            a_fm_mis.Visible = true;
							a_dc_fm_mis.Visible = true;
                            a_ClaimRatio.Visible = true;
                        }
			if (userrole.Equals("TNMSC Viewer"))
                        {
                            a_fm_mis.Visible = true;
			    a_dc_fm_mis.Visible = true;
                        }

                        if (userrole.ToLower().Equals("cmo"))
                        {
                            a_mm_Mis.Visible = true;
                            a_histMIS.Visible = true;
                        }
			            //nithya
 			            //a_mm_Mis.Visible = false;
                        HealthCampMIS.Visible = false;
                        NCDCampMIS.Visible = false;
                        a_ClaimRatio.Visible = false;

                        break;
                    case "HS":
                        if (userrole.Contains("Manager") || userrole.Contains("Admin") || userrole.Contains("Power"))
                        {
                            a_ppnhome.HRef = "../PPN/TPA/UI/HSInbox.aspx";

                            a_fm_mis.Visible = false;
							a_dc_fm_mis.Visible = false;
                            a_Statistics.Visible = true;
                            //a_queue.Visible = true;
                        }
                      
                        else
                        {
                            Response.Redirect("~/hConnect/LoginPPN.aspx");
                        }
                        break;
                    case "I":
                        a_ppnhome.HRef = "../Payer/PayerInbox.aspx";

                        break;
                    case "D":
                        break;
                    case "C":
                        break;
                    case "P":
                        break;
                    case "B":
                        break;
                }

            }
        }

    }

    #endregion
}
