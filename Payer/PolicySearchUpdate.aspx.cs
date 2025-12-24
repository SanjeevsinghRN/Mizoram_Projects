/*'**************************************************************************************************
'   File Name			: PolicySearchUpdate.aspx.cs
'   Author Name		    :   
'   Date of creation	: 
'   Summary				: Policy Search & Update
'   Revision History
'   Date                Changed By              Summary
'--------------------------------------------------------------------------
'   [date changed]      [name]           		[summary of change made. You can place the 
'															Issue number if change is made against any
'															Issue else place a summary of change made.]
 * 08/04/2011           Bipin Kumar             Created 
 * 30/06/2011           Shyjith KV              Migrated to SqlServer
' **************************************************************************************************/

using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Globalization;

public partial class Payer_PolicySearchUpdate : System.Web.UI.Page
{
    #region PRIVATE FIELDS

    HelperBAL objHelpBAL = new HelperBAL();
    PolicyBAL objPolicyBAL = new PolicyBAL();
    NewEntityBAL objEntityBAL = null;

    #endregion

    #region EVENT METHODS
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (Session["userid"] == null)
            {
                Response.Redirect("../hConnect/SessionExpiredhCon.htm");
            }
            else
            {
                if (!IsPostBack)
                {
                    Txtpolsum.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                    Txtpolprem.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                    BtnPolicy.Attributes.Add("OnClick", "javascript:return FormFieldValidate();");
                    TxtVillage.Attributes.Add("onfocus", "javascript:SetMasterContextKey();");

                    string entitycode = Convert.ToString(Session["entitycode"]);
                    hidTpacode.Value = entitycode;

                    DdlRelation.Items.AddRange(objHelpBAL.GetRelation());
                    FillInsurance();
                    FillPolicy();
                    //FillCorporate();
                    FillZone();
                    FillFamilyAndCardType();
                    FillGroup();
                }
            }
        }
        catch (HttpException ex)
        {
            LblPolicyMsg1.Text = "There seems to be Network Exception. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            LblPolicyMsg1.Text = "There seems to be an Exception. Please inform the IT Team!!" + ex.Message;
        }
    }

    protected void DdlInsTPA_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            FillPolicy();
        }
        catch (HttpException ex)
        {
            LblPolicyMsg1.Text = "There seems to be Network Exception. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            LblPolicyMsg1.Text = "There seems to be an Exception. Please inform the IT Team!!" + ex.Message;
        }
    }

    protected void DdlBranchZone_OnSelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            FillBranch();
        }
        catch (HttpException ex)
        {
            LblPolicyMsg1.Text = "There seems to be Network Exception. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            LblPolicyMsg1.Text = "There seems to be an Exception. Please inform the IT Team!!" + ex.Message;
        }
    }

    protected void DdlBranch_OnSelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            FillAgent();
        }
        catch (HttpException ex)
        {
            LblPolicyMsg1.Text = "There seems to be Network Exception. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            LblPolicyMsg1.Text = "There seems to be an Exception. Please inform the IT Team!!" + ex.Message;
        }
    }

    protected void BtnUpdate_OnClick(object sender, EventArgs e)
    {
        try
        {
            LBLMessage.Text = "";
            LblPolicyMsg1.Text = "";

            if (Validate())
            {
                objPolicyBAL.InsertUpdateMemberPolicy(GetControlValues());
                LBLMessage.Text = "Records Updated.";
                ClearFields();
            }
            Tab_PolicyData.Visible = false;
        }
        catch (HttpException ex)
        {
            LBLMessage.Text = "There seems to be Network Exception. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            LBLMessage.Text = "There seems to be an Exception. Please inform the IT Team!!" + ex.Message;
        }
    }

    protected void Btnsearch_OnClick(object sender, EventArgs e)
    {
        //PolicySearchUpdateBAL objBAL = null;
        Payer_MemebrPolicy_Info objBO = null;

        try
        {
            string orgSearch = Textsearch.Text.Trim().ToUpper();
            ClearFields();
            LBLMessage.Text = "";
            LblPolicyMsg1.Text = "";

            if (orgSearch.Length < 3)
            {
                LblPolicyMsg1.Text = "Please enter atleast three characters.";
            }
            else
            {
                Tab_PolicyData.Visible = true;
                string entitycode = Convert.ToString(Session["entitycode"]);
                Txtpolno.Text = orgSearch;

                //objBAL = new PolicySearchUpdateBAL();
                objBO = new Payer_MemebrPolicy_Info();
                objBO = objPolicyBAL.GetMemberPolicyInfo(orgSearch, entitycode);

                if (objBO != null)
                {
                    LblPolicyMsg1.Text = "Record Found! Please Update It.";
                    SetControlValues(objBO);
                }
                else
                {
                    LblPolicyMsg1.Text = "Record Not Found! Please Insert New Record.";
                } 
            }
        }
        catch (HttpException ex)
        {
            LblPolicyMsg1.Text = "There seems to be Network Exception. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            LblPolicyMsg1.Text = "There seems to be an Exception. Please inform the IT Team!!" + ex.Message;
        }
        finally
        {
            objBO = null;
        }
    }
    
    #endregion

    #region PRIVATE METHODS
    private void FillPolicy()
    {
        DataTable poldt = null;
        string InsCompCode = "";
        try
        {
            string entitycode = Convert.ToString(Session["entitycode"]);
            string condQuery = "";

            if (DdlInsTPA.SelectedIndex > 0)
            {
                condQuery = " AND UPPER(INSCOMP_CODE)=? ";
            }
            string selectquery = "SELECT POLICYID,POLICYNAME FROM PAYER_POLICY  WHERE UPPER(entitycode)=? and status=? " + condQuery + " ORDER BY POLICYNAME";

            if (DdlInsTPA.SelectedIndex > 0)
            {
                InsCompCode = DdlInsTPA.SelectedValue.ToUpper();
            }
            poldt = new DataTable();
            poldt = objPolicyBAL.FillPolicy(selectquery, entitycode.ToUpper(), InsCompCode);
            ddlpolicytype.Items.Clear();
            ddlpolicytype.DataSource = poldt;
            ddlpolicytype.DataTextField = poldt.Columns[1].ToString();
            ddlpolicytype.DataValueField = poldt.Columns[0].ToString();
            ddlpolicytype.DataBind();

            ddlpolicytype.Items.Insert(0, "Select Policy");
            ddlpolicytype.Items[0].Value = "0";
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (poldt != null) poldt.Dispose();
        }
    }

    private void FillInsurance()
    {
        DataTable tbInsurance = null;
        
        try
        {
            DdlInsTPA.Items.Clear();
            string entitycode = Convert.ToString(Session["entitycode"]);
            string entitytype = Convert.ToString(Session["entitytype"]);
            tbInsurance = new DataTable();
            string cachekey = "";
            objEntityBAL = new NewEntityBAL();
            if (entitytype == "T")
            {
                cachekey = entitycode + "EnablePayerInsuranceAff";

                if (Cache[cachekey] == null)
                {
                    objEntityBAL.GetPayerInsuranceAff(entitycode);
                }

                string iscompenable = Convert.ToString(Cache[cachekey]);

                if (iscompenable == "Y")
                {
                    cachekey = entitycode + "_PayerInsuranceAff";

                    if (Cache[cachekey] == null)
                    {
                        objEntityBAL.GetPayerInsuranceAff(entitycode);
                    }

                    tbInsurance = (DataTable)Cache[cachekey];

                    if (tbInsurance != null)
                    {
                        DdlInsTPA.DataSource = tbInsurance;
                        DdlInsTPA.DataTextField = Convert.ToString(tbInsurance.Columns[1]);
                        DdlInsTPA.DataValueField = Convert.ToString(tbInsurance.Columns[0]);
                        DdlInsTPA.DataBind();
                    }
                }
                DdlInsTPA.Items.Insert(0, "ALL");
                DdlInsTPA.Items[0].Value = "0";
            }
        }
        finally
        {
            if (tbInsurance != null) tbInsurance.Dispose();
            objEntityBAL = null;
        }
    }

    //private void FillCorporate()
    //{
    //    CorporateNewBAL objCorpBAL = null;
    //    DataTable dt = null;
    //    try
    //    {
    //        objCorpBAL = new CorporateNewBAL();
    //        dt = (DataTable)objCorpBAL.GetALLCorporate();
    //        ddlcorporate.DataSource = dt;
    //        ddlcorporate.DataValueField = dt.Columns[0].ToString();
    //        ddlcorporate.DataTextField = dt.Columns[1].ToString();
    //        ddlcorporate.DataBind();

    //        ddlcorporate.Items.Insert(0, "Select Corporate");
    //        ddlcorporate.Items[0].Value = "0";
    //    }
    //    finally
    //    {
    //        objCorpBAL = null; ;
    //        if (dt != null) dt.Dispose();
    //    }
    //}

    private void FillZone()
    {
        DataTable zonedt = null;
        ZoneBAL objZoneBAL = null;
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
            objZoneBAL = null;
        }
    }

    private void FillBranch()
    {
        DataTable branchdt = null;
        PayerBranchBAL objBranchBAL = null;
        try
        {
            objBranchBAL = new PayerBranchBAL();
            DdlBranch.Items.Clear();
            string branchzone = DDLtpaZone.SelectedItem.Text;
            string entitycode = Convert.ToString(Session["entitycode"]);
            string cachekey = entitycode + "_PayerBranches";

            if (Cache[cachekey] == null)
            {
                objBranchBAL.GetPayerBranches(entitycode);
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
                    DdlBranch.DataSource = newdt;
                    DdlBranch.DataTextField = Convert.ToString(newdt.Columns["BRANCHNAME"]);
                    DdlBranch.DataValueField = Convert.ToString(newdt.Columns["BRANCHCODE"]);
                    DdlBranch.DataBind();
                }
            }

            DdlBranch.Items.Insert(0, "Select Branch");
            DdlBranch.Items[0].Value = "0";
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (branchdt != null) branchdt.Dispose();
            objBranchBAL = null;
        }
    }

    private void FillAgent()
    {
        DataTable dt = null;
        PayerNewAgentBAL objAgentBAL = null;
        try
        {
            objAgentBAL = new PayerNewAgentBAL();
            string branchcode = DdlBranch.SelectedValue.Trim();
            dt = new DataTable();
            dt = objAgentBAL.FillAgent(branchcode);
            ddlagent.DataSource = dt;
            ddlagent.DataValueField = dt.Columns[0].ToString();
            ddlagent.DataTextField = dt.Columns[1].ToString();
            ddlagent.DataBind();

            ddlagent.Items.Insert(0, "DIRECT");
            ddlagent.Items[0].Value = "DIRECT";
        }
        finally
        {
            if (dt != null) dt.Dispose();
            objAgentBAL = null;
        }
    }

    private void FillFamilyAndCardType()
    {
        DataTable dt = null;
        MasterCardBAL objCardBAL = null;
        FamilyMasterBAL objFamilyBAL = null;
        try
        {
            objCardBAL = new MasterCardBAL();
            objFamilyBAL = new FamilyMasterBAL();
            DdlCardType.Items.Clear();
            DdlFamilyType.Items.Clear();
            string entitycode = Convert.ToString(Session["entitycode"]);
            dt = new DataTable();
            string cachekey = entitycode + "EnablePayerCardType";

            if (Cache[cachekey] == null)
            {
                objCardBAL.GetCardType(entitycode);
            }

            string cardtypeenable = Convert.ToString(Cache[cachekey]);

            if (cardtypeenable == "Y")
            {
                cachekey = entitycode + "_PayerCardType";

                if (Cache[cachekey] == null)
                {
                    objCardBAL.GetCardType(entitycode);
                }

                dt = (DataTable)Cache[cachekey];

                DdlCardType.DataSource = dt;
                DdlCardType.DataTextField = Convert.ToString(dt.Columns[1]);
                DdlCardType.DataValueField = Convert.ToString(dt.Columns[0]);
                DdlCardType.DataBind();

                DdlCardType.Items.Insert(0, "Select CardType");
                DdlCardType.Items[0].Value = "0";
            }
            else
            {
                DdlCardType.Visible = false;
                TxtRationCardNo.Visible = false;
            }

            cachekey = entitycode + "EnablePayerFamilyType";

            if (Cache[cachekey] == null)
            {
                objFamilyBAL.GetFamilyType(entitycode);
            }

            cardtypeenable = Convert.ToString(Cache[cachekey]);

            if (cardtypeenable == "Y")
            {
                cachekey = entitycode + "_PayerFamilyType";

                if (Cache[cachekey] == null)
                {
                    objFamilyBAL.GetFamilyType(entitycode);
                }

                dt = (DataTable)Cache[cachekey];
                DdlFamilyType.DataSource = dt;
                DdlFamilyType.DataTextField = Convert.ToString(dt.Columns[1]);
                DdlFamilyType.DataValueField = Convert.ToString(dt.Columns[0]);
                DdlFamilyType.DataBind();

                DdlFamilyType.Items.Insert(0, "Select Family Type");
                DdlFamilyType.Items[0].Value = "0";
            }
        }
        finally
        {
            if (dt != null) dt.Dispose();
            objCardBAL = null;
            objFamilyBAL = null;
        }
    }

    private void FillGroup()
    {
        DataTable dt = null;
        String cachekey = String.Empty;
        String cardtypeenable = String.Empty;
        GroupDivisionMasterBAL objGroupBAL = null;
        try
        {
            objGroupBAL = new GroupDivisionMasterBAL();
            DdlGroupDivision.Items.Clear();
            dt = new DataTable();
            string entitycode = Convert.ToString(Session["entitycode"]);
            cachekey = entitycode + "EnablePayerGroupMaster";

            if (Cache[cachekey] == null)
            {
                objGroupBAL.GetGroupMaster(entitycode);
            }

            cardtypeenable = Convert.ToString(Cache[cachekey]);

            if (cardtypeenable == "Y")
            {
                cachekey = entitycode + "_PayerGroupMaster";

                if (Cache[cachekey] == null)
                {
                    objGroupBAL.GetGroupMaster(entitycode);
                }

                dt = (DataTable)Cache[cachekey];
                DdlGroupDivision.DataSource = dt;
                DdlGroupDivision.DataTextField = Convert.ToString(dt.Columns[1]);
                DdlGroupDivision.DataValueField = Convert.ToString(dt.Columns[0]);
                DdlGroupDivision.DataBind();

                DdlGroupDivision.Items.Insert(0, "Select Group/Division");
                DdlGroupDivision.Items[0].Value = "0";

            }
            else
            {
                DdlGroupDivision.Visible = false;
            }
        }
        finally
        {
            if (dt != null) dt.Dispose();
            objGroupBAL = null;
        }
    }

    private Payer_MemebrPolicy_Info GetControlValues()
    {
        Payer_MemebrPolicy_Info objBO = new Payer_MemebrPolicy_Info();
        CultureInfo culture = new CultureInfo("ru-RU");
        DateTime Policy_SDate = new DateTime();
        DateTime Policy_CloseDate = new DateTime();

        objBO.EntityCode = Session["entitycode"].ToString();
        objBO.PolicyNo = Textsearch.Text.Trim();
        objBO.SumAssured = Convert.ToDouble(Txtpolsum.Text.Trim());

        if (DdlFamilyType.SelectedIndex > 0)
        {
            objBO.FamilyType = DdlFamilyType.SelectedItem.Text;
        }

        if (DdlCardType.SelectedIndex > 0)
        {
            objBO.CardType = DdlCardType.SelectedItem.Text;
        }

        if (DdlInsTPA.SelectedIndex > 0)
        {
            objBO.Insurance = DdlInsTPA.SelectedItem.Value;
            objBO.InsuranceName = DdlInsTPA.SelectedItem.Text;
        }

        objBO.TPA = Session["entitycode"].ToString();
        objBO.CardNo = TxtRationCardNo.Text.Trim();

        if (DdlGroupDivision.SelectedIndex > 0)
        {
            objBO.GroupID = DdlGroupDivision.SelectedItem.Value;
        }

        if (DdlGroupDivision.SelectedIndex > 0)
        {
            objBO.GroupName = DdlGroupDivision.SelectedItem.Text;
        }

        objBO.Premium_Amt = Convert.ToDouble(Txtpolprem.Text.Trim());

        if (DDLtpaZone.SelectedIndex > 0)
        {
            objBO.ZoneName = DDLtpaZone.SelectedItem.Text;
        }

        if (DdlBranch.SelectedIndex > 0)
        {
            objBO.BranchOffice = DdlBranch.SelectedItem.Value;
        }

        if (ddlagent.SelectedIndex > 0)
        {
            objBO.PolAgent = ddlagent.SelectedItem.Text;
        }

        objBO.PolNominee = TxtName.Text.Trim();

        if (DdlRelation.SelectedIndex > 0)
        {
            objBO.NomineeRelation = DdlRelation.SelectedItem.Text;
        }

        objBO.Village = TxtVillage.Text.Trim();

        if (ddlpolicytype.SelectedIndex > 0)
        {
            objBO.PolicyProduct = ddlpolicytype.SelectedItem.Value;
        }

        DateTime.TryParse(txtFromDate.Value.Trim(), culture, DateTimeStyles.None, out Policy_SDate);
        DateTime.TryParse(txtToDate.Value.Trim(), culture, DateTimeStyles.None, out Policy_CloseDate);
        objBO.Policy_SDate = Policy_SDate;
        objBO.Policy_CloseDate = Policy_CloseDate;

        return objBO;
    }

    private void SetControlValues(Payer_MemebrPolicy_Info objBO)
    {
        Txtpolsum.Text = (objBO.SumAssured == null ? "" : objBO.SumAssured.ToString());

        DdlFamilyType.ClearSelection();
        if (DdlFamilyType.Items.FindByText(objBO.FamilyType) != null)
        {
            DdlFamilyType.Items.FindByText(objBO.FamilyType).Selected = true;
        }

        DdlCardType.ClearSelection();
        if (DdlCardType.Items.FindByText(objBO.CardType) != null)
        {
            DdlCardType.Items.FindByText(objBO.CardType).Selected = true;
        }

        DdlInsTPA.ClearSelection();
        if (DdlInsTPA.Items.FindByValue(objBO.Insurance) != null)
        {
            DdlInsTPA.Items.FindByValue(objBO.Insurance).Selected = true;
        }

        TxtRationCardNo.Text = (objBO.CardNo == null ? "" : objBO.CardNo);

        DdlGroupDivision.ClearSelection();
        if (DdlGroupDivision.Items.FindByValue(objBO.GroupID) != null)
        {
            DdlGroupDivision.Items.FindByValue(objBO.GroupID).Selected = true;
        }

        Txtpolprem.Text = (objBO.Premium_Amt == null ? "" : objBO.Premium_Amt.ToString());

        DDLtpaZone.ClearSelection();
        if (DDLtpaZone.Items.FindByText(objBO.ZoneName) != null)
        {
            DDLtpaZone.Items.FindByText(objBO.ZoneName).Selected = true;
        }

        FillBranch();
        DdlBranch.ClearSelection();

        if (DdlBranch.Items.FindByValue(objBO.BranchOffice) != null)
        {
            DdlBranch.Items.FindByValue(objBO.BranchOffice).Selected = true;
        }

        FillAgent();
        ddlagent.ClearSelection();

        if (ddlagent.Items.FindByText(objBO.PolAgent) != null)
        {
            ddlagent.Items.FindByText(objBO.PolAgent).Selected = true;
        }

        TxtName.Text = (objBO.PolNominee == null ? "" : objBO.PolNominee);

        DdlRelation.ClearSelection();
        if (DdlRelation.Items.FindByText(objBO.NomineeRelation) != null)
        {
            DdlRelation.Items.FindByText(objBO.NomineeRelation).Selected = true;
        }

        TxtVillage.Text = (objBO.Village == null ? "" : objBO.Village);

        FillPolicy();
        ddlpolicytype.ClearSelection();
        if (ddlpolicytype.Items.FindByValue(objBO.PolicyProduct) != null)
        {
            ddlpolicytype.Items.FindByValue(objBO.PolicyProduct).Selected = true;
        }

        if (objBO.Policy_SDate != null)
        {
            if (objBO.Policy_SDate.ToString() != (new DateTime()).ToString())
            {
                txtFromDate.Value = objBO.Policy_SDate.ToString("dd/MM/yyyy");
                txtToDate.Value = objBO.Policy_CloseDate.ToString("dd/MM/yyyy");
            }
        }
    }

    private void ClearFields()
    {
        try
        {
            Txtpolno.Text = "";
            Textsearch.Text = "";
            Txtpolsum.Text = "";
            DdlFamilyType.SelectedIndex = 0;
            DdlCardType.SelectedIndex = 0;
            DdlInsTPA.SelectedIndex = 0;
            TxtRationCardNo.Text = "";
            DdlGroupDivision.SelectedIndex = 0;
            DdlGroupDivision.SelectedIndex = 0;
            Txtpolprem.Text = "";
            DDLtpaZone.SelectedIndex = 0;

            //Branch
            DdlBranch.Items.Clear();
            DdlBranch.Items.Insert(0, "Select Branch");
            DdlBranch.Items[0].Value = "0";
            DdlBranch.SelectedIndex = -1;

            //Agent
            ddlagent.Items.Clear();
            ddlagent.Items.Insert(0, "DIRECT");
            ddlagent.Items[0].Value = "DIRECT";
            ddlagent.SelectedIndex = -1;

            TxtName.Text = "";
            DdlRelation.SelectedIndex = 0;
            TxtVillage.Text = "";
            ddlpolicytype.SelectedIndex = -1;
            txtFromDate.Value = "";
            txtToDate.Value = "";
            TxtEmpNo.Text = "";
        }
        catch { }
    }

    private bool Validate()
    {
        bool Validate = true;

        if (txtFromDate.Value.Trim().Length < 3)
        {
            LBLMessage.Text = "Please Enter Policy Start Date !!";
            Validate = false;
        }
        else if (txtToDate.Value.Trim().Length < 3)
        {
            LBLMessage.Text = "Please Enter Policy End Date !!";
            Validate = false;
        }
        else if (Txtpolno.Text.Trim().Length < 3)
        {
            LBLMessage.Text = "Please Enter Policy Number !!";
            Validate = false;
        }
        else if (Txtpolprem.Text.Trim().Length < 1)
        {
            LBLMessage.Text = "Please Enter Policy Premium!!";
            Validate = false;
        }
        else if (Txtpolsum.Text.Trim().Length < 1)
        {
            LBLMessage.Text = "Please Enter Policy Sum Assured!!";
            Validate = false;
        }

        return Validate;
    }
    #endregion
}
