using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;


public partial class CGHS_HealthCampNewAttendee : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    HCAttendeeBAL objHCAttendeeBAL = null;
    HelperBAL objHelperBAL = null;    
    MasterVillageBAL objVillageBAL = null;
    EntityMemberDistrictBAL objDistrictBAL = null;
    entityMemberTalukBAL objTalukBAL = null;
    DrugListMasterBAL objDrugListMasterBAL = null;
    NewEntityBAL objEntityBAL = null;
    MasterCardBAL objMasterCardBAL =null;
    HCAttendeeBO objHCAttendeeBO = null;
    NewEntityBAL objNewEntityBAL = null;
    HCOprationProcedureMasterBAL objHCOprationProcedureMasterBAL = null;
    HelperDateUI objHelperDateUI = null;
    HospitalEmpanelmentMasterBAL objHospitalEmpanelmentMasterBAL = null;

    #endregion

    #region EVENT METHODS
    protected void Page_Load(object sender, EventArgs e)
    {
        DataTable dt = null;
        try
        {
            string logOutURL = "~/hConnect/SessionExpiredhCon.htm";
            string redirectURL = "~/CGHS/HealthCampAttendee.aspx";
            if (Session["userid"] == null)
            {
                Response.Redirect(logOutURL);
            }
            else
            {
                txtContact.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                txtContact.Attributes.Add("OnPaste", "javascript:return false;");
                txtRefHospContact.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                txtRefHospContact.Attributes.Add("OnPaste", "javascript:return false;");
                txtQty.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                txtQty.Attributes.Add("OnPaste", "javascript:return false;");
                
                Lblmsg.Text = "";
                if (!IsPostBack)
                {
                    string userrole = Convert.ToString(Session["userrole"]);
                    string refno = "";
                    refno = Convert.ToString(Request.QueryString["refno"]);
                    string attendeeId = "";
                    attendeeId = Convert.ToString(Request.QueryString["attendeeid"]);
                    string entityType = Convert.ToString(Session["entitytype"]);                    
                    string entityCode = Convert.ToString(Session["entitycode"]);
                                      

                    if (!string.IsNullOrEmpty(refno))
                    {
                        if (!IsCampIdValid(refno, entityType, entityCode))
                        {
                            string msg = "Invalid Camp Id !!";
                            Session["msg"] = msg;
                            Response.Redirect(redirectURL);
                        }
                        else
                        {
                            if (refno.Length > 3)
                            {                                
                                string payercode = "";
                                objHelperBAL = new HelperBAL();
                                objHCAttendeeBAL = new HCAttendeeBAL();
                                if (entityType.Equals("T"))
                                {
                                    payercode = entityCode;
                                }
                                else
                                {
                                    payercode = GetPayerCode();
                                }

                                DataTable HCDetailsdt = null;
                                HCDetailsdt = new DataTable();
                                HCDetailsdt = objHCAttendeeBAL.GetHealthCampDetails(entityType, entityCode, refno);
                                if (HCDetailsdt.Rows.Count > 0)
                                {
                                    FillHCDetails(HCDetailsdt);
                                    FillScreeningDoc();
                                }

                                string cachekey = payercode + "EnablePayerCardType";
                                dt = new DataTable();
                                objMasterCardBAL = new MasterCardBAL();
                                if (Cache[cachekey] == null)
                                {
                                    objMasterCardBAL.GetCardType(payercode);
                                }
                                string villageenable = Convert.ToString(Cache[cachekey]);
                                if (villageenable == "Y")
                                {
                                    cachekey = payercode + "_PayerCardType";

                                    if (Cache[cachekey] == null)
                                    {
                                        objMasterCardBAL.GetCardType(payercode);
                                    }

                                    dt = (DataTable)Cache[cachekey];
                                    ddlCardType.DataSource = dt;
                                    ddlCardType.DataTextField = Convert.ToString(dt.Columns[1]);
                                    ddlCardType.DataValueField = Convert.ToString(dt.Columns[0]);
                                    ddlCardType.DataBind();

                                    ddlCardType.Items.Insert(0, "Select Card Type");
                                    ddlCardType.Items[0].Value = "0";
                                }

                                ddlCaste.Items.AddRange(objHelperBAL.GetCaste());
                                ddlRelationship.Items.AddRange(objHelperBAL.GetRelation());


                                objVillageBAL = new MasterVillageBAL();
                                cachekey = payercode + "EnablePayerVillage";
                                if (Cache[cachekey] == null)
                                {
                                    objVillageBAL.GetPayerVillage(payercode);
                                }
                                villageenable = Convert.ToString(Cache[cachekey]);
                                if (villageenable == "Y")
                                {
                                    cachekey = payercode + "_PayerVillage";
                                    if (Cache[cachekey] == null)
                                    {
                                        objVillageBAL.GetPayerVillage(payercode);
                                    }
                                    dt = (DataTable)Cache[cachekey];
                                    ddlVillage.DataSource = dt;
                                    ddlVillage.DataTextField = Convert.ToString(dt.Columns[1]);
                                    ddlVillage.DataValueField = Convert.ToString(dt.Columns[0]);
                                    ddlVillage.DataBind();
                                    ddlVillage.Items.Insert(0, "Select Village");
                                    ddlVillage.Items[0].Value = "0";
                                }

                                cachekey = payercode + "EnablePayerDistrict";
                                objDistrictBAL = new EntityMemberDistrictBAL();
                                if (Cache[cachekey] == null)
                                {
                                    objDistrictBAL.GetPayerDistrict(payercode);
                                }
                                villageenable = Convert.ToString(Cache[cachekey]);
                                if (villageenable == "Y")
                                {
                                    cachekey = "EntityDistrict_" + payercode;
                                    if (Cache[cachekey] == null)
                                    {
                                        objDistrictBAL.GetEntityDistrict(payercode);
                                    }
                                    dt = (DataTable)Cache[cachekey];
                                    ddlDistrict.DataSource = dt;
                                    ddlDistrict.DataTextField = Convert.ToString(dt.Columns[0]);
                                    ddlDistrict.DataValueField = Convert.ToString(dt.Columns[0]);
                                    ddlDistrict.DataBind();
                                    ddlDistrict.Items.Insert(0, "Select District");
                                    ddlDistrict.Items[0].Value = "0";
                                }

                                cachekey = payercode + "EnablePayerTaluk";
                                objTalukBAL = new entityMemberTalukBAL();
                                if (Cache[cachekey] == null)
                                {
                                    objTalukBAL.GetEntityTaluk(payercode);
                                }
                                villageenable = Convert.ToString(Cache[cachekey]);
                                if (villageenable == "Y")
                                {
                                    cachekey = payercode + "_PayerTaluk";
                                    if (Cache[cachekey] == null)
                                    {
                                        objTalukBAL.GetEntityTaluk(payercode);
                                    }
                                    dt = (DataTable)Cache[cachekey];
                                    ddlTaluk.DataSource = dt;
                                    ddlTaluk.DataTextField = Convert.ToString(dt.Columns[0]);
                                    ddlTaluk.DataValueField = Convert.ToString(dt.Columns[0]);
                                    ddlTaluk.DataBind();
                                    ddlTaluk.Items.Insert(0, "Select Taluk");
                                    ddlTaluk.Items[0].Value = "0";
                                }
                                cachekey = payercode + "EnableDrugList";
                                Cache.Remove(cachekey);
                                objDrugListMasterBAL = new DrugListMasterBAL();
                                if (Cache[cachekey] == null)
                                {
                                    objDrugListMasterBAL.GetBrandName(payercode);
                                }
                                villageenable = Convert.ToString(Cache[cachekey]);
                                if (villageenable == "Y")
                                {
                                    cachekey = payercode + "_EnableDrugList";
                                    if (Cache[cachekey] == null)
                                    {
                                        objDrugListMasterBAL.GetBrandName(payercode);
                                    }
                                    dt = (DataTable)Cache[cachekey];
                                    ddlBrandName.DataSource = dt;
                                    ddlBrandName.DataTextField = Convert.ToString(dt.Columns[1]);
                                    ddlBrandName.DataValueField = Convert.ToString(dt.Columns[0]);
                                    ddlBrandName.DataBind();
                                    ddlBrandName.Items.Insert(0, "Select Brand Name");
                                    ddlBrandName.Items[0].Value = "0";
                                }
                                objNewEntityBAL = new NewEntityBAL();
                                DataTable hsdt = new DataTable();
                                hsdt = objNewEntityBAL.GetAffHospitals(payercode);
                                ddlRefHospName.DataSource = hsdt;
                                ddlRefHospName.DataTextField = Convert.ToString(hsdt.Columns[1]);
                                ddlRefHospName.DataValueField = Convert.ToString(hsdt.Columns[0]);
                                ddlRefHospName.DataBind();
                                ddlRefHospName.Items.Insert(0, "Select Hospital Name");
                                ddlRefHospName.Items[0].Value = "0";

                                objHCOprationProcedureMasterBAL = new HCOprationProcedureMasterBAL();
                                DataTable opdt = new DataTable();
                                cachekey = "OpProcedure_" + payercode;
                                if (Cache[cachekey] == null)
                                {
                                    opdt = objHCOprationProcedureMasterBAL.GetOpProcedure(payercode);
                                    Cache.Insert(cachekey, opdt, null, DateTime.MaxValue, TimeSpan.FromDays(1));
                                }
                                opdt = (DataTable)Cache[cachekey];
                                ddlOpProcedure.DataSource = opdt;
                                ddlOpProcedure.DataTextField = Convert.ToString(opdt.Columns[2]);
                                ddlOpProcedure.DataValueField = Convert.ToString(opdt.Columns[0]);
                                ddlOpProcedure.DataBind();
                                ddlOpProcedure.Items.Insert(0, "Select Op Procedure");
                                ddlOpProcedure.Items[0].Value = "0";

                                if (!string.IsNullOrEmpty(attendeeId))
                                {
                                    if (attendeeId.Length > 3)
                                    {
                                        lblHeaderAttendee.Text = "Update Attendee Information for healthcamp attendee id: " + attendeeId;
                                        BtnSave.Text = "Update";
                                        BtnPrint.Visible = true;
                                        FillAttendeeDetails(refno, attendeeId);
                                    }
                                }
                            }
                            else
                            {
                                Response.Redirect(redirectURL);
                            }
                        }
                    }
                    else
                    {
                        Response.Redirect(redirectURL);
                    }
                }                
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be an HttpException. Please inform the IT Team !!" + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. Please inform the IT Team !!" + ex.ToString();
        }
    }
     
    protected void ddlGenericName_OnSelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            string genName = ddlGenericName.SelectedItem.Text.Trim();
            string brandname = ddlBrandName.SelectedItem.Text.Trim();
            objDrugListMasterBAL = new DrugListMasterBAL();
            DataTable dt = new DataTable();
            string entitycode = "";
            entitycode = GetPayerCode();
            dt = objDrugListMasterBAL.GetDrugClass(genName, brandname, entitycode);
            ddlClass.DataSource = dt;
            ddlClass.DataTextField = Convert.ToString(dt.Columns[0]);
            ddlClass.DataValueField = Convert.ToString(dt.Columns[0]);
            ddlClass.DataBind();
            ddlClass.Items.Insert(0, "Select Class");
            ddlClass.Items[0].Value = "0";
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be an HttpException. Please inform the IT Team !!" + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. Please inform the IT Team !!" + ex.ToString();
        }
    }  

    protected void ddlBrandName_OnSelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            if (ddlBrandName.SelectedIndex > 0)
            {
                string drugListId = ddlBrandName.SelectedValue;
                objDrugListMasterBAL = new DrugListMasterBAL();
                DataTable dt = new DataTable();
                string entitycode = "";
                entitycode = GetPayerCode();
                dt = objDrugListMasterBAL.GetGenericNClassName(drugListId);
                if (dt.Rows.Count > 0)
                {
                    ddlGenericName.Items.Clear();
                    ddlClass.Items.Clear();
                    ddlGenericName.Items.Add(dt.Rows[0]["GENERIC_NAME"].ToString());
                    ddlClass.Items.Add(dt.Rows[0]["CLASS"].ToString());
                }
                else
                {
                    ddlGenericName.Items.Clear();
                    ddlClass.Items.Clear();
                }
            }
            else
            {
                ddlGenericName.Items.Clear();
                ddlClass.Items.Clear();
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be an HttpException. Please inform the IT Team !!" + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. Please inform the IT Team !!" + ex.ToString();
        }
    }

    protected void btnAddDP_OnClick(object sender, EventArgs e)
    {
        if (!validateDrugListFields())
        {
            return;
        }
        string entitycode = "";
        entitycode = GetPayerCode();
        string GenericName = ddlGenericName.SelectedItem.Text.Trim();
        string BrandName = ddlBrandName.SelectedItem.Text.Trim();
        string ClassName = ddlClass.SelectedItem.Text.Trim();
        string Strenght = txtStrenght.Text.Trim();
        string Qty = txtQty.Text.Trim();
        string DrugListId = "";
        string msg = "There is No Item to Show !!";
        DataTable DrugDetailsdt = null;
        DataTable NewDrugDetailsdt = null;        
        try
        {
            objDrugListMasterBAL = new DrugListMasterBAL();
            DrugDetailsdt = new DataTable();
            NewDrugDetailsdt = new DataTable();
            DrugDetailsdt.Columns.Add("DRUG_LIST_ID",typeof(decimal));
            DrugDetailsdt.Columns.Add("GENERIC_NAME",typeof(string));
            DrugDetailsdt.Columns.Add("BRAND_NAME",typeof(string));
            DrugDetailsdt.Columns.Add("CLASS",typeof(string));
            DrugDetailsdt.Columns.Add("STRENGTH",typeof(string));
            DrugDetailsdt.Columns.Add("QTY",typeof(decimal));
            NewDrugDetailsdt = DrugDetailsdt.Clone();
            DrugListId = objDrugListMasterBAL.GetDrugListId(GenericName, BrandName, ClassName, entitycode);
            DataRow dr = NewDrugDetailsdt.NewRow();
            dr["DRUG_LIST_ID"] = Convert.ToString(DrugListId);
            dr["GENERIC_NAME"] = Convert.ToString(GenericName);
            dr["BRAND_NAME"] = Convert.ToString(BrandName);
            dr["CLASS"] = Convert.ToString(ClassName);
            dr["STRENGTH"] = Convert.ToString(Strenght);
            dr["QTY"] = Convert.ToString(Qty);
            NewDrugDetailsdt.Rows.Add(dr);
            if (ViewState["DrugDetailsPrescribedDt"] != null)
            {
                DrugDetailsdt = (DataTable)ViewState["DrugDetailsPrescribedDt"];
                DrugDetailsdt.Merge(NewDrugDetailsdt);
                ViewState["DrugDetailsPrescribedDt"] = DrugDetailsdt;
                gdDrugPrescribed.DataSource = DrugDetailsdt;
                gdDrugPrescribed.DataBind();               
                if (DrugDetailsdt.Rows.Count < 1)
                {
                    Lblmsg.Text = msg;
                }
            }
            else
            {
                gdDrugPrescribed.DataSource = NewDrugDetailsdt;
                gdDrugPrescribed.DataBind();
                ViewState["DrugDetailsPrescribedDt"] = NewDrugDetailsdt;
                if (NewDrugDetailsdt.Rows.Count < 1)
                {
                    Lblmsg.Text = msg;
                }
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be an HttpException. Please inform the IT Team !!" + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. Please inform the IT Team !!" + ex.ToString();
        }
        finally
        {
            if (DrugDetailsdt != null) { DrugDetailsdt.Dispose(); }
            if (NewDrugDetailsdt != null) { NewDrugDetailsdt.Dispose(); }

        }   
    }

    protected void gdDrugPrescribed_OnRowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {            
            if (e.Row.RowType == DataControlRowType.DataRow)
            {               
                LinkButton db = (LinkButton)e.Row.FindControl("LinkButton2") as LinkButton;
                db.OnClientClick = string.Format("return confirm('Are You Sure To Delete The Prescribed Drug ?')");
            }            
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be network problem !!";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There Seems to be an Exception. Please Inform the IT Team !! " + ex.ToString();
        }
    }

    protected void gdDrugPrescribed_OnRowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        DataTable dt = new DataTable();
        dt = (DataTable)ViewState["DrugDetailsPrescribedDt"];
        string attendeeId = Convert.ToString(Request.QueryString["attendeeid"]);        
        objHCAttendeeBAL = new HCAttendeeBAL();
        try
        {
            if (dt.Rows.Count > 0)
            {
                DataRow dr = dt.Rows[e.RowIndex];
                string drugListId = Convert.ToString(dr[0]);
                dt.Rows.RemoveAt(e.RowIndex);
                if (!string.IsNullOrEmpty(attendeeId))
                {
                    objHCAttendeeBAL.DeleteDrugPres(attendeeId, drugListId);
                }
                gdDrugPrescribed.DataSource = dt;
                gdDrugPrescribed.DataBind();
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be an HttpException. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. Please inform the IT Team!!" + ex.ToString();
        }
        finally
        {
            if (dt != null)
            {
                dt.Dispose();
            }
            objHCAttendeeBAL = null;
        }
    }

    protected void btnAddTests_OnClick(object sender, EventArgs e)
    {
        if (!validateTestAndInvestigation())
        {
            return;
        }
        string entitycode = "";
        entitycode = GetPayerCode();       
        string TestID = "";
        string TestName = "";
        DataTable TestDetailsdt = null;
        DataTable NewTestdt = null;
        string msg = "There is No Item to Show !!";       
        try
        {
            objDrugListMasterBAL = new DrugListMasterBAL();
            TestDetailsdt = new DataTable();
            NewTestdt = new DataTable();
            TestDetailsdt.Columns.Add("TEST_ID",typeof(decimal));
            TestDetailsdt.Columns.Add("TEST_NAME",typeof(string));
         
            NewTestdt = TestDetailsdt.Clone();
            TestID = hidTestsAndInvestigations.Value;
            TestName = txtTestsAndInvestigations.Text;
            DataRow dr = NewTestdt.NewRow();
            dr["TEST_ID"] = Convert.ToString(TestID);
            dr["TEST_NAME"] = Convert.ToString(TestName);           
            NewTestdt.Rows.Add(dr);
            if (ViewState["TestsInvestigationsDt"] != null)
            {
                TestDetailsdt = (DataTable)ViewState["TestsInvestigationsDt"];
                TestDetailsdt.Merge(NewTestdt);
                ViewState["TestsInvestigationsDt"] = TestDetailsdt;
                gdTestsAndInvestigations.DataSource = TestDetailsdt;
                gdTestsAndInvestigations.DataBind();               
                if (TestDetailsdt.Rows.Count < 1)
                {
                    Lblmsg.Text = msg;
                }
            }
            else
            {
                gdTestsAndInvestigations.DataSource = NewTestdt;
                gdTestsAndInvestigations.DataBind();
                ViewState["TestsInvestigationsDt"] = NewTestdt;
                if (NewTestdt.Rows.Count < 1)
                {
                    Lblmsg.Text = msg;
                }
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be an HttpException. Please inform the IT Team !!" + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. Please inform the IT Team !!" + ex.ToString();
        }
        finally
        {
            if (TestDetailsdt != null) { TestDetailsdt.Dispose(); }
            if (NewTestdt != null) { NewTestdt.Dispose(); }

        }   
    }

    protected void gdTestsAndInvestigations_OnRowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                LinkButton db = (LinkButton)e.Row.FindControl("LinkButton1") as LinkButton;
                db.OnClientClick = string.Format("return confirm('Are You Sure To Delete The Selected Test And Investigation ?')");
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be network problem !!";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There Seems to be an Exception. Please Inform the IT Team !! " + ex.ToString();
        }
    }

    protected void gdTestsAndInvestigations_OnRowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        DataTable dt = new DataTable();
        dt = (DataTable)ViewState["TestsInvestigationsDt"];
        string attendeeId = Convert.ToString(Request.QueryString["attendeeid"]);        
        objHCAttendeeBAL = new HCAttendeeBAL();
        try
        {
            if (dt.Rows.Count > 0)
            {
                DataRow dr = dt.Rows[e.RowIndex];
                string testid = Convert.ToString(dr[0]);
                dt.Rows.RemoveAt(e.RowIndex);
                if (!string.IsNullOrEmpty(attendeeId))
                {
                    objHCAttendeeBAL.DeleteTest(attendeeId, testid);
                }
                gdTestsAndInvestigations.DataSource = dt;                
                gdTestsAndInvestigations.DataBind();
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be an HttpException. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. Please inform the IT Team!!" + ex.ToString();
        }
        finally
        {
            if (dt != null)
            {
                dt.Dispose();
            }
        }
    }

    protected void btnAddPD_OnClick(object sender, EventArgs e)
    {
        if (!validateProvisionalDiag())
        {
            return;
        }
        string entitycode = "";
        entitycode = GetPayerCode();
        string ProvisionalICD = "";
        string ICDcode = "";
        string ICDName = "";
        DataTable ICDDetailsdt = null;
        DataTable NewICDdt = null;
        string msg = "There is No Item to Show !!";
        try
        {
            objDrugListMasterBAL = new DrugListMasterBAL();
            ICDDetailsdt = new DataTable();
            NewICDdt = new DataTable();
            ICDDetailsdt.Columns.Add("ICD_CODE",typeof(string));
            //ICDDetailsdt.Columns.Add(new DataColumn("ICD_DESCRIPTION"));

            NewICDdt = ICDDetailsdt.Clone();
            //TestID = hidTestsAndInvestigations.Value;
            ICDcode = txtProvisionalDiagnosis.Text;
            ICDName = txtProvisionalDiagnosis.Text;
            DataRow dr = NewICDdt.NewRow();
            dr["ICD_CODE"] = Convert.ToString(ICDcode);
            //dr["ICD_DESCRIPTION"] = Convert.ToString(ICDName);
            NewICDdt.Rows.Add(dr);
            if (ViewState["ProvisionalDiagDt"] != null)
            {
                ICDDetailsdt = (DataTable)ViewState["ProvisionalDiagDt"];
                ICDDetailsdt.Merge(NewICDdt);
                ViewState["ProvisionalDiagDt"] = ICDDetailsdt;
                gdProvisionalDiagnosis.DataSource = ICDDetailsdt;
                gdProvisionalDiagnosis.DataBind();
                if (ICDDetailsdt.Rows.Count < 1)
                {
                    Lblmsg.Text = msg;
                }
            }
            else
            {
                gdProvisionalDiagnosis.DataSource = NewICDdt;
                gdProvisionalDiagnosis.DataBind();
                ViewState["ProvisionalDiagDt"] = NewICDdt;
                if (NewICDdt.Rows.Count < 1)
                {
                    Lblmsg.Text = msg;
                }
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be an HttpException. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. Please inform the IT Team!!" + ex.ToString();
        }
        finally
        {
            if (ICDDetailsdt != null)
            {
                ICDDetailsdt.Dispose();
            }
            if (NewICDdt != null)
            {
                NewICDdt.Dispose();
            }
        }
    }

    protected void gdProvisionalDiagnosis_OnRowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                LinkButton db = (LinkButton)e.Row.FindControl("LinkButton3") as LinkButton;
                db.OnClientClick = string.Format("return confirm('Are You Sure To Delete The Provisional Diagnosis ?')");
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be network problem !!";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There Seems to be an Exception. Please Inform the IT Team !! " + ex.ToString();
        }
    }

    protected void gdProvisionalDiagnosis_OnRowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        DataTable dt = new DataTable();
        dt = (DataTable)ViewState["ProvisionalDiagDt"];
        string attendeeId = Convert.ToString(Request.QueryString["attendeeid"]);        
        objHCAttendeeBAL = new HCAttendeeBAL();
        try
        {
            if (dt.Rows.Count > 0)
            {
                DataRow dr = dt.Rows[e.RowIndex];
                string icdCode = Convert.ToString(dr[0]);
                dt.Rows.RemoveAt(e.RowIndex);
                if (!string.IsNullOrEmpty(attendeeId))
                {
                    objHCAttendeeBAL.DeleteProvDiag(attendeeId, icdCode);
                }
                gdProvisionalDiagnosis.DataSource = dt;
                gdProvisionalDiagnosis.DataBind();
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be an HttpException. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. Please inform the IT Team!!" + ex.ToString();
        }
        finally
        {
            if (dt != null)
            {
                dt.Dispose();
            }
        }
    }

    protected void BtnSave_OnClick(object sender, EventArgs e)
    {
        string refno = Convert.ToString(Request.QueryString["refno"]);
        string redirectUrl = "";
        bool isSaved = false;
        if (!string.IsNullOrEmpty(refno))
        {
            redirectUrl += "~/CGHS/HealthCampAttendee.aspx?refno=" + refno;
        }
        else
        {
            redirectUrl += "~/CGHS/HealthCampAttendee.aspx";
        }
        try
        {
            if (FinalValidation())
            {
                SaveAttendeeDetails();
                isSaved = true;
            }
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString();
        }
        finally
        {
            if (isSaved)
            {
                Response.Redirect(redirectUrl);
            }
        }
    }

    protected void ddlRefHospName_OnSelectedIndexChanged(object sender, EventArgs e)
    {        
        hidRefHospCode.Value = "";
        string Key="RefHospCode"+ Session.SessionID;
        if (ddlRefHospName.SelectedIndex > 1)
        {
            hidRefHospCode.Value = ddlRefHospName.SelectedItem.Value;            
        }
        string cachekey = "Specialist" + Session.SessionID;
        Cache.Remove(cachekey);        
        Session[Key] = hidRefHospCode.Value;                
        FillSpeciality();
    }

    protected void BtnPrint_OnClick(object sender, EventArgs e)
    {
        string refno = Convert.ToString(Request.QueryString["refno"]);
        string attendeeid = Convert.ToString(Request.QueryString["attendeeid"]);
        try
        {
            if ((!string.IsNullOrEmpty(refno)) && (!string.IsNullOrEmpty(attendeeid)))
            {
                string RefferalCard = "HealthCampAttendeePrint.aspx";
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.open('" + RefferalCard + "?refno=" + refno + "&attendeeid=" + attendeeid + "','Form','menubar=1,scrollbars=1,resizable=1,height=800,width=900');", true);
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('attendee not found !!')", true);
            }
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString();
        }
    }
    #endregion

    #region PRIVATE METHODS
    private void FillHCDetails(DataTable dt)
    {
        lblCampId.Text = Convert.ToString(dt.Rows[0]["REFNO"]);
        hidParticipatingHospCode.Value = Convert.ToString(dt.Rows[0]["HOSPCODE"]);
        lblParticipatingHospital.Text = Convert.ToString(dt.Rows[0]["HOSPNAME"]);       
        lblDateFrom.Text = Convert.ToString(dt.Rows[0]["DATEFROM"]);
        lblDateTo.Text = Convert.ToString(dt.Rows[0]["DATETO"]);
        lblHospAddress.Text = Convert.ToString(dt.Rows[0]["HOSPADDRESS"]);
        lblCampType.Text = Convert.ToString(dt.Rows[0]["CAMPTYPE"]);
        lblCampAddress.Text = Convert.ToString(dt.Rows[0]["HCADDRESS"]);
        lblContactNo.Text = Convert.ToString(dt.Rows[0]["HOSPCONTACT"]);
        lblCoordinatorName.Text = Convert.ToString(dt.Rows[0]["HCCOORDINATOR"]);
        lblCampDoctorName.Text = Convert.ToString(dt.Rows[0]["HCDOCNAME"]);
        foreach (DataRow dr in dt.Rows)
        {
            lblSpecialitiesCovered.Text += Convert.ToString(dr["SPECIALITIES"])+"</br>";
        }
    }

    private DataTable SaveDrugPrescribed()
    {
        DataTable dt = null;
        dt = new DataTable();

        dt.Columns.Add("Drug_List_Id",typeof(decimal));
        dt.Columns.Add("Drug_Strength",typeof(string));
        dt.Columns.Add("Drug_Quantity",typeof(decimal));
        foreach (GridViewRow Gr in gdDrugPrescribed.Rows)
        {
            DataRow dr = dt.NewRow();
            string genName = Gr.Cells[1].Text;
            string brandName = Gr.Cells[2].Text;
            string className = Gr.Cells[3].Text;
            HiddenField hidDrugId = (HiddenField)Gr.Cells[0].FindControl("hidDrugId") as HiddenField;
            string id = hidDrugId.Value;
            dr["Drug_List_Id"] = id;
            dr["Drug_Strength"] = Gr.Cells[4].Text;
            dr["Drug_Quantity"] = Gr.Cells[5].Text;
            dt.Rows.Add(dr);
        }
        return dt;
    }

    private DataTable SaveTestInvestigation()
    {
        DataTable dt = null;
        dt = new DataTable();

        dt.Columns.Add("TEST_ID",typeof(decimal));            
        foreach (GridViewRow Gr in gdTestsAndInvestigations.Rows)
        {                
            DataRow dr = dt.NewRow();                
            HiddenField testId = (HiddenField)Gr.Cells[0].FindControl("hidTestId") as HiddenField;
            string id= testId.Value;
            dr["TEST_ID"] = id;
            dt.Rows.Add(dr);
        }

        return dt;
    }

    private DataTable SaveProvisionalDiag()
    {
        DataTable dt = null;
        dt = new DataTable();

        dt.Columns.Add("ICD_CODE",typeof(string));
        foreach (GridViewRow Gr in gdProvisionalDiagnosis.Rows)
        {
            DataRow dr = dt.NewRow();
            string TestId = Gr.Cells[0].Text;
            dr["ICD_CODE"] = TestId;
            dt.Rows.Add(dr);
        }

        return dt;
    }

    private void SaveAttendeeDetails()
    {        
        HelperDateUI objHelperDateUI = null;
        DataTable DrugPrescribedTable = null;
        DataTable TestInvestigationTable = null;
        DataTable ProvisionalDiagTable = null;
        string entitycode = "";
        entitycode = Convert.ToString(Session["entitycode"]);
        //entitycode = GetPayerCode();
        string userid = Convert.ToString(Session["userid"]);
        string RefNo = Convert.ToString(Request.QueryString["refno"]);
        string AttendeeId = Convert.ToString(Request.QueryString["attendeeid"]);        
        string msg = "";
        try
        {

            objHCAttendeeBO = new HCAttendeeBO();
            objHelperDateUI = new HelperDateUI();
            objHCAttendeeBAL = new HCAttendeeBAL();
            if (AttendeeId != null)
            {
                objHCAttendeeBO.ATTENDEE_ID = Convert.ToInt32(AttendeeId);
            }
            objHCAttendeeBO.ENTITY_CODE = entitycode;
            objHCAttendeeBO.ATTENDEE = txtAttendeeName.Text.Trim();
            if (ddlCardType.SelectedIndex > 0)
            {
                objHCAttendeeBO.CARD_TYPE = ddlCardType.SelectedItem.Text;
            }
            objHCAttendeeBO.CARD_NO = txtCardNo.Text.Trim();
            objHCAttendeeBO.FAMILY_HEAD_NAME = txtFamilyHeadName.Text.Trim(); ;
            if (ddlCaste.SelectedIndex > 0)
            {
                objHCAttendeeBO.CASTE = ddlCaste.SelectedItem.Text;
            }
            if (ddlRelationship.SelectedIndex > 0)
            {
                objHCAttendeeBO.RELATIONSHIP_WITH_MAIN_MEMB = ddlRelationship.SelectedItem.Text.Trim();
            }
            objHCAttendeeBO.OCCUPATION = txtOccupation.Text.Trim();
            objHCAttendeeBO.PATIENT_VISIT_DATE = objHelperDateUI.IndiaToUS(txtVisitDate.Value);
            objHCAttendeeBO.ADDRESS = txtAttendeeAddress.Text.Trim();
            objHCAttendeeBO.SMART_CARD_NO = txtSmartCardNo.Text.Trim();
            if (ddlVillage.SelectedIndex > 0)
            {
                objHCAttendeeBO.VILLAGE = ddlVillage.SelectedItem.Text;
            }
            objHCAttendeeBO.DATE_OF_BIRTH = objHelperDateUI.IndiaToUS(txtDOB.Value);
            if (rbSex.SelectedItem.Text == "Male")
            {
                objHCAttendeeBO.SEX = "M";
            }
            else
            {
                objHCAttendeeBO.SEX = "F";
            }
            if (ddlTaluk.SelectedIndex > 0)
            {
                objHCAttendeeBO.TALUK = ddlTaluk.SelectedItem.Text;
            }
            if (ddlDistrict.SelectedIndex > 0)
            {
                objHCAttendeeBO.DISTRICT = ddlDistrict.SelectedItem.Text;
            }
            objHCAttendeeBO.CONTACT_NO = txtContact.Text.Trim();
            int CCID = 0;
            Int32.TryParse((hidChiefComplaint.Value), out CCID);
            objHCAttendeeBO.CHIEF_COMPLAINT_ID = Convert.ToInt32(CCID);
            int SSID = 0;
            Int32.TryParse((hidSignsAndSymptoms.Value), out SSID);
            objHCAttendeeBO.SIGNS_AND_SYMPTOMS_ID = Convert.ToInt32(SSID);
            if (rbPT.SelectedItem != null)
            {
                if (rbPT.SelectedItem.Text == "InPatient")
                {
                    objHCAttendeeBO.PATIENT_TYPE = "IP";
                }
                else if (rbPT.SelectedItem.Text == "OutPatient")
                {
                    objHCAttendeeBO.PATIENT_TYPE = "OP";
                }
            }
            if (ddlOpProcedure.SelectedIndex > 0)
            {
                objHCAttendeeBO.NAME_OF_OP_PROCEDURE = ddlOpProcedure.SelectedItem.Text;
            }
            objHCAttendeeBO.FINAL_DIAG_ICD_CODE = txtFinalDiagnosis.Text.Trim();
            if (ddlScreeningDoctor.SelectedIndex > 0)
            {
                objHCAttendeeBO.SCREENING_DOCTOR_ID = Convert.ToInt32(ddlScreeningDoctor.SelectedItem.Value);
            }

            if (ddlRefHospName.SelectedIndex > 0)
            {
                objHCAttendeeBO.REFERED_HOSP_CODE = ddlRefHospName.SelectedItem.Value;
            }

            string addate = txtReportingDate.Value.Trim() + " " + ddlhour.SelectedValue + ":" + TxtMin.Text.Trim() + " " + ddlampm.SelectedItem.Text;
            objHCAttendeeBO.REPORTING_DATE = objHelperDateUI.IndiaToUS(addate);
            objHCAttendeeBO.HOSP_REF_ADDRESS = txtRefHospAddress.Text;
            if (ddlSpeciality.SelectedIndex > 0)
            {
                objHCAttendeeBO.SPECIALITY_ID = Convert.ToInt32(ddlSpeciality.SelectedItem.Value);
            }
            objHCAttendeeBO.HOSP_REF_CONTACT_NO = txtRefHospContact.Text.Trim();

            int SpecID = 0;
            Int32.TryParse((hidSpecialist.Value), out SpecID);
            objHCAttendeeBO.SPECIALIST_ID = SpecID;

            DrugPrescribedTable = new DataTable();
            DrugPrescribedTable = SaveDrugPrescribed();
            TestInvestigationTable = new DataTable();
            TestInvestigationTable = SaveTestInvestigation();
            ProvisionalDiagTable = new DataTable();
            ProvisionalDiagTable = SaveProvisionalDiag();

            objHCAttendeeBAL.InsertUpdateAttendeeDetails(objHCAttendeeBO, DrugPrescribedTable, TestInvestigationTable, ProvisionalDiagTable, RefNo, userid);

            string sessionkey = "HealthCampAttendee_RefNo";
            if (Session[sessionkey] != null)
            {
                Session.Remove(sessionkey);
            }
            msg =" Attendee "+objHCAttendeeBO.ATTENDEE+  "'s Details have been " + BtnSave.Text + "d.";
            Session["msg"] = msg;

        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (objHCAttendeeBO != null) { objHCAttendeeBO = null; }
            if (objHelperDateUI != null) { objHelperDateUI = null; }
            if (objHCAttendeeBAL != null) { objHCAttendeeBAL = null; }             
        }
    }

    private void FillScreeningDoc()
    {
        DataTable screenDocDt = null;
        screenDocDt = new DataTable();
        objHospitalEmpanelmentMasterBAL = new HospitalEmpanelmentMasterBAL();
        string entitycode = "";
        entitycode = GetPayerCode();
        try
        {

            screenDocDt = objHospitalEmpanelmentMasterBAL.GetSpecialist(entitycode, hidParticipatingHospCode.Value);
            ddlScreeningDoctor.DataSource = screenDocDt;
            ddlScreeningDoctor.DataTextField = Convert.ToString(screenDocDt.Columns[1]);
            ddlScreeningDoctor.DataValueField = Convert.ToString(screenDocDt.Columns[0]);
            ddlScreeningDoctor.DataBind();
            ddlScreeningDoctor.Items.Insert(0, "Select Screening Doctor");
            ddlScreeningDoctor.Items[0].Value = "0";
        }
        finally
        {
            if (screenDocDt != null) screenDocDt.Dispose();
        }    
    }

    private void FillAttendeeDetails(string refno, string attendeeid)
    {
        try
        {
            objHCAttendeeBAL = new HCAttendeeBAL();
            //string attendeeId = Convert.ToString(Request.QueryString["attendeeid"]);

            DataTable AttendeeDetailsdt = new DataTable();
            AttendeeDetailsdt = objHCAttendeeBAL.FillAttendeeDetails(attendeeid);
            DataTable TestInvestdt = new DataTable();
            TestInvestdt = objHCAttendeeBAL.FillTestsInvestDetails(attendeeid);
            DataTable DrugDetailsdt = new DataTable();
            DrugDetailsdt = objHCAttendeeBAL.FillDrugDetails(attendeeid);
            DataTable ProvDiagdt = new DataTable();
            ProvDiagdt = objHCAttendeeBAL.FillProvDiagDetails(attendeeid);

            DataRow AttendeeRow = AttendeeDetailsdt.Rows[0];
            txtAttendeeName.Text = Convert.ToString(AttendeeRow["ATTENDEE"]);
            txtAttendeeAddress.Text = Convert.ToString(AttendeeRow["ADDRESS"]);

            if (ddlCardType.Items.FindByText(AttendeeRow["CARD_TYPE"].ToString()) != null)
            {
                ddlCardType.ClearSelection();
                ddlCardType.Items.FindByText(AttendeeRow["CARD_TYPE"].ToString()).Selected = true;
            }
            txtCardNo.Text = Convert.ToString(AttendeeRow["CARD_NO"]);
            txtFamilyHeadName.Text = Convert.ToString(AttendeeRow["FAMILY_HEAD_NAME"]);

            if (ddlCaste.Items.FindByText(AttendeeRow["CASTE"].ToString()) != null)
            {
                ddlCaste.ClearSelection();
                ddlCaste.Items.FindByText(AttendeeRow["CASTE"].ToString()).Selected = true;
            }

            if (ddlRelationship.Items.FindByText(AttendeeRow["RELATIONSHIP_WITH_MAIN_MEMB"].ToString()) != null)
            {
                ddlRelationship.ClearSelection();
                ddlRelationship.Items.FindByText(AttendeeRow["RELATIONSHIP_WITH_MAIN_MEMB"].ToString()).Selected = true;
            }

            txtOccupation.Text = Convert.ToString(AttendeeRow["OCCUPATION"]);

            objHelperDateUI = new HelperDateUI();

            txtVisitDate.Value = objHelperDateUI.USToindia(Convert.ToDateTime(AttendeeRow["PATIENT_VISIT_DATE"]));
            if (DrugDetailsdt.Rows.Count > 0)
            {
                gdDrugPrescribed.DataSource = DrugDetailsdt;
                gdDrugPrescribed.DataBind();
                ViewState["DrugDetailsPrescribedDt"] = DrugDetailsdt;
            }

            txtSmartCardNo.Text = Convert.ToString(AttendeeRow["SMART_CARD_NO"]);

            if (ddlVillage.Items.FindByText(AttendeeRow["VILLAGE"].ToString()) != null)
            {
                ddlVillage.ClearSelection();
                ddlVillage.Items.FindByText(AttendeeRow["VILLAGE"].ToString()).Selected = true;
            }
            txtContact.Text = Convert.ToString(AttendeeRow["CONTACT_NO"]);

            txtDOB.Value = objHelperDateUI.USToindia(Convert.ToDateTime(AttendeeRow["DATE_OF_BIRTH"]));

            if (Convert.ToString(AttendeeRow["SEX"]) == "M")
            {
                rbSex.Items.FindByText("Male").Selected = true;
            }
            else
            {
                rbSex.Items.FindByText("Female").Selected = true;
            }

            if (ddlTaluk.Items.FindByText(AttendeeRow["TALUK"].ToString()) != null)
            {
                ddlTaluk.ClearSelection();
                ddlTaluk.Items.FindByText(AttendeeRow["TALUK"].ToString()).Selected = true;
            }

            if (ddlDistrict.Items.FindByText(AttendeeRow["DISTRICT"].ToString()) != null)
            {
                ddlDistrict.ClearSelection();
                ddlDistrict.Items.FindByText(AttendeeRow["DISTRICT"].ToString()).Selected = true;
            }
            txtChiefComplaint.Text = Convert.ToString(AttendeeRow["CHIEF_COMPLAINT"]);
            hidChiefComplaint.Value = Convert.ToString(AttendeeRow["CHIEF_COMPLAINT_ID"]);
            if (TestInvestdt.Rows.Count > 0)
            {
                gdTestsAndInvestigations.DataSource = TestInvestdt;
                gdTestsAndInvestigations.DataBind();
                ViewState["TestsInvestigationsDt"] = TestInvestdt;
            }
            txtSignsAndSymptoms.Text = Convert.ToString(AttendeeRow["SIGNS_AND_SYMPTOMS"]);
            hidSignsAndSymptoms.Value = Convert.ToString(AttendeeRow["SIGNS_AND_SYMPTOMS_ID"]);

            if (AttendeeRow["PATIENT_TYPE"].ToString() == "IP")
            {
                rbPT.Items.FindByText("InPatient").Selected = true;
            }
            else if (AttendeeRow["PATIENT_TYPE"].ToString() == "OP")
            {
                rbPT.Items.FindByText("OutPatient").Selected = true;
            }
            if (ProvDiagdt.Rows.Count > 0)
            {
                gdProvisionalDiagnosis.DataSource = ProvDiagdt;
                gdProvisionalDiagnosis.DataBind();
                ViewState["ProvisionalDiagDt"] = ProvDiagdt;
            }
            if (ddlOpProcedure.Items.FindByText(AttendeeRow["NAME_OF_OP_PROCEDURE"].ToString()) != null)
            {
                ddlOpProcedure.ClearSelection();
                ddlOpProcedure.Items.FindByText(AttendeeRow["NAME_OF_OP_PROCEDURE"].ToString()).Selected = true;
            }
            txtFinalDiagnosis.Text = Convert.ToString(AttendeeRow["FINAL_DIAG_ICD_CODE"]);

            if (ddlScreeningDoctor.Items.FindByValue(AttendeeRow["SCREENING_DOCTOR_ID"].ToString()) != null)
            {
                ddlScreeningDoctor.ClearSelection();
                ddlScreeningDoctor.Items.FindByValue(AttendeeRow["SCREENING_DOCTOR_ID"].ToString()).Selected = true;
            }

            if (ddlRefHospName.Items.FindByValue(AttendeeRow["REFERED_HOSP_CODE"].ToString()) != null)
            {
                ddlRefHospName.ClearSelection();
                ddlRefHospName.Items.FindByValue(AttendeeRow["REFERED_HOSP_CODE"].ToString()).Selected = true;
            }
            hidRefHospCode.Value = Convert.ToString(AttendeeRow["REFERED_HOSP_CODE"]);
            FillSpeciality();
            string repTime = Convert.ToDateTime(AttendeeRow["REPORTING_DATE"]).ToString();
            string repdate = objHelperDateUI.USToindia(Convert.ToDateTime(repTime));
            string[] adate = repTime.Split(' ');
            txtReportingDate.Value = repdate;
            if (adate.Length > 2)
            {
                if (ddlampm.Items.FindByText(adate[2]) != null)
                {
                    ddlampm.Items.FindByText(adate[2]).Selected = true;
                }
                string[] time = adate[1].Split(':');
                if (ddlhour.Items.FindByText(time[0]) != null)
                {
                    ddlhour.Items.FindByText(time[0]).Selected = true;
                }
                TxtMin.Text = time[1];
            }
            txtRefHospAddress.Text = Convert.ToString(AttendeeRow["HOSP_REF_ADDRESS"]);

            if (ddlSpeciality.Items.FindByValue(AttendeeRow["SPECIALITY_ID"].ToString()) != null)
            {
                ddlSpeciality.ClearSelection();
                ddlSpeciality.Items.FindByValue(AttendeeRow["SPECIALITY_ID"].ToString()).Selected = true;
            }

            txtSpecialist.Text = Convert.ToString(AttendeeRow["SPECIALIST_NAME"].ToString());
            hidSpecialist.Value = Convert.ToString(AttendeeRow["SPECIALIST_ID"].ToString());


            txtRefHospContact.Text = Convert.ToString(AttendeeRow["HOSP_REF_CONTACT_NO"]);
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be an HttpException. Please inform the IT Team !!" + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. Please inform the IT Team !!" + ex.ToString();
        }
    }

    private void FillSpeciality()
    {     
        DataTable specialityDt = null;
        try
        {
            specialityDt = new DataTable();
            objHospitalEmpanelmentMasterBAL = new HospitalEmpanelmentMasterBAL();
            string entitycode = "";
            entitycode = GetPayerCode();

            specialityDt = objHospitalEmpanelmentMasterBAL.GetSpeciality(entitycode, hidRefHospCode.Value);
            ddlSpeciality.DataSource = specialityDt;
            ddlSpeciality.DataTextField = Convert.ToString(specialityDt.Columns[3]);
            ddlSpeciality.DataValueField = Convert.ToString(specialityDt.Columns[2]);
            ddlSpeciality.DataBind();
            ddlSpeciality.Items.Insert(0, "Select Speciality");
            ddlSpeciality.Items[0].Value = "0";
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be an HttpException. Please inform the IT Team !!" + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. Please inform the IT Team !!" + ex.ToString();
        }
    }

    private bool IsCampIdValid(string refno, string entityType, string entityCode)
    {
        bool flag = false;
        objHCAttendeeBAL = new HCAttendeeBAL();
        try
        {
            flag = objHCAttendeeBAL.IsCampIdValid(refno,entityType,entityCode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return flag;  
    }

    private string GetPayerCode()
    {
        string refno = Convert.ToString(Request.QueryString["refno"]);
        string payercode = "";
        string sessionkey = "HealthCampNewattendee";
        objHCAttendeeBAL = new HCAttendeeBAL();
        if (ViewState["PayerCode"] == null)
        {
            if (!string.IsNullOrEmpty(refno))
            {
                payercode = objHCAttendeeBAL.GetPayerCode(refno);
                ViewState["PayerCode"] = payercode;                
                Session[sessionkey] = payercode;
            }
        }
        else
        {
            payercode = (string)ViewState["PayerCode"];
            Session[sessionkey] = payercode;
        }
        return payercode;
    }

    private bool FinalValidation()
    {
        bool retval = true;
        if (txtAttendeeName.Text.Trim().Length <3)
        {
            retval = false;
            Lblmsg.Text = "Please Enter Name !!";
            txtAttendeeName.Focus();
        }
        else if (ddlCardType.SelectedIndex == 0)
        {
            retval = false;
            Lblmsg.Text = "Please Select Card Type !!";
            ddlCardType.Focus();
        }
        else if(txtCardNo.Text.Trim().Length<3)
        {
            retval = false;
            Lblmsg.Text = "Please Enter Card Number !!";
            txtCardNo.Focus();
        }
        else if (txtFamilyHeadName.Text.Trim().Length < 3)
        {
            retval = false;
            Lblmsg.Text = "Please Enter Family Head Name !!";
            txtFamilyHeadName.Focus();
        }
        else if (txtVisitDate.Value.Length < 10)
        {
            retval = false;
            Lblmsg.Text = "Please Enter Visit Date !!";
            txtVisitDate.Focus();
        }
        else if(txtDOB.Value.Length<10)
        {
            retval = false;
            Lblmsg.Text = "Please Enter Date Of Birth !!";
            txtDOB.Focus();
        }
        else if (hidChiefComplaint.Value=="")
        {
            retval = false;
            Lblmsg.Text = "Please Enter Chief Complaint !!";
            txtChiefComplaint.Focus();
        }
        else if (hidSignsAndSymptoms.Value == "")
        {
            retval = false;
            Lblmsg.Text = "Please Enter Signs And Symptoms !!";
            txtSignsAndSymptoms.Focus();
        }
        else if (gdProvisionalDiagnosis ==null || gdProvisionalDiagnosis.Rows.Count==0)
        {
            retval = false;
            Lblmsg.Text = "Please Enter Provisional Diagnosis !!";
            txtProvisionalDiagnosis.Focus();
        }
        else if (ddlScreeningDoctor.SelectedIndex == 0)
        {
            retval = false;
            Lblmsg.Text = "Please Enter Screening Doctor !!";
            ddlScreeningDoctor.Focus();
        }
        return retval;
    }

    private Boolean validateDrugListFields()
    {
        Boolean isvalidate = true;
        if (ddlBrandName.SelectedIndex == 0)
        {
            Lblmsg.Text = "Select Brand Name";
            ddlBrandName.Focus();
            isvalidate = false;
        }
        else if (txtStrenght.Text.Trim().Length == 0)
        {
            Lblmsg.Text = "Enter Drug List Strength";
            txtStrenght.Focus();
            isvalidate = false;
        }
        else if (txtQty.Text.Trim().Length == 0)
        {
            Lblmsg.Text = "Enter Drug List Quantity ";
            txtQty.Focus();
            isvalidate = false;
        }
        return isvalidate;
    }

    private Boolean validateTestAndInvestigation()
    {
        Boolean isvalidate = true;
        if (txtTestsAndInvestigations.Text == "" || txtTestsAndInvestigations.Text == "Enter Tests/Investigations")
        {
            Lblmsg.Text = "Enter Tests And Investigations ";
            isvalidate = false;
        }
        return isvalidate;
    }

    private Boolean validateProvisionalDiag()
    {
        Boolean isvalidate = true;
        if (txtProvisionalDiagnosis.Text == "" || txtProvisionalDiagnosis.Text == "Enter ICD Code")
        {
            Lblmsg.Text = "Enter Provisional Diagnosis ";
            isvalidate = false;
        }
        return isvalidate;
    }
    #endregion
}
