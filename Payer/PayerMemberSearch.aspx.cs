using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Globalization;
using System.Threading;
using System.Collections.Generic;

public partial class Payer_PayerMemberSearch : System.Web.UI.Page
{
    #region PRIVATE FIELDS

    MemberBAL objMemberBAL = new MemberBAL();
    ZoneBAL objZoneBAL = null;
    string entitycode = string.Empty;
    string policyid = string.Empty;  
    #endregion
    
    #region PRIVATE METHODS

       private bool IsValidDate(string strDate)
    {
        DateTime date;

        if (DateTime.TryParseExact(strDate, "dd/MM/yyyy", System.Globalization.DateTimeFormatInfo.InvariantInfo, System.Globalization.DateTimeStyles.None, out date))
        {
            return true;
        }
        else
        {
            return false;
        }
    }

 
    #endregion

    #region EVENT METHODS

    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            entitycode = Request.QueryString["payerCode"] == null ? "T_18193" : QueryStringModule.DecryptParam("payerCode", Request.QueryString["payerCode"].ToString());
            policyid = Request.QueryString["policyid"] == null ? "116935" : QueryStringModule.DecryptParam("policyid", Request.QueryString["policyid"].ToString());
            
            ObjectDataSource1.SelectMethod = "Select";
            ObjectDataSource1.TypeName = "PayerMemberSearch";
            GVPolicyMember.DataSourceID = "ObjectDataSource1";
            
            Lblmsg.Text = "";


            //Lblmsg.Text = QueryStringModule.EncryptParam("policyid", "117670") + "   " + policyid;


            //string sessionid = HttpContext.Current.Session.SessionID;
            //Lblmsg.Text = sessionid;

