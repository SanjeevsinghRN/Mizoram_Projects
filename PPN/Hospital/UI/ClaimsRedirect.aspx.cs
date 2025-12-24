using System;
using System.Collections;
using System.Configuration;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class PPN_Hospital_UI_Data_ClaimsRedirect : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    ClaimsBAL objClaimsBAL = null;
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    UserBAL objUserBAL = new UserBAL();
    #endregion

    #region EVENT METHODS
    
    protected void Page_Load(object sender, EventArgs e)
    {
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

            if (Request.QueryString["refno"] != null)
            {
                string DP_refno = QueryStringModule.DecryptParam("refno", Request.QueryString["refno"].ToString());
                string refno = QueryStringModule.EncryptParam("refno", DP_refno);

                if ((DP_refno.Length > 3) && (DP_refno.Length < 25))
                {
                    if ((DP_refno.Contains("'")) || (DP_refno.Contains("--")) || (DP_refno.Contains(";")))
                    {
                        Session["msg"] = "Invalid Ref No.";
                        Server.Transfer("HospitalClaimInbox.aspx", false);
                    }
                    else
                    {
                        string userid = Session["userid"].ToString();

                        objClaimsBAL = new ClaimsBAL();
                        string msg = "yes";
                        string[] ClaimStatus = new string[5];
                        ClaimStatus = objClaimsBAL.SelectClaimStatus(Session["getview"].ToString(), DP_refno);

                        if (ClaimStatus[0].Length > 2)
                        {
                            string claimstatus = ClaimStatus[0].ToString();
                            int totalappamount = Convert.ToInt32(ClaimStatus[1]);
                            string tpacode = ClaimStatus[4].ToString();
                            if (claimstatus == "UNSUBMITTED")
                            {
                                if ((tpacode.Contains("CGHS")) || (tpacode.Contains("ECHS")))
                                {

                                    if (DP_refno.Contains("T") == true)
                                    {
                                        Response.Redirect("~/CGHS/TAClaimSubmit.aspx?refno=" + refno);
                                    }

                                    else
                                    {

                                        Response.Redirect("~/CGHS/ClaimSubmit.aspx?refno=" + refno);
                                    }
                                }
                                //if (totalappamount <= 0)
                                //{
                                //    Response.Redirect(QueryStringModule.Encrypt("HospitalClaimInbox.aspx?msg=" + msg), false);
                                //}
                                //else if (totalappamount > 0 && (tpacode == "" || tpacode == "NEED MORE INFO")) //Added by Nithya on 12/03/2014 - preAuth & claim validation
                                if (tpacode == "" || tpacode == "NEED MORE INFO")
                                {
                                    Response.Redirect(QueryStringModule.Encrypt("HospitalClaimInbox.aspx?msg=" + msg), false);
                                }
                                else
                                {
                                    if (DP_refno.Contains("T") == true)
                                    {
                                        Response.Redirect("~/CGHS/TAClaimSubmit.aspx?refno=" + refno);
                                    }
                                    else
                                    {

                                        Response.Redirect("~/CGHS/ClaimSubmit.aspx?refno=" + refno);
                                    }
                                }
                            }
                            else
                            {
                                if (DP_refno.Contains("T") == true)
                                {
                                    Response.Redirect("~/CGHS/TaClaimHistory.aspx?refno=" + refno);
                                }
                                else
                                {
                                    Response.Redirect("~/CGHS/ClaimHistory.aspx?refno=" + refno);
                                }
                            }
                        }
                        else
                        {
                            Session["msg"] = "Invalid Ref No.";
                            Response.Redirect("HospitalClaimInbox.aspx", false);
                        }

                    }


                }
                else
                {
                    Session["msg"] = "Invalid Ref No.";
                    Response.Redirect("HospitalClaimInbox.aspx", false);
                }
            }
            else
            {
                Session["msg"] = "Invalid Ref No.";
                Response.Redirect("HospitalClaimInbox.aspx", false);
            }
        }
        catch (Exception Ex)
        {
        }
        finally
        {
            objClaimsBAL = null;
        }
    }

    #endregion
}

