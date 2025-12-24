using System;
using System.Data;
//using System.Configuration;
//using System.Collections;
using System.Web;
using System.Web.Security;
using System.Web.UI;
//using System.Web.UI.WebControls;
//using System.Web.UI.WebControls.WebParts;
//using System.Web.UI.HtmlControls;


public partial class Payer_PayerMISGraph : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    ZoneBAL objZoneBAL = null;
    PayerBranchBAL objPayerBranchBAL = null;
    PolicyBAL objPolicyBAL = null;
    NewEntityBAL objNewEntityBAL = null;
    MISBAL objMISBAL=null;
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
                Lblmsg.Text = "";
                if (!IsPostBack)
                {
                    FillZone();
                    FillBranch();
                    FillPolicy();
                    FillCorporate();
                    CreatepayerGraphs();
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

    protected void DDLtpaZone_OnSelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            FillBranch();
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

    protected void BTNGenerateMIS_Click(object sender, EventArgs e)
    {
        try
        {
            CreatepayerGraphs();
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
    
    private void FillZone()
    { DataTable zonedt=null;
        try
        {
            objZoneBAL = new ZoneBAL();
            string entitycode = Session["entitycode"].ToString();
            if (Cache["AffZone"] == null)
            {

                objZoneBAL.GetAffZone();
            }
            zonedt = (DataTable)Cache["AffZone"];
            bool flag = false;
            int i = 0;
            DDLtpaZone.Items.Insert(i, "Select Branch Zone");
            DDLtpaZone.Items[i].Value = "0";

            foreach (DataRow row in zonedt.Rows)
            {
                if (row["PAYERCODE"].ToString().Equals(entitycode))
                {
                    flag = true;
                    string[] Zonename = row["ZONENAME"].ToString().Split('|');
                    for (i = 0; i < Zonename.Length; i++)
                    {
                        DDLtpaZone.Items.Insert(i + 1, Zonename[i]);
                        DDLtpaZone.Items[i + 1].Value = Zonename[i];
                    }
                    break;
                }
            }
            if (!flag)
            {
                if (Application["TPAZONE"] == null)
                {
                    Application["TPAZONE"] = objZoneBAL.GetTPAZone();
                }
                zonedt = (DataTable)Application["TPAZONE"];
                DDLtpaZone.DataSource = zonedt;
                DDLtpaZone.DataTextField = Convert.ToString(zonedt.Columns[0]);
                DDLtpaZone.DataValueField = Convert.ToString(zonedt.Columns[0]);
                DDLtpaZone.DataBind();
                DDLtpaZone.Items.Insert(0, "Select Branch Zone");
                DDLtpaZone.Items[0].Value = "0";
            }
        }
        finally
        {
            if (zonedt != null) zonedt.Dispose();
            if (objZoneBAL != null) objZoneBAL = null;
        }
    }

    private void FillBranch()
    {
        DataTable branchdt = null;
        try
        {
            objPayerBranchBAL = new PayerBranchBAL();
            DropDownList1.Items.Clear();
            string branchzone = DDLtpaZone.SelectedItem.Text;
            string entitycode = Convert.ToString(Session["entitycode"]);
            string cachekey = entitycode + "_PayerBranches";
            if (Cache[cachekey] == null)
            {
                objPayerBranchBAL.GetPayerBranches(entitycode);
            }
            branchdt = (DataTable)Cache[cachekey];
            if (branchdt != null)
            {
                DataRow[] newrow = branchdt.Select("BRANCH_ZONE='" + branchzone + "'");
                DataTable newdt = branchdt.Clone();
                foreach (DataRow row in newrow)
                {
                    newdt.ImportRow(row);
                }
                if (newdt.Rows.Count > 0)
                {
                    DropDownList1.DataSource = newdt;
                    DropDownList1.DataTextField = Convert.ToString(newdt.Columns["BRANCHNAME"]);
                    DropDownList1.DataValueField = Convert.ToString(newdt.Columns["BRANCHCODE"]);
                    DropDownList1.DataBind();
                }
            }

            DropDownList1.Items.Insert(0, "Select Branch");
            DropDownList1.Items[0].Value = "0";
        }
        finally
        {
            if (branchdt != null) branchdt.Dispose();
            if (objPayerBranchBAL != null) objPayerBranchBAL = null;
        }
    }

    private void FillPolicy()
    {
        DataTable policydt = null;
        try
        {
            objPolicyBAL = new PolicyBAL();
            DropDownList3.Items.Clear();
            string entitycode = Convert.ToString(Session["entitycode"]);
            string cachekey = entitycode + "_PayerPolicy";
            if (Cache[cachekey] == null)
            {
                objPolicyBAL.GetPayerPolicy();
            }
            policydt = (DataTable)Cache[cachekey];
            if (policydt != null)
            {
                DropDownList3.DataSource = policydt;
                DropDownList3.DataValueField = policydt.Columns["POLICYID"].ToString();
                DropDownList3.DataTextField = policydt.Columns["POLICYNAME"].ToString();
                DropDownList3.DataBind();
            }
            DropDownList3.Items.Insert(0, "Select Policy");
            DropDownList3.Items[0].Value = "0";
        }
        finally
        {
            if (policydt != null) policydt.Dispose();
            if (objPolicyBAL != null) objPolicyBAL = null;
        }
    }

    private void FillCorporate()
    {
        DataTable dt = null;
        try
        {
            objNewEntityBAL = new NewEntityBAL();
            dt = (DataTable)objNewEntityBAL.GetALLCorporate();
            DropDownList4.DataSource = dt;
            DropDownList4.DataValueField = dt.Columns[0].ToString();
            DropDownList4.DataTextField = dt.Columns[1].ToString();
            DropDownList4.DataBind();
            DropDownList4.Items.Insert(0, "Select Corporate");
            DropDownList4.Items[0].Value = "0";
        }
        finally 
        {
            if (dt != null) dt.Dispose();
            if (objNewEntityBAL != null) objNewEntityBAL = null;
        }
    }
   
    private string FindConditionQuery()
    {
        string condition = "";
        if (DDLtpaZone.SelectedIndex > 0)
        {
            condition += " AND BRANCHZONE=? ";
        }
        if (DropDownList1.SelectedIndex > 0)
        {
            condition += " AND BRANCHCODE=? ";
        }
        if (DropDownList3.SelectedIndex > 0)
        {
            condition += " AND POLICYTYPE=? ";
        }
        if (DropDownList4.SelectedIndex > 0)
        {
            condition += " AND corporate=? ";
        }
        if (MemberTypeDDL.SelectedIndex > 0)
        {
            condition += " AND MEMBTYPE=? ";
        }
        if (statusDDL.SelectedIndex > 0)
        {
            condition += " AND a.STATUS=? ";
        }
        return condition;
    }

    protected void CreatepayerGraphs()
    {
        string entitycode = Session["entitycode"].ToString();
        string condition = FindConditionQuery();
        string dateQuery = ValidateDates();
        ViewState["PolicyType"] = DropDownList3.SelectedValue.Trim();
        ViewState["PayerZone"] = DDLtpaZone.SelectedItem.Text.Trim();
        ViewState["Branch"] = DropDownList1.SelectedValue.Trim();
        ViewState["Corporate"] = DropDownList4.SelectedValue.Trim();
        ViewState["Membertype"] = MemberTypeDDL.SelectedItem.Text.Trim();
        ViewState["MemberStatus"] = statusDDL.SelectedItem.Text.Trim();
        ViewState["branchid"] = DropDownList1.SelectedItem.Text.Trim();
        ViewState["policyid"] = DropDownList3.SelectedItem.Text.Trim().Replace("'","");
        ViewState["corpname"] = DropDownList4.SelectedItem.Text.Trim();
        DataTable globalDataTable =null;
        try
        {   string viewname=Convert.ToString(Session["getview"]);
            string BRANCHZONE = "";
            string BRANCHCODE = "";
            string POLICYTYPE = "";
            string corporate = "";
            string tillDate = "";
            string MEMBTYPE = "";
            string STATUS = "";
            string fromDate = ""; 
            if (DDLtpaZone.SelectedIndex > 0)
            {
                BRANCHZONE=DDLtpaZone.SelectedItem.Text.Trim();
            }
            if (DropDownList1.SelectedIndex > 0)
            {
               BRANCHCODE= DropDownList1.SelectedValue.Trim();
            }
            if (DropDownList3.SelectedIndex > 0)
            {
                POLICYTYPE=DropDownList3.SelectedValue.Trim();
            }
            if (DropDownList4.SelectedIndex > 0)
            {
               corporate= DropDownList4.SelectedValue.Trim();
            }
            if (MemberTypeDDL.SelectedIndex > 0)
            {
                MEMBTYPE= MemberTypeDDL.SelectedItem.Text.Trim();
            }
            if (statusDDL.SelectedIndex > 0)
            {
                STATUS=statusDDL.SelectedItem.Text.Trim();
            }
            if ((txtFromDate.Value.Trim().Length == 10) && (txtToDate.Value.Trim().Length == 10))
            {
                fromDate= txtFromDate.Value.Trim();
                tillDate = txtToDate.Value.Trim();
            }
            objMISBAL=new MISBAL();
            globalDataTable=objMISBAL.CreatepayerGraphs(entitycode,BRANCHZONE,BRANCHCODE,POLICYTYPE,corporate,MEMBTYPE,STATUS,fromDate,tillDate,viewname,condition,dateQuery);
            if (globalDataTable.Rows.Count > 0)
            {
                bool isGraph = false;
                # region ZonewiseCaseVolumePieChart
                DataTable spDt = globalDataTable.DefaultView.ToTable(true, "BRANCHZONE");
                string zonename = "";
                string appt_count = "";
                int apptcount = 0;
                Double policycount = 0;
                Double claimcount = 0;
                foreach (DataRow dr in spDt.Rows)
                {
                    if (dr["BRANCHZONE"].ToString().Length > 2)
                    {
                        apptcount = 0;
                        isGraph = true;
                        policycount = 0;
                        claimcount = 0;
                        foreach (DataRow dr1 in globalDataTable.Rows)
                        {
                            if (dr1["BRANCHZONE"].ToString().Equals(dr["BRANCHZONE"].ToString()))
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
                                    zonename = zonename + "|" + dr1["BRANCHZONE"].ToString();
                                }
                                apptcount++;
                            }
                        }
                        zonename = zonename + "\\n" + "Claimed Amt:" + claimcount + "\\nPremium Amt: ," + policycount + "," + dr["BRANCHZONE"].ToString();
                    }
                }
                if (isGraph)
                {
                    ViewState["zone_name_count"] = zonename.Trim('|');
                    zonechartpie.Visible = true;
                }
                else
                {
                    ViewState["zone_name_count"] = "";
                    zonechartpie.Visible = false;
                }
                #endregion
                # region PolicyCaseVolumePieChart
                spDt = globalDataTable.DefaultView.ToTable(true, "policyid");
                string policyname = "";
                appt_count = "";
                apptcount = 0;
                foreach (DataRow dr in spDt.Rows)
                {
                    if (dr["policyid"].ToString().Length > 2)
                    {
                        apptcount = 0;
                        isGraph = true;
                        foreach (DataRow dr1 in globalDataTable.Rows)
                        {
                            if (dr1["policyid"].ToString().Equals(dr["policyid"].ToString()))
                            {
                                if (apptcount == 0)
                                {
                                    policyname = policyname + "|" + dr1["policyname"].ToString().Replace(",", "").Replace("'","");
                                }
                                apptcount++;
                            }
                        }
                        policyname = policyname + "," + apptcount.ToString() + "," + dr["policyid"].ToString();
                    }
                }
                if (isGraph)
                {
                    ViewState["Policy_name_count"] = policyname.Trim('|');
                    Policychartpie.Visible = true;
                }
                else
                {
                    ViewState["Policy_name_count"] = "";
                    Policychartpie.Visible = false;
                }
                #endregion
                # region BranchCaseVolumePieChart
                spDt = globalDataTable.DefaultView.ToTable(true, "branchcode");
                string branchname = "";
                policycount = 0;
                claimcount = 0;
                appt_count = "";
                apptcount = 0;
                foreach (DataRow dr in spDt.Rows)
                {
                    if (dr["branchcode"].ToString().Length > 2)
                    {
                        apptcount = 0;
                        policycount = 0;
                        claimcount = 0;
                        isGraph = true;
                        foreach (DataRow dr1 in globalDataTable.Rows)
                        {
                            if (dr1["branchcode"].ToString().Equals(dr["branchcode"].ToString()))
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
                                    branchname = branchname + "|" + dr1["BRANCHNAME"].ToString().Replace(",", "");
                                }
                                apptcount++;
                            }
                        }
                        branchname = branchname + "\\n" + "Claimed Amt:" + claimcount + "\\nPremium Amt:," + policycount + "," + dr["branchcode"].ToString();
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
                # region MemberLineAndBar
                spDt = new DataTable();
                spDt = globalDataTable.DefaultView.ToTable(true, "MONTHYEAR");
                string membertype = "";
                appt_count = "";
                int Retail_cnt = 0;
                int Corporate_cnt = 0;
                int Government_cnt = 0;
                double govpolicy = 0;
                double corpolicy = 0;
                isGraph = false;
                foreach (DataRow dr in spDt.Rows)
                {
                    apptcount = 0;
                    Retail_cnt = 0;
                    Corporate_cnt = 0;
                    Government_cnt = 0;
                    policycount = 0;
                    claimcount = 0;
                    govpolicy = 0;
                    corpolicy = 0;
                    foreach (DataRow dr1 in globalDataTable.Rows)
                    {
                        if (dr1["MONTHYEAR"].ToString().Equals(dr["MONTHYEAR"].ToString()))
                        {
                            isGraph = true;
                            if (dr1["MEMBTYPE"].ToString().Equals("Retail"))
                            {
                                if ((dr1["POLICYPREMIUM"]).ToString().Length > 0)
                                {
                                    policycount += Convert.ToDouble(dr1["POLICYPREMIUM"]);
                                }
                                if ((dr1["claimamount"]).ToString().Length > 0)
                                {
                                    claimcount += Convert.ToDouble(dr1["claimamount"]);
                                }
                            }
                            else if (dr1["MEMBTYPE"].ToString().Equals("Corporate"))
                            {
                                if ((dr1["POLICYPREMIUM"]).ToString().Length > 0)
                                {
                                    corpolicy += Convert.ToDouble(dr1["POLICYPREMIUM"]);
                                }
                                if ((dr1["claimamount"]).ToString().Length > 0)
                                {
                                    claimcount += Convert.ToDouble(dr1["claimamount"]);
                                }
                            }
                            else if (dr1["MEMBTYPE"].ToString().Equals("Government"))
                            {
                                if ((dr1["POLICYPREMIUM"]).ToString().Length > 0)
                                {
                                    govpolicy += Convert.ToDouble(dr1["POLICYPREMIUM"]);
                                }
                                if ((dr1["claimamount"]).ToString().Length > 0)
                                {
                                    claimcount += Convert.ToDouble(dr1["claimamount"]);
                                }
                            }
                            else
                            {
                                if ((dr1["POLICYPREMIUM"]).ToString().Length > 0)
                                {
                                    policycount += Convert.ToDouble(dr1["POLICYPREMIUM"]);
                                }
                                if ((dr1["claimamount"]).ToString().Length > 0)
                                {
                                    claimcount += Convert.ToDouble(dr1["claimamount"]);
                                }
                            }
                        }
                    }
                    membertype = membertype + "|" + dr["MONTHYEAR"].ToString() + "," + policycount + "," + corpolicy + "," + govpolicy + "," + claimcount;
                }
                if (isGraph)
                {
                    MemberLineAndBar.Visible = true;
                    ViewState["memb_name_count"] = membertype.Trim('|');
                }
                else
                {
                    ViewState["memb_name_count"] = "";
                    MemberLineAndBar.Visible = false;
                }
                #endregion
                # region CorporatewiseCaseVolumePieChart
                spDt = globalDataTable.DefaultView.ToTable(true, "INSCOMPCODE");
                string corporatename = "";
                appt_count = "";
                apptcount = 0;
                policycount = 0;
                claimcount = 0;
                foreach (DataRow dr in spDt.Rows)
                {
                    if (dr["INSCOMPCODE"].ToString().Length > 2)
                    {
                        apptcount = 0;
                        isGraph = true;
                        policycount = 0;
                        claimcount = 0;
                        foreach (DataRow dr1 in globalDataTable.Rows)
                        {
                            if (dr1["MEMBTYPE"].ToString().Equals("Corporate"))
                            {
                                if (dr1["INSCOMPCODE"].ToString().Equals(dr["INSCOMPCODE"].ToString()))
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
                                        corporatename = corporatename + "|" + dr1["inscompname"].ToString();
                                    }
                                    apptcount++;
                                }
                            }
                        }
                        corporatename = corporatename + "\\n" + "Claimed Amt:" + claimcount + "\\nPremium Amt:," + policycount + "," + dr["INSCOMPCODE"].ToString();
                    }
                }
                if (isGraph)
                {
                    ViewState["corp_count"] = corporatename.Trim('|');
                    corporatechartpie.Visible = true;
                }
                else
                {
                    ViewState["corp_count"] = "";
                    corporatechartpie.Visible = false;
                }
                #endregion
                # region Branch wise Active/Inactive
                spDt = globalDataTable.DefaultView.ToTable(true, "BRANCHNAME");
                string activename = "";
                appt_count = "";
                apptcount = 0;
                int Active_cnt = 0;
                int InActive_cnt = 0;
                foreach (DataRow dr in spDt.Rows)
                {
                    if (dr["BRANCHNAME"].ToString().Length > 2)
                    {
                        apptcount = 0;
                        Active_cnt = 0;
                        InActive_cnt = 0;
                        isGraph = true;
                        foreach (DataRow dr1 in globalDataTable.Rows)
                        {
                            if (dr1["BRANCHNAME"].ToString().Equals(dr["BRANCHNAME"].ToString()))
                            {
                                if (dr1["STATUS"].ToString().Equals("Active"))
                                {
                                    Active_cnt++;
                                }
                                else if (dr1["STATUS"].ToString().Equals("Inactive"))
                                {
                                    InActive_cnt++;
                                }
                                apptcount++;
                            }
                        }
                        activename = activename + "|" + dr["BRANCHNAME"].ToString().Replace(",", "") + "\\n" + "Active:" + Active_cnt.ToString() + " And Inactive:" + InActive_cnt.ToString() + "," + apptcount.ToString() + "," + dr["BRANCHNAME"].ToString();
                    }
                }
                if (isGraph)
                {
                    ViewState["active_name_count"] = activename.Trim('|');
                    Activepie.Visible = true;
                }
                else
                {
                    ViewState["active_name_count"] = "";
                    Activepie.Visible = false;
                }
                #endregion
            }
            else
            {
                ViewState["zone_name_count"] = "";
                ViewState["Policy_name_count"] = "";
                ViewState["branch_name_count"] = "";
                ViewState["memb_name_count"] = "";
                ViewState["corp_count"] = "";
                ViewState["active_name_count"] = "";
                zonechartpie.Visible = false;
                Policychartpie.Visible = false;
                branchchartpie.Visible = false;
                MemberLineAndBar.Visible = false;
                corporatechartpie.Visible = false;
                Activepie.Visible = false;
                Lblmsg.Text = "No Graphs to Show !!";
               
            }
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "Graph Cannot be load !!";
        }
        finally
        {
            if (globalDataTable != null) globalDataTable.Dispose();
            if (objMISBAL != null) objMISBAL = null;
          
        }
    }

    protected string ValidateDates()
    {
        string dateQuery = "";
        string calender1 = txtFromDate.Value.Trim();
        string calender2 = txtToDate.Value.Trim();
        if ((calender1.Length == 10) && (calender2.Length == 10) && (calender1.Contains("/")) && (calender2.Contains("/")))
        {
            dateQuery = @" and APPDATE between CONVERT(DATETIME,?,103) and CONVERT(DATETIME,?,103)  ";
        }
        else
        {
            dateQuery = " and APPDATE >=GETDATE()-15";
        }
        return dateQuery;
    }

    #endregion
}
