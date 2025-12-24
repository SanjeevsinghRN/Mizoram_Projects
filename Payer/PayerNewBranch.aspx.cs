using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Payer_PayerNewBranch : System.Web.UI.Page
{
    #region PRIVATE FIELD
    PayerBranchBAL branchBAL = null;
    HelperBAL helperBAL = new HelperBAL();
    PAYER_BRANCHMANAGE branchBO = null;
    ZoneBAL ZBAL = new ZoneBAL();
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
                    Txtpincode.Attributes.Add("OnPaste", "javascript:return false;");
                    TxtMgrMob.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                    TxtMgrMob.Attributes.Add("OnPaste", "javascript:return false;");
                    Txtempsize.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                    Txtempsize.Attributes.Add("OnPaste", "javascript:return false;");
                    Txtcussize.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                    Txtcussize.Attributes.Add("OnPaste", "javascript:return false;");
                    Txtagentsize.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                    Txtagentsize.Attributes.Add("OnPaste", "javascript:return false;");
                    Txtbankac.Attributes.Add("OnKeyPress", "javascript:return AccountValidate(event);");
                    Txtbankac.Attributes.Add("OnPaste", "javascript:return false;");
                    Txtbankmicr.Attributes.Add("OnKeyPress", "javascript:return AccountValidate(event);");
                    Txtbankmicr.Attributes.Add("OnPaste", "javascript:return false;");
                    Txtphone.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                    Txtphone.Attributes.Add("OnPaste", "javascript:return false;");
                    getTPAZOne();

                    if (Request.QueryString["branchcode"] != null)
                    {
                        string branchcode = Convert.ToString(Request.QueryString["branchcode"]);
                        if ((branchcode.Length > 5) && (branchcode.Length <= 30))
                        {
                            if (helperBAL.CheckBlackList(branchcode))
                            {
                                LblMsg.Text = "Invalid Branch Code !!";
                            }
                            else
                            {
                                FillBranchDetails();
                            }
                        }
                        else
                        {
                            LblMsg.Text = "Invalid Branch Code !!";
                        }
                    }
                }
            }
        }
        catch (HttpException ex)
        {
            LblMsg.Text = "There seems to be Network Problem !!";
        }
        catch (Exception ex)
        {
            LblMsg.Text = ex.ToString();
        }
    }

    protected void BtnSaveEdit_Click(object sender, EventArgs e)
    {
        branchBAL = new PayerBranchBAL();
        if (FinalValidation())
        {
            bool emailsend = false;
            string msg = "";
            branchBO = new PAYER_BRANCHMANAGE();
            try
            {
                string btntype = BtnSaveEdit.Text.Trim();
                string branchcode = Convert.ToString(Request.QueryString["branchcode"]);
                string entitycode = Convert.ToString(Session["entitycode"]);
                string userid = Convert.ToString(Session["userid"]);


                branchBO.BRANCHCODE = branchcode;
                branchBO.ENTITYCODE = entitycode;
                branchBO.BRANCHNAME = TxtBranchName.Text.Trim();
                branchBO.BRANCH_MGR = TxtBranchMgr.Text.Trim();
                branchBO.MGR_MOB = TxtMgrMob.Text.Trim();
                branchBO.BRANCH_ZONE = DDLBranchZone.SelectedItem.Text.Trim();
                branchBO.ADDRESS = Txtaddress.Text.Trim();
                branchBO.CITY = Txtcity.Text.Trim();
                branchBO.PINCODE = Txtpincode.Text.Trim();
                branchBO.STATE = Txtstate.Text.Trim();
                branchBO.COUNTRY = Txtcountry.Text.Trim();
                branchBO.PHONE = Txtphone.Text.Trim();
                branchBO.FAX = Txtfax.Text.Trim();
                branchBO.EMAIL = Txtemail.Text.Trim();
                branchBO.Website = Txtwebsite.Text.Trim();
                branchBO.EMP_SIZE = Txtempsize.Text.Trim();
                branchBO.AGENT_SIZE = Txtagentsize.Text.Trim();
                branchBO.Cus_size = Txtcussize.Text.Trim();
                branchBO.STARTDATE = txtFromDate.Value.Trim();
                branchBO.STARTBY = Txtstartby.Text.Trim();
                branchBO.BRANCH_BANK = Txtbankname.Text.Trim();
                branchBO.BANK_CITY = Txtbankcity.Text.Trim();
                branchBO.BANK_MICR = Txtbankmicr.Text.Trim();
                branchBO.BRANCH_ACCNO = Txtbankac.Text.Trim();
                branchBO.REMARKS = Txtremarks.Text.Trim();
                branchBO.CreateBy = userid;
                branchBO.BtnType = btntype;

                branchBAL.Savebranch(branchBO);

                msg = "Branch " + TxtBranchName.Text+" " + BtnSaveEdit.Text + "d !!";

                emailsend = true;
                if (btntype.Equals("Save"))
                {
                    ResetFields();
                }
            }
            catch (HttpException ex)
            {
                LblMsg.Text = "There seems to be Network Problem !!";
            }
            catch (Exception ex)
            {
                LblMsg.Text = ex.ToString();
            }
            finally
            {
                if (emailsend)
                {
                    GetPayerBranches();
                    Session["msg"] = msg;
                    Server.Transfer("PayerBranch.aspx");
                }
                branchBAL = null;
                branchBO = null;
            }
        }
    }

    protected void BtnActivate_Click(object sender, EventArgs e)
    {
        string entitycode = Convert.ToString(HttpContext.Current.Session["entitycode"]);
        string btntext = BtnActivate.Text;
        string status = "";
        bool emailsend = false;
        if (btntext.Equals("Disable"))
        {
            status = "Inactive";
        }
        else
        {
            status = "Active";
        }
        string branchcode = Convert.ToString(Request.QueryString["branchcode"]);
        branchBAL = new PayerBranchBAL();

        try
        {
            branchBAL.BtnActivate(status,branchcode);
            emailsend = true;
        }
        catch (HttpException ex)
        {
            LblMsg.Text = "There seems to be Network Problem !!";
        }
        catch (Exception ex)
        {
            LblMsg.Text = ex.ToString();
        }
        finally
        {

            if (emailsend)
            {
                string cachekey = entitycode + "_PayerBranches";
                if (Cache[cachekey] != null)
                {
                    Cache.Remove(cachekey);
                }
                GetPayerBranches();
                if (btntext.Equals("Disable"))
                {
                    BtnActivate.Text = "Enable";
                    Session["msg"] = "Branch " + TxtBranchName.Text + " has been Disabled !!";
                }
                else
                {
                    BtnActivate.Text = "Disable";
                    Session["msg"] = "Branch " + TxtBranchName.Text + " has been Enabled !!";
                }
                Response.Redirect("PayerBranch.aspx");
                branchBAL = null;
            }
        }
    }
    #endregion

    #region PRIVATE METHODS
    private bool FinalValidation()
    {
        double result;
        if (TxtBranchName.Text.Trim().Length < 3)
        {
            LblMsg.Text = "Please Enter Branch Name !!";
            return false;
        }
        else if (DDLBranchZone.SelectedIndex < 1)
        {
            LblMsg.Text = "Please Select Branch Zone !!";
            return false;
        }
        else if (TxtBranchMgr.Text.Trim().Length < 3)
        {
            LblMsg.Text = "Please Enter Branch Manager !!";
            return false;
        }
        else if (TxtMgrMob.Text.Trim().Length < 3)
        {
            LblMsg.Text = "Please Enter Manager Mob No. !!";
            return false;
        }
        else if (Txtaddress.Text.Trim().Length < 3)
        {
            LblMsg.Text = "Please Enter Branch Address !!";
            return false;
        }
        else if (Txtcity.Text.Trim().Length < 3)
        {
            LblMsg.Text = "Please Enter City  !!";
            return false;
        }
        else if (Txtemail.Text.Trim().Length < 3)
        {
            LblMsg.Text = "Please Enter Branch Email  !!";
            return false;
        }
        else if (!Double.TryParse(TxtMgrMob.Text.Trim(), out result))
        {
            LblMsg.Text = "Please Enter Manager Mobile in Numbers  !!";
            return false;
        }
        else if ((Txtempsize.Text.Trim().Length > 0) && (!Double.TryParse(Txtempsize.Text.Trim(), out result)))
        {
            LblMsg.Text = "Please Enter Employee Size in Numbers  !!";
            return false;
        }
        else if ((Txtagentsize.Text.Trim().Length > 0) && (!Double.TryParse(Txtagentsize.Text.Trim(), out result)))
        {
            LblMsg.Text = "Please Enter Agent Size in Numbers  !!";
            return false;
        }
        else if ((Txtcussize.Text.Trim().Length > 0) && (!Double.TryParse(Txtcussize.Text.Trim(), out result)))
        {
            LblMsg.Text = "Please Enter Customer  Size in Numbers  !!";
            return false;
        }
        else if ((Txtpincode.Text.Trim().Length > 3) && (!Double.TryParse(Txtpincode.Text.Trim(), out result)))
        {
            LblMsg.Text = "Please Enter Pincode in Numbers  !!";
            return false;
        }

        else
        {
            return true;
        }
    }

    private void ResetFields()
    {
        TxtBranchName.Text = "";
        TxtBranchMgr.Text = "";
        TxtMgrMob.Text = "";
        DDLBranchZone.ClearSelection();
        Txtaddress.Text = "";
        Txtcity.Text = "";
        Txtpincode.Text = "";
        Txtstate.Text = "";
        Txtcountry.Text = "";
        Txtphone.Text = "";
        Txtfax.Text = "";
        Txtemail.Text = "";
        Txtwebsite.Text = "";
        Txtempsize.Text = "";
        Txtagentsize.Text = "";
        Txtcussize.Text = "";
        txtFromDate.Value = "";
        Txtstartby.Text = "";
        Txtremarks.Text = "";

        Txtbankname.Text = "";
        Txtbankcity.Text = "";
        Txtbankmicr.Text = "";
        Txtbankac.Text = "";
    }

    private void FillBranchDetails()
    {
        branchBAL = new PayerBranchBAL();
        branchBO = new PAYER_BRANCHMANAGE();

        string branchcode = Convert.ToString(Request.QueryString["branchcode"]);
        try
        {
            branchBO = branchBAL.FillBranchDetails(branchcode);

            TxtBranchName.Text = branchBO.BRANCHNAME;
            TxtBranchMgr.Text = branchBO.BRANCH_MGR;
            TxtMgrMob.Text = branchBO.MGR_MOB;

            if (DDLBranchZone.Items.FindByValue(branchBO.BRANCH_ZONE) != null)
            {
                DDLBranchZone.Items.FindByValue(branchBO.BRANCH_ZONE).Selected = true;
            }

            Txtaddress.Text = branchBO.ADDRESS; ;
            Txtcity.Text = branchBO.CITY;
            Txtpincode.Text = branchBO.PINCODE;
            Txtstate.Text = branchBO.STATE;
            Txtcountry.Text = branchBO.COUNTRY;
            Txtphone.Text = branchBO.PHONE;
            Txtfax.Text = branchBO.FAX;
            Txtemail.Text = branchBO.EMAIL;
            Txtwebsite.Text = branchBO.Website;
            Txtempsize.Text = branchBO.EMP_SIZE;
            Txtagentsize.Text = branchBO.AGENT_SIZE;
            Txtcussize.Text = branchBO.Cus_size;
            if (branchBO.STARTDATE != "")
            {
                txtFromDate.Value = branchBO.STARTDATE.ToString();
            }
            else
            {
                txtFromDate.Value = "";
            }
            Txtstartby.Text = branchBO.STARTBY;
            Txtremarks.Text = branchBO.REMARKS;

            Txtbankname.Text = branchBO.BRANCH_BANK;
            Txtbankcity.Text = branchBO.BANK_CITY;
            Txtbankmicr.Text = branchBO.BANK_MICR;
            Txtbankac.Text = branchBO.BRANCH_ACCNO;

            BtnSaveEdit.Text = "Update";
            BtnActivate.Visible = true;
            if (branchBO.STATUS.Equals("Active"))
            {
                BtnActivate.Text = "Disable";
            }
            else
            {
                BtnActivate.Text = "Enable";
            }
        }
        finally
        {

            branchBO = null;
            branchBAL = null;
        }
    }

    public void getTPAZOne()
    {
        DataTable zonedt = null;
        branchBAL = new PayerBranchBAL();
        ZBAL = new ZoneBAL();
        string entitycode = Session["entitycode"].ToString();
        
        try
        {
            zonedt = new DataTable();
            //string cachekey = "AffZone";
            //Cache.Remove(cachekey);
           
            if (Cache["AffZone"] == null)
            {
                ZBAL.GetAffZone();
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

                zonedt = ZBAL.GetTPAZone();
                DDLBranchZone.DataSource = zonedt;
                DDLBranchZone.DataTextField = Convert.ToString(zonedt.Columns[0]);
                DDLBranchZone.DataBind();
                DDLBranchZone.Items.Insert(0, "Select Branch Zone");
                DDLBranchZone.Items[0].Value = "0";
            }
        }
        finally
        {
            if (zonedt != null) { zonedt.Dispose(); }
            ZBAL = null;          
        }
    }

    public void GetPayerBranches()
    {
        string entitycode = Convert.ToString(HttpContext.Current.Session["entitycode"]);
        DataTable EntityDT = null;
        try
        {
            EntityDT = new DataTable();

            string cachekey = entitycode + "_PayerBranches";
            if (Cache[cachekey] == null)
            {
                branchBAL.GetPayerBranches(entitycode);
            }
            EntityDT = (DataTable)Cache[cachekey];
            if (EntityDT.Rows.Count <1)
            {
                LblMsg.Text = "There is no Item to Show";
            }
         
        }
        finally
        {
            if (EntityDT != null) { EntityDT.Dispose(); }

        }
    }
    #endregion
}
