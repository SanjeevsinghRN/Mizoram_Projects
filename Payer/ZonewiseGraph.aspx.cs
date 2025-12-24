using System;
using System.Data;
using System.Web;

public partial class Payer_ZonewiseGraph : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    DataTable dt = null;
    string todate = ""; string PayerZone = ""; string fromdate = ""; string Branch = ""; string PolicyType = "";
    string sql = ""; string Corporate = ""; string Membertype = ""; string MemberStatus = ""; string clickvalue = "";
    string Policytype = ""; string msg1 = ""; string msg = ""; string branchid = ""; string policyid = ""; string corpname = "";
    MISBAL objMISBAL = null;
    #endregion

    #region EVENT METHODS
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (Session["userid"] == null)
            {
                Response.Redirect("../hConnect/SessionExpiredhCon.htm",false);
            }
            else
            {
                if (!IsPostBack)
                {

                    if (validate())
                    {
                        GenerateGraph();
                    }
                    else
                    {
                        Lblmsg.Text = "Invalid data";
                    }

                }
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception.  !!" + ex.ToString();
        }


    }

    #endregion

    #region PRIVATE METHODS

    private void GenerateGraph()
    {
        try
        {
            string viewname = Convert.ToString(Session["getview"]);
            string entitycode = Session["entitycode"].ToString();
            clickvalue = Convert.ToString(Request.QueryString["clickvalue"]).ToString().Trim();
            PayerZone = Convert.ToString(Request.QueryString["PayerZone"]).ToString().Trim();
            Branch = Convert.ToString(Request.QueryString["Branch"]).ToString().Trim();
            PolicyType = Convert.ToString(Request.QueryString["PolicyType"]).ToString().Trim();
            Corporate = Convert.ToString(Request.QueryString["Corporate"]).ToString().Trim();
            Membertype = Convert.ToString(Request.QueryString["Membertype"]).ToString().Trim();
            MemberStatus = Convert.ToString(Request.QueryString["MemberStatus"]).ToString().Trim();
            todate = Convert.ToString(Request.QueryString["todate"]).Trim();
            fromdate = Convert.ToString(Request.QueryString["fromdate"]).Trim();
           
            branchid = Convert.ToString(Request.QueryString["branchid"]).ToString().Trim();
            policyid = Convert.ToString(Request.QueryString["policyid"]).ToString().Trim();
            corpname = Convert.ToString(Request.QueryString["corpname"]).ToString().Trim();

            if (Branch != "0")
            {
                msg1 += ", Branch : " + branchid;
            }
            if (PolicyType != "0")
            {
                msg1 += ", Policy Type : " + policyid;
            }
            if (Membertype != "Select Member type")
            {
                msg1 += ", Member type : " + Membertype;
            }
            if (Corporate != "0")
            {
                msg1 += ", Corporate : " + corpname;
            }
            if (MemberStatus != "Select Member Status")
            {
                msg1 += ", Member Status : " + MemberStatus;
            }
            objMISBAL = new MISBAL();
            dt = objMISBAL.GenerateGraphZonewise(entitycode, branchid, Policytype, Membertype, Corporate, MemberStatus, fromdate, todate, clickvalue, viewname);
            Lblmsg.Text = "Member type wise Premium Amt. and Claimed Amt. for Payer Zone:" + clickvalue + msg1 + msg;
            if (dt.Rows.Count > 0)
            {
                bool isGraph = false;
                # region BranchCaseVolumePieChart
                DataTable spDt = dt.DefaultView.ToTable(true, "MEMBTYPE");
                string typeMember = "";
                string appt_count = "";
                Double policycount = 0;
                Double claimcount = 0;
                int apptcount = 0;
                foreach (DataRow dr in spDt.Rows)
                {
                    if (dr["MEMBTYPE"].ToString().Length > 2)
                    {
                        apptcount = 0;
                        isGraph = true;
                        policycount = 0;
                        claimcount = 0;
                        foreach (DataRow dr1 in dt.Rows)
                        {
                            if (dr1["MEMBTYPE"].ToString().Equals(dr["MEMBTYPE"].ToString()))
                            {
                                if ((dr1["POLICYPREMIUM"]).ToString().Length > 0)
                                {
                                    policycount += Convert.ToDouble(dr1["POLICYPREMIUM"]);
                                }
                                if ((dr1["claimamount"]).ToString().Length > 0)
                                {
                                    claimcount += Convert.ToDouble(dr1["claimamount"]);
                                }

                                if (apptcount == 0)
                                {
                                    typeMember = typeMember + "|" + dr1["MEMBTYPE"].ToString();
                                }
                                apptcount++;
                            }
                        }
                        typeMember = typeMember + "\\n" + "Claimed Amt:" + claimcount + "\\nPremium Amt:," + policycount;
                    }
                }
                if (isGraph)
                {
                    ViewState["Membertype_name_count"] = typeMember.Trim('|');
                    Membertypechartpie.Visible = true;

                }
                else
                {
                    ViewState["agent_name_count"] = "";
                    Membertypechartpie.Visible = false;
                }
                #endregion
            }
            else
            {
                ViewState["agent_name_count"] = "";
                Membertypechartpie.Visible = false;
                Lblmsg.Text = "No Graphs to Show !!";
            }
        }
        finally
        {
            if (objMISBAL != null) objMISBAL = null;
        }
    }

    private bool validate()
    {
        HelperBAL objHelperBAL = new HelperBAL();
        bool retval = true;
        if ((Request.QueryString["PayerZone"]) != null)
        {
            PayerZone = Convert.ToString(Request.QueryString["PayerZone"]).ToString();
            if ((PayerZone.Length > 3) && (PayerZone.Length <= 50))
            {
                if (objHelperBAL.CheckBlackList(PayerZone))
                {
                    retval = false;
                }
            }
        }
        else
        {
            retval = false;
        }
        if ((Request.QueryString["Branch"]) != null)
        {
            Branch = Convert.ToString(Request.QueryString["Branch"]).ToString();
            if ((Branch.Length > 3) && (Branch.Length <= 50))
            {
                if (objHelperBAL.CheckBlackList(Branch))
                {
                    retval = false;
                }
            }
        }
        else
        {
            retval = false;
        }

        if ((Request.QueryString["PolicyType"]) != null)
        {
            PolicyType = Convert.ToString(Request.QueryString["PolicyType"]).ToString();
            if ((PolicyType.Length > 3) && (PolicyType.Length <= 50))
            {
                if (objHelperBAL.CheckBlackList(PolicyType))
                {
                    retval = false;
                }
            }
        }
        else
        {
            retval = false;
        }
        if ((Request.QueryString["Corporate"]) != null)
        {
            Corporate = Convert.ToString(Request.QueryString["Corporate"]).ToString();
            if ((Corporate.Length > 3) && (Corporate.Length <= 25))
            {
                if (objHelperBAL.CheckBlackList(Corporate))
                {
                    retval = false;
                }
            }
        }
        else
        {
            retval = false;
        }
        if ((Request.QueryString["Membertype"]) != null)
        {
            Membertype = Convert.ToString(Request.QueryString["Membertype"]).ToString();
            if ((Membertype.Length > 3) && (Membertype.Length <= 30))
            {
                if (objHelperBAL.CheckBlackList(Membertype))
                {
                    retval = false;
                }
            }
        }
        else
        {
            retval = false;
        }
        if ((Request.QueryString["MemberStatus"]) != null)
        {
            MemberStatus = Convert.ToString(Request.QueryString["MemberStatus"]).ToString();
            if ((MemberStatus.Length > 3) && (MemberStatus.Length <= 50))
            {
                if (objHelperBAL.CheckBlackList(MemberStatus))
                {
                    retval = false;
                }
            }
        }
        else
        {
            retval = false;
        }
        if ((Request.QueryString["todate"]) != null)
        {
            todate = Convert.ToString(Request.QueryString["todate"]).Trim();
            if (todate.Length == 10)
            {
                if (todate.Contains("/"))
                {
                    if (objHelperBAL.CheckBlackList(todate))
                    {
                        retval = false;
                    }
                }
                else
                {
                    retval = false;
                }
            }
        }
        else
        {
            if (todate.Length != 0)
            {
                retval = false;
            }
        }
        if ((Request.QueryString["fromdate"]) != null)
        {
            fromdate = Convert.ToString(Request.QueryString["fromdate"]).Trim();
            if (fromdate.Length == 10)
            {
                if (fromdate.Contains("/"))
                {
                    if (objHelperBAL.CheckBlackList(fromdate))
                    {
                        retval = false;
                    }
                }
                else
                {
                    retval = false;
                }
            }
        }
        else
        {
            if (fromdate.Length != 0)
            {
                retval = false;
            }
        }


        if ((Request.QueryString["clickvalue"]) != null)
        {
            clickvalue = Convert.ToString(Request.QueryString["clickvalue"]).ToString();
            if ((clickvalue.Length > 3) && (clickvalue.Length <= 50))
            {
                if (objHelperBAL.CheckBlackList(clickvalue))
                {
                    retval = false;
                }
            }
        }
        else
        {
            retval = false;
        }
        if ((Request.QueryString["branchid"]) != null)
        {
            branchid = Convert.ToString(Request.QueryString["branchid"]).ToString();
            if ((branchid.Length > 3) && (branchid.Length <= 50))
            {
                if (objHelperBAL.CheckBlackList(branchid))
                {
                    retval = false;
                }
            }
        }
        else
        {
            retval = false;
        }
        if ((Request.QueryString["policyid"]) != null)
        {
            policyid = Convert.ToString(Request.QueryString["policyid"]).ToString();
            if ((policyid.Length > 3) && (policyid.Length <= 50))
            {
                if (objHelperBAL.CheckBlackList(policyid))
                {
                    retval = false;
                }
            }
        }
        else
        {
            retval = false;
        }

        if ((Request.QueryString["corpname"]) != null)
        {
            corpname = Convert.ToString(Request.QueryString["corpname"]).ToString();
            if ((corpname.Length > 3) && (corpname.Length <= 50))
            {
                if (objHelperBAL.CheckBlackList(corpname))
                {
                    retval = false;
                }
            }
        }
        else
        {
            retval = false;
        }
        return retval;
    }

    #endregion
}
