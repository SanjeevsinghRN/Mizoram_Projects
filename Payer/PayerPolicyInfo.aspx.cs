using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.OleDb;

public partial class Payer_PayerPolicyInfo : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    HelperBAL objHelpBAL = new HelperBAL();
    #endregion

    #region EVENT METHODS
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (Session["userid"] == null)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "popup_window=window.open('../hConnect/LoginPPN.aspx','_top','menubar=1,scrollbars=1,resizable=1');", true);
            }
            else
            {
                if (!IsPostBack)
                {
                    if (Request.QueryString["POLICYNO"] != null)
                    {
                        string URN=Convert.ToString(Request.QueryString["POLICYNO"]);
                        DdlRelation.Items.AddRange(objHelpBAL.GetRelation());
                        a_Photo.Attributes.Add("src", "MemberImage.ashx?URN=" + URN);
                        a_Photo.Attributes.Add("border-width", "0");
                        FillPolicyData();
                    }
                    else
                    {
                        Lblmsg.Text = "Invalid Policy No !!";
                    }
                }
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again.";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There Seems to be an Exception. Please Inform the IT Team !! " + ex.ToString();
        }
    }

    protected void BtnUpdate_OnClick(object sender, EventArgs e)
    {

        int flag = 0;
        Payer_MemebrPolicy_Info objPolInfoBO = new Payer_MemebrPolicy_Info();
        PolicyBAL objPolicyBAL = new PolicyBAL();
        try
        {
            string policyno = Convert.ToString(Request.QueryString["POLICYNO"]).Trim();
            string entitycode = Session["entitycode"].ToString();
            string familytype = "";
            if (DdlFamilyType.SelectedIndex > 0)
            {
                familytype = DdlFamilyType.SelectedItem.Text;
            }
            objPolInfoBO.FamilyType = familytype;
            string cardtype = "";

            if (DdlCardType.SelectedIndex > 0)
            {
                cardtype = DdlCardType.SelectedItem.Text;
            }
            objPolInfoBO.CardType = cardtype;
            
            string groupname = "";
            string groupid = "";
            if (DdlGroupDivision.SelectedIndex > 0)
            {
                groupname = DdlGroupDivision.SelectedItem.Text;
                groupid = DdlGroupDivision.SelectedValue.ToString();
            }
            objPolInfoBO.GroupName = groupname;
            objPolInfoBO.GroupID = groupid;
            
            string cardno = "";
            cardno = TxtRationCardNo.Text.Trim();
            objPolInfoBO.CardNo = cardno;
            string insurance = "";
            if (DdlInsurance.SelectedIndex > 0)
            {
                insurance = DdlInsurance.SelectedValue;
            }
            objPolInfoBO.Insurance = insurance;
            
            string tpa = "";
            if (DdlTpa.SelectedIndex > 0)
            {
                tpa = DdlTpa.SelectedValue;
            }

            string NPS_NO = "";
            if(TxtNPSNo.Text.Trim().Length > 1)
                NPS_NO = TxtNPSNo.Text.Trim();

            string Grade = "";
            if (DdlEmpGrade.SelectedIndex > 0)
            {
                Grade = DdlEmpGrade.SelectedValue;
            }
            else
            {
                Grade = "";
            }
            objPolInfoBO.TPA = tpa;
            

            String NomineeName = TxtName.Text.Trim();
            String NomineeRelation = "";

            if (DdlRelation.SelectedIndex > 0)
            {
                NomineeRelation = DdlRelation.SelectedItem.Text.Trim();
            }
            objPolInfoBO.PolNominee = NomineeName;
            objPolInfoBO.NomineeRelation = NomineeRelation;

            //objPolInfoBO.NPS_NO = NPS_NO;
            //objPolInfoBO.GRADE = Grade;

            objPolInfoBO.EntityCode = entitycode;
            objPolInfoBO.PolicyNo = policyno;

            objPolInfoBO.Insurance = insurance;
            objPolInfoBO.Insurance = insurance;
            objPolInfoBO.InsuranceName = DdlInsurance.SelectedItem.Text;

            if (DdlInsurance.SelectedIndex > 0)
            {
                flag = 1;
            }
            objPolicyBAL.MemberPolicyInfoUpdate(objPolInfoBO, flag);
            Label5.Text = "Family & Card Type, Card No., Group/Division, Insurance & TPA Information has been Updated ";
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again.";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There Seems to be an Exception. Please Inform the IT Team !! " + ex.ToString();
        }
    }
    #endregion

    #region PRIVATE METHODS
    private void FillPolicyData()
    {
        GroupDivisionMasterBAL objGroupBAL = new GroupDivisionMasterBAL();
        MasterCardBAL objCardBAL = new MasterCardBAL();
        FamilyMasterBAL objFamilyBAL = new FamilyMasterBAL();
        NewEntityBAL objEntityBAL = new NewEntityBAL();
        DataTable dt = null;
        try
        {
            string entitycode = Convert.ToString(Session["entitycode"]);
            string policyno = Convert.ToString(Request.QueryString["POLICYNO"]);

           // FillEmployeeGrade();

            bool flag = false;
            dt = new DataTable();
            string cachekey = entitycode + "EnablePayerCardType";

            if (Cache[cachekey] == null)
            {
                objCardBAL.GetCardType(entitycode);
                //Payer.GetCardType(entitycode);
            }

            string cardtypeenable = Convert.ToString(Cache[cachekey]);

            if (cardtypeenable == "Y")
            {
                flag = true;
                cachekey = entitycode + "_PayerCardType";

                if (Cache[cachekey] == null)
                {
                    objCardBAL.GetCardType(entitycode);
                    //Payer.GetCardType(entitycode);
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
                flag = true;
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
            else
            {
                DdlFamilyType.Visible = false;
            }

            cachekey = entitycode + "EnablePayerInsuranceAff";

            if (Cache[cachekey] == null)
            {
                objEntityBAL.GetPayerInsuranceAff(entitycode);
            }

            cardtypeenable = Convert.ToString(Cache[cachekey]);

            if (cardtypeenable == "Y")
            {
                flag = true;
                cachekey = entitycode + "_PayerInsuranceAff";

                if (Cache[cachekey] == null)
                {
                    objEntityBAL.GetPayerInsuranceAff(entitycode);
                }

                dt = (DataTable)Cache[cachekey];
                DdlInsurance.DataSource = dt;
                DdlInsurance.DataTextField = Convert.ToString(dt.Columns[1]);
                DdlInsurance.DataValueField = Convert.ToString(dt.Columns[0]);
                DdlInsurance.DataBind();

                DdlInsurance.Items.Insert(0, "Select Insurance");
                DdlInsurance.Items[0].Value = "0";
            }
            else
            {
                DdlInsurance.Visible = false;
            }

            cachekey = entitycode + "EnablePayerTPAAff";
            if (Cache[cachekey] == null)
            {
                objEntityBAL.GetPayerTPAAff(entitycode);
            }

            cardtypeenable = Convert.ToString(Cache[cachekey]);

            if (cardtypeenable == "Y")
            {
                flag = true;
                cachekey = entitycode + "_PayerTPAAff";

                if (Cache[cachekey] == null)
                {
                    objEntityBAL.GetPayerTPAAff(entitycode);
                }

                dt = (DataTable)Cache[cachekey];
                DdlTpa.DataSource = dt;
                DdlTpa.DataTextField = Convert.ToString(dt.Columns[1]);
                DdlTpa.DataValueField = Convert.ToString(dt.Columns[0]);
                DdlTpa.DataBind();

                DdlTpa.Items.Insert(0, "Select TPA");
                DdlTpa.Items[0].Value = "0";

            }
            else
            {
                DdlTpa.Visible = false;
            }


            cachekey = entitycode + "EnablePayerGroupMaster";

            if (Cache[cachekey] == null)
            {
                objGroupBAL.GetGroupMaster(entitycode);
            }

            cardtypeenable = Convert.ToString(Cache[cachekey]);

            if (cardtypeenable == "Y")
            {
                flag = true;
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

            if (!flag)
            {
                BtnUpdate.Visible = false;
            }

            dt = new DataTable();
            MemberBAL objMembBAL = new MemberBAL();
            dt = objMembBAL.getPolicyMembers(policyno, entitycode);
            GVPolicyMember.DataSource = dt;
            GVPolicyMember.DataBind();

            double result = 0;
            double claimedamt = 0;
            string polsumassured = "";

            foreach (DataRow drow in dt.Rows)
            {
                double.TryParse(Convert.ToString(drow["CLAIMAMT"]), out result);
                claimedamt += result;
                polsumassured = Convert.ToString(drow["POLSUM_ASSURED"]);
            }

            Lblmsg.Text = "Policy Members Information for Policy No: " + policyno + "<br>" +
              "Policy Sum Assured: " + polsumassured + "; Total Claimed Amount: " + Convert.ToString(claimedamt);

            PreAuthBAL objPreAuthBAL = new PreAuthBAL();
            dt = objPreAuthBAL.getPreAuthInfo(policyno, entitycode);
            GVPreAuth.DataSource = dt;
            GVPreAuth.DataBind();
            int totalpreauthOpen = 0;

            foreach (DataRow drow in dt.Rows)
            {
                if (Convert.ToString(drow["AUTHORIZEDTIME"]).Length < 5)
                {
                    totalpreauthOpen++;
                }
            }

            Label1.Text = "Preauth Information for Policy No: " + policyno + "<br>" +
                "Total Preauth: " + dt.Rows.Count.ToString() + "; Total Preauth Open: " + totalpreauthOpen.ToString();

            if (dt.Rows.Count < 1)
            {
                Label1.Text = "There Is No Item to Show !!";
            }

            ClaimsBAL objClaimBAL = new ClaimsBAL();
            dt = objClaimBAL.getClaimInfo(policyno, entitycode);
            GVClaim.DataSource = dt;
            GVClaim.DataBind();
            totalpreauthOpen = 0;

            foreach (DataRow drow in dt.Rows)
            {
                if (Convert.ToString(drow["CLAIMPROTIME"]).Length < 5)
                {
                    totalpreauthOpen++;
                }
            }

            Label2.Text = "Claim Information for Policy No: " + policyno + "<br>" +
                "Total Claims: " + dt.Rows.Count.ToString() + "; Total Claims Open: " + totalpreauthOpen.ToString();

            if (dt.Rows.Count < 1)
            {
                Label2.Text = "There Is No Item to Show !!";
            }

            //dt = objPolInfoBAL.getReimburseInfo(policyno, entitycode);
            //GVReimburse.DataSource = dt;
            //GVReimburse.DataBind();

            //if (dt.Rows.Count < 1)
            //{
            //    Label3.Text = "There Is No Item to Show !!";
            //}

            PolicyBAL objPolicyBAL = new PolicyBAL();
            dt = objPolicyBAL.getFamilyTypeInfo(policyno, entitycode);
            if (dt.Rows.Count > 0)
            {
                DataRow row = dt.Rows[0];

                if (DdlFamilyType.Items.FindByText(Convert.ToString(row["FAMILYTYPE"])) != null)
                {
                    DdlFamilyType.Items.FindByText(Convert.ToString(row["FAMILYTYPE"])).Selected = true;
                }
                if (DdlCardType.Items.FindByText(Convert.ToString(row["CARDTYPE"])) != null)
                {
                    DdlCardType.Items.FindByText(Convert.ToString(row["CARDTYPE"])).Selected = true;
                }
                if (DdlGroupDivision.Items.FindByValue(Convert.ToString(row["GROUPID"])) != null)
                {
                    DdlGroupDivision.Items.FindByValue(Convert.ToString(row["GROUPID"])).Selected = true;
                }
                if (dt.Rows[0].ItemArray.GetValue(4) != null)
                {
                    TxtRationCardNo.Text = Convert.ToString(dt.Rows[0].ItemArray.GetValue(4));
                }

                if (DdlInsurance.Items.FindByValue(Convert.ToString(row["INSURANCE"])) != null)
                {
                    DdlInsurance.Items.FindByValue(Convert.ToString(row["INSURANCE"])).Selected = true;
                }
                if (DdlTpa.Items.FindByValue(Convert.ToString(row["TPA"])) != null)
                {
                    DdlTpa.Items.FindByValue(Convert.ToString(row["TPA"])).Selected = true;
                }
                if (row["POLNOMINEE"] != null)
                {
                    this.TxtName.Text = Convert.ToString(row["POLNOMINEE"]);
                }
                if (DdlRelation.Items.FindByText(Convert.ToString(row["NOMINEERELATION"])) != null)
                {
                    DdlRelation.Items.FindByText(Convert.ToString(row["NOMINEERELATION"])).Selected = true;
                }

                DdlEmpGrade.ClearSelection();
                if (DdlEmpGrade.Items.FindByValue(row["GRADE"].ToString()) != null)
                {
                    DdlEmpGrade.Items.FindByValue(row["GRADE"].ToString()).Selected = true;
                }

                TxtNPSNo.Text = (row["NPS_NO"] == DBNull.Value ? "" : row["NPS_NO"].ToString());
            }
            // ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "parent.resizeCaller();", true);
        }
        finally
        {
            if (dt != null) dt.Dispose();
        }
    }

    //private void FillEmployeeGrade()
    //{
    //    EmployeeGradeMasterBAL objBAL = null;
    //    String CorpID = "";
    //    DataTable dt = new DataTable();

    //    try
    //    {
    //        CorpID = GetCorpID();
    //        if (CorpID != "")
    //        {
    //            objBAL = new EmployeeGradeMasterBAL();
    //            dt = objBAL.GetEmployeeGradeByCorpID(CorpID);
    //            DdlEmpGrade.DataSource = dt;
    //            DdlEmpGrade.DataTextField = Convert.ToString(dt.Columns["GRADE"]);
    //            DdlEmpGrade.DataValueField = Convert.ToString(dt.Columns["GRADEID"]);
    //            DdlEmpGrade.DataBind();
    //        }

    //        DdlEmpGrade.Items.Insert(0, "Select Grade");
    //        DdlEmpGrade.Items[0].Value = "0";
    //    }
    //    finally
    //    {
    //        objBAL = null;
    //        if (dt != null) dt.Dispose();
    //    }
    //}

    //public String GetCorpID()
    //{
       
    //    String CorpID = "";
    //    PolicyBAL objPolicyBAL = new PolicyBAL();
    //    string policyno = string.Empty;
    //    policyno = Request.QueryString["POLICYNO"].ToString();
    //    CorpID = objPolicyBAL.GetCorpID(policyno);
    //    return CorpID;
    //}


    #endregion
}
