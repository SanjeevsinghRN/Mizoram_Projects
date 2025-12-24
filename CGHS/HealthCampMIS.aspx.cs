using System;
using System.Data;
using System.Web;
using System.Web.UI;


public partial class CGHS_HealthCampMIS : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        try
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
                        //a_fm_mis.Visible = true;
                    }

                    string entitytype = Session["entitytype"].ToString();

                    switch (entitytype)
                    {
                        //case "H":
                        //    //a_ppnhome.HRef = "../CGHS/HealthCampInbox.aspx";

                        //    break;
                        case "T":
                            a_ppnhome.HRef = "../CGHS/HealthCampInbox.aspx";
                            //a_histMIS.Visible = true;
                            //a_Statistics.Visible = true;
                            //a_penalty.Visible = true;
                            break;
                        //case "HS":
                        //    if (userrole.Contains("Manager") || userrole.Contains("Admin") || userrole.Contains("Power"))
                        //    {
                        //        //a_ppnhome.HRef = "../CGHS/HealthCampInbox.aspx";

                        //        //a_fm_mis.Visible = false;

                        //        //a_Statistics.Visible = true;
                        //        //a_queue.Visible = true;
                        //    }
                        //    else
                        //    {
                        //        Response.Redirect("~/hConnect/LoginPPN.aspx");
                        //    }
                        //    break;
                        //case "I":
                        //    a_ppnhome.HRef = "../CGHS/HealthCampInbox.aspx";

                        //    break;
                        //case "D":
                        //    break;
                        //case "C":
                        //    break;
                        //case "P":
                        //    break;
                        //case "B":
                        //    break;
                    }

                }
            }

        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('There seems to be problem in Network Connectivity. Please try again.');", true);
        }
    }
}
