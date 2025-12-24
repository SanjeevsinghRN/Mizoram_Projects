using System;
using System.Data;
using System.Web;
 
public partial class Payer_PolicyTypeGraph : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    DataTable dt = null;
    string todate = ""; string PayerZone = ""; string fromdate = ""; string Branch = ""; string PolicyType = "";
    string sql = ""; string Corporate = ""; string Membertype = ""; string MemberStatus = ""; string clickvalue = "";
    string Policytype = ""; string msg1 = ""; string msg = ""; string branchid = ""; string corpname = "";
    MISBAL objMISBAL = null;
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
    #endregion

    #region PRIVATE METHODS
    private void GenerateGraph()
    {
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
        string policyid = "";
        //OracleCommand cmd1 = new OracleCommand("SELECT policyname FROM PAYER_POLICY WHERE policyid=:vpolicyid", conn);
        //OracleDataAdapter da = new OracleDataAdapter(cmd1);
        //cmd1.Parameters.AddWithValue("@vpolicyid", clickvalue.Trim());
        //da.Fill(ds);
        objMISBAL = new MISBAL();
        policyid = objMISBAL.policyname(clickvalue);
        branchid = Convert.ToString(Request.QueryString["branchid"]).ToString().Trim();
        corpname = Convert.ToString(Request.QueryString["corpname"]).ToString().Trim();
        if (PayerZone != "Select Branch Zone")
        {
            msg1 += ", Payer Zone : " + PayerZone;
        }
        if (Branch != "0")
        {
            msg1 += ", Branch : " + branchid;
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
       
        dt = objMISBAL.GeneratePolicyTypeGraph(entitycode, PayerZone, branchid, Policytype, Membertype, Corporate, Membertype, fromdate, todate, clickvalue);

        Lblmsg.Text = "Branch Wise case volume for Policy Type:" + policyid + msg1 + msg;
        if (dt.Rows.Count > 0)
        {
            bool isGraph = false;
            # region BranchCaseVolumePieChart
            DataTable spDt = dt.DefaultView.ToTable(true, "branchcode");
            string branchname = "";
            string appt_count = "";
            int apptcount = 0;
            foreach (DataRow dr in spDt.Rows)
            {
                if (dr["branchcode"].ToString().Length > 2)
                {
                    apptcount = 0;
                    isGraph = true;
                    foreach (DataRow dr1 in dt.Rows)
                    {
                        if (dr1["branchcode"].ToString().Equals(dr["branchcode"].ToString()))
                        {
                            if (apptcount == 0)
                            {
                                branchname = branchname + "|" + dr1["BRANCHNAME"].ToString().Replace(",","");
                            }
                            apptcount++;
                        }
                    }
                    branchname = branchname  + "," + apptcount.ToString();
                }
            }
            if (isGraph)
            {
                ViewState["branch_name_count"] = branchname.Trim('|');
                branchchartpie.Visible = true;
                
            }
            else
            {
                ViewState["branch_name_count"] = "";
                branchchartpie.Visible = false;
            }
            #endregion
        }
        else
        {
            ViewState["branch_name_count"] = "";
            branchchartpie.Visible = false;
            Lblmsg.Text = "No Graphs to Show !!";
        }
       
    }

    private bool validate()
    {
        bool retval = true;
        if ((Request.QueryString["PayerZone"]) != null)
        {
            PayerZone = Convert.ToString(Request.QueryString["PayerZone"]).ToString();
            if ((PayerZone.Length > 3) && (PayerZone.Length <= 50))
            {
                if (Helper.CheckBlackList(PayerZone))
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
                if (Helper.CheckBlackList(Branch))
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
                if (Helper.CheckBlackList(PolicyType))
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
                if (Helper.CheckBlackList(Corporate))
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
                if (Helper.CheckBlackList(Membertype))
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
                if (Helper.CheckBlackList(MemberStatus))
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
                    if (Helper.CheckBlackList(todate))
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
                    if (Helper.CheckBlackList(fromdate))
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
                if (Helper.CheckBlackList(clickvalue))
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
                if (Helper.CheckBlackList(branchid))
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
                if (Helper.CheckBlackList(corpname))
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
