using System;
using System.Configuration;
using System.Data;
using System.Web;
using System.Web.UI.WebControls;

public partial class hConnect_ADDDiagnosticTest : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    ADDDiagnosticTestBAL objADDDiagnosticTestBAL = new ADDDiagnosticTestBAL();
    HelperBAL objHelperBAL = new HelperBAL();
    NewEntityBAL EntityBAL = new NewEntityBAL();
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    UserBAL objUserBAL = new UserBAL();
    #endregion

    #region EVENT METHODS

    protected void Page_Load(object sender, EventArgs e)
    {
        string entityCode = "";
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
            else if (!objUserBAL.isPageExits(Session["entitytype"].ToString(), Session["userrole"].ToString(), System.IO.Path.GetFileName(Request.Path)))
            {
                Response.Redirect(logoutUrl);
            }
            else
            {
                if (!IsPostBack)
                {
                    BTNUpdate.Visible = false;
                    string entityType = Session["entitytype"].ToString();
                    
                    DataTable EntitynameDT = new DataTable();
                    if (Application["AllTPA"] == null)
                    {
                        Application["AllTPA"] = EntityBAL.GetALLTPA();
                    }
                    EntitynameDT = (DataTable)Application["AllTPA"];
                    if (EntitynameDT != null)
                    {
                        if (EntitynameDT.Rows.Count > 0)
                        {
                            DDLTpa.DataSource = EntitynameDT;
                            DDLTpa.DataTextField = Convert.ToString(EntitynameDT.Columns[1]);
                            DDLTpa.DataValueField = Convert.ToString(EntitynameDT.Columns[0]);
                            DDLTpa.DataBind();
                        }
                    }
                    DDLTpa.Items.Insert(0, "Select");
                    DDLTpa.Items[0].Value = "0";
                    DDLSpeciality.Items.Insert(0, new ListItem("Select Speciality", "0"));

                    if (entityType.Equals("HS"))
                    {
                        DDLTpa.Enabled = true;
                        
                    }
                    else if (entityType.Equals("T"))
                    {
                        entityCode = Convert.ToString(Session["entitycode"]);
                        DDLTpa.Text = entityCode;
                        DDLTpa.Enabled = false;
                        GetSpecialities();
                    }
                }
            }
        }

        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be an HttpException. Please inform the IT Team!!" + ex.ToString(); ;
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. Please inform the IT Team!!" + ex.ToString();
        }

    }
    
    protected void DDLSpeciality_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            if (DDLSpeciality.SelectedIndex > 0)
            {
                FillDctestGrid();
                BTNUpdate.Visible = false;
                BtnSave.Visible = true;
            }
            else
            {
                Aff_DctestGrid.DataSource = "";
                Aff_DctestGrid.DataBind();
                BTNUpdate.Visible = false;
                BtnSave.Visible = false;
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be an HttpException. Please inform the IT Team!!" + ex.ToString(); ;
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. Please inform the IT Team!!" + ex.ToString();
        }

    }

    protected void BTNUpdate_Click(object sender, EventArgs e)
    {
        try
        {
            if (DDLSpeciality.SelectedIndex > 0)
            {
                string dctestname = TxtDcTest.Text.Trim();
                string testdesc = Txtdescription.Text.Trim();
                string createdBy = "";
                string FLAG = "Update";
                string EntityCode = "";
                string entityTpye = "";
                entityTpye = Session["entitytype"].ToString();
                if (entityTpye.Equals("HS"))
                {
                    EntityCode = DDLTpa.SelectedValue.ToString();
                }
                else if (entityTpye.Equals("T"))
                {
                    EntityCode = Convert.ToString(Session["entitycode"]);
                }
                if ((objHelperBAL.CheckBlackList(dctestname)) || (objHelperBAL.CheckBlackList(testdesc)))
                {
                    Lblmsg.Text = "Invalid Test Name or Description!!";
                }
                else
                {
                    if (dctestname.Length > 3)
                    {
                        int specialityID = Convert.ToInt32(DDLSpeciality.SelectedItem.Value);
                        //int Dctestid = Convert.ToInt32(ViewState["testid"]);
                        int Dctestid = Convert.ToInt32(Aff_DctestGrid.SelectedDataKey["DCTESTID"]);
                        objADDDiagnosticTestBAL.UpdateInsertDiagnosticsTest(dctestname, testdesc, specialityID, Dctestid, FLAG, EntityCode, createdBy);
                        Lblmsg.Text = "Test " + dctestname + " is Updated !";
                        FillDctestGrid();
                        TxtDcTest.Text = "";
                        Txtdescription.Text = "";
                        DDLSpeciality.SelectedIndex = 0;
                        BTNUpdate.Visible = false;
                        BtnSave.Visible = true;
                        if(entityTpye.Equals("HS"))
                        {
                            DDLTpa.SelectedIndex = 0;
                        }
                    }
                }
            }
            else
            {
                Lblmsg.Text = "Please Select a Medical Speciality !!";
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be an HttpException. Please inform the IT Team!!" + ex.ToString(); ;
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. Please inform the IT Team!!" + ex.ToString();
        }


    }

    protected void BTNCancel_Click(object sender, EventArgs e)
    {
        try
        {
            DDLTpa.SelectedIndex = 0;
            DDLSpeciality.SelectedIndex = 0;
            TxtDcTest.Text = "";
            Txtdescription.Text = "";
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be an HttpException. Please inform the IT Team!!" + ex.ToString(); ;
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. Please inform the IT Team!!" + ex.ToString();
        }

    }

    protected void BtnSave_Click(object sender, EventArgs e)
    {
        try
        {
            if (DDLSpeciality.SelectedIndex > 0)
            {
                string dctestname = TxtDcTest.Text.Trim();
                string testdesc = Txtdescription.Text.Trim();
                string createdBy = Convert.ToString(Session["userid"]);
                string entitycode = "";
                int Dctestid=0;
                //DataTable dt = null;
                string Flag="Insert";
                string entityTpye = "";
                entityTpye = Session["entitytype"].ToString();
                if (entityTpye.Equals("HS"))
                {
                    entitycode = DDLTpa.SelectedValue.ToString();
                }
                else if (entityTpye.Equals("T"))
                {
                    entitycode = Convert.ToString(Session["entitycode"]);
                }
                if ((objHelperBAL.CheckBlackList(dctestname)) || (objHelperBAL.CheckBlackList(testdesc)))
                {
                    Lblmsg.Text = "Invalid Test Name or Description!!";
                }
                else
                {
                    if (dctestname.Length > 3)
                    {
                        int specialityID = Convert.ToInt32(DDLSpeciality.SelectedItem.Value);
                        bool isValid = objADDDiagnosticTestBAL.CheckDiagnosticsTest(entitycode, dctestname, specialityID);
                        if (isValid)
                        {
                            Lblmsg.Text = " The Test " + TxtDcTest.Text + " Already Exists!!";
                        }
                        else
                        {
                            objADDDiagnosticTestBAL.UpdateInsertDiagnosticsTest(dctestname, testdesc, specialityID, Dctestid, Flag, entitycode, createdBy);
                            Lblmsg.Text = "Test " + dctestname + "  is Added !";
                        }
                        string Cachekey = entitycode + "PrePostOp";
                        Cache.Remove(Cachekey);
                        FillDctestGrid();
                        TxtDcTest.Text = "";
                        Txtdescription.Text = "";
                        DDLSpeciality.SelectedIndex = 0;
                        if (entityTpye.Equals("HS"))
                        {
                            DDLTpa.SelectedIndex = 0;
                        }
                    }
                }
            }
            else
            {
                Lblmsg.Text = "Please Select a Medical Speciality !!";
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be an HttpException. Please inform the IT Team!!" + ex.ToString(); ;
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. Please inform the IT Team!!" + ex.ToString();
        }

    }

    protected void Aff_DctestGrid_SelectedIndexChanged(object sender, EventArgs e)
    {
        string entityTpye = "";
        string entitycode = "";
        string specialityid = "";
        try
        {
            BTNUpdate.Visible = true;
            BtnSave.Visible = false;

            entityTpye = Session["entitytype"].ToString();
            if (entityTpye.Equals("HS"))
            {
                entitycode = Aff_DctestGrid.SelectedDataKey["ENTITY_CODE"].ToString();
                specialityid = Aff_DctestGrid.SelectedDataKey["SPECIALITY_ID"].ToString();
                DDLTpa.SelectedValue = entitycode;
                DDLSpeciality.SelectedValue = specialityid;
            }
            else if (entityTpye.Equals("T"))
            {
                specialityid = Aff_DctestGrid.SelectedDataKey["SPECIALITY_ID"].ToString();
                DDLSpeciality.SelectedValue = specialityid;
            }
            //int Dctestid = Convert.ToInt32(Aff_DctestGrid.SelectedDataKey.Value);
            int Dctestid = Convert.ToInt32(Aff_DctestGrid.SelectedDataKey["DCTESTID"]);
            string[] dctest = objADDDiagnosticTestBAL.DctestInfo(Dctestid);
            if (dctest != null)
            {
                TxtDcTest.Text = dctest[0].ToString();
                Txtdescription.Text = dctest[1].ToString();
            }

        }

        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be an HttpException. Please inform the IT Team!!" + ex.ToString(); ;
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. Please inform the IT Team!!" + ex.ToString();
        }
    }

    protected void DDLTpa_SelectedIndexChanged(object sender, EventArgs e)
    {
        string entityType = "";
        string tpaCode = "";
        try
        {
            
            entityType = Convert.ToString(Session["entitytype"]);
            if(entityType.Equals("HS"))
            {
                tpaCode = DDLTpa.SelectedValue.ToString();
                GetSpecialities();
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be an HttpException. Please inform the IT Team!!" + ex.ToString(); ;
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. Please inform the IT Team!!" + ex.ToString();
        }
    }

    #endregion

    #region PRIVATE METHODS

    private void FillDctestGrid()
    {
        string specialityID = DDLSpeciality.SelectedItem.Value.Trim();
        DataTable dt = null;
        try
        {
            dt = objADDDiagnosticTestBAL.FillDctestGrid(specialityID);
            if (dt.Rows.Count > 0)
            {
                Aff_DctestGrid.DataSource = dt;
                Aff_DctestGrid.DataBind();
            }
            else
            {
                Lblmsg.Text = "There is no item to show!!";
            }
        }
        finally
        {
            if (dt != null) dt.Dispose();
        }
    }

    private void GetSpecialities()
    {
        string EntityCode = "";
        DataTable dtSpecialities = null;
        PackageBAL objPackageBAL = new PackageBAL();
        string tpaCode = "";
        String entityType = "";
        try
        {
            entityType = Convert.ToString(Session["entitytype"]);
            if (entityType.Equals("HS"))
            {
                tpaCode = DDLTpa.SelectedValue.ToString();
                //dtSpecialities = objPackageBAL.FillPackageSpecialityCategory(tpaCode);
                dtSpecialities = objPackageBAL.FillPackageCategory(tpaCode);
            }
            else if (entityType.Equals("T"))
            {
                EntityCode = Convert.ToString(Session["entitycode"]);
                //dtSpecialities = objPackageBAL.FillPackageCategory(EntityCode);
                dtSpecialities = objPackageBAL.FillPackageCategory(EntityCode);
            }
            DDLSpeciality.DataSource = dtSpecialities;
            DDLSpeciality.DataTextField = Convert.ToString(dtSpecialities.Columns[1]);
            DDLSpeciality.DataValueField = Convert.ToString(dtSpecialities.Columns[0]);
            DDLSpeciality.DataBind();
            DDLSpeciality.Items.Insert(0, new ListItem("Select Speciality", "0"));
        }
        finally
        {

        }
    }

    #endregion
 }