            if (!IsPostBack)
            {
                string cachekey = "PayerMemberSearch" + Session.SessionID;
                Cache.Remove(cachekey);
                hidPayer.Value = entitycode;
                //txtVillage.Attributes.Add("OnKeyPress", "javascript:return CharacterValidate(event);");
                txtName.Attributes.Add("OnKeyPress", "javascript:return CharacterValidate(event);");
                txtPincode.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                txtMobile.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                txtURN.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                //txtVillage.Attributes.Add("onfocus", "javascript:SetMasterContextKey();");
                string sessmsg = Convert.ToString(Session["msg"]);
                if (sessmsg.Length > 3)
                {
                    Lblmsg.Text = sessmsg;
                }

                Session["msg"] = "";
                FillDistrict(entitycode);
                //FillTaluk(entitycode);

                PageControls_Decode();
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again.";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. Please inform the IT Team." + ex.Message;
        }
    }

    private bool FinalValidation()
    {
        if (!(txtURN.Text.Trim().Length > 0 || txtRationCard.Text.Trim().Length > 0 || txtName.Text.Trim().Length > 0 || ddlGender.SelectedIndex > 0 || txtMobile.Text.Trim().Length > 0 || ddlDistrict.SelectedIndex > 0 || ddlVillage.SelectedIndex > 0 || ddlTaluk.SelectedIndex > 0 || txtPincode.Text.Trim().Length > 0))
        {
            Lblmsg.Text = "Please Enter correct value for search";
            return false;
        }

        if (txtURN.Text.Trim().Length > 0 && txtURN.Text.Trim().Length != 22)
        {
            Lblmsg.Text = "URN should be 22 digit";
            return false;
        }

        if (txtURN.Text.Trim().Length == 22 && IsNumeric(txtURN.Text.Trim()) == false)
        {
            Lblmsg.Text = "URN should be Integer";
            return false;
        }

        if (txtMobile.Text.Trim().Length > 0 && txtMobile.Text.Trim().Length != 10)
        {
            Lblmsg.Text = "Mobile No should be 10 digit";
            return false;
        }

        if (txtMobile.Text.Trim().Length == 10 && IsNumeric(txtMobile.Text.Trim()) == false)
        {
            Lblmsg.Text = "Mobile No should be Integer";
            return false;
        }

        if (txtPincode.Text.Trim().Length > 0 && txtPincode.Text.Trim().Length != 6)
        {
            Lblmsg.Text = "Pincode should be 6 digit";
            return false;
        }

        if (txtPincode.Text.Trim().Length == 6 && IsNumeric(txtPincode.Text.Trim()) == false)
        {
            Lblmsg.Text = "Pincode should be Integer";
            return false;
        }


        return true;
    }


    protected void btnAdvSearch_Click(object sender, EventArgs e)
    {
        ClaimsBAL objClaimsBAL = new ClaimsBAL();
        try
        {

            if (FinalValidation())
            {

                PageControls_Encode();

                DataTable dt = new DataTable();

                string tpacode = entitycode;
                string policyno = !String.IsNullOrEmpty(txtURN.Text.Trim()) ? txtURN.Text.Trim() : string.Empty;
                string rationcardno = !String.IsNullOrEmpty(txtRationCard.Text.Trim()) ? txtRationCard.Text.Trim() : string.Empty;

                string memberName = !String.IsNullOrEmpty(txtName.Text.Trim()) ? txtName.Text.Trim() : string.Empty;
                string gender = ddlGender.SelectedIndex > 0 ? ddlGender.SelectedItem.Text.ToString() : string.Empty;
                string mobileNo = !String.IsNullOrEmpty(txtMobile.Text.Trim()) ? txtMobile.Text.Trim() : string.Empty;
                string district = ddlDistrict.SelectedIndex > 0 ? ddlDistrict.SelectedItem.Value.ToString() : string.Empty;
                string village = ddlVillage.SelectedIndex > 0 ? ddlVillage.SelectedItem.Value.ToString() : string.Empty;
                string taluk = ddlTaluk.SelectedIndex > 0 ? ddlTaluk.SelectedItem.Value.Trim() : string.Empty;
                string pincode = !String.IsNullOrEmpty(txtPincode.Text.Trim()) ? txtPincode.Text.Trim() : string.Empty;
                string isPrimary = "Y";

                string cachekey = "PayerMemberSearch" + Session.SessionID;
                Cache.Remove(cachekey);
                dt = objClaimsBAL.getSearchMemberDetails("MAIN_MEMBER_WITH_FAMILYMEMBER", policyno, rationcardno, tpacode, memberName, gender, mobileNo, district, village, taluk, pincode, isPrimary);
                Cache.Insert(cachekey, dt, null, DateTime.MaxValue, TimeSpan.FromMinutes(5));

                Lblmsg.Text = dt.Rows.Count == 0 ? "There is no Item to Show." : string.Empty;
            }

        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again.";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. Please inform the IT Team." + ex.Message;
        }
        finally
        {
            objClaimsBAL = null;
        }
    }

   
    private void FillDistrict(string entitycode)
    {
        DataTable dt = null;
        EntityMemberDistrictBAL objDistrictBAL = null;
        try
        {
            string cachekey = "EntityDistrict_" + entitycode;
            objDistrictBAL = new EntityMemberDistrictBAL();
            if (Cache[cachekey] == null)
            {
                objDistrictBAL.GetPayerDistrict(entitycode);
            }
            dt = (DataTable)Cache[cachekey];
            ddlDistrict.Items.Clear();
            ddlDistrict.DataSource = dt;
            //for (int i = 0; i <= dt.Rows.Count - 1; i++)
            //{
            //    dt.Rows[i][0] = dt.Rows[i][0].ToString().Replace("PUDUKOTTAI", "PUDUKKOTTAI");
            //    dt.Rows[i][1] = dt.Rows[i][1].ToString().Replace("PUDUKOTTAI", "PUDUKKOTTAI");
            //}
            if (dt != null)
            {
                ddlDistrict.DataTextField = Convert.ToString(dt.Columns[0]);
                ddlDistrict.DataValueField = Convert.ToString(dt.Columns[1]);
                ddlDistrict.DataBind();
            }
            ddlDistrict.Items.Insert(0, "Select District");
            ddlDistrict.Items[0].Value = "0";

            FillTaluk(entitycode, "0");
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (objDistrictBAL != null)
                objDistrictBAL = null;
            if (dt != null)
                dt.Dispose();
        }
    }

    private void FillTaluk(string entitycode, string DistrictCode)
    {
        entityMemberTalukBAL objTalukBAL = null;
        DataTable dt = null;
        try
        {
            objTalukBAL = new entityMemberTalukBAL();
            string cachekey = entitycode + "_PayerTaluk_" + DistrictCode;
            if (Cache[cachekey] == null)
            {
                objTalukBAL.GetEntityTalukByDistrict(entitycode, DistrictCode);
            }
            dt = new DataTable();
            dt = (DataTable)Cache[cachekey];

            ddlTaluk.Items.Clear();     
            if (dt != null)
            {
               if (dt.Rows.Count > 0)
               {
                    ddlTaluk.DataSource = dt;                 
                    ddlTaluk.DataTextField = Convert.ToString(dt.Columns[0]);
                    ddlTaluk.DataValueField = Convert.ToString(dt.Columns[1]);
                    ddlTaluk.DataBind();               
                }
            }
            ddlTaluk.Items.Insert(0, "Select Taluk");
            ddlTaluk.Items[0].Value = "0";

            FillVillage(entitycode, "0", "0");
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (objTalukBAL != null)
                objTalukBAL = null;
            if (dt != null)
                dt.Dispose();
        }
    }

    protected void ddlDistrict_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            string DistrictCode = ddlDistrict.SelectedItem.Value;
            FillTaluk(entitycode, DistrictCode);
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again.";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. Please inform the IT Team." + ex.Message;
        }
    }

    protected void GVPolicyMember_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (!IsCallback)
        {
            try
            {
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    HyperLink hyper1 = (HyperLink)e.Row.Cells[0].Controls[0];
                    string url = hyper1.NavigateUrl.ToString() + "&policyid=" + policyid;
                    string encrptUrl =  QueryStringModule.Encrypt(url);
                    hyper1.NavigateUrl = encrptUrl;

                    HyperLink hyper2 = (HyperLink)e.Row.Cells[1].Controls[0];
                    hyper2.NavigateUrl = encrptUrl;


                    string pmflag= e.Row.Cells[7].Text.Trim() == "1" ? "Yes" : ""; ;
                    e.Row.Cells[7].Text = pmflag;
                }


            }
            catch (HttpException ex)
            {
                Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again.";
            }
            catch (Exception ex)
            {
                Lblmsg.Text = "There seems to be an Exception. Please inform the IT Team." + ex.Message;
            }
        }
    }

    public Dictionary<string, string> PageControls_Encode()
    {
        Dictionary<string, string> allTextEnteredOnPage = new Dictionary<string, string>();
        foreach (Control c in Page.Controls)
        {
            foreach (Control childc in c.Controls)
            {
                if (childc is TextBox)
                {
                    TextBox ctrl = (TextBox)childc;
                    allTextEnteredOnPage.Add(ctrl.ID, Server.HtmlEncode(ctrl.Text));
                    ctrl.Text = Server.HtmlEncode(ctrl.Text);
                }             
            }
        }
        return allTextEnteredOnPage;
    }

    public Dictionary<string, string> PageControls_Decode()
    {
        Dictionary<string, string> allTextEnteredOnPage = new Dictionary<string, string>();
        foreach (Control c in Page.Controls)
        {
            foreach (Control childc in c.Controls)
            {
                if (childc is TextBox)
                {
                    TextBox ctrl = (TextBox)childc;
                    allTextEnteredOnPage.Add(ctrl.ID, Server.HtmlDecode(ctrl.Text));
                    ctrl.Text = Server.HtmlDecode(ctrl.Text);
                    //ctrl.Attributes.Add("onpaste", "JavaScript:return false;");
                }                
            }
        }
        return allTextEnteredOnPage;
    }

    public static bool IsNumeric(string checkvalue)
    {
        foreach (char c in checkvalue)
        {
            if (!char.IsDigit(c) && c != '.')
            {
                return false;
            }
        }

        return true;
    }
     #endregion


    protected void ddlTaluk_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            string DistrictCode = ddlDistrict.SelectedItem.Value;
            string talukCode = ddlTaluk.SelectedItem.Value;
            FillVillage(entitycode, DistrictCode, talukCode);
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again.";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. Please inform the IT Team." + ex.Message;
        }
    }

    private void FillVillage(string entitycode, string DistrictCode, string talukCode)
    {
        MasterVillageBAL objVillageBAL = null;
        DataTable dt = null;
        try
        {
            objVillageBAL = new MasterVillageBAL();
            string cachekey = entitycode + "_PayerVillage_" + DistrictCode + "_" + talukCode;
            if (Cache[cachekey] == null)
            {
                objVillageBAL.GetPayerVillageByTaluk(entitycode, DistrictCode, talukCode);
            }
            dt = new DataTable();
            dt = (DataTable)Cache[cachekey];

            ddlVillage.Items.Clear();
            if (dt != null)
            {
                if (dt.Rows.Count > 0)
                {
                    ddlVillage.DataSource = dt;
                    ddlVillage.DataTextField = Convert.ToString(dt.Columns[0]);
                    ddlVillage.DataValueField = Convert.ToString(dt.Columns[1]);
                    ddlVillage.DataBind();
                }
            }
            ddlVillage.Items.Insert(0, "Select Village");
            ddlVillage.Items[0].Value = "0";
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (objVillageBAL != null)
                objVillageBAL = null;
            if (dt != null)
                dt.Dispose();
        }
    }


}
