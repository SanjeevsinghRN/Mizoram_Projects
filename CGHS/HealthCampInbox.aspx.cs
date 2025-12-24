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

public partial class CGHS_HealthCampInbox : System.Web.UI.Page
{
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
                LblUserName.Text = Convert.ToString(Session["username"]);
                string userrole = Convert.ToString(Session["userrole"]);
                string entitytype = Session["entitytype"].ToString();
                //Notifiable Disease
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

                if ((userrole.Contains("Manager")) || (userrole.Contains("CampCoordinator")) || (userrole.Contains("Finance")) || (userrole.Contains("CampViewer")))
                {
                    if (entitytype.Equals("T"))
                    {
                        a_new_healthcamp.Visible = true;
                        a_ncdCamps.Visible = true;
                        a_new_ncdCamp.Visible = true; //added by Nithya on 29/12/2014 - ncd camp
                        a_hc_masters.Visible = true;
                        a_bills.Visible = false;
                        a_payment.Visible = false;
                        a_mis.Visible = true;
                        a_healthcamps.Visible = true;
                        a_HCSchedule.Visible = false;
                        a_HCBills.Visible = false;
                        if (userrole.Contains("CampViewer"))
                        {
                            a_new_healthcamp.Visible = false;
                            a_new_ncdCamp.Visible = false; //added by Nithya on 29/12/2014 - ncd camp
                            a_hc_masters.Visible = false;
                            a_mis.Visible = false;
                        }
                    }                
                    else if (entitytype.Equals("H"))
                    {
                        a_new_healthcamp.Visible = false;
                        a_ncdCamps.Visible = false;
                        a_new_ncdCamp.Visible = false; //added by Nithya on 29/12/2014 - ncd camp
                        a_hc_masters.Visible = false;
                        a_bills.Visible = false;
                        a_HCBills.Visible = false;
                        a_payment.Visible = false;
                        a_mis.Visible = false;
                        a_healthcamps.Visible = false;
                    }                  
                }
                else if (userrole.Contains("PreAuthorizer"))
                {
                    a_new_healthcamp.Visible = false;
                    a_healthcamps.Visible = false;
                    a_ncdCamps.Visible = false;
                    a_new_ncdCamp.Visible = false; //added by Nithya on 29/12/2014 - ncd camp
                    a_hc_masters.Visible = false;
                    a_bills.Visible = false;
                    a_HCBills.Visible = false;
                    a_payment.Visible = false;
                    a_mis.Visible = false;
                    a_healthcamps.Visible = false;
                    a_profile.Visible = false;
                    a_HCSchedule.Visible = true;
                }
               
                else
                {
                    Response.Redirect("~/hConnect/LoginPPN.aspx");
                }

            }
        }
    }
}
