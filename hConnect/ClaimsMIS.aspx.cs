/*'**************************************************************************************************
'   File Name			: ClaimsMIS.aspx.cs
'   Author Name		    :   
'   Date of creation	: 
'   Summary				: Claims (Re-Imbursement) MIS
'   Revision History
'   Date                Changed By              Summary
'--------------------------------------------------------------------------
'   [date changed]      [name]           		[summary of change made. You can place the 
'															Issue number if change is made against any
'															Issue else place a summary of change made.]
 * 03/02/2011           Rex                     In Query Add NOMINEE Field
 * 19/03/2011           Rex                     Added Expanded MIS Functionality and changed to 3 Tier 
 *                                              Architecture
' **************************************************************************************************/

using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.IO;
using System.Text;

public partial class hConnect_ClaimsMIS : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    readonly ClaimsBAL objClaimsBAL = new ClaimsBAL();
    ReImbursementClaimsMISBO claims_obj = null;
    ReImbursementClaimsBAL ObjReImbursementClaimsBAL = null;
    MasterVillageBAL objMasterVillageBAL = null;
    FamilyMasterBAL objFamilyMasterBAL = null;
    readonly HelperUI objHelperUI = new HelperUI();
    readonly HelperBAL objHelperBAL = new HelperBAL();
    #endregion

    #region EVENT METHODS
    protected void Page_Load(object sender, EventArgs e)
    {
        objMasterVillageBAL = new MasterVillageBAL();
        objFamilyMasterBAL = new FamilyMasterBAL();
        DataTable dt = null;
        try
        {
            if (Session["userid"] == null)
            {
                Server.Transfer("SessionExpiredhCon.htm");
            }
            else
            {
                string entitytype = Convert.ToString(Session["entitytype"]);
                ObjectDataSource1.SelectMethod = "Select";
                ObjectDataSource1.TypeName = "ClaimsReMIS";
                MisGridView.DataSourceID = "ObjectDataSource1";
                if (entitytype == "T")
                    MisGridView.Columns[15].Visible = true;

                if (!IsPostBack)
                {
                    string cachkey = "ClaimMISReImb_" + Session.SessionID;
                    if (Cache[cachkey] != null)
                    {
                        Cache.Remove(cachkey);
                    }
                    BTNMIS.Attributes.Add("OnClick", "javascript:return ValidateAppTypeSelORNot('btnmis');");
                    ExcelImageBtn.Attributes.Add("OnClick", "javascript:return ValidateAppTypeSelORNot('btnexcel');");
                    BTNChart.Attributes.Add("OnClick", "javascript:return ValidateAppTypeSelORNot('btng');");
                    BTNBar.Attributes.Add("OnClick", "javascript:return ValidateAppTypeSelORNot('btng');");
                    BTNTAT.Attributes.Add("OnClick", "javascript:return ValidateAppTypeSelORNot('btng');");
                    BtnClaimsHeadED.Attributes.Add("OnClick", "javascript:return ValidateAppTypeSelORNot('btnmis');");
                    getTPAZOne();
                    GetProviders();
                    DdlStatus.Items.AddRange(objHelperBAL.GetReImbursementStatus());
                    FillAllInsuranceTpa();
                    dt = new DataTable();

                    string entitycode = Convert.ToString(Session["entitycode"]);
                    string cachkey1 = entitycode + "_EnablePayerSpecialClaimType";
                    if (Cache[cachkey1] == null)
                    {
                        objClaimsBAL.GetPayerSpecialClaimType(entitycode);
                    }
                    if (Convert.ToString(Cache[cachkey1]) == "Y")
                    {
                        BtnSP.Visible = true;
                        switch (entitytype)
                        {
                            case "T":
                                LblSPType.Visible = true;
                                DdlSPClaimType.Visible = true;
                                cachkey1 = entitycode + "_PayerSpecialClaimType";
                                if (Cache[cachkey1] == null)
                                {
                                    objClaimsBAL.GetPayerSpecialClaimType(entitycode);
                                }
                                dt = (DataTable)Cache[cachkey1];
                                DdlSPClaimType.DataSource = dt;
                                DdlSPClaimType.DataValueField = Convert.ToString(dt.Columns[0]);
                                DdlSPClaimType.DataTextField = Convert.ToString(dt.Columns[1]);
                                DdlSPClaimType.DataBind();
                                DdlSPClaimType.Items.Insert(0, "Select Special Claim Type");
                                DdlSPClaimType.Items[0].Value = "0";
                                break;
                        }
                    }

                    switch (entitytype)
                    {
                        case "T":

                            TR_FamilyCardType.Visible = true;
                            string cachekey = "";
                            cachekey = entitycode + "EnablePayerVillage";
                            if (Cache[cachekey] == null)
                            {
                                objMasterVillageBAL.GetPayerVillage(entitycode);
                            }
                            string villageenable = Convert.ToString(Cache[cachekey]);
                            if (villageenable == "Y")
                            {
                                lblVillage.Visible = true;
                                DdlVillage.Visible = true;
                                TR_Village.Visible = true;
                                cachekey = entitycode + "_PayerVillage";
                                if (Cache[cachekey] == null)
                                {
                                    objMasterVillageBAL.GetPayerVillage(entitycode);
                                }
                                dt = (DataTable)Cache[cachekey];
                                DdlVillage.DataSource = dt;
                                DdlVillage.DataTextField = Convert.ToString(dt.Columns[1]);
                                DdlVillage.DataValueField = Convert.ToString(dt.Columns[0]);
                                DdlVillage.DataBind();
                                DdlVillage.Items.Insert(0, "Select Village");
                                DdlVillage.Items[0].Value = "0";
                            }
                            cachekey = entitycode + "EnablePayerFamilyType";
                            if (Cache[cachekey] == null)
                            {
                                objFamilyMasterBAL.GetFamilyType(entitycode);
                            }
                            string cardtypeenable = Convert.ToString(Cache[cachekey]);
                            if (cardtypeenable == "Y")
                            {
                                lblFamilyType.Visible = true;
                                DdlFamilyType.Visible = true;
                                TR_FamilyCardType.Visible = true;
                                cachekey = entitycode + "_PayerFamilyType";
                                if (Cache[cachekey] == null)
                                {
                                    objFamilyMasterBAL.GetFamilyType(entitycode);
                                }
                                dt = (DataTable)Cache[cachekey];
                                DdlFamilyType.DataSource = dt;
                                DdlFamilyType.DataTextField = Convert.ToString(dt.Columns[1]);
                                DdlFamilyType.DataValueField = Convert.ToString(dt.Columns[0]);
                                DdlFamilyType.DataBind();

                                DdlFamilyType.Items.Insert(0, "Select Family Type");
                                DdlFamilyType.Items[0].Value = "0";
                            }
                            break;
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
            Lblmsg.Text = ex.ToString();

        }
        finally
        {
            if (dt != null)
                dt.Dispose();
        }
    }

    protected void BTNMIS_Click(object sender, EventArgs e)
    {
         string entitytype = Convert.ToString(Session["entitytype"]);
        string entitycode = Convert.ToString(Session["entitycode"]);
        ObjReImbursementClaimsBAL = new ReImbursementClaimsBAL();
        claims_obj = new ReImbursementClaimsMISBO();
        string msg = string.Empty;
        GVSP.Visible = false;
        MisGridView.Visible = true;
        DataTable dt=new DataTable();
        try
        {
            ViewState["btntype"] = "CLAIMSMIS";
            claims_obj = GenerateBO();
            string cachkey = "ClaimMISReImb_" + HttpContext.Current.Session.SessionID;
            msg = ObjReImbursementClaimsBAL.GenerateMIS(claims_obj, entitytype, entitycode);
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString();

        }
        finally
        {
            claims_obj = null;
           // BALObj = null;
        }
    }

    protected void MisGridView_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        string entitytype = Convert.ToString(Session["entitytype"]);
        string entitycode = Convert.ToString(Session["entitycode"]);
        DataTable dt = null;
        //string msg = "";
        try
        {
            claims_obj = new ReImbursementClaimsMISBO();
            //BALObj = new ReImbursementClaimsMISBAL();
            string cachkey = "ClaimMISReImb_" + Session.SessionID;          
            if (Cache[cachkey] == null)
            {
                ObjReImbursementClaimsBAL.GenerateMIS(claims_obj, entitytype, entitycode);
            }
            dt = (DataTable)Cache[cachkey];
            MisGridView.PageIndex = e.NewPageIndex;
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }

        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString();

        }
        finally
        {
            if (dt != null)
                dt.Dispose();
            claims_obj = null;
            //BALObj = null;
        }
    }

    protected void ExcelImageBtn_Click(object sender, EventArgs e)
    {
        string entitytype = Session["entitytype"].ToString();
        string cachekey = "ClaimMISReImb_" + Session.SessionID;
        DataTable soDt = null;
        DataTable oDt = null;
        
        //string msg = "";
        try
        {
            if (Cache[cachekey] == null)
            {
                claims_obj = new ReImbursementClaimsMISBO();
              //  BALObj = new ReImbursementClaimsMISBAL();
                claims_obj = GenerateBO();
               // msg = BALObj.GenerateMIS(claims_obj);
            }
            soDt = (DataTable)Cache[cachekey];
            oDt = soDt.Copy();
            oDt.Columns["REFNO"].ColumnName = "Ref Id";
            oDt.Columns["PR_NAME"].ColumnName = "Patient";
            oDt.Columns["HOSPNAME"].ColumnName = "Hospital";
            oDt.Columns["TPAZONE"].ColumnName = "Zone";
            oDt.Columns["PR_TPAID"].ColumnName = "Patient Payer Id";
            oDt.Columns["CLAIMTYPE"].ColumnName = "Claim Type";
            oDt.Columns["TREATMENTCOST"].ColumnName = "Bill Amt.";
            oDt.Columns["TOTALAPPAMOUNT"].ColumnName = "App. Amt.";
            oDt.Columns["CLAIMSTATUS"].ColumnName = "Status";
            oDt.Columns["REQTIME"].ColumnName = "Submit Time";
            oDt.Columns["AUTHORIZEDTIME"].ColumnName = "Process Time";
            oDt.Columns["TIMEDIFF"].ColumnName = "TAT";
            oDt.Columns["APPROVEDBY"].ColumnName = "Processed By";
            oDt.Columns["NOMINEE"].ColumnName = "Nominee";
            oDt.Columns.Remove("DATEORDER1");
            oDt.Columns.Remove("DATEORDER2");
            if (entitytype != "T")
                oDt.Columns.Remove("NOMINEE");
            string strBody = DataTable2ExcelString(oDt);
            Response.AppendHeader("Content-Type", "application/vnd.ms-excel");
            Response.AppendHeader("Content-disposition", "attachment; filename=MISReportReImbursement.xls");
            Response.Write(strBody);
            Response.End();
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }

        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString();

        }
        finally
        {
           if (oDt != null)
               oDt.Dispose();
           if (soDt != null)
               soDt.Dispose();
           claims_obj = null;
           //BALObj = null;
        }
    }

    protected void BTNChart_Click(object sender, EventArgs e)
    {
        string entitytype = Convert.ToString(Session["entitytype"]);
        string entitycode = Convert.ToString(Session["entitycode"]);
        ObjReImbursementClaimsBAL = new ReImbursementClaimsBAL();
        claims_obj = new ReImbursementClaimsMISBO();
        string msg = string.Empty;
        try
        {
            ViewState["btntype"] = "";
            claims_obj = new ReImbursementClaimsMISBO();
            //BALObj = new ReImbursementClaimsMISBAL();
            claims_obj = GenerateBO();
            msg=ObjReImbursementClaimsBAL.Generate_PieChart(claims_obj, entitytype, entitycode);            
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.open('ClaimsMISPieChart.aspx?msg=" + msg + "','Form','menubar=1,scrollbars=1,resizable=1,height=500,width=700');", true);
        }

        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }

        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString();

        }
        finally
        {
            claims_obj = null;
            //BALObj = null;
        }
    }

    protected void BTNBar_Click(object sender, EventArgs e)
    {
        string entitytype = Convert.ToString(Session["entitytype"]);
        string entitycode = Convert.ToString(Session["entitycode"]);
        DataTable dt = new DataTable();
        ObjReImbursementClaimsBAL = new ReImbursementClaimsBAL();
        claims_obj = new ReImbursementClaimsMISBO();
        string fromdate = txtFromDate.Value.Trim();
        string todate = txtToDate.Value.Trim();
        string status = DdlStatus.SelectedItem.Text;
        string claimtype = DDLAppType.SelectedItem.Text;
        string tpa = DdlTpa.SelectedValue.Trim();
        string insurance = DdlInsurance.SelectedValue.Trim();
        string zone = DDLtpaZone.SelectedItem.Text;
        string hospcode = DdlProvider.SelectedValue.Trim();
        string hospname = DdlProvider.SelectedItem.Text.Trim().Replace("&", "and").Replace("'", "");       
        string village = "";
        if(DdlVillage.SelectedItem != null)
        village = DdlVillage.SelectedItem.Text.Trim();
        string familytype = "";
        if (DdlFamilyType.SelectedItem != null)
        familytype = DdlFamilyType.SelectedItem.Text.Trim();
        string specialclaimtype = "";
        if (DdlSPClaimType.SelectedItem != null)
        specialclaimtype = DdlSPClaimType.SelectedItem.Text.Trim();
        //string condition = "";
        string msg = string.Empty;

        try
        {
            ViewState["btntype"] = "";
            claims_obj = new ReImbursementClaimsMISBO();
            //BALObj = new ReImbursementClaimsMISBAL();
            claims_obj = GenerateBO();
            msg= ObjReImbursementClaimsBAL.Generate_BarChart(claims_obj, entitytype, entitycode);            
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.open('ClaimsMISBarGraph.aspx?msg=" + msg + "&fromdate=" + fromdate + "&todate=" + todate + "&status=" + status + "&claimtype=" + claimtype + "&zone=" + zone + "&hospcode=" + hospcode + "&entitycode=" + entitycode + "&hospname=" + hospname + "&tpa=" + tpa + "&insurance=" + insurance + "&village=" + village + "&familytype=" + familytype + "&specialclaimtype=" + specialclaimtype + "','Form','menubar=1,scrollbars=1,resizable=1,height=500,width=700');", true);
            
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }

        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString();

        }
        finally
        {
            claims_obj = null;
           // BALObj = null;
        }
    }

    protected void BTNTAT_Click(object sender, EventArgs e)
    {
        string entitytype = Convert.ToString(Session["entitytype"]);
        string entitycode = Convert.ToString(Session["entitycode"]);
        ObjReImbursementClaimsBAL = new ReImbursementClaimsBAL();
        claims_obj = new ReImbursementClaimsMISBO();
        string msg = string.Empty;        
        try
        {
            ViewState["btntype"] = "";
            claims_obj = new ReImbursementClaimsMISBO();
            //BALObj = new ReImbursementClaimsMISBAL();
            claims_obj = GenerateBO();
            msg = ObjReImbursementClaimsBAL.Generate_TATChart(claims_obj, entitytype, entitycode); 
           ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.open('ClaimsMISTATGraph.aspx?msg=" + msg + "','Form','menubar=1,scrollbars=1,resizable=1,height=500,width=700');", true);          
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString();

        }
        finally
        {
            claims_obj = null;
           // BALObj = null;
        }
    }

    protected void BtnSP_Click(object sender, EventArgs e)
    {
        string entitytype = Convert.ToString(Session["entitytype"]);
        string entitycode = Convert.ToString(Session["entitycode"]);
        ObjReImbursementClaimsBAL = new ReImbursementClaimsBAL();
        claims_obj = new ReImbursementClaimsMISBO();
        DataTable dt = new DataTable();
        GVSP.Visible = true;
        MisGridView.Visible = false;
         string msg = string.Empty;
        try
        {
            ViewState["btntype"] = "";
            claims_obj = new ReImbursementClaimsMISBO();
             claims_obj = GenerateBO();          
            string cachkey = "ClaimMISReImbSPClaim_" + HttpContext.Current.Session.SessionID;
            if (Cache[cachkey] == null)
            {
                ObjReImbursementClaimsBAL.GenerateSPClaims(claims_obj, entitytype, entitycode);
            }
            dt = (DataTable)Cache[cachkey];
            GVSP.DataSource = dt;
            GVSP.DataBind();
            if (dt.Rows.Count < 1)
            {
                Lblmsg.Text = "There is no data to display!!!"; ;
            }
            else
            {
                if (objHelperUI.IsDate(txtFromDate.Value.Trim(), txtToDate.Value.Trim()))
                {
                    Lblmsg.Text = "Special Claim Type wise number of cases between " + txtFromDate.Value.Trim() + " and " + txtToDate.Value.Trim() + "";
                }
                else
                {
                    Lblmsg.Text = "Special Claim Type wise number of cases for last 30 days ";
                }
            }

        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString();
        }
        finally
        {
            if (dt != null)
                dt.Dispose();
            claims_obj = null;
            //BALObj = null;
        }
    }

    protected void BtnClaimsHeadED_Click(object sender, EventArgs e)
    {
        string entitytype = Convert.ToString(Session["entitytype"]);
        string entitycode = Convert.ToString(Session["entitycode"]);
        ObjReImbursementClaimsBAL = new ReImbursementClaimsBAL();
        claims_obj = new ReImbursementClaimsMISBO();
        string msg = string.Empty;
        GVSP.Visible = false;
        MisGridView.Visible = true;
        try
        {       
            //BALObj = new ReImbursementClaimsMISBAL();
            ViewState["btntype"] = "ED-CLAIMS";
            claims_obj = GenerateBO();
            string cachkey = "ClaimMISReImb_" + HttpContext.Current.Session.SessionID;
            msg = ObjReImbursementClaimsBAL.GenerateMIS(claims_obj, entitytype, entitycode);
            Lblmsg.Text = msg;
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }

        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString();
        }
        finally
        {
            claims_obj = null;
            //BALObj = null;
        }
    }

    protected void Expandmis_Click(object sender, EventArgs e)
    {
        string entitytype = Convert.ToString(Session["entitytype"]);
        string entitycode = Convert.ToString(Session["entitycode"]);
        ObjReImbursementClaimsBAL = new ReImbursementClaimsBAL();
        claims_obj = new ReImbursementClaimsMISBO();
        GVSP.Visible = false;
        MisGridView.Visible = true;
        DataTable dt = null;
        DataTable oDt = null;

        try
        {
            ViewState["btntype"] = "";          
           // BALObj = new ReImbursementClaimsMISBAL();
            claims_obj = GenerateBO();
            //dt = BALObj.GenerateExpandedMIS(claims_obj);
            oDt = dt.Copy();

            oDt.Columns["REFNO"].ColumnName = "Ref No.";
            oDt.Columns["PR_NAME"].ColumnName = "Patient Name";
            oDt.Columns["PR_SEX"].ColumnName = "Gender";
            oDt.Columns["PR_AGE"].ColumnName = "Patient Age";
            oDt.Columns["TPAZONE"].ColumnName = "Payer Zone";
            oDt.Columns["PR_TPA"].ColumnName = "Branch Name";
            oDt.Columns["HOSPNAME"].ColumnName = "Hosp/Lab/Clinic";
            oDt.Columns["HOSP_ADDRESS"].ColumnName = "Hosp/Lab/Clinic  Address";
            oDt.Columns["HOSP_LOC"].ColumnName = "Hosp/Lab/Clinic City/Location";
            oDt.Columns["HOSPREGNO"].ColumnName = "Hospital Reg No.";
            oDt.Columns["TREATDOCTOR"].ColumnName = "Treating Doctor";
            oDt.Columns["PR_IPOPNO"].ColumnName = "Patient IPOP No";
            oDt.Columns["INSCOMPNAME"].ColumnName = "Insurance Company ";
            oDt.Columns["PR_CORP"].ColumnName = "Employer/Corporate";
            oDt.Columns["PR_CORPID"].ColumnName = "Emplyee ID";
            oDt.Columns["PR_POLNO"].ColumnName = "Card No.";
            oDt.Columns["PR_TPAID"].ColumnName = "Patient TPA ID";
            oDt.Columns["PR_POLTYPE"].ColumnName = "Policy Type";
            oDt.Columns["PR_ADD"].ColumnName = "Patient Address";
            oDt.Columns["VILLAGE"].ColumnName = "Patient Village";
            oDt.Columns["PR_LOC"].ColumnName = "Patient City";
            oDt.Columns["FAMILYTYPE"].ColumnName = "Family Type";
            oDt.Columns["FAMILYCARDTYPE"].ColumnName = "Family Card Type";
            oDt.Columns["EMPLOYEENAME"].ColumnName = "Main Member/Employee";
            oDt.Columns["RELATION"].ColumnName = "Relation with Primary Insured/Main Member ";
            oDt.Columns["CLAIMTYPE"].ColumnName = "Claim Type";
            oDt.Columns["CLAIMFILTER"].ColumnName = "OP/SP Claim Type";
            oDt.Columns["ADATE"].ColumnName = "Admission Date";
            oDt.Columns["DDATE"].ColumnName = "Discharged Date";
            oDt.Columns["ROOMTYPE"].ColumnName = "Room/Ward Type";
            oDt.Columns["REQTIME"].ColumnName = "Submission Time";
            oDt.Columns["AUTHORIZEDTIME"].ColumnName = "Authorized Time";

            oDt.Columns["CLAIMSTATUS"].ColumnName = "Status";
            oDt.Columns["TIMEDIFF"].ColumnName = "TAT";
            oDt.Columns["POLNOMINEE"].ColumnName = "Nominee Name";
            oDt.Columns["ADAILMENT"].ColumnName = "Chief Complaints / Admission Ailment";
            oDt.Columns["PDIAGNOSIS1"].ColumnName = "Diagnosis";
            oDt.Columns["ProposedLineTreatment"].ColumnName = "Proposed Line of Treatment";
            oDt.Columns["PACKAGE_PRO"].ColumnName = "Package/Procedure Name";
            oDt.Columns["PACKAGE_RATE"].ColumnName = "Package/Procedure Rate";
            oDt.Columns["TREATMENTCOST"].ColumnName = "Claims Bill Amt.";
            oDt.Columns["APVR_AMT"].ColumnName = "Approver Amt.";
            oDt.Columns["EDC_AMT"].ColumnName = "ED Approved Amt.";
            oDt.Columns["TOTALAPPAMOUNT"].ColumnName = "Final Approved Amount";
            oDt.Columns["REMARKS"].ColumnName = "Remarks ";

            oDt.Columns["GROUPNAME"].ColumnName = "Group/Division";
            oDt.Columns["AGENTNAME"].ColumnName = "Agent Name";
            oDt.Columns["TATI"].ColumnName = "TAT-I";
            oDt.Columns["SUMASSURED"].ColumnName = "Total Sum Assured";
            oDt.Columns["REMAMT"].ColumnName = "Balance Sum Assured";
            oDt.Columns["CLAIMEDALLOWANCE"].ColumnName = "Claimed Rest Allowance";
            oDt.Columns["APPROVEDALLOWANCE"].ColumnName = "Approved Rest Allowance";
            oDt.Columns["FAMILYMEMBERS"].ColumnName = "No. Of Family Memb.";

            oDt.Columns.Remove("DATEORDER");


            string strBody = DataTable2ExcelString(oDt);
            Response.AppendHeader("Content-Type", "application/vnd.ms-excel");
            Response.AppendHeader("Content-disposition", "attachment; filename=ExpandedMISReport.xls");
            Response.Write(strBody);
            Response.End();

        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }

        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString();
        }
        finally
        {
            if (dt != null)
                dt.Dispose();
            claims_obj = null;
            //BALObj = null;
        }
    }

    #endregion

    #region PRIVATE METHODS
    private void GetProviders()
    {
        NewEntityBAL objNewEntityBAL = new NewEntityBAL();
        DataTable hospdt = null;
        DataTable dclabdt = null;
        DataTable providerdt = null;
        try
        {
            if (Application["AllHospitals"] == null)
            {
                Application["AllHospitals"] = objNewEntityBAL.GetALLHospitals();
            }
            if (Application["AllDCLabs"] == null)
            {
                Application["AllDCLabs"] = objNewEntityBAL.GetALLDCLabs();
            }
            hospdt = (DataTable)Application["AllHospitals"];
            dclabdt = (DataTable)Application["AllDCLabs"];
            providerdt = new DataTable();
            providerdt.Merge(hospdt);
            providerdt.Merge(dclabdt);
            DdlProvider.DataSource = providerdt;
            DdlProvider.DataTextField = providerdt.Columns[1].ToString();
            DdlProvider.DataValueField = providerdt.Columns[0].ToString();
            DdlProvider.DataBind();
            DdlProvider.Items.Insert(0, "Select Hospital/Lab");
            int count = providerdt.Rows.Count;
            DdlProvider.Items.Insert(count + 1, new ListItem("Other Hospitals", "OTHERS"));
        }
        finally
        {
            if (hospdt != null)
                hospdt.Dispose();

            if (dclabdt != null)
                dclabdt.Dispose();

            if (providerdt != null)
                providerdt.Dispose();
        }
    }

    public void getTPAZOne()
    {
        ZoneBAL objZoneBAL = new ZoneBAL();
        DataTable zonedt = null;
        try
        {
            string entitycode = Session["entitycode"].ToString();
            if (Cache["AffZone"] == null)
            {
                objZoneBAL.GetAffZone();
            }
            zonedt = (DataTable)Cache["AffZone"];
            bool flag = false;
            int i = 0;
            if (entitycode.Contains("CGHS"))
            {
                DDLtpaZone.Items.Insert(i, "Select CGHS Dispensary");
                DDLtpaZone.Items[i].Value = "0";
            }
            else if (entitycode.Contains("ECHS"))
            {
                DDLtpaZone.Items.Insert(i, "Select ECHS Polyclinics");
                DDLtpaZone.Items[i].Value = "0";
            }
            else
            {
                DDLtpaZone.Items.Insert(i, "Select TPA Zone");
                DDLtpaZone.Items[i].Value = "0";
            }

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
                DDLtpaZone.DataBind();
                DDLtpaZone.Items.Insert(0, "Select TPA Zone");
            }
        }
        finally
        {
            if (zonedt != null)
                zonedt.Dispose();

        }

    }

    private void FillAllInsuranceTpa()
    {
        string entitycode = Convert.ToString(Session["entitycode"]);
        string cachekey = "";
        DataTable dt = null;
        string entitytype = Session["entitytype"].ToString();
        string cardtypeenable = "";
        NewEntityBAL objNewEntityBAL = new NewEntityBAL(); 
        try
        {
            switch (entitytype)
            {
                case "I":
                    DdlInsurance.Visible = false;
                    lblInsurance.Visible = false;
                    cachekey = entitycode + "EnablePayerTPAAff";
                    if (Cache[cachekey] == null)
                    {
                        objNewEntityBAL.GetPayerTPAAff(entitycode);
                    }
                    cardtypeenable = Convert.ToString(Cache[cachekey]);
                    if (cardtypeenable == "Y")
                    {
                        cachekey = entitycode + "_PayerTPAAff";
                        if (Cache[cachekey] == null)
                        {
                            objNewEntityBAL.GetPayerTPAAff(entitycode);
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
                        objNewEntityBAL.GetPayerInsuranceAff(entitycode);
                    }
                    cardtypeenable = Convert.ToString(Cache[cachekey]);
                    if (cardtypeenable == "Y")
                    {
                        cachekey = entitycode + "_PayerInsuranceAff";
                        if (Cache[cachekey] == null)
                        {
                            objNewEntityBAL.GetPayerInsuranceAff(entitycode);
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
            if (dt != null)
                dt.Dispose();
        }
    }
      
    public string DataTable2ExcelString(System.Data.DataTable oDt)
    {
        StringBuilder sbTop = new StringBuilder();
        sbTop.Append("<html xmlns:o=\"urn:schemas-microsoft-com:office:office\" xmlns:x=\"urn:schemas-microsoft-com:office:excel\" ");//excel sheet line
        sbTop.Append("<xml><x:ExcelWorkbook><x:ExcelWorksheets><x:ExcelWorksheet><x:Name>" + oDt.TableName + "</x:Name><x:WorksheetOptions>");
        sbTop.Append("<x:ProtectStructure>False</x:ProtectStructure><x:ProtectWindows>False</x:ProtectWindows></x:ExcelWorkbook></xml>");
        sbTop.Append("<![endif]--></head><body><table>");
        string bottom = "</table></body></html>";
        StringBuilder sb = new StringBuilder();
        //Header
        sb.Append("<tr>");
        for (int i = 0; i < oDt.Columns.Count; i++)
        {
            sb.Append("<td><b>" + oDt.Columns[i].ColumnName + "</b></td>");
        }
        sb.Append("</tr>");
        //Items
        for (int x = 0; x < oDt.Rows.Count; x++)
        {
            if (x % 2 == 0)
            {
                //sb.Append("<tr style='background-color:#e0e4ee'>");
                sb.Append("<tr>");
            }
            else
            {
                sb.Append("<tr>");
            }
            for (int i = 0; i < oDt.Columns.Count; i++)
            {
                sb.Append("<td>" + oDt.Rows[x][i] + "</td>");
            }
            sb.Append("</tr>");
        }
        string SSxml = sbTop.ToString() + sb.ToString() + bottom;
        return SSxml;
    }
 
    private ReImbursementClaimsMISBO GenerateBO()
    {
        claims_obj = new ReImbursementClaimsMISBO();
        string btntype = ViewState["btntype"].ToString();
        try
        {
            claims_obj.BtnType = btntype;
            if (DDLAppType.SelectedIndex > 0)
            {
                claims_obj.CLAIMTYPE = DDLAppType.SelectedItem.Text;
            }
            if (DdlStatus.SelectedIndex > 0)
            {
                if (btntype.Equals("ED-CLAIMS"))
                {
                    claims_obj.edc_status = DdlStatus.SelectedItem.Text + "-ED";
                   
                }
                else
                {
                    claims_obj.CLAIMSTATUS = DdlStatus.SelectedItem.Text ;
                   
                }

            }
            if (DdlProvider.SelectedIndex > 0)
            {
                claims_obj.HOSPCODE = DdlProvider.SelectedValue.Trim();
               
            }
            if (DDLtpaZone.SelectedIndex > 0)
            {
                claims_obj.TPAZONE = DDLtpaZone.SelectedItem.Text.Trim();
            }
            if (DdlTpa.SelectedIndex > 0)
            {
                claims_obj.PR_TPACODE = DdlTpa.SelectedValue.Trim();
            }
            if (DdlInsurance.SelectedIndex > 0)
            {
                claims_obj.pr_inscomp = DdlInsurance.SelectedValue.Trim();
            }
            if (DdlVillage.SelectedIndex > 0)
            {
                claims_obj.VILLAGE = DdlVillage.SelectedItem.Text.Trim();
            }
            if (DdlFamilyType.SelectedIndex > 0)
            {
                claims_obj.FAMILYTYPE = DdlFamilyType.SelectedItem.Text.Trim();
            }
            if (DdlOPvisit.SelectedIndex > 0)
            {
                claims_obj.VISITTYPE = DdlOPvisit.SelectedValue.Trim();
            }
            if (DdlSPClaimType.SelectedIndex > 0)
            {
                claims_obj.SP_CLAIMTYPE = DdlSPClaimType.SelectedItem.Text.Trim();
            }
            claims_obj.FilterType = DdlDateFilter.SelectedValue.Trim();
            if ((txtFromDate.Value.Length == 10) && (txtToDate.Value.Length == 10))
            {
                if (objHelperUI.IsDate(txtFromDate.Value.Trim(), txtToDate.Value.Trim()))
                {
                    claims_obj.FromDate = txtFromDate.Value.Trim();
                    claims_obj.ToDate = txtToDate.Value.Trim();

                }
            }
            return claims_obj;
        }
        finally
        {
            claims_obj = null;
        }
        
    }
    #endregion

    
}
