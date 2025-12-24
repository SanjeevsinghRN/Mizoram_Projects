using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Payer_PayerMISData : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    string skdrdpentitycode = "T_12860";
    int CacheExp = 5;
    #endregion

    #region EVENT METHODS
    protected void Page_Load(object sender, EventArgs e)
    {
        DataTable dt=null;
        try
        {
            if (Session["userid"] == null)
            {
                Response.Redirect("../hConnect/SessionExpiredhCon.htm");
            }
            else
            {
                btncorporate.Visible = false;
                Lblmsg.Text = "";
                ObjectDataSource1.SelectMethod = "Select";
                ObjectDataSource1.TypeName = "PayerMIS";
                GridView1.DataSourceID = "ObjectDataSource1";

                ObjectDataSource2.SelectMethod = "Select";
                ObjectDataSource2.TypeName = "PayerMISPolicyFamily";
                GVPolicyFamilyMIS.DataSourceID = "ObjectDataSource2";
                if (!IsPostBack)
                {
                    string cachekey = "payerMIS_" + Session.SessionID;
                    string cachkey1 = "payerMISPolicyFamily_" + Session.SessionID;
                    DDLAgeGroup.Items.AddRange(new HelperBAL().GetAgeGroup());
                    bool flag = false;
                    if (Cache[cachekey] != null)
                    {
                        Cache.Remove(cachekey);
                    }
                    if (Cache[cachkey1] != null)
                    {
                        Cache.Remove(cachkey1);
                    }
                    FillZone();
                    FillBranch();
                    FillPolicy();
                    //FillCorporate();
                    ViewState["btntype"] = "";

                    dt = new DataTable();
                    string entitycode = Convert.ToString(Session["entitycode"]);
                    if (entitycode == skdrdpentitycode)
                    {
                        LblBranchZoneH.Text = "Project Office";
                        LblBranchNameH.Text = "Zone/Circle";
                    }

                    cachekey = entitycode + "EnablePayerVillage";
                    if (Cache[cachekey] == null)
                    {
                        new MasterVillageBAL().GetPayerVillage(entitycode);
                    }
                    string villageenable = Convert.ToString(Cache[cachekey]);
                    if (villageenable == "Y")
                    {
                        lblVillage.Visible = true;
                        DdlVillage.Visible = true;
                        TR_DistVillage.Visible = true;
                        GridView1.Columns[24].Visible = true;
                        cachekey = entitycode + "_PayerVillage";
                        if (Cache[cachekey] == null)
                        {
                            new MasterVillageBAL().GetPayerVillage(entitycode);
                        }
                        dt = (DataTable)Cache[cachekey];
                        DdlVillage.DataSource = dt;
                        DdlVillage.DataTextField = Convert.ToString(dt.Columns[1]);
                        DdlVillage.DataValueField = Convert.ToString(dt.Columns[0]);
                        DdlVillage.DataBind();
                        DdlVillage.Items.Insert(0, "Select Village");
                        DdlVillage.Items[0].Value = "0";
                    }

                    cachekey = entitycode + "EnablePayerDistrict";
                    if (Cache[cachekey] == null)
                    {
                        new EntityMemberDistrictBAL().GetPayerDistrict(entitycode);
                    }
                    villageenable = Convert.ToString(Cache[cachekey]);
                    if (villageenable == "Y")
                    {
                        LblDistrict.Visible = true;
                        DdlDistrict.Visible = true;
                        TR_DistVillage.Visible = true;
                        GridView1.Columns[23].Visible = true;
                        cachekey = "EntityDistrict_" + entitycode;
                        if (Cache[cachekey] == null)
                        {
                            new EntityMemberDistrictBAL().GetEntityDistrict(entitycode);
                        }
                        dt = (DataTable)Cache[cachekey];
                        DdlDistrict.DataSource = dt;
                        DdlDistrict.DataTextField = Convert.ToString(dt.Columns[0]);
                        DdlDistrict.DataValueField = Convert.ToString(dt.Columns[0]);
                        DdlDistrict.DataBind();
                        DdlDistrict.Items.Insert(0, "Select District");
                        DdlDistrict.Items[0].Value = "0";
                    }
                    cachekey = entitycode + "EnablePayerCardType";
                    if (Cache[cachekey] == null)
                    {
                        new MasterCardBAL().GetCardType(entitycode);
                    }
                    string cardtypeenable = Convert.ToString(Cache[cachekey]);
                    if (cardtypeenable == "Y")
                    {
                        lblcardType.Visible = true;
                        DdlCardType.Visible = true;
                        TR_FamilyCardType.Visible = true;
                        GridView1.Columns[26].Visible = true;
                        cachekey = entitycode + "_PayerCardType";
                        if (Cache[cachekey] == null)
                        {
                            new MasterCardBAL().GetCardType(entitycode);
                        }
                        dt = (DataTable)Cache[cachekey];

                        DdlCardType.DataSource = dt;
                        DdlCardType.DataTextField = Convert.ToString(dt.Columns[1]);
                        DdlCardType.DataValueField = Convert.ToString(dt.Columns[0]);
                        DdlCardType.DataBind();

                        DdlCardType.Items.Insert(0, "Select CardType");
                        DdlCardType.Items[0].Value = "0";

                    }

                    cachekey = entitycode + "EnablePayerFamilyType";
                    if (Cache[cachekey] == null)
                    {
                        new FamilyMasterBAL().GetFamilyType(entitycode);
                    }
                    cardtypeenable = Convert.ToString(Cache[cachekey]);
                    if (cardtypeenable == "Y")
                    {
                        lblFamilyType.Visible = true;
                        DdlFamilyType.Visible = true;
                        TR_FamilyCardType.Visible = true;
                        GridView1.Columns[25].Visible = true;
                        cachekey = entitycode + "_PayerFamilyType";
                        if (Cache[cachekey] == null)
                        {
                            new FamilyMasterBAL().GetFamilyType(entitycode);
                        }
                        dt = (DataTable)Cache[cachekey];
                        DdlFamilyType.DataSource = dt;
                        DdlFamilyType.DataTextField = Convert.ToString(dt.Columns[1]);
                        DdlFamilyType.DataValueField = Convert.ToString(dt.Columns[0]);
                        DdlFamilyType.DataBind();

                        DdlFamilyType.Items.Insert(0, "Select Family Type");
                        DdlFamilyType.Items[0].Value = "0";
                    }

                    cachekey = entitycode + "EnablePayerGroupMaster";
                    if (Cache[cachekey] == null)
                    {
                        new GroupDivisionMasterBAL().GetGroupMaster(entitycode);
                    }
                    cardtypeenable = Convert.ToString(Cache[cachekey]);
                    if (cardtypeenable == "Y")
                    {
                        GridView1.Columns[27].Visible = true;
                        Tr_GroupDiv.Visible = true;
                        lblgroupdiv.Visible = true;
                        DdlGroupDivision.Visible = true;

                        cachekey = entitycode + "_PayerGroupMaster";
                        if (Cache[cachekey] == null)
                        {
                            new GroupDivisionMasterBAL().GetGroupMaster(entitycode);
                        }
                        dt = (DataTable)Cache[cachekey];
                        DdlGroupDivision.DataSource = dt;
                        DdlGroupDivision.DataTextField = Convert.ToString(dt.Columns[1]);
                        DdlGroupDivision.DataValueField = Convert.ToString(dt.Columns[0]);
                        DdlGroupDivision.DataBind();
                        DdlGroupDivision.Items.Insert(0, "Select Group/Division");
                        DdlGroupDivision.Items[0].Value = "0";
                    }

                    DDLAgent.Items.Clear();
                    cachekey = entitycode + "_PayerPolicyAgents";
                    if (Cache[cachekey] == null)
                    {
                        new PayerNewAgentBAL().GetPayerPolicyAgents(entitycode);
                    }

                    if (Cache[cachekey] != null)
                    {
                        dt = (DataTable)Cache[cachekey];
                        if (dt.Rows.Count > 0)
                        {
                            Tr_GroupDiv.Visible = true;
                            LblAgent.Visible = true;
                            DDLAgent.Visible = true;

                            string filter = "";
                            //if (DDLtpaZone.SelectedIndex > 0)
                            //{
                            //    filter = " BRANCH_ZONE='" + DDLtpaZone.SelectedValue.Trim() + "' ";
                            //}
                            //if (DdlBranch.SelectedIndex > 0)
                            //{
                            //    filter += " AND BRANCH_CODE='" + DdlBranch.SelectedValue.Trim() + "' ";
                            //}

                            if (filter.Length > 3)
                            {
                                DataRow[] newrow = dt.Select(filter);
                                DataTable newdt = dt.Clone();
                                foreach (DataRow row in newrow)
                                {
                                    newdt.ImportRow(row);
                                }
                                if (newdt.Rows.Count > 0)
                                {
                                    DDLAgent.DataSource = newdt;
                                    DDLAgent.DataTextField = Convert.ToString(newdt.Columns["AGENT_NAME"]);
                                    DDLAgent.DataValueField = Convert.ToString(newdt.Columns["AGENTID"]);
                                    DDLAgent.DataBind();
                                }
                            }
                            else
                            {
                                DDLAgent.DataSource = dt;
                                DDLAgent.DataTextField = Convert.ToString(dt.Columns["AGENT_NAME"]);
                                DDLAgent.DataValueField = Convert.ToString(dt.Columns["AGENTID"]);
                                DDLAgent.DataBind();
                            }
                        }
                        DDLAgent.Items.Insert(0, "DIRECT");
                        DDLAgent.Items[0].Value = "DIRECT";
                    }
                    DDLAgent.Items.Insert(0, "Select Agent");
                    DDLAgent.Items[0].Value = "0";

                    FillAllInsuranceTpa();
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
        finally
        {
            if (dt != null) dt.Dispose();
        }
    }
    
    protected void DDLtpaZone_OnSelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            FillBranch();
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "setTimeout('onUpdated()',200);", true);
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
            ViewState["btntype"] = "MemberMIS";
            GenerateSearchReport();
            GridView1.Visible = true;
            GridView2.Visible = false;
            GridView3.Visible = false;
            GridView4.Visible = false;
            GridView5.Visible = false;
            GridView6.Visible = false;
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

    protected void GridView1_PageIndexChanging1(object sender, GridViewPageEventArgs e)
    {
        try
        {
            string cachekey = "payerMIS_" + Session.SessionID;
            if (Cache[cachekey] == null)
            {
                GenerateSearchReport();
            }
            GridView1.PageIndex = e.NewPageIndex;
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

    protected void BtnCaseVolume_Click(object sender, EventArgs e)
    {   
        DataTable globalDataTable=null;
        try
        {
            string BranchZone = "";
            string BranchCode = "";
            string PolicyType = "";
            string Corporate = "";
            string MembType = "";
            string status = "";
            string TpaCode = "";
            string InsCode = "";

            Lblmsg.Text = "Branch MIS";
            ViewState["btntype"] = "BranchMIS";
            TabStats.Visible = false;
            GridView1.Visible = false;
            GridView2.Visible = false;
            GridView3.Visible = true;
            GridView4.Visible = false;
            GridView5.Visible = false;
            GridView6.Visible = false;
            GVRelation.Visible = false;
            GVPolicyFamilyMIS.Visible = false;
            string entitycode = Session["entitycode"].ToString();
            string entitytype = Session["entitytype"].ToString();
            if (DDLtpaZone.SelectedIndex > 0)
            {
                BranchZone = DDLtpaZone.SelectedItem.Text.Trim();
            }
            if (DropDownList1.SelectedIndex > 0)
            {
                BranchCode = DropDownList1.SelectedValue.Trim();
            }
            if (DropDownList3.SelectedIndex > 0)
            {
                PolicyType = DropDownList3.SelectedValue.Trim();
            }
            if (DropDownList4.SelectedIndex > 0)
            {
                Corporate = DropDownList4.SelectedValue.Trim();
            }
            if (MemberTypeDDL.SelectedIndex > 0)
            {
                MembType = MemberTypeDDL.SelectedItem.Text.Trim();
            }
            if (statusDDL.SelectedIndex > 0)
            {
                status = statusDDL.SelectedItem.Text.Trim();
            }
            if (DdlTpa.SelectedIndex > 0)
            {
                TpaCode = DdlTpa.SelectedValue.Trim();
            }
            if (DdlInsurance.SelectedIndex > 0)
            {
                InsCode = DdlInsurance.SelectedValue.Trim();
            }
            

            globalDataTable = new DataTable();
            globalDataTable=new PayerBranchBAL().GenerateBranchMIS(entitycode, entitytype, BranchZone, BranchCode, PolicyType, Corporate, MembType, status, TpaCode, InsCode);
            ViewState["Exceldt"] = globalDataTable;
            GridView3.DataSource = globalDataTable;
            GridView3.DataBind();
            if (globalDataTable.Rows.Count < 1)
            {
                Lblmsg.Text = "There is no Item to Show !!";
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
        finally
        {
            if(globalDataTable != null) globalDataTable.Dispose();
        }

    }

    protected void Btnbillmis_Click(object sender, EventArgs e)
    {
       DataTable globalDataTable = null;
       try
       {
           string BranchZone = "";
           string BranchCode = "";
           string PolicyType = "";
           string MembType = "";
           string status = "";
           string TpaCode = "";
           string InsCode = "";

           TabStats.Visible = false;
           GridView1.Visible = false;
           GridView2.Visible = false;
           GridView3.Visible = false;
           GridView4.Visible = true;
           GridView5.Visible = false;
           GridView6.Visible = false;
           GVRelation.Visible = false;
           GVPolicyFamilyMIS.Visible = false;
           if (DDLtpaZone.SelectedIndex > 0)
           {
               BranchZone = DDLtpaZone.SelectedItem.Text.Trim();
           }
           if (DropDownList1.SelectedIndex > 0)
           {
               BranchCode = DropDownList1.SelectedValue.Trim();
           }
           if (DropDownList3.SelectedIndex > 0)
           {
               PolicyType = DropDownList3.SelectedValue.Trim();
           }
           
           if (MemberTypeDDL.SelectedIndex > 0)
           {
               MembType = MemberTypeDDL.SelectedItem.Text.Trim();
           }
           if (statusDDL.SelectedIndex > 0)
           {
               status = statusDDL.SelectedItem.Text.Trim();
           }
           if (DdlTpa.SelectedIndex > 0)
           {
               TpaCode = DdlTpa.SelectedValue.Trim();
           }
           if (DdlInsurance.SelectedIndex > 0)
           {
               InsCode = DdlInsurance.SelectedValue.Trim();
           }

           ViewState["btntype"] = "AgentMIS";
           Lblmsg.Text = "Agent MIS";
           GridView1.Visible = false;
           GridView2.Visible = false;
           GridView3.Visible = false;
           GridView5.Visible = false;
           GridView6.Visible = false;
           string entitycode = Session["entitycode"].ToString();
           string entitytype = Session["entitytype"].ToString();
           globalDataTable = new DataTable();
           globalDataTable = new PayerNewAgentBAL().GenerateAgentMIS(entitycode, entitytype, BranchZone, BranchCode, PolicyType, MembType, status, TpaCode, InsCode);
           ViewState["Exceldt"] = globalDataTable;
           GridView4.DataSource = globalDataTable;
           GridView4.DataBind();
           if (globalDataTable.Rows.Count < 1)
           {
               Lblmsg.Text = "There is no Item to Show !!";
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
       finally
       {
           if (globalDataTable != null) globalDataTable.Dispose();
       }

    }

    protected void Btnpolicy_Click(object sender, EventArgs e)
    {
        DataTable globalDataTable = null;
        try
        {
            TabStats.Visible = false;
            string age1 = "";
            string age2 = "";
            if (DDLAgeGroup.SelectedIndex > 0)
            {
                string agebetween = DDLAgeGroup.SelectedValue.Trim();
                char[] splitter = { '-' };
                string[] arInfo = agebetween.Split(splitter);
                for (int x = 0; x < arInfo.Length; x++)
                {
                    age1 = arInfo[0].ToString();
                    age2 = arInfo[1].ToString();
                }
            }

            string entitycode = Session["entitycode"].ToString();
            string entitytype = Session["entitytype"].ToString();

            string Age1 = "";
            string Age2 = "";
            string FamilyType = "";
            string CardType = "";
            string GroupID = "";
            string BranchZone = "";
            string BranchCode = "";
            string PolicyType = "";
            string Corporate = "";
            string MembType = "";
            string status = "";
            string Village = "";
            string District = "";
            string Gender = "";
            string TpaCode = "";
            string InsCode = "";
            string AgentCode = "";

            if (DDLtpaZone.SelectedIndex > 0)
            {
                BranchZone = DDLtpaZone.SelectedItem.Text.Trim();
            }
            if (DropDownList1.SelectedIndex > 0)
            {
                BranchCode = DropDownList1.SelectedValue.Trim();
            }
            if (DropDownList3.SelectedIndex > 0)
            {
                PolicyType = DropDownList3.SelectedValue.Trim();
            }
            if (DropDownList4.SelectedIndex > 0)
            {
                Corporate = DropDownList4.SelectedValue.Trim();
            }
            if (MemberTypeDDL.SelectedIndex > 0)
            {
                MembType = MemberTypeDDL.SelectedItem.Text.Trim();
            }
            if (statusDDL.SelectedIndex > 0)
            {
                status = statusDDL.SelectedItem.Text.Trim();
            }
            if (DdlVillage.SelectedIndex > 0)
            {
                Village = DdlVillage.SelectedItem.Text.Trim();
            }
            if (DdlDistrict.SelectedIndex > 0)
            {
                District = DdlDistrict.SelectedItem.Text.Trim();
            }
            if (DDLGender.SelectedIndex > 0)
            {
                Gender = DDLGender.SelectedItem.Text.Trim();
            }
            if (DdlTpa.SelectedIndex > 0)
            {
                TpaCode = DdlTpa.SelectedValue.Trim();
            }
            if (DdlInsurance.SelectedIndex > 0)
            {
                InsCode = DdlInsurance.SelectedValue.Trim();
            }
            if (DDLAgent.SelectedIndex > 0)
            {
                AgentCode = DDLAgent.SelectedValue.Trim();
            }

            if (DDLAgeGroup.SelectedIndex > 0)
            {
                Age1 = age1;
                Age2 = age2;
            }
            if (DdlFamilyType.SelectedIndex > 0)
            {
                FamilyType = DdlFamilyType.SelectedItem.Text.Trim();
            }
            if (DdlCardType.SelectedIndex > 0)
            {
                CardType = DdlCardType.SelectedItem.Text.Trim();
            }
            if (DdlGroupDivision.SelectedIndex > 0)
            {
                GroupID = DdlGroupDivision.SelectedValue.Trim();
            }
            ViewState["btntype"] = "PolicyMIS";
            Lblmsg.Text = "Policy MIS";
            TabStats.Visible = false;
            GridView1.Visible = false;
            GridView2.Visible = true;
            GridView3.Visible = false;
            GridView4.Visible = false;
            GridView5.Visible = false;
            GridView6.Visible = false;
            GVRelation.Visible = false;
            GVPolicyFamilyMIS.Visible = false;
            globalDataTable = new PolicyBAL().GeneratePolicyMIS(entitycode, entitytype, Age1, Age2, Gender, FamilyType, CardType, GroupID, BranchZone, BranchCode, PolicyType, Corporate, MembType, status, Village, District, TpaCode, InsCode, AgentCode);
            ViewState["Exceldt"] = globalDataTable;
            GridView2.DataSource = globalDataTable;
            GridView2.DataBind();
            if (globalDataTable.Rows.Count < 1)
            {
                Lblmsg.Text = "There is no Item to Show !!";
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
        finally
        {
            if (globalDataTable != null) globalDataTable.Dispose();
        }
    }

    protected void btncorporate_Click(object sender, EventArgs e)
    {
        try
        {
        //DataTable globalDataTable = new DataTable();
        //OracleCommand cmd = null;
        //TabStats.Visible = false;
        //GridView1.Visible = false;
        //GridView2.Visible = false;
        //GridView3.Visible = false;
        //GridView4.Visible = false;
        //GridView5.Visible = true;
        //GridView6.Visible = false;
        //GVRelation.Visible = false;
        //GVPolicyFamilyMIS.Visible = false;
        //OracleDataAdapter dataAdapter = null;
        //string condition1 = "";
        //string age1 = "";
        //string age2 = "";
        //if (DDLAgeGroup.SelectedIndex > 0)
        //{
        //    string agebetween = DDLAgeGroup.SelectedValue.Trim();
        //    char[] splitter = { '-' };
        //    string[] arInfo = agebetween.Split(splitter);
        //    for (int x = 0; x < arInfo.Length; x++)
        //    {
        //        age1 = arInfo[0].ToString();
        //        age2 = arInfo[1].ToString();
        //    }
        //}
        //if (DDLAgeGroup.SelectedIndex > 0)
        //{
        //    condition1 += " AND agegroup between ''||:age1||'' and ''||:age2||'' ";
        //}
        //if (DdlFamilyType.SelectedIndex > 0)
        //{
        //    condition1 += " AND b.familytype=:FAMILYTYPE";
        //}
        //if (DdlCardType.SelectedIndex > 0)
        //{
        //    condition1 += " AND b.cardtype=:CARDTYPE";
        //}
        //if (DdlGroupDivision.SelectedIndex > 0)
        //{
        //    condition1 += " AND b.GROUPID=:vGROUPID";
        //}
       
        //    ViewState["btntype"] = "CorporateMIS";
        //    Lblmsg.Text = "Corporate MIS";
        //    GridView1.Visible = false;
        //    GridView2.Visible = false;
        //    GridView3.Visible = false;
        //    GridView4.Visible = false;
        //    GridView6.Visible = false;
        //    string entitycode = Session["entitycode"].ToString();
        //    string condition = FindConditionQuery();

        //    string entitytype = Session["entitytype"].ToString();
        //    switch (entitytype)
        //    {
        //        case "T":
        //            commonquery = @"SELECT INSCOMPCODE,inscompname,(Active+Inactive)COUNT,Active,Inactive,POLICYPREMIUM,NVL(CLAIMAMT,'0')CLAIMAMT FROM(SELECT INSCOMPCODE,inscompname,NVL((POLICYPREMIUM+POLICYPREMIUM1),'0')POLICYPREMIUM,NVL(Active,'0')Active,NVL(Inactive,'0')Inactive FROM MASTERINSURANCECOMPANY ab " +
        //               "LEFT OUTER JOIN(SELECT CORPORATE,MAX(MEMBERID)MEMBERID,MAX(POLICYNO)POLICYNO,MAX(entitycode)entitycode,NVL(SUM(POLICYPREMIUM),'0')POLICYPREMIUM,NVL(SUM(POLICYPREMIUM1),'0')POLICYPREMIUM1,SUM(Active)Active,SUM(Inactive)Inactive FROM " +
        //               "(SELECT a.*,b.familytype,b.cardtype,b.groupid,b.groupname FROM(SELECT CORPORATE,a.MEMBERID,POLICYNO,entitycode,DECODE(status,'Active',POLICYPREMIUM,'0')POLICYPREMIUM,DECODE(status,'Inactive',POLICYPREMIUM,'0')POLICYPREMIUM1,DECODE(status,'Active','1','0')Active,DECODE(status,'Inactive','1','0')Inactive,GENDER,AGE,(CASE WHEN INSTR(trim(age),'Years',1)='4' THEN REPLACE(REPLACE(REPLACE(age,'Years',''),'Days',''),'Months','') ELSE CASE WHEN INSTR(trim(age),'Years',1)='3' THEN '0' || REPLACE(REPLACE(REPLACE(age,'Years',''),'Days',''),'Months','') ELSE CASE WHEN INSTR(trim(age),'Years',1)='0' THEN '0' END END END)agegroup FROM PAYER_MEMBDEMOGRAPHIC a, PAYER_MEMBPOLICY b WHERE a.MEMBERID=b.MEMBERID  AND membtype='Corporate' AND a.ENTITYCODE=:ventitycode " + condition + " AND corporate IS NOT NULL)a " +
        //               "LEFT OUTER JOIN PAYER_MEMEBRPOLICY_INFO b ON( a.entitycode=b.entitycode AND a.POLICYNO=b.POLICYNO ) WHERE a.MEMBERID IS NOT NULL " + condition1 + ")GROUP BY CORPORATE)bc ON(ab.INSCOMPCODE=bc.CORPORATE) WHERE active>0 OR inactive>0)s " +
        //               "LEFT OUTER JOIN(SELECT a.corporate,SUM(CLAIMAMT) CLAIMAMT FROM  PAYER_MEMBPOLICY a ,(SELECT PR_TPAID,SUM(CLAIMAMT) CLAIMAMT FROM (SELECT a.REFNO,PR_TPAID,CLAIMAPPAMOUNT CLAIMAMT FROM PATIENTINFODETAILS a,TPADETAILS b,HOSPDETAILS c WHERE a.refno=b.refno AND a.refno=c.refno UNION SELECT REFNO,PR_TPAID,TOTALAPPAMOUNT  CLAIMAMT FROM CLAIM_REIMBURSE  WHERE PR_TPACODE=:ventitycode) GROUP BY PR_TPAID)b WHERE a.memberid=b.PR_TPAID AND a.membtype='Corporate' AND corporate IS NOT NULL GROUP BY a.corporate)t ON(s.INSCOMPCODE=t.corporate) ORDER BY inscompname ASC ";

        //            break;
        //        case "I":
        //            commonquery = @"SELECT INSCOMPCODE,inscompname,(Active+Inactive)COUNT,Active,Inactive,POLICYPREMIUM,NVL(CLAIMAMT,'0')CLAIMAMT FROM(SELECT INSCOMPCODE,inscompname,NVL((POLICYPREMIUM+POLICYPREMIUM1),'0')POLICYPREMIUM,NVL(Active,'0')Active,NVL(Inactive,'0')Inactive FROM MASTERINSURANCECOMPANY ab " +
        //               "LEFT OUTER JOIN(SELECT CORPORATE,MAX(MEMBERID)MEMBERID,MAX(POLICYNO)POLICYNO,MAX(entitycode)entitycode,NVL(SUM(POLICYPREMIUM),'0')POLICYPREMIUM,NVL(SUM(POLICYPREMIUM1),'0')POLICYPREMIUM1,SUM(Active)Active,SUM(Inactive)Inactive FROM " +
        //               "(SELECT a.*,b.familytype,b.cardtype,b.groupid,b.groupname FROM(SELECT CORPORATE,a.MEMBERID,POLICYNO,entitycode,DECODE(status,'Active',POLICYPREMIUM,'0')POLICYPREMIUM,DECODE(status,'Inactive',POLICYPREMIUM,'0')POLICYPREMIUM1,DECODE(status,'Active','1','0')Active,DECODE(status,'Inactive','1','0')Inactive,GENDER,AGE,(CASE WHEN INSTR(trim(age),'Years',1)='4' THEN REPLACE(REPLACE(REPLACE(age,'Years',''),'Days',''),'Months','') ELSE CASE WHEN INSTR(trim(age),'Years',1)='3' THEN '0' || REPLACE(REPLACE(REPLACE(age,'Years',''),'Days',''),'Months','') ELSE CASE WHEN INSTR(trim(age),'Years',1)='0' THEN '0' END END END)agegroup,INSCOMPCODE FROM PAYER_MEMBDEMOGRAPHIC a, PAYER_MEMBPOLICY b WHERE a.MEMBERID=b.MEMBERID  AND membtype='Corporate' AND INSCOMPCODE=:ventitycode " + condition + " AND corporate IS NOT NULL)a " +
        //               "LEFT OUTER JOIN PAYER_MEMEBRPOLICY_INFO b ON( a.entitycode=b.entitycode AND a.POLICYNO=b.POLICYNO ) WHERE a.MEMBERID IS NOT NULL " + condition1 + ")GROUP BY CORPORATE)bc ON(ab.INSCOMPCODE=bc.CORPORATE) WHERE active>0 OR inactive>0)s " +
        //               "LEFT OUTER JOIN(SELECT a.corporate,SUM(CLAIMAMT) CLAIMAMT FROM  PAYER_MEMBPOLICY a ,(SELECT PR_TPAID,SUM(CLAIMAMT) CLAIMAMT FROM (SELECT a.REFNO,PR_TPAID,CLAIMAPPAMOUNT CLAIMAMT FROM PATIENTINFODETAILS a,TPADETAILS b,HOSPDETAILS c WHERE a.refno=b.refno AND a.refno=c.refno UNION SELECT REFNO,PR_TPAID,TOTALAPPAMOUNT  CLAIMAMT FROM CLAIM_REIMBURSE  WHERE PR_INSCOMP=:ventitycode) GROUP BY PR_TPAID)b WHERE a.memberid=b.PR_TPAID AND a.membtype='Corporate' AND corporate IS NOT NULL GROUP BY a.corporate)t ON(s.INSCOMPCODE=t.corporate) ORDER BY inscompname ASC ";

        //            break;
        //    }
        //    cmd = new OracleCommand(commonquery, conn);
        //    cmd.Parameters.AddWithValue("@entitycode", entitycode);
        //    if (DDLtpaZone.SelectedIndex > 0)
        //    {
        //        cmd.Parameters.AddWithValue("@BRANCHZONE", DDLtpaZone.SelectedItem.Text.Trim());
        //    }
        //    if (DropDownList1.SelectedIndex > 0)
        //    {
        //        cmd.Parameters.AddWithValue("@vBRANCHCODE", DropDownList1.SelectedValue.Trim());
        //    }
        //    if (DropDownList3.SelectedIndex > 0)
        //    {
        //        cmd.Parameters.AddWithValue("@POLICYTYPE", DropDownList3.SelectedValue.Trim());
        //    }
        //    if (DropDownList4.SelectedIndex > 0)
        //    {
        //        cmd.Parameters.AddWithValue("@vCORPORATE", DropDownList4.SelectedValue.Trim());
        //    }
        //    if (MemberTypeDDL.SelectedIndex > 0)
        //    {
        //        cmd.Parameters.AddWithValue("@MEMBTYPE", MemberTypeDDL.SelectedItem.Text.Trim());
        //    }
        //    if (statusDDL.SelectedIndex > 0)
        //    {
        //        cmd.Parameters.AddWithValue("@STATUS", statusDDL.SelectedItem.Text.Trim());
        //    }
        //    if (DdlVillage.SelectedIndex > 0)
        //    {
        //        cmd.Parameters.AddWithValue("@VILLAGE", DdlVillage.SelectedItem.Text.Trim());
        //    }
        //    if (DdlDistrict.SelectedIndex > 0)
        //    {
        //        cmd.Parameters.AddWithValue("@DISTRICT", DdlDistrict.SelectedItem.Text.Trim());
        //    }
        //    if (DDLGender.SelectedIndex > 0)
        //    {
        //        cmd.Parameters.AddWithValue("@vGENDER", DDLGender.SelectedItem.Text.Trim());
        //    }
        //    if (DdlTpa.SelectedIndex > 0)
        //    {
        //        cmd.Parameters.AddWithValue("@vtpacode", DdlTpa.SelectedValue.Trim());
        //    }
        //    if (DdlInsurance.SelectedIndex > 0)
        //    {
        //        cmd.Parameters.AddWithValue("@vinscode", DdlInsurance.SelectedValue.Trim());
        //    }
        //    if (DDLAgent.SelectedIndex > 0)
        //    {
        //        cmd.Parameters.AddWithValue("@vAGENTCODE", DDLAgent.SelectedValue.Trim());
        //    }
        //    if (DDLAgeGroup.SelectedIndex > 0)
        //    {
        //        cmd.Parameters.AddWithValue("@vage1", age1);
        //        cmd.Parameters.AddWithValue("@vage2", age2);
        //    }
        //    if (DdlFamilyType.SelectedIndex > 0)
        //    {
        //        cmd.Parameters.AddWithValue("@FAMILYTYPE", DdlFamilyType.SelectedItem.Text.Trim());
        //    }
        //    if (DdlCardType.SelectedIndex > 0)
        //    {
        //        cmd.Parameters.AddWithValue("@CARDTYPE", DdlCardType.SelectedItem.Text.Trim());
        //    }
        //    if (DdlGroupDivision.SelectedIndex > 0)
        //    {
        //        cmd.Parameters.AddWithValue("@vGROUPID", DdlGroupDivision.SelectedValue.Trim());
        //    }
        //    dataAdapter = new OracleDataAdapter(cmd);
        //    dataAdapter.Fill(globalDataTable);
        //    ViewState["Exceldt"] = globalDataTable;
        //    GridView5.DataSource = globalDataTable;
        //    GridView5.DataBind();
        //    if (globalDataTable.Rows.Count < 1)
        //    {
        //        Lblmsg.Text = "There is no Item to Show !!";
        //    }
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

    protected void BtnRetail_Click(object sender, EventArgs e)
    {
       DataTable globalDataTable = null;
       try
       {

           TabStats.Visible = false;
           string age1 = "";
           string age2 = "";
           if (DDLAgeGroup.SelectedIndex > 0)
           {
               string agebetween = DDLAgeGroup.SelectedValue.Trim();
               char[] splitter = { '-' };
               string[] arInfo = agebetween.Split(splitter);
               for (int x = 0; x < arInfo.Length; x++)
               {
                   age1 = arInfo[0].ToString();
                   age2 = arInfo[1].ToString();
               }
           }
           string Age1 = "";
           string Age2 = "";
           string FamilyType = "";
           string CardType = "";
           string GroupID = "";
           string BranchZone = "";
           string BranchCode = "";
           string PolicyType = "";
           string Corporate = "";
           string MembType = "";
           string status = "";
           string Village = "";
           string District = "";
           string Gender = "";
           string TpaCode = "";
           string InsCode = "";
           string AgentCode = "";

           if (DDLtpaZone.SelectedIndex > 0)
           {
               BranchZone = DDLtpaZone.SelectedItem.Text.Trim();
           }
           if (DropDownList1.SelectedIndex > 0)
           {
               BranchCode = DropDownList1.SelectedValue.Trim();
           }
           if (DropDownList3.SelectedIndex > 0)
           {
               PolicyType = DropDownList3.SelectedValue.Trim();
           }
           if (DropDownList4.SelectedIndex > 0)
           {
               Corporate = DropDownList4.SelectedValue.Trim();
           }
           if (MemberTypeDDL.SelectedIndex > 0)
           {
               MembType = MemberTypeDDL.SelectedItem.Text.Trim();
           }
           if (statusDDL.SelectedIndex > 0)
           {
               status = statusDDL.SelectedItem.Text.Trim();
           }
           if (DdlVillage.SelectedIndex > 0)
           {
               Village = DdlVillage.SelectedItem.Text.Trim();
           }
           if (DdlDistrict.SelectedIndex > 0)
           {
               District = DdlDistrict.SelectedItem.Text.Trim();
           }
           if (DDLGender.SelectedIndex > 0)
           {
               Gender = DDLGender.SelectedItem.Text.Trim();
           }
           if (DdlTpa.SelectedIndex > 0)
           {
               TpaCode = DdlTpa.SelectedValue.Trim();
           }
           if (DdlInsurance.SelectedIndex > 0)
           {
               InsCode = DdlInsurance.SelectedValue.Trim();
           }
           if (DDLAgent.SelectedIndex > 0)
           {
               AgentCode = DDLAgent.SelectedValue.Trim();
           }


           if (DDLAgeGroup.SelectedIndex > 0)
           {
               Age1 = age1;
               Age2 = age2;
           }
           if (DdlFamilyType.SelectedIndex > 0)
           {
               FamilyType = DdlFamilyType.SelectedItem.Text.Trim();
           }
           if (DdlCardType.SelectedIndex > 0)
           {
               CardType = DdlCardType.SelectedItem.Text.Trim();
           }
           if (DdlGroupDivision.SelectedIndex > 0)
           {
               GroupID = DdlGroupDivision.SelectedValue.Trim();
           }

           ViewState["btntype"] = "RetailMIS";
           Lblmsg.Text = "Retail MIS";
           TabStats.Visible = false;
           GridView1.Visible = false;
           GridView2.Visible = false;
           GridView3.Visible = false;
           GridView4.Visible = false;
           GridView5.Visible = false;
           GridView6.Visible = true;
           GVRelation.Visible = false;
           GVPolicyFamilyMIS.Visible = false;
           string entitycode = Session["entitycode"].ToString();
           string entitytype = Session["entitytype"].ToString();
           globalDataTable = new MemberBAL().GenerateRetailMIS(entitycode, entitytype, Age1, Age2, FamilyType, CardType, GroupID, BranchZone, BranchCode, PolicyType, Corporate, MembType, status, Village, District, Gender, TpaCode, InsCode, AgentCode);
           ViewState["Exceldt"] = globalDataTable;
           GridView6.DataSource = globalDataTable;
           GridView6.DataBind();
           if (globalDataTable.Rows.Count < 1)
           {
               Lblmsg.Text = "There is no Item to Show !!";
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
       finally
       {
          if(globalDataTable!=null) globalDataTable.Dispose();
       }
    }

    protected void ExcelImageBtn_Click(object sender, EventArgs e)
    {
        DataTable oDt = new DataTable();
        DataTable soDt = new DataTable();
        try
        {
            InsertMIS_DownoloadTrail();
            string btntype = Convert.ToString(ViewState["btntype"]);
            if ((ViewState["btntype"].ToString().Trim()) == "MemberMIS")
            {
                string cachekey = "payerMIS_" + Session.SessionID;
                if (Cache[cachekey] == null)
                {
                    GenerateSearchReport();
                }
                soDt = (DataTable)Cache[cachekey];
                oDt = soDt.Copy();
                oDt.Columns["MEMBERID"].ColumnName = "Member Id";
                oDt.Columns["MEMBERNAME"].ColumnName = "Member";
                oDt.Columns["GENDER"].ColumnName = "Gender";
                oDt.Columns["MEMBTYPE"].ColumnName = "Member Type";
                oDt.Columns["MEMB_MOB"].ColumnName = "Mobile";
                oDt.Columns["BRANCHNAME"].ColumnName = "Payer Branch";
                oDt.Columns["AGENTNAME"].ColumnName = "Agent";
                oDt.Columns["POLICYPREMIUM"].ColumnName = "Premium Amt.";
                oDt.Columns["claimamount"].ColumnName = "Total Claimed Amt.";
                oDt.Columns["POLICY_CLOSEDATE"].ColumnName = "Last Premium Date";
                oDt.Columns["NEXTPREMDATE"].ColumnName = "Next Premium Date";
                oDt.Columns["POLICYTYPE"].ColumnName = "Policy Type";
                oDt.Columns["MEMB_VILLAGE"].ColumnName = "Village";
                oDt.Columns["MEMB_DISTRICT"].ColumnName = "District";
                oDt.Columns["FAMILYTYPE"].ColumnName = "Family Type";
                oDt.Columns["CARDTYPE"].ColumnName = "Card Type";
                oDt.Columns["STATUS"].ColumnName = "Status";
                oDt.Columns["AGE"].ColumnName = "Age";
                oDt.Columns["BRANCHZONE"].ColumnName = "Zone";
                oDt.Columns["GROUPNAME"].ColumnName = "Group/Division";
                oDt.Columns.Remove("dateorder1");
                oDt.Columns.Remove("ENTITYCODE");
                oDt.Columns.Remove("POLICYNO");
                oDt.Columns.Remove("AGEGROUP");
                oDt.Columns.Remove("GROUPID");

                if (oDt.Columns.Contains("CASHLESSCOUNT"))
                {
                    oDt.Columns["CASHLESSCOUNT"].ColumnName = "# Cashless";
                }
                if (oDt.Columns.Contains("IPCOUNT"))
                {
                    oDt.Columns["IPCOUNT"].ColumnName = "# IP Claims";
                }
                if (oDt.Columns.Contains("IPCOUNT"))
                {
                    oDt.Columns["0PCOUNT"].ColumnName = "# 0P Claims";
                }
                if (oDt.Columns.Contains("SPCOUNT"))
                {
                    oDt.Columns["SPCOUNT"].ColumnName = "# SP Claims";
                }
                if (oDt.Columns.Contains("TOTALCLAIMS"))
                {
                    oDt.Columns["TOTALCLAIMS"].ColumnName = "Total Claims";
                }
                if (oDt.Columns.Contains("TOTALREIMBCOUNT"))
                {
                    oDt.Columns.Remove("TOTALREIMBCOUNT");
                }
                if (oDt.Columns.Contains("TOTALREIMBAMOUNT"))
                {
                    oDt.Columns.Remove("TOTALREIMBAMOUNT");
                }

                if (oDt.Columns.Contains("IPAMOUNT"))
                {
                    oDt.Columns["IPAMOUNT"].ColumnName = "IP Claim Amt.";
                }
                if (oDt.Columns.Contains("OPAMOUNT"))
                {
                    oDt.Columns["OPAMOUNT"].ColumnName = "OP Claim Amt.";
                }
                if (oDt.Columns.Contains("SPAMOUNT"))
                {
                    oDt.Columns["SPAMOUNT"].ColumnName = "SP Claim Amt.";
                }


            }
            if ((ViewState["btntype"].ToString().Trim()) == "PolicyFamilyMIS")
            {
                string cachekey1 = "payerMISPolicyFamily_" + Session.SessionID;
                if (Cache[cachekey1] == null)
                {
                    GeneratePolicyFamilyMIS();
                }
                soDt = (DataTable)Cache[cachekey1];
                oDt = soDt.Copy();
                oDt.Columns["POLICYNO"].ColumnName = "Policy No.";
                oDt.Columns["POLICYTYPE"].ColumnName = "Policy Type";
                oDt.Columns["MEMBTYPE"].ColumnName = "Member Type";
                oDt.Columns["BRANCHZONE"].ColumnName = "Zone";
                oDt.Columns["BRANCHNAME"].ColumnName = "Payer Branch";
                oDt.Columns["AGENTNAME"].ColumnName = "Agent";
                oDt.Columns["POLICYPREMIUM"].ColumnName = "Premium Amt.";
                oDt.Columns["claimamount"].ColumnName = "Claimed Amt.";
                oDt.Columns["POLICY_SDATE"].ColumnName = "Policy Start Date";
                oDt.Columns["POLICY_CLOSEDATE"].ColumnName = "Policy Close Date";
                oDt.Columns["NEXTPREMDATE"].ColumnName = "Next Premium Date";
                oDt.Columns["MEMB_DISTRICT"].ColumnName = "District";
                oDt.Columns["MEMB_VILLAGE"].ColumnName = "Village";
                oDt.Columns["familytype"].ColumnName = "Family Type";
                oDt.Columns["cardtype"].ColumnName = "Card Type";
                oDt.Columns["groupname"].ColumnName = "Group/Division";
                oDt.Columns.Remove("GROUPID");
            }
            if ((ViewState["btntype"].ToString().Trim()) == "BranchMIS")
            {
                soDt = (DataTable)ViewState["Exceldt"];
                oDt = soDt.Copy();
                oDt.Columns["BRANCHZONE"].ColumnName = "Zone";
                oDt.Columns["BRANCHNAME"].ColumnName = "Branch";
                oDt.Columns["COUNT"].ColumnName = "#Members";
                oDt.Columns["POLICYPREMIUM"].ColumnName = "Total Premium Amt.";
                oDt.Columns["CLAIMAMT"].ColumnName = "Total Claim Amt.";
                oDt.Columns["ACTIVEMEMBERS"].ColumnName = "#Active Members";
                oDt.Columns["AGENTS"].ColumnName = "#Agents";
                oDt.Columns["ACTIVEAGENTS"].ColumnName = "#Active Agents";
                oDt.Columns.Remove("ENTITYCODE");
                oDt.Columns.Remove("BRANCHCODE");
            }
            if ((ViewState["btntype"].ToString().Trim()) == "AgentMIS")
            {
                soDt = (DataTable)ViewState["Exceldt"];
                oDt = soDt.Copy();
                oDt.Columns["COUNT"].ColumnName = "#Members";
                oDt.Columns["POLICYPREMIUM"].ColumnName = "Total Premium Amt.";
                oDt.Columns["CLAIMAMT"].ColumnName = "Total Claim Amt.";
                oDt.Columns["INACTIVE"].ColumnName = "#InActive Members";
                oDt.Columns["ACTIVE"].ColumnName = "#Active Members";
                oDt.Columns["AGENTSTATUS"].ColumnName = "Status";
                oDt.Columns.Remove("AGENTCODE");
            }
            if ((ViewState["btntype"].ToString().Trim()) == "PolicyMIS")
            {
                soDt = (DataTable)ViewState["Exceldt"];
                oDt = soDt.Copy();
                oDt.Columns["COUNT"].ColumnName = "#Members";
                oDt.Columns["POLICYPREMIUM"].ColumnName = "Total Premium Amt.";
                oDt.Columns["CLAIMAMT"].ColumnName = "Total Claim Amt.";
                oDt.Columns["INACTIVE"].ColumnName = "#InActive Members";
                oDt.Columns["ACTIVE"].ColumnName = "#Active Members";
                oDt.Columns["POLICYTYPE"].ColumnName = "Policy";
                oDt.Columns["BRANCHZONE"].ColumnName = "Zone";
            }
            if ((ViewState["btntype"].ToString().Trim()) == "CorporateMIS")
            {
                soDt = (DataTable)ViewState["Exceldt"];
                oDt = soDt.Copy();
                oDt.Columns["inscompname"].ColumnName = "Corporate";
                oDt.Columns["COUNT"].ColumnName = "#Members";
                oDt.Columns["POLICYPREMIUM"].ColumnName = "Total Premium Amt.";
                oDt.Columns["CLAIMAMT"].ColumnName = "Total Claim Amt.";
                oDt.Columns["INACTIVE"].ColumnName = "#InActive Members";
                oDt.Columns["ACTIVE"].ColumnName = "#Active Members";
                oDt.Columns.Remove("INSCOMPCODE");
            }
            if ((ViewState["btntype"].ToString().Trim()) == "RetailMIS")
            {
                soDt = (DataTable)ViewState["Exceldt"];
                oDt = soDt.Copy();
                oDt.Columns["COUNT"].ColumnName = "#Retail Members";
                oDt.Columns["CORPORATE"].ColumnName = "Zone";
                oDt.Columns["POLICYPREMIUM"].ColumnName = "Total Premium Amt.";
                oDt.Columns["CLAIMAMT"].ColumnName = "Total Claim Amt.";
                oDt.Columns["INACTIVE"].ColumnName = "#InActive Members";
                oDt.Columns["ACTIVE"].ColumnName = "#Active Members";
            }
            if ((ViewState["btntype"].ToString().Trim()) == "RelationMIS")
            {
                soDt = (DataTable)ViewState["Exceldt"];
                oDt = soDt.Copy();
                oDt.Columns["RELATION"].ColumnName = "Relation";
                oDt.Columns["TOTAL"].ColumnName = "#Total Members";
                oDt.Columns["ActiveMEM"].ColumnName = "#Active Members";
                oDt.Columns["InActiveMEM"].ColumnName = "#InActive Members";
            }
            string strBody =new HelperBAL().DataTable2ExcelString(oDt);
            Response.AppendHeader("Content-Type", "application/vnd.ms-excel");
            Response.AppendHeader("Content-disposition", "attachment; filename=PayerMISReport.xls");
            Response.Write(strBody);
            
            //Response.End();
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception.  !!" + ex.ToString();
        }
        finally
        {
            if(oDt != null) oDt.Dispose();
            if(soDt != null) soDt.Dispose();
        }
    }

    protected void BtnStatistics_Click(object sender, EventArgs e)
    {
        DataSet ds = new DataSet();
        try
        {
            TabStats.Visible = true;
            GridView1.Visible = false;
            GridView2.Visible = false;
            GridView3.Visible = false;
            GridView4.Visible = false;
            GridView5.Visible = false;
            GridView6.Visible = false;
            GVRelation.Visible = false;
            GVPolicyFamilyMIS.Visible = false;

            string entitytype = Session["entitytype"].ToString();
            string entitycode = Session["entitycode"].ToString();
            ds = new ClaimsBAL().GenerateClaimsStatics(entitycode, entitytype);
            LblAvgPremium.Text = ds.Tables["dt"].Rows[0].ItemArray.GetValue(0).ToString();
            LblAvgSumAssured.Text = ds.Tables["dt1"].Rows[0].ItemArray.GetValue(0).ToString();
            LblAvgPremiumPerLakh.Text = ds.Tables["dt2"].Rows[0].ItemArray.GetValue(0).ToString();

            LblIncRatioTot.Text = ds.Tables["dt3"].Rows[0].ItemArray.GetValue(0).ToString();
            LblIncRatioCashless.Text = ds.Tables["dt3"].Rows[0].ItemArray.GetValue(1).ToString();
            LblIncRatioReImb.Text = ds.Tables["dt3"].Rows[0].ItemArray.GetValue(2).ToString();

            LblClaimRatioTot.Text = ds.Tables["dt3"].Rows[0].ItemArray.GetValue(3).ToString();
            LblClaimRatioCashless.Text = ds.Tables["dt3"].Rows[0].ItemArray.GetValue(4).ToString();
            LblClaimRatioReImb.Text = ds.Tables["dt3"].Rows[0].ItemArray.GetValue(5).ToString();

            LblAvgClaimValTot.Text = ds.Tables["dt3"].Rows[0].ItemArray.GetValue(6).ToString();
            LblAvgClaimValCashless.Text = ds.Tables["dt3"].Rows[0].ItemArray.GetValue(7).ToString();
            LblAvgClaimValReImb.Text = ds.Tables["dt3"].Rows[0].ItemArray.GetValue(8).ToString();
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception.  !!" + ex.ToString();
        }
        finally
        {
            if (ds != null) ds.Dispose();
        }
    }

    protected void BtnRelationMIS_Click(object sender, EventArgs e)
    {
        DataTable dt = null;
        try
        {
            string entitycode = Session["entitycode"].ToString();
            string entitytype = Session["entitytype"].ToString();
            string Age1 = "";
            string Age2 = "";
            string FamilyType = "";
            string CardType = "";
            string GroupID = "";
            string BranchZone = "";
            string BranchCode = "";
            string PolicyType = "";
            string Corporate = "";
            string MembType = "";
            string status = "";
            string Village = "";
            string District = "";
            string Gender = "";
            string TpaCode = "";
            string InsCode = "";
            string AgentCode = "";
            string age1 = "";
            string age2 = "";
            if (DDLAgeGroup.SelectedIndex > 0)
            {
                string agebetween = DDLAgeGroup.SelectedValue.Trim();
                char[] splitter = { '-' };
                string[] arInfo = agebetween.Split(splitter);
                for (int x = 0; x < arInfo.Length; x++)
                {
                    age1 = arInfo[0].ToString();
                    age2 = arInfo[1].ToString();
                }
            }

            if (DDLAgeGroup.SelectedIndex > 0)
            {
                Age1 = age1;
                Age2 = age2;
            }
            if (DdlFamilyType.SelectedIndex > 0)
            {
                FamilyType = DdlFamilyType.SelectedItem.Text.Trim();
            }
            if (DdlCardType.SelectedIndex > 0)
            {
                CardType = DdlCardType.SelectedItem.Text.Trim();
            }
            if (DdlGroupDivision.SelectedIndex > 0)
            {
                GroupID = DdlGroupDivision.SelectedValue.Trim();
            }

            if (DDLtpaZone.SelectedIndex > 0)
            {
                BranchZone = DDLtpaZone.SelectedItem.Text.Trim();
            }
            if (DropDownList1.SelectedIndex > 0)
            {
                BranchCode = DropDownList1.SelectedValue.Trim();
            }
            if (DropDownList3.SelectedIndex > 0)
            {
                PolicyType = DropDownList3.SelectedValue.Trim();
            }
            if (DropDownList4.SelectedIndex > 0)
            {
                Corporate = DropDownList4.SelectedValue.Trim();
            }
            if (MemberTypeDDL.SelectedIndex > 0)
            {
                MembType = MemberTypeDDL.SelectedItem.Text.Trim();
            }
            if (statusDDL.SelectedIndex > 0)
            {
                status = statusDDL.SelectedItem.Text.Trim();
            }
            if (DdlVillage.SelectedIndex > 0)
            {
                Village = DdlVillage.SelectedItem.Text.Trim();
            }
            if (DdlDistrict.SelectedIndex > 0)
            {
                District = DdlDistrict.SelectedItem.Text.Trim();
            }
            if (DDLGender.SelectedIndex > 0)
            {
                Gender = DDLGender.SelectedItem.Text.Trim();
            }
            if (DdlTpa.SelectedIndex > 0)
            {
                TpaCode = DdlTpa.SelectedValue.Trim();
            }
            if (DdlInsurance.SelectedIndex > 0)
            {
                InsCode = DdlInsurance.SelectedValue.Trim();
            }
            if (DDLAgent.SelectedIndex > 0)
            {
                AgentCode = DDLAgent.SelectedValue.Trim();
            }

            ViewState["btntype"] = "RelationMIS";
            Lblmsg.Text = "Relation MIS";
            TabStats.Visible = false;
            GridView1.Visible = false;
            GridView2.Visible = false;
            GridView3.Visible = false;
            GridView4.Visible = false;
            GridView5.Visible = false;
            GridView6.Visible = false;
            GVPolicyFamilyMIS.Visible = false;
            GVRelation.Visible = true;
            dt = new MemberBAL().GenerateRelationMIS(entitycode, entitytype, Age1, Age2, FamilyType, CardType, GroupID, BranchZone, BranchCode, PolicyType, Corporate, MembType, status, Village, District, Gender, TpaCode, InsCode, AgentCode);
            ViewState["Exceldt"] = dt;
            GVRelation.DataSource = dt;
            GVRelation.DataBind();

            if (dt.Rows.Count < 1)
            {
                Lblmsg.Text = "There is no Item to Show !!";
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
        finally
        {
            if (dt != null) dt.Dispose();
        }
    }

    protected void BtnPolicyFamilyMIS_Click(object sender, EventArgs e)
    {
        try
        {
            GeneratePolicyFamilyMIS();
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

    protected void GVPolicyFamilyMIS_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        try
        {
            string cachekey = "payerMISPolicyFamily_" + Session.SessionID;
            if (Cache[cachekey] == null)
            {
                GeneratePolicyFamilyMIS();
            }
            GVPolicyFamilyMIS.PageIndex = e.NewPageIndex;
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
    {
        DataTable zonedt = null;
        try
        {
            string entitycode = Session["entitycode"].ToString();
            if (Cache["AffZone"] == null)
            {
                new ZoneBAL().GetAffZone();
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
                    Application["TPAZONE"] = new ZoneBAL().GetTPAZone();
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
        }
    }

    private void FillBranch()
    {
        DataTable branchdt = null;
        DataTable newdt = null;
        try
        {
            DropDownList1.Items.Clear();
            string branchzone = DDLtpaZone.SelectedItem.Text;
            string entitycode = Convert.ToString(Session["entitycode"]);
            string cachekey = entitycode + "_PayerBranches";
            if (Cache[cachekey] == null)
            {
                new PayerBranchBAL().GetPayerBranches(entitycode);
            }
            branchdt = (DataTable)Cache[cachekey];
            if (branchdt != null)
            {
                DataRow[] newrow = branchdt.Select("BRANCH_ZONE='" + branchzone + "'");
                newdt = branchdt.Clone();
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
            if (newdt != null) newdt.Dispose();
        }
    }

    private void FillPolicy()
    {
        DataTable branchdt = null;
        try
        {
            DropDownList3.Items.Clear();
            string entitycode = Convert.ToString(Session["entitycode"]);
            string cachekey = entitycode + "_PayerPolicy";
            if (Cache[cachekey] == null)
            {
                new PolicyBAL().GetPayerPolicy();
            }
            branchdt = (DataTable)Cache[cachekey];
            if (branchdt != null)
            {
                DropDownList3.DataSource = branchdt;
                DropDownList3.DataValueField = branchdt.Columns["POLICYID"].ToString();
                DropDownList3.DataTextField = branchdt.Columns["POLICYNAME"].ToString();
                DropDownList3.DataBind();
            }
            DropDownList3.Items.Insert(0, "Select Policy");
            DropDownList3.Items[0].Value = "0";
        }
        finally
        {
            if (branchdt != null) branchdt.Dispose();
        }
    }

    //private void FillCorporate()
    //{
    //    //DataTable dt = (DataTable)new NewEntityBAL().GetALLCorporate();

    //    //DropDownList4.DataSource = dt;
    //    //DropDownList4.DataValueField = dt.Columns[0].ToString();
    //    //DropDownList4.DataTextField = dt.Columns[1].ToString();
    //    //DropDownList4.DataBind();

    //    //DropDownList4.Items.Insert(0, "Select Corporate");
    //    //DropDownList4.Items[0].Value = "0";
    //}

    private void FillAllInsuranceTpa()
    {
      
        string cachekey = "";
        DataTable dt = null;
        try
        {
            string entitycode = Convert.ToString(Session["entitycode"]);
            string entitytype = Session["entitytype"].ToString();
            string cardtypeenable = "";
            switch (entitytype)
            {
                case "I":
                    DdlInsurance.Visible = false;
                    lblInsurance.Visible = false;
                    cachekey = entitycode + "EnablePayerTPAAff";
                    if (Cache[cachekey] == null)
                    {
                        new NewEntityBAL().GetPayerTPAAff(entitycode);
                    }
                    cardtypeenable = Convert.ToString(Cache[cachekey]);
                    if (cardtypeenable == "Y")
                    {
                        cachekey = entitycode + "_PayerTPAAff";
                        if (Cache[cachekey] == null)
                        {
                            new NewEntityBAL().GetPayerTPAAff(entitycode);
                        }
                        dt = (DataTable)Cache[cachekey];
                        if (dt.Rows.Count > 0)
                        {
                            DdlTpa.DataSource = dt;
                            DdlTpa.DataTextField = Convert.ToString(dt.Columns[1]);
                            DdlTpa.DataValueField = Convert.ToString(dt.Columns[0]);
                            DdlTpa.DataBind();
                        }
                    }
                    DdlTpa.Items.Insert(0, "Select TPA");
                    DdlTpa.Items[0].Value = "0";
                    break;
                case "T":
                    DdlTpa.Visible = false;
                    lbltpa.Visible = false;
                    cachekey = entitycode + "EnablePayerInsuranceAff";
                    if (Cache[cachekey] == null)
                    {
                        new NewEntityBAL().GetPayerInsuranceAff(entitycode);
                    }
                    cardtypeenable = Convert.ToString(Cache[cachekey]);
                    if (cardtypeenable == "Y")
                    {
                        cachekey = entitycode + "_PayerInsuranceAff";
                        if (Cache[cachekey] == null)
                        {
                            new NewEntityBAL().GetPayerInsuranceAff(entitycode);
                        }
                        dt = (DataTable)Cache[cachekey];
                        if (dt.Rows.Count > 0)
                        {
                            DdlInsurance.DataSource = dt;
                            DdlInsurance.DataTextField = Convert.ToString(dt.Columns[1]);
                            DdlInsurance.DataValueField = Convert.ToString(dt.Columns[0]);
                            DdlInsurance.DataBind();
                        }
                    }
                    DdlInsurance.Items.Insert(0, "Select Insurance");
                    DdlInsurance.Items[0].Value = "0";
                    break;
            }
        }
        finally
        {
            if (dt != null) dt.Dispose();
        }
    }

    private void GeneratePolicyFamilyMIS()
    {
        string cachekey2 = "payerMIS_" + Session.SessionID;
        if (Cache[cachekey2] != null)
        {
            Cache.Remove(cachekey2);
        }
        Lblmsg.Text = "Policy/Family MIS";
        DataTable globalDataTable = null;
        
        TabStats.Visible = false;
        GridView1.Visible = false;
        GridView2.Visible = false;
        GridView3.Visible = false;
        GridView4.Visible = false;
        GridView5.Visible = false;
        GridView6.Visible = false;
        GVRelation.Visible = false;
        GVPolicyFamilyMIS.Visible = true;
        ViewState["btntype"] = "PolicyFamilyMIS";
        try
        {
            string entitycode =Convert.ToString(Session["entitycode"].ToString());
            string entitytype =Convert.ToString(Session["entitytype"].ToString());

            string FamilyType = "";
            string CardType = "";
            string GroupID = "";
            string BranchZone = "";
            string BranchCode = "";
            string PolicyType = "";
            string MembType = "";
            string Village = "";
            string District = "";
            string TpaCode = "";
            string InsCode = "";
            string AgentCode = "";
            //CultureInfo culture = new CultureInfo("ru-RU");
            string FromDate = "";
            string ToDate = "";

            if (DDLtpaZone.SelectedIndex > 0)
            {
                BranchZone = DDLtpaZone.SelectedItem.Text.Trim();
            }
            if (DropDownList1.SelectedIndex > 0)
            {
                BranchCode = DropDownList1.SelectedValue.Trim();
            }
            if (DropDownList3.SelectedIndex > 0)
            {
                PolicyType = DropDownList3.SelectedValue.Trim();
            }
            
            if (MemberTypeDDL.SelectedIndex > 0)
            {
                MembType = MemberTypeDDL.SelectedItem.Text.Trim();
            }
            
            if (DdlVillage.SelectedIndex > 0)
            {
                Village = DdlVillage.SelectedItem.Text.Trim();
            }
            if (DdlDistrict.SelectedIndex > 0)
            {
                District = DdlDistrict.SelectedItem.Text.Trim();
            }
           
            if (DdlTpa.SelectedIndex > 0)
            {
                TpaCode = DdlTpa.SelectedValue.Trim();
            }
            if (DdlInsurance.SelectedIndex > 0)
            {
                InsCode = DdlInsurance.SelectedValue.Trim();
            }
            if (DDLAgent.SelectedIndex > 0)
            {
                AgentCode = DDLAgent.SelectedValue.Trim();
            }

            if ((txtFromDate.Value.Trim().Length == 10) && (txtToDate.Value.Trim().Length == 10))
            {
                FromDate = txtFromDate.Value.Trim().ToString();
                ToDate = txtToDate.Value.Trim().ToString();
            }
            
            if (DdlFamilyType.SelectedIndex > 0)
            {
                FamilyType = DdlFamilyType.SelectedItem.Text.Trim();
            }
            if (DdlCardType.SelectedIndex > 0)
            {
                CardType = DdlCardType.SelectedItem.Text.Trim();
            }
            if (DdlGroupDivision.SelectedIndex > 0)
            {
                GroupID = DdlGroupDivision.SelectedValue.Trim();
            }
            globalDataTable=new PolicyBAL().GeneratePolicyFamilyMIS(entitycode, entitytype, FamilyType, CardType, GroupID, BranchZone, BranchCode, PolicyType, MembType, Village, District, TpaCode, InsCode, AgentCode, FromDate, ToDate);
            string cachekey = "payerMISPolicyFamily_" + Session.SessionID;
            Cache.Insert(cachekey, globalDataTable, null, DateTime.MaxValue, TimeSpan.FromMinutes(CacheExp));
            if (globalDataTable.Rows.Count < 1)
            {
                Lblmsg.Text = "There is no Item to Show !!";
            }
        }
        finally
        {
            if(globalDataTable!=null)globalDataTable.Dispose();
        }
    }

    void GenerateSearchReport()
    {
        DataTable globalDataTable=null;
        try
        {
            string cachkey1 = "payerMISPolicyFamily_" + Session.SessionID;
            if (Cache[cachkey1] != null)
            {
                Cache.Remove(cachkey1);
            }
            Lblmsg.Text = "Member MIS";
            int totalcnt = 100000;
            TabStats.Visible = false;
            GridView1.Visible = true;
            GridView2.Visible = false;
            GridView3.Visible = false;
            GridView4.Visible = false;
            GridView5.Visible = false;
            GridView6.Visible = false;
            GVRelation.Visible = false;
            GVPolicyFamilyMIS.Visible = false;

            string entitycode = Session["entitycode"].ToString();
            string entitytype = Session["entitytype"].ToString();

            string Age1 = "";
            string Age2 = "";
            string FamilyType = "";
            string CardType = "";
            string GroupID = "";
            string BranchZone = "";
            string BranchCode = "";
            string PolicyType = "";
            string Corporate = "";
            string MembType = "";
            string status = "";
            string Village = "";
            string District = "";
            string Gender = "";
            string TpaCode = "";
            string InsCode = "";
            string AgentCode = "";
            
            //CultureInfo culture = new CultureInfo("ru-RU");
            string FromDate = "";
            string ToDate = "";
            string age1 = "";
            string age2 = "";
            if (DDLAgeGroup.SelectedIndex > 0)
            {
                string agebetween = DDLAgeGroup.SelectedValue.Trim();
                char[] splitter = { '-' };
                string[] arInfo = agebetween.Split(splitter);
                for (int x = 0; x < arInfo.Length; x++)
                {
                    age1 = arInfo[0].ToString();
                    age2 = arInfo[1].ToString();
                }
            }

            if (DDLtpaZone.SelectedIndex > 0)
            {
                BranchZone = DDLtpaZone.SelectedItem.Text.Trim();
            }
            if (DropDownList1.SelectedIndex > 0)
            {
                BranchCode = DropDownList1.SelectedValue.Trim();
            }
            if (DropDownList3.SelectedIndex > 0)
            {
                PolicyType = DropDownList3.SelectedValue.Trim();
            }
            if (DropDownList4.SelectedIndex > 0)
            {
                Corporate = DropDownList4.SelectedValue.Trim();
            }
            if (MemberTypeDDL.SelectedIndex > 0)
            {
                MembType = MemberTypeDDL.SelectedItem.Text.Trim();
            }
            if (statusDDL.SelectedIndex > 0)
            {
                status = statusDDL.SelectedItem.Text.Trim();
            }
            if (DdlVillage.SelectedIndex > 0)
            {
                Village = DdlVillage.SelectedItem.Text.Trim();
            }
            if (DdlDistrict.SelectedIndex > 0)
            {
                District = DdlDistrict.SelectedItem.Text.Trim();
            }
            if (DDLGender.SelectedIndex > 0)
            {
                Gender = DDLGender.SelectedItem.Text.Trim();
            }
            if (DdlTpa.SelectedIndex > 0)
            {
                TpaCode = DdlTpa.SelectedValue.Trim();
            }
            if (DdlInsurance.SelectedIndex > 0)
            {
                InsCode = DdlInsurance.SelectedValue.Trim();
            }
            if (DDLAgent.SelectedIndex > 0)
            {
                AgentCode = DDLAgent.SelectedValue.Trim();
            }

            if ((txtFromDate.Value.Trim().Length == 10) && (txtToDate.Value.Trim().Length == 10))
            {
                 FromDate = txtFromDate.Value.Trim();
                 ToDate = txtToDate.Value.Trim();  
            }
            if (DDLAgeGroup.SelectedIndex > 0)
            {
                Age1 = age1;
                Age2 = age2;
            }
            if (DdlFamilyType.SelectedIndex > 0)
            {
                FamilyType = DdlFamilyType.SelectedItem.Text.Trim();
            }
            if (DdlCardType.SelectedIndex > 0)
            {
                CardType = DdlCardType.SelectedItem.Text.Trim();
            }
            if (DdlGroupDivision.SelectedIndex > 0)
            {
                GroupID = DdlGroupDivision.SelectedValue.Trim();
            }
            globalDataTable = new DataTable();
            globalDataTable = new MemberClaimBAL().GenerateSearchReport(entitycode, entitytype, Age1, Age2, FamilyType, CardType, GroupID, BranchZone, BranchCode, PolicyType, Corporate, MembType, status, Village, District, Gender, TpaCode, InsCode, AgentCode, FromDate, ToDate);
            string cachekey = "payerMIS_" + Session.SessionID;
            Cache.Insert(cachekey, globalDataTable, null, DateTime.MaxValue, TimeSpan.FromMinutes(CacheExp));
            if (globalDataTable.Rows.Count < 1)
            {
                Lblmsg.Text = "There is no Item to Show !!";
            }
        }
        finally
        {
            if (globalDataTable != null) globalDataTable.Dispose();
        }
       
    }

    private void InsertMIS_DownoloadTrail()
    {
        MISDownloadTrailBO BO = new MISDownloadTrailBO();
        MISBAL BAL = new MISBAL();
        BO.PAYER = "";
        BO.PROVIDER = "";
        string entitytype = Session["entitytype"].ToString();
        string entitycode = Session["entitycode"].ToString();
        BO.ENTITYCODE = entitycode;
        BO.USERID = Convert.ToString(Session["userid"]);
        BO.USERNAME= Convert.ToString(Session["username"]);
        BO.USERROLE = Convert.ToString(Session["userrole"]);
        BO.ENTITYNAME = Convert.ToString(Session["entityname"]);
        if ((txtFromDate.Value.Trim().Length == 10) && (txtToDate.Value.Trim().Length == 10))
        {
            BO.TIMEFROM =txtFromDate.Value.Trim().ToString();
            BO.TIMETO = txtToDate.Value.Trim().ToString();
        }
        else
        {
            BO.TIMETO =DateTime.Now.ToString("dd/MM/yyyy");
            BO.TIMEFROM =DateTime.Now.AddDays(-60).ToString("dd/MM/yyyy");
        }
        BAL.InsertMISDownloadTrail(BO);
    }

    #endregion
}
