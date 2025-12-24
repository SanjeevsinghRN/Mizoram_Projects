using System;
using System.Data;
using System.Web.UI.WebControls;
using System.Web;
using System.Configuration;
using System.IO;

public partial class Payer_PayerNewAgent : System.Web.UI.Page
{
    #region PRIVATE FIELD
    ZoneBAL ObjZoneBAL = new ZoneBAL();
    PayerBranchBAL ObjBranchBAL = new PayerBranchBAL();
    PayerNewAgentBAL ObjAgentNewBAL = new PayerNewAgentBAL();
    HelperBAL ObjHelperBAL = new HelperBAL();
    PayerAgentBO ObjPayerAgentBO=new PayerAgentBO(); 
    int w0 = 125;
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
                    Txtpincode.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                    TxtagentMob.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                    TxtMgrMob.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                    Txtphone.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                    Txtfax.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                    Txtbankac.Attributes.Add("OnKeyPress", "javascript:return AccountValidate(event);");
                    Txtbankmicr.Attributes.Add("OnKeyPress", "javascript:return AccountValidate(event);");

                    DDlphotoID.Items.AddRange(ObjHelperBAL.GetCustomerIdcard());
                    ddlmarital.Items.AddRange(ObjHelperBAL.GetMaritalStatus());
                    getTPAZOne();
                    LoadAgentType();
                    string userrole = Session["userrole"].ToString().Trim();
                    if (userrole.Contains("Manager") || userrole.Contains("Admin") || userrole.Contains("Power"))
                    {
                        BtnSaveEdit.Visible = true;
                        // BtnActivate.Visible = true;
                    }
                    if (Request.QueryString["agentid"] != null)
                    {
                        string agentcode = Convert.ToString(Request.QueryString["agentid"]);
                        if ((agentcode.Length > 3) && (agentcode.Length <= 30))
                        {
                            if (ObjHelperBAL.CheckBlackList(agentcode))
                            {
                                LblMsg.Text = "Invalid Agent Id !!";
                            }
                            else
                            {
                                LblAgentHeader.Text = "Update Agent Information for " + agentcode;
                                FillAgentDetails();
                            }
                        }
                        else
                        {
                            LblMsg.Text = "Invalid Agent Id !!";
                        }
                    }
                    else
                    {
                        userimage.Visible = false;
                        BtnUpload.Visible = false;
                    }
                }
            }
        }
        catch (HttpException ex)
        {
            LblMsg.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            LblMsg.Text = ex.ToString() + "There seems to be an Exception. Please inform the IT Team!!";
        }
    }

    protected void BtnSaveEdit_Click(object sender, EventArgs e)
    {
        if (FinalValidation())
        {
            bool emailsend = false;
            string msg = "";
string entitycode = Convert.ToString(Session["entitycode"]);
            try
            {
                string btntype = BtnSaveEdit.Text.Trim();

                string vagentCode = string.Empty;
                string userid = Convert.ToString(Session["userid"]);

                ObjPayerAgentBO._AGENT_NAME = Txtagentname.Text.Trim();
                ObjPayerAgentBO._AGENT_MOB = Convert.ToInt64(TxtagentMob.Text.Trim());
                ObjPayerAgentBO._BRANCH_ZONE = DDLBranchZone.SelectedValue.Trim();
                ObjPayerAgentBO._BRANCH_CODE = DdlBranch.SelectedValue.Trim();
                ObjPayerAgentBO._AGENT_MGR = Txtagentmgr.Text.Trim();

                if (TxtMgrMob.Text.Trim().Length == 0)
                {
                    ObjPayerAgentBO._MGR_MOB = 0;
                }
                else
                {
                    ObjPayerAgentBO._MGR_MOB = Convert.ToInt64(TxtMgrMob.Text.Trim());
                }

                ObjPayerAgentBO._ADDRESS = Txtaddress.Text.Trim();
                ObjPayerAgentBO._CITY = Txtcity.Text.Trim();

                if (Txtpincode.Text.Trim().Length == 0)
                {
                    ObjPayerAgentBO._PINCODE = 0;
                }
                else
                {
                    ObjPayerAgentBO._PINCODE = Convert.ToInt64(Txtpincode.Text.Trim());
                }
                ObjPayerAgentBO._STATE = Txtstate.Text.Trim();
                ObjPayerAgentBO._COUNTRY = Txtcountry.Text.Trim();
                ObjPayerAgentBO._PHONE = Txtphone.Text.Trim();
                ObjPayerAgentBO._FAX = Txtfax.Text.Trim();
                ObjPayerAgentBO._EMAIL = Txtemail.Text.Trim();
                ObjPayerAgentBO._WEBSITE = Txtwebsite.Text.Trim();
                ObjPayerAgentBO._STARTDATE = txtFromDate.Value;
                ObjPayerAgentBO._CLOSEDATE = txtToDate.Value;
                ObjPayerAgentBO._MARITALSTATAUS = ddlmarital.SelectedItem.Text;
                ObjPayerAgentBO._AGENT_BANK = txtbankname.Text.Trim();
                ObjPayerAgentBO._BANK_CITY = txtbankcity.Text.Trim();
                ObjPayerAgentBO._BANK_MICR = Txtbankmicr.Text.Trim();
                ObjPayerAgentBO._AGENT_ACCNO = Txtbankac.Text.Trim();
                ObjPayerAgentBO._REMARKS = Txtremarks.Text.Trim();
                ObjPayerAgentBO._STATUS = "Active";
                ObjPayerAgentBO._CREATEBY = userid;
                ObjPayerAgentBO._ENTITYCODE = entitycode;
                ObjPayerAgentBO._GENDER = ddlsex.SelectedItem.Text;
                ObjPayerAgentBO._IDCARD_TYPE = DDlphotoID.SelectedItem.Text;
                ObjPayerAgentBO._IDCARD_NO = TxtIdcardno.Text.Trim();
                ObjPayerAgentBO._FATHER = TxtFather.Text.Trim();
                ObjPayerAgentBO._MOTHER = TxtMother.Text.Trim();
                ObjPayerAgentBO._HUSBAND = Txthusband.Text.Trim();
                ObjPayerAgentBO._AGENTTYPEID = DdlAgentType.SelectedValue;
                ObjPayerAgentBO._AGENTIDNO = TxtAgentIDNo.Text;

                if (btntype.Equals("Save"))
                {
                    vagentCode = ObjAgentNewBAL.GetInsertUpdateAgentDetails(ObjPayerAgentBO, "INSERT", "", userid);

                    if (vagentCode.Length > 3)
                    {
                        UploadPhoto(vagentCode);
                    }
                    msg = "New Agent " + Txtagentname.Text + " is Created !!";
                }
                else
                {
                    vagentCode = Convert.ToString(Request.QueryString["agentid"]);
                    vagentCode = ObjAgentNewBAL.GetInsertUpdateAgentDetails(ObjPayerAgentBO, "UPDATE", vagentCode, userid);
                    msg = "Agent " + Txtagentname.Text + "'s Details has been Updated !!";
                }

                Session["msg"] = msg;
                ObjAgentNewBAL.GetPayerPolicyAgents(ObjPayerAgentBO._ENTITYCODE);
                string cachekey = "PayerAgent_" + Session.SessionID;
                if (Cache[cachekey] != null)
                {
                    Cache.Remove(cachekey);
                }
                string cachekey1 = "PayerPayOutRuleData_" + Session.SessionID;
                if (Cache[cachekey1] != null)
                {
                    Cache.Remove(cachekey1);
                }
               string cachekey2 = entitycode + "_PayerPolicyAgents";
                if (Cache[cachekey2] != null)
                {
                    Cache.Remove(cachekey2);
                }
                Response.Redirect("PayerAgent.aspx");
            }
            catch (HttpException ex)
            {
                LblMsg.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team!!";
            }
            catch (Exception ex)
            {
                LblMsg.Text = ex.ToString() + "There seems to be an Exception. Please inform the IT Team!!";
            }
        }
    }

    protected void BtnActivate_Click(object sender, EventArgs e)
    {
        string btntext = BtnActivate.Text;
        string status = "";
        string entitycode = Convert.ToString(Session["entitycode"]);
        bool emailsend = false;
        try
        {
            string agentid = Convert.ToString(Request.QueryString["agentid"]);
            string userid = Convert.ToString(Session["userid"]);

            if (btntext.Equals("Disable"))
            {
                status = "Inactive";
            }
            else
            {
                status = "Active";
            }


            ObjPayerAgentBO._EN_DIS_REM = btntext;
            ObjPayerAgentBO._EN_DIS_BY = userid;

            ObjAgentNewBAL.GetUpdateAgentDisableDetails(status, ObjPayerAgentBO, agentid);
            Session["msg"] = "Agent " + Txtagentname.Text + " has been " + btntext + "d !!";
            ObjAgentNewBAL.GetPayerPolicyAgents(entitycode);
            emailsend = true;
        }
        catch (HttpException ex)
        {
            LblMsg.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            LblMsg.Text = ex.ToString() + "There seems to be an Exception. Please inform the IT Team!!";
        }
        finally
        {
            if (emailsend)
            {
                string cachekey = "PayerAgent_" + Session.SessionID;
                if (Cache[cachekey] != null)
                {
                    Cache.Remove(cachekey);
                }
                Response.Redirect("PayerAgent.aspx");
            }
        }
    }

    protected void DDLBranchZone_SelectedIndexChanged(object sender, EventArgs e)
    {
        FillBranchNames();
    }

    protected void BtnUpload_Click(object sender, EventArgs e)
    {
        string agentid = Convert.ToString(Request.QueryString["agentid"]);
        UploadPhoto(agentid);
    }
    #endregion

    #region PRIVATE METHODS
    private bool FinalValidation()
    {
        double result;
        long num;
        if (Txtagentname.Text.Trim().Length < 3)
        {
            LblMsg.Text = "Please Enter Agent Name !!";
            return false;
        }
        else if (!Int64.TryParse(TxtagentMob.Text.Trim(), out num))
        {
            LblMsg.Text = "Please Enter Agent Mob In Numbers!!";
            return false;
        }
        else if (TxtagentMob.Text.Trim().Length < 10)
        {
            LblMsg.Text = "Please Enter Agent Mobile No(min 10 dig.) !!";
            return false;
        }
        else if (DDLBranchZone.SelectedIndex < 1)
        {
            LblMsg.Text = "Please Select Branch Zone !!";
            return false;
        }
        else if (DdlBranch.SelectedIndex < 1)
        {
            LblMsg.Text = "Please Select Branch Name !!";
            return false;
        }
        else if (Txtagentmgr.Text.Trim().Length < 3)
        {
            LblMsg.Text = "Please Enter Agent Manager !!";
            return false;
        }
        else if ((TxtMgrMob.Text.Trim().Length > 0) && (TxtMgrMob.Text.Trim().Length < 10))
        {
            LblMsg.Text = "Please Enter Manager Mob.(min 10 dig.)!!";
            return false;
        }

        else if ((!Int64.TryParse(TxtMgrMob.Text.Trim(), out num)) && (TxtMgrMob.Text.Trim().Length > 0))
        {
            LblMsg.Text = "Please Enter Manager Mob. In Numbers!!";
            return false;
        }
        else if ((!Int64.TryParse(Txtpincode.Text.Trim(), out num)) && (Txtpincode.Text.Trim().Length > 0))
        {
            LblMsg.Text = "Please Enter pincode In Numbers!!";
            return false;
        }
        else if (Txtaddress.Text.Trim().Length < 3)
        {
            LblMsg.Text = "Please Enter Agent Address !!";
            return false;
        }
        else if (Txtcity.Text.Trim().Length < 3)
        {
            LblMsg.Text = "Please Enter City  !!";
            return false;
        }
        else if ((Txtphone.Text.Trim().Length > 0) && (Txtphone.Text.Trim().Length < 8))
        {
            LblMsg.Text = "Please Enter Telephon No.(min 8 dig.)!!";
            return false;
        }

        else if ((!Int64.TryParse(Txtphone.Text.Trim(), out num)) && (Txtphone.Text.Trim().Length > 0))
        {
            LblMsg.Text = "Please Enter Telephon No. In Numbers!!";
            return false;
        }
        else if ((!Int64.TryParse(Txtfax.Text.Trim(), out num)) && (Txtfax.Text.Trim().Length > 0))
        {
            LblMsg.Text = "Please Enter fax No. In Numbers!!";
            return false;
        }
        else if (Txtemail.Text.Trim().Length < 3)
        {
            LblMsg.Text = "Please Enter Agent Email  !!";
            return false;
        }
        //else if ((Txtbankac.Text.Trim().Length < 3) && (!Double.TryParse(Txtbankac.Text.Trim(), out result)))
        //{
        //    LblMsg.Text = "Please Enter Branch Bank A/C No. in Numbers  !!";
        //    return false;
        //}
        else
        {
            return true;
        }
    }

    private void FillBranchNames()
    {
        DataTable branchdt = new DataTable();
        DataTable newdt = new DataTable();
        try
        {
            DdlBranch.Items.Clear();
            string branchzone = DDLBranchZone.SelectedItem.Text;
            string entitycode = Convert.ToString(Session["entitycode"]);
            string cachekey = entitycode + "_PayerBranches";
            if (Cache[cachekey] == null)
            {
                ObjBranchBAL.GetPayerBranches(entitycode);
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
                    DdlBranch.DataSource = newdt;
                    DdlBranch.DataTextField = Convert.ToString(newdt.Columns["BRANCHNAME"]);
                    DdlBranch.DataValueField = Convert.ToString(newdt.Columns["BRANCHCODE"]);
                    DdlBranch.DataBind();
                }
            }
            DdlBranch.Items.Insert(0, "Select Branch Name");
            DdlBranch.Items[0].Value = "0";
        }
        catch (Exception Ex)
        {
            LblMsg.Text = Ex.ToString();
        }
        finally
        {
            if (branchdt != null)
            { branchdt.Dispose(); }
            if (newdt != null)
            { newdt.Dispose(); }
        }
    }

    private void FillAgentDetails()
    {
        string agentid = Convert.ToString(Request.QueryString["agentid"]);
        DataTable agentdt = null;
        try
        {
            agentdt = new DataTable();
            agentdt = ObjAgentNewBAL.GetAgentDetails(agentid);

            if (agentdt.Rows.Count > 0)
            {
                DataRow agentrow = agentdt.Rows[0];

                Txtagentname.Text = agentrow["AGENT_NAME"].ToString();
                TxtagentMob.Text = agentrow["AGENT_MOB"].ToString();
                Txtagentmgr.Text = agentrow["AGENT_MGR"].ToString();

                if (agentrow["MGR_MOB"].ToString() == "0")
                {
                    TxtMgrMob.Text = "";
                }
                else
                {
                    TxtMgrMob.Text = agentrow["MGR_MOB"].ToString();
                }

                if (DDLBranchZone.Items.FindByValue(agentrow["BRANCH_ZONE"].ToString()) != null)
                {
                    DDLBranchZone.ClearSelection();
                    DDLBranchZone.Items.FindByValue(agentrow["BRANCH_ZONE"].ToString()).Selected = true;
                }
                FillBranchNames();
                if (DdlBranch.Items.FindByValue(agentrow["BRANCH_CODE"].ToString()) != null)
                {
                    DdlBranch.ClearSelection();
                    DdlBranch.Items.FindByValue(agentrow["BRANCH_CODE"].ToString()).Selected = true;
                }
                LoadAgentType();
                if (DdlAgentType.Items.FindByValue(agentrow["AGENTTYPEID"].ToString()) != null)
                {
                    DdlAgentType.ClearSelection();
                    DdlAgentType.Items.FindByValue(agentrow["AGENTTYPEID"].ToString()).Selected = true;
                }
                Txtaddress.Text = agentrow["ADDRESS"].ToString();
                Txtcity.Text = agentrow["CITY"].ToString();
                if (agentrow["PINCODE"].ToString() == "0")
                {
                    Txtpincode.Text = "";
                }
                else
                {
                    Txtpincode.Text = agentrow["PINCODE"].ToString();
                }
                Txtstate.Text = agentrow["STATE"].ToString();
                Txtcountry.Text = agentrow["COUNTRY"].ToString();
                Txtphone.Text = agentrow["PHONE"].ToString();
                Txtfax.Text = agentrow["FAX"].ToString();
                Txtemail.Text = agentrow["EMAIL"].ToString();
                Txtwebsite.Text = agentrow["WEBSITE"].ToString();
                txtFromDate.Value = agentrow["STARTDATE1"].ToString();
                txtToDate.Value = agentrow["CLOSEDATE1"].ToString();
                Txtremarks.Text = agentrow["REMARKS"].ToString();
                txtbankname.Text = agentrow["AGENT_BANK"].ToString();
                txtbankcity.Text = agentrow["BANK_CITY"].ToString();
                Txtbankmicr.Text = agentrow["BANK_MICR"].ToString();
                Txtbankac.Text = agentrow["AGENT_ACCNO"].ToString();
                TxtAgentIDNo.Text = agentrow["AgentIDNo"].ToString();


                TxtIdcardno.Text = agentrow["IDCARD_NO"].ToString();
                if (ddlsex.Items.FindByText(agentrow["GENDER"].ToString()) != null)
                {
                    ddlsex.Items.FindByText(agentrow["GENDER"].ToString()).Selected = true;
                }
                if (DDlphotoID.Items.FindByText(agentrow["IDCARD_TYPE"].ToString()) != null)
                {
                    DDlphotoID.Items.FindByText(agentrow["IDCARD_TYPE"].ToString()).Selected = true;
                }
                if (ddlmarital.Items.FindByText(agentrow["MARITALSTATAUS"].ToString()) != null)
                {
                    ddlmarital.Items.FindByText(agentrow["MARITALSTATAUS"].ToString()).Selected = true;
                }
                TxtFather.Text = agentrow["FATHER"].ToString();
                TxtMother.Text = agentrow["MOTHER"].ToString();
                Txthusband.Text = agentrow["HUSBAND"].ToString();


                if (agentrow["AGENT_PHOTO"].ToString().Length > 3)
                {
                    string imageloc = ConfigurationManager.AppSettings["PayerAgentLocation"] + "\\" + agentrow["AGENT_PHOTO"].ToString();

                    if (File.Exists(imageloc))
                    {
                        System.Drawing.Image Image1 = System.Drawing.Image.FromFile(imageloc);
                        double h1 = Image1.PhysicalDimension.Height;
                        double w1 = Image1.PhysicalDimension.Width;
                        double ratio = h1 / w1;

                        if (w1 > w0)
                        {
                            w1 = w0;
                            h1 = ratio * w0;
                        }
                        if (h1 > w0)
                        {
                            h1 = w0;
                            w1 = 1 / ratio * w0;
                        }
                        userimage.Width = Convert.ToInt32(w1);
                        userimage.Height = Convert.ToInt32(h1);
                        Image1.Dispose();

                        userimage.Src = "~/preauthfiles/PAYERAGENT/" + agentrow["AGENT_PHOTO"].ToString() + "";
                    }
                    else
                    {
                        userimage.Visible = false;
                    }
                }
                else
                {
                    userimage.Visible = false;
                }

                BtnSaveEdit.Text = "Update";
                string userrole = Session["userrole"].ToString().Trim();
                if (userrole.Contains("Manager") || userrole.Contains("Admin") || userrole.Contains("Power"))
                {
                    BtnActivate.Visible = true;
                }
                if (agentrow["STATUS"].ToString().Equals("Active"))
                {
                    BtnActivate.Text = "Disable";
                }
                else
                {
                    BtnActivate.Text = "Enable";
                }
            }
            else
            {
                LblMsg.Text = "Invalid Agent Id !!";
            }
        }
        catch (Exception Ex)
        {
            LblMsg.Text = Ex.ToString();
        }
        finally
        {
            if (agentdt != null) agentdt.Dispose();
        }
    }

    private void UploadPhoto(string agentid)
    {
        bool isupload = false;
        if (FileUpload1.HasFile)
        {
            string Photo_URL = "";

            if (FileUpload1.PostedFile.ContentLength > 0 && FileUpload1.PostedFile.ContentLength < 100000)
            {
                Photo_URL = agentid + FileUpload1.FileName;
                string SaveLocation = ConfigurationManager.AppSettings["PayerAgentLocation"] + "\\";
                SaveLocation = SaveLocation + Photo_URL;
                FileUpload1.PostedFile.SaveAs(SaveLocation);
                isupload = true;
            }
            else
            {
                isupload = false;
                LblMsg.Text = "File Size is too Large !!";
            }

            if (isupload)
            {
                ObjAgentNewBAL.GetUploadPhoto(Photo_URL, agentid);
                LblMsg.Text = "Agent Image has been Uploaded !!";
                userimage.Visible = true;
                FillAgentDetails();
            }
        }
        else
        {
            LblMsg.Text = "Please Select One Image File !!";
        }
    }

    private void LoadAgentType()
    {
        DataTable PADt = new DataTable();
        string cachekey = "";
        try
        {
            string entitycode = Convert.ToString(Session["entitycode"]);
            cachekey = entitycode + "Enable_" + "AgenttypeMaster";
            if (Cache[cachekey] == null)
            {
                ObjAgentNewBAL.CreateAgentTypeMasterCache(entitycode);
            }
            string iscompare = Convert.ToString(Cache[cachekey]);
            if (iscompare == "Y")
            {
                cachekey = entitycode + "_" + "AgenttypeMaster"; ;
                if (Cache[cachekey] == null)
                {
                    ObjAgentNewBAL.CreateAgentTypeMasterCache(entitycode);
                }
                PADt = (DataTable)Cache[cachekey];
                DdlAgentType.DataSource = PADt;
                DdlAgentType.DataTextField = PADt.Columns[0].ToString();
                DdlAgentType.DataValueField = PADt.Columns[1].ToString();
                DdlAgentType.DataBind();
                DdlAgentType.Items.Insert(0, new ListItem("ALL", "0"));
            }
            else
            {
                DdlAgentType.Items.Clear();
                DdlAgentType.Items.Insert(0, new ListItem("ALL ", "0"));
            }
        }
        finally
        {
            if (PADt != null)
            {
                PADt.Dispose();
            }
        }
    }

    public void getTPAZOne()
    {
        DataTable zonedt = null;
        try
        {
            zonedt = new DataTable();
            string entitycode = Session["entitycode"].ToString();
            if (Cache["AffZone"] == null)
            {
                ObjZoneBAL.GetAffZone();
            }
            zonedt = (DataTable)Cache["AffZone"];
            bool flag = false;
            int i = 0;
            DDLBranchZone.Items.Insert(i, "Select Branch Zone");
            DDLBranchZone.Items[i].Value = "0";

            foreach (DataRow row in zonedt.Rows)
            {
                if (row["PAYERCODE"].ToString().Equals(entitycode))
                {
                    flag = true;
                    string[] Zonename = row["ZONENAME"].ToString().Split('|');
                    for (i = 0; i < Zonename.Length; i++)
                    {
                        DDLBranchZone.Items.Insert(i + 1, Zonename[i]);
                        DDLBranchZone.Items[i + 1].Value = Zonename[i];
                    }
                    break;
                }
            }
            if (!flag)
            {
                if (Application["TPAZONE"] == null)
                {
                    Application["TPAZONE"] = ObjZoneBAL.GetTPAZone();
                }
                zonedt = (DataTable)Application["TPAZONE"];
                DDLBranchZone.DataSource = zonedt;
                DDLBranchZone.DataTextField = Convert.ToString(zonedt.Columns[0]);
                DDLBranchZone.DataValueField = Convert.ToString(zonedt.Columns[0]);
                DDLBranchZone.DataBind();
                DDLBranchZone.Items.Insert(0, "Select Branch Zone");
                DDLBranchZone.Items[0].Value = "0";
            }
        }
        finally
        {
            if (zonedt != null)
            { zonedt.Dispose(); }
        }
    }
    #endregion
}
