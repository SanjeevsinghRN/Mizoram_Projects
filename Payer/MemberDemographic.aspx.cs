
using System;
using System.Data;
using System.Collections;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using System.Globalization;
using System.IO;
using System.Configuration;
using System.Text;
using System.Net;
using System.Xml;

public partial class Payer_MemberDemographic : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    int w0 = 125;

    MasterVillageBAL objVillagBAL = new MasterVillageBAL();
    HelperBAL objHelperBAL = new HelperBAL();
    MemberBAL objMemberBAL = new MemberBAL();
    ZoneBAL objZoneBAL = null;
    EntityMemberDistrictBAL objDistBAL = null;
    PayerBranchBAL objBranch = null;
    PayerNewAgentBAL objAgentBAL = null;
    BoardBAL objBoardBAL = null;
    entityMemberTalukBAL objTalukBAL = new entityMemberTalukBAL();
    #endregion

    #region EVENT METHODS
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["userid"] == null)
        {
            Response.Redirect("../hConnect/SessionExpiredhCon.htm");
        }
        else
        {
            if (!IsPostBack)
            {
                DataTable dt = null;
                try
                {
                    objDistBAL = new EntityMemberDistrictBAL();
                    Txtpincode.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                    TxtagentMob.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                    Txtmob.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                    Txtbankac.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                    Txtbankmicr.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                    Txtpincode.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                    TxtAge.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                    BtnUpdate.Attributes.Add("OnClick", "javascript:return FormFieldValidate();");
                    TxtVillage.Attributes.Add("onfocus", "javascript:SetMasterContextKey();");

                    if (Request.QueryString["memberid"] != null)
                    {
                        dt = new DataTable();
                        string entitycode = Convert.ToString(Session["entitycode"]);
                        hidPayer.Value = entitycode;
                        string cachekey = entitycode + "EnablePayerVillage";
                        if (Cache[cachekey] == null)
                        {
                            objVillagBAL.GetPayerVillage(entitycode);
                        }
                        string villageenable = Convert.ToString(Cache[cachekey]);
                        //if (villageenable == "Y")
                        //{
                        //    lblVillage.Visible = true;
                        //    TxtVillage.Visible = true;
                        //    TR_DistVillage.Visible = true;
                        //    cachekey = entitycode + "_PayerVillage";
                        //    if (Cache[cachekey] == null)
                        //    {
                        //        objVillagBAL.GetPayerVillage(entitycode);
                        //    }
                        //    dt = new DataTable();
                        //    dt = (DataTable)Cache[cachekey];
                        //    DdlVillage.DataSource = dt;
                        //    DdlVillage.DataTextField = Convert.ToString(dt.Columns[1]);
                        //    DdlVillage.DataValueField = Convert.ToString(dt.Columns[0]);
                        //    DdlVillage.DataBind();
                        //    DdlVillage.Items.Insert(0, "Select Village");
                        //    DdlVillage.Items[0].Value = "0";
                        //}

                        cachekey = entitycode + "EnablePayerDistrict";
                        if (Cache[cachekey] == null)
                        {
                            objDistBAL.GetPayerDistrict(entitycode);
                        }
                        villageenable = Convert.ToString(Cache[cachekey]);
                        if (villageenable == "Y")
                        {
                            LblDistrict.Visible = true;
                            DdlDistrict.Visible = true;
                            TR_DistVillage.Visible = true;
                            cachekey = "EntityDistrict_" + entitycode;
                            if (Cache[cachekey] == null)
                            {
                                dt = objDistBAL.GetEntityDistrict(entitycode);
                            }
                            dt = (DataTable)Cache[cachekey];
                            DdlDistrict.DataSource = dt;
                            DdlDistrict.DataTextField = Convert.ToString(dt.Columns[0]);
                            DdlDistrict.DataValueField = Convert.ToString(dt.Columns[0]);
                            DdlDistrict.DataBind();
                            DdlDistrict.Items.Insert(0, "Select District");
                            DdlDistrict.Items[0].Value = "0";
                        }
                        FillTaluk(entitycode);
                        //getTPAZOne();
                        FillBoard();
                        DDlphotoID.Items.AddRange(objHelperBAL.GetCustomerIdcard());
                        ddlmarital.Items.AddRange(objHelperBAL.GetMaritalStatus());
                        FillMemberDeatails();

                    }
                }
                catch (HttpException ex)
                {
                    LBLMessage.Text = "There seems to be Network Exception. Please inform the IT Team!!";
                }
                catch (Exception ex)
                {
                    LBLMessage.Text = "There seems to be an Exception. Please inform the IT Team!!" + ex.Message;
                }
                finally
                {
                    objDistBAL = null;
                    if (dt != null) dt.Dispose();
                }
            }
        }
    }

    protected void DDLtpaZone_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            FillBranch();
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "setTimeout('onUpdated()',1000);", true);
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

    protected void DdlBranch_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            FillAgent();
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "setTimeout('onUpdated()',1000);", true);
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

    protected void BtnUpload_Click(object sender, EventArgs e)
    {
        bool isupload = false;
        string fext = String.Empty;
        try
        {
            if (FileUpload1.HasFile)
            {
                string Photo_URL = "";
                string memberid = Convert.ToString(Request.QueryString["memberid"]);
                if (FileUpload1.PostedFile.ContentLength > 0 && FileUpload1.PostedFile.ContentLength < 100000)
                {
                    string strDate = DateTime.Now.ToString("dd-MM-yyyy HH:mm:ss");
                    strDate = strDate.Replace(":", "_");
                    strDate = strDate.Replace(" ", "_");
                    fext = System.IO.Path.GetExtension(this.FileUpload1.PostedFile.FileName);
                    Photo_URL = memberid + "_" + strDate + "_Photo" + fext;
                    string SaveLocation = ConfigurationManager.AppSettings["PayerMemberLocation"] + "\\";
                    SaveLocation = SaveLocation + Photo_URL;
                    FileUpload1.PostedFile.SaveAs(SaveLocation);
                    isupload = true;
                }
                else
                {
                    isupload = false;
                    LBLMessage.Text = "File Size is too Large !!";
                }

                if (isupload)
                {
                    objMemberBAL.updateMemberPhoto(memberid, Photo_URL);
                    LBLMessage.Text = "Your Image has been Uploaded !!";
                    FillMemberDeatails();
                }
            }
            else
            {
                LBLMessage.Text = "Please Select One Image File !!";
            }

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

    protected void BtnUpdate_Click(object sender, EventArgs e)
    {
        Payer_MembdemographicBO objPmBO = null;
        MemberDetailsBo objMemberDetailsBo = new MemberDetailsBo();

        string village = "";
        string district = "";
        string entitycode = Convert.ToString(Session["entitycode"]);
        try
        {
            objPmBO = new Payer_MembdemographicBO();
            if (FinalValidation())
            {
                string memberid = Convert.ToString(Request.QueryString["memberid"]);

                objPmBO.MEMBERID = memberid;
                objPmBO.MemberName = Txtname.Text.Trim();
                objPmBO.entitycode = entitycode;
                //objPmBO.BranchCode = DdlBranch.SelectedValue.Trim();

                //objPmBO.BranchName = DdlBranch.SelectedItem.Text.Trim();
                //objPmBO.BranchZone = DDLtpaZone.SelectedItem.Text.Trim();

                objPmBO.AgentCode = ddlagent.SelectedValue.Trim();
                if (objPmBO.AgentCode.Length > 20)
                {
                    objPmBO.AgentCode = objPmBO.AgentCode.Substring(0, 19).ToString();
                }
                objPmBO.AgentName = ddlagent.SelectedItem.Text.Trim();
                objPmBO.AgentMob = (TxtagentMob.Text.Trim() == "" ? 0 : Convert.ToInt64(TxtagentMob.Text.Trim()));
                objPmBO.MembMob = (Txtmob.Text.Trim() == "" ? 0 : Convert.ToInt64(Txtmob.Text.Trim()));
                objPmBO.Age = TxtAge.Value.Trim() + " " + DDlage.SelectedItem.Text.Trim();
                objPmBO.Dob = txtdob.Value.Trim();

                objPmBO.Gender = ddlsex.SelectedItem.Text.Trim();
                objPmBO.IdCardType = DDlphotoID.SelectedItem.Text.Trim();
                objPmBO.IdCardNo = TxtIdcardno.Text.Trim();
                objPmBO.MaritalStatus = ddlmarital.SelectedItem.Text.Trim();

                objPmBO.Address = Txtaddress.Text.Trim();
                objPmBO.City = Txtcity.Text.Trim();
                if (IsInteger(Txtpincode.Text.Trim()))
                {
                    objPmBO.Pincode = Convert.ToInt64(Txtpincode.Text.Trim());
                }
                else
                {
                    objPmBO.Pincode = 0;
                }
                objPmBO.State = Txtstate.Text.Trim();

                objPmBO.Country = Txtcountry.Text.Trim();
                objPmBO.Phone = Txtphone.Text.Trim();
                objPmBO.Fax = Txtfax.Text.Trim();
                objPmBO.Email = Txtemail.Text.Trim();

                objPmBO.WebSite = Txtwebsite.Text.Trim();
                objPmBO.CreatedBy = Convert.ToString(Session["userid"]);
                objPmBO.MembBank = Txtbankname.Text.Trim();
                objPmBO.BankCity = Txtbankcity.Text.Trim();

                objPmBO.BankMicr = Txtbankmicr.Text.Trim();
                objPmBO.MembAccno = Txtbankac.Text.Trim();
                objPmBO.Father = TxtFather.Text.Trim();
                objPmBO.Mother = TxtMother.Text.ToString();

                objPmBO.Husband = Txthusband.Text.Trim();
                //if (DdlVillage.SelectedIndex > 0)
                //{
                //    village = DdlVillage.SelectedItem.Text;
                //}
                village = Convert.ToString(TxtVillage.Text);
                if (DdlDistrict.SelectedIndex > 0)
                {
                    district = DdlDistrict.SelectedItem.Text;
                }
                objPmBO.Village = village;
                objPmBO.District = district;

                objMemberDetailsBo.AADHARNO = txtAadharNo.Text;
                objMemberDetailsBo.BOARDNAME = ddlBoardName.SelectedItem.Text;
                objMemberDetailsBo.TALUK = ddlTaluk.SelectedItem.Text;
                objMemberDetailsBo.IS_VALIDATED_AADHAR = Convert.ToInt32(hidIsAadhaarValidated.Value);
                objMemberBAL.memberDemogrphicUpdate(objPmBO, objMemberDetailsBo);

                string cachkey = entitycode + "_PayerAllMember";
                Cache.Remove(cachkey);
                LBLMessage.Text = "Member Demographic Information is Updated !!";

            }
        }
        catch (Exception Ex)
        {
            LBLMessage.Text = "There seems to be an Exception. Please inform the IT Team!! " + Ex.ToString();
        }
        finally
        {
            objPmBO = null;
        }
    }

    protected void BtnValidateAadhaar_Click(object sender, EventArgs e)
    {

        if (txtAadharNo.Text.Trim().Length > 3)
        {
            AadhaarIntegrationBO objAadhaarIntegrationBO = new AadhaarIntegrationBO();
            AadhaarIntegration objAadhaarIntegration = new AadhaarIntegration();

            objAadhaarIntegrationBO.AadhaarId = txtAadharNo.Text;
            objAadhaarIntegrationBO.Name = Txtname.Text;
            objAadhaarIntegrationBO.DOB = txtdob.Value;
            objAadhaarIntegrationBO.MobileNo = Txtmob.Text;
            objAadhaarIntegrationBO.Email = Txtemail.Text;
            objAadhaarIntegrationBO.BiomaticName = "Mantra";
            objAadhaarIntegrationBO.Serial = "Mantra";
            objAadhaarIntegrationBO.Model = "MFS100";
            objAadhaarIntegrationBO.FingureDetail = ddlFingure.SelectedItem.Text;
            objAadhaarIntegrationBO.FingureCode = txtIsoTemplate.Value;
            objAadhaarIntegrationBO.Flag = "AUTH";
            objAadhaarIntegrationBO.OTP = "";
            objAadhaarIntegrationBO.PIN = "";
            objAadhaarIntegrationBO.DEPT = "TNSRDH";
            objAadhaarIntegrationBO.VendorId = "100";

            StringBuilder xmlString = objAadhaarIntegration.GetXML(objAadhaarIntegrationBO);

            string P_URL = Convert.ToString(ConfigurationManager.AppSettings["AadhaarWebService"]);
            P_URL = P_URL + "?reqXml=" + xmlString.ToString();

            byte[] data = Encoding.UTF8.GetBytes(xmlString.ToString());
            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(P_URL);
            request.Method = "POST";
            request.ContentType = "application/x-www-form-urlencoded";
            // request.ContentLength = xmlString.ToString().Length;
            request.ContentLength = xmlString.ToString().Length;
            Stream dataStream = request.GetRequestStream();
            dataStream.Write(data, 0, data.Length);
            dataStream.Close();
            WebResponse response = null;
            try
            {

                response = request.GetResponse();
                string responseData = new StreamReader(response.GetResponseStream()).ReadToEnd();

                XmlReader xReader = XmlReader.Create(new StringReader(responseData));
                while (xReader.Read())
                {
                    if (xReader.Name == "Status")
                    {
                        string Value = xReader.ReadString();
                        if (Value.ToUpper().Equals("NO"))
                            hidIsAadhaarValidated.Value = "0";
                        else if (Value.ToUpper().Equals("YES"))
                            hidIsAadhaarValidated.Value = "1";

                        break;
                    }
                }
                if (hidIsAadhaarValidated.Value == "0")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Aadhaar Validation Not Success');", true);
                }
                else if (hidIsAadhaarValidated.Value == "1")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Aadhaar Validation Success');", true);
                }
            }
            catch (Exception EX)
            {
                LBLMessage.Text = EX.ToString();
            }
        }
        else
        {
            hidIsAadhaarValidated.Value = "0";
        }
    }
    #endregion

    #region PRIVATE METHODS
    private void FillBranch()
    {
        DataTable branchdt = null;
        DataTable newdt = null;

        try
        {
            objBranch = new PayerBranchBAL();
            branchdt = new DataTable();
            newdt = new DataTable();
            DdlBranch.Items.Clear();
            string branchzone = DDLtpaZone.SelectedValue.Trim();
            string entitycode = Convert.ToString(Session["entitycode"]);
            string cachekey = entitycode + "_PayerBranches";
            if (Cache[cachekey] == null)
            {
                objBranch.GetPayerBranches(entitycode);
            }

            branchdt = (DataTable)Cache[cachekey];
            if (branchdt.Rows.Count > 0)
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
            DdlBranch.Items.Insert(0, "Select Branch");
            DdlBranch.Items[0].Value = "0";
        }
        finally
        {
            if (branchdt != null) branchdt.Dispose();
            if (newdt != null) newdt.Dispose();
        }
    }

    private void FillAgent()
    {
        DataTable dtAgent = null;

        try
        {
            dtAgent = new DataTable();
            objAgentBAL = new PayerNewAgentBAL();
            ddlagent.Items.Clear();
            string branchcode = DdlBranch.SelectedValue.Trim();

            dtAgent = objAgentBAL.selectPayerAgent(branchcode, "Active");
            if (dtAgent.Rows.Count > 0)
            {
                ddlagent.DataSource = dtAgent;
                ddlagent.DataValueField = dtAgent.Columns[0].ToString();
                ddlagent.DataTextField = dtAgent.Columns[1].ToString();
                ddlagent.DataBind();
            }
            ddlagent.Items.Insert(0, "DIRECT");
            ddlagent.Items[0].Value = "DIRECT";
        }
        finally
        {
            if (dtAgent != null) dtAgent.Dispose();
        }
    }

    private void getTPAZOne()
    {
        try
        {
            objZoneBAL = new ZoneBAL();
            string entitycode = Session["entitycode"].ToString();
            if (Cache["AffZone"] == null)
            {
                objZoneBAL.GetAffZone();
            }
            DataTable zonedt = (DataTable)Cache["AffZone"];
            bool flag = false;
            int i = 0;
            DDLtpaZone.Items.Insert(i, "Select Zone");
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
                DDLtpaZone.Items.Insert(0, "Select Zone");
                DDLtpaZone.Items[0].Value = "0";
            }
        }
        finally
        {
            objZoneBAL = null;
        }
    }

    private void FillMemberDeatails()
    {

        DataTable MembDt = null;
        try
        {
            MembDt = new DataTable();
            string memberid = Convert.ToString(Request.QueryString["memberid"]);
            MembDt = objMemberBAL.FillMemberDeatails(memberid);

            if (MembDt.Rows.Count > 0)
            {
                DataRow membrow = MembDt.Rows[0];
                Txtname.Text = membrow["MEMBERNAME"].ToString();
                Txtmob.Text = membrow["MEMB_MOB"].ToString();
                TxtagentMob.Text = membrow["AGENT_MOB"].ToString();
                if (DDLtpaZone.Items.FindByText(membrow["BRANCHZONE"].ToString()) != null)
                {
                    DDLtpaZone.ClearSelection();
                    DDLtpaZone.Items.FindByText(membrow["BRANCHZONE"].ToString()).Selected = true;
                }

                //FillBranch();
                if (DdlBranch.Items.FindByValue(membrow["BRANCHCODE"].ToString()) != null)
                {
                    DdlBranch.ClearSelection();
                    DdlBranch.Items.FindByValue(membrow["BRANCHCODE"].ToString()).Selected = true;
                }
                FillAgent();
                if (ddlagent.Items.FindByValue(membrow["AGENTCODE"].ToString()) != null)
                {
                    ddlagent.ClearSelection();
                    ddlagent.Items.FindByValue(membrow["AGENTCODE"].ToString()).Selected = true;
                }

                //if (DdlVillage.Items.FindByText(membrow["MEMB_VILLAGE"].ToString()) != null)
                //{
                //    DdlVillage.ClearSelection();
                //    DdlVillage.Items.FindByText(membrow["MEMB_VILLAGE"].ToString()).Selected = true;
                //}
                TxtVillage.Text = membrow["MEMB_VILLAGE"].ToString();

                if (DdlDistrict.Items.FindByText(membrow["MEMB_DISTRICT"].ToString()) != null)
                {
                    DdlDistrict.ClearSelection();
                    DdlDistrict.Items.FindByText(membrow["MEMB_DISTRICT"].ToString()).Selected = true;
                }
                LblDistrict_V.Text = membrow["DISTRICT_V"].ToString();
                //lblVillage_V.Text = membrow["VILLAGE_V"].ToString();

                txtdob.Value = membrow["DOB1"].ToString();
                if (ddlsex.Items.FindByText(membrow["GENDER"].ToString()) != null)
                {
                    ddlsex.Items.FindByText(membrow["GENDER"].ToString()).Selected = true;
                }

                string age = membrow["AGE"].ToString();
                string[] agearr = age.Split(' ');
                if (agearr.Length == 2)
                {
                    TxtAge.Value = agearr[0].Trim();
                    if (DDlage.Items.FindByText(agearr[1].Trim()) != null)
                    {
                        DDlage.Items.FindByText(agearr[1].Trim()).Selected = true;
                    }
                }
                else if (agearr.Length == 1)
                {
                    TxtAge.Value = agearr[0].Trim();
                }

                if (DDlphotoID.Items.FindByText(membrow["IDCARD_TYPE"].ToString()) != null)
                {
                    DDlphotoID.Items.FindByText(membrow["IDCARD_TYPE"].ToString()).Selected = true;
                }
                if (ddlmarital.Items.FindByText(membrow["MARITALSTATAUS"].ToString()) != null)
                {
                    ddlmarital.Items.FindByText(membrow["MARITALSTATAUS"].ToString()).Selected = true;
                }
                TxtIdcardno.Text = membrow["IDCARD_NO"].ToString();
                Txtaddress.Text = membrow["ADDRESS"].ToString();

                TxtaddressTamil.Text = membrow["ADDRESS1_V"].ToString();
                if (TxtaddressTamil.Text.Trim().Length < 3)
                {
                    TxtaddressTamil.Text = membrow["ADDRESS1_V"].ToString();
                    TxtaddressTamil.Font.Name = "LT-ET-Ramya";
                    //TxtaddressTamil.Enabled = false;
                }

                //Txtaddress.Text = membrow["ADDRESS"].ToString();
                Txtcity.Text = membrow["CITY"].ToString();
                Txtpincode.Text = membrow["PINCODE"].ToString();
                Txtstate.Text = membrow["STATE"].ToString();
                Txtcountry.Text = membrow["COUNTRY"].ToString();
                Txtphone.Text = membrow["PHONE"].ToString();
                Txtfax.Text = membrow["FAX"].ToString();
                Txtemail.Text = membrow["EMAIL"].ToString();
                Txtwebsite.Text = membrow["WEBSITE"].ToString();


                Txtbankname.Text = membrow["MEMB_BANK"].ToString();
                Txtbankcity.Text = membrow["BANK_CITY"].ToString();
                Txtbankmicr.Text = membrow["BANK_MICR"].ToString();
                Txtbankac.Text = membrow["MEMB_ACCNO"].ToString();


                TxtFather.Text = membrow["FATHER"].ToString();
                TxtMother.Text = membrow["MOTHER"].ToString();
                Txthusband.Text = membrow["HUSBAND"].ToString();

                //txtTaluk.Text = membrow["TALUK_V"].ToString();
                //txtBoardName.Text = membrow["BOARDNAME"].ToString();
                if (ddlTaluk.Items.FindByText(membrow["TALUK_V"].ToString()) != null)
                {
                    ddlTaluk.ClearSelection();
                    ddlTaluk.Items.FindByText(membrow["TALUK_V"].ToString()).Selected = true;
                }

                if (ddlBoardName.Items.FindByText(membrow["BOARDNAME"].ToString()) != null)
                {
                    ddlBoardName.ClearSelection();
                    ddlBoardName.Items.FindByText(membrow["BOARDNAME"].ToString()).Selected = true;
                }
                txtAadharNo.Text = membrow["AADHARNO"].ToString();

                if (membrow["MEMB_PHOTO"].ToString().Length > 3)
                {
                    string imageloc = ConfigurationManager.AppSettings["PayerMemberLocation"] + "\\" + membrow["MEMB_PHOTO"].ToString();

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

                        userimage.Src = "/preauthfiles/PAYERMEMBER/" + membrow["MEMB_PHOTO"].ToString() + "";
                        //userimage.Src = imageloc;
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
            }
        }
        finally
        {
            if (MembDt != null) MembDt.Dispose();
        }
    }

    private bool FinalValidation()
    {
        long result = 0;
        DateTime dt;
        CultureInfo culture = new CultureInfo("ru-RU");

        if (Txtname.Text.Trim().Length < 3)
        {
            LBLMessage.Text = "Please Enter Member Name !!";
            return false;
        }
        else if (Txtmob.Text.Trim().Length < 10)
        {
            LBLMessage.Text = "Please Enter Valid Member Mobile Number !!";
            return false;
        }
        //else if (DDLtpaZone.SelectedIndex < 1)
        //{
        //    LBLMessage.Text = "Please Select Branch Zone !!";
        //    return false;
        //}
        //else if (DdlBranch.SelectedIndex < 1)
        //{
        //    LBLMessage.Text = "Please Select Branch !!";
        //    return false;
        //}

        else if (TxtAge.Value.Trim().Length < 1)
        {
            LBLMessage.Text = "Please Enter Member Age !!";
            return false;
        }
        else if (TxtIdcardno.Text.Trim().Length < 1)
        {
            LBLMessage.Text = "Please Enter Member Photo ID Card Number !!";
            return false;
        }
        else if (Txtaddress.Text.Trim().Length < 3)
        {
            LBLMessage.Text = "Please Enter Member Address !!";
            return false;
        }
        else if (Txtcity.Text.Trim().Length < 1)
        {
            LBLMessage.Text = "Please Enter Member City !!";
            return false;
        }
        else if (!Int64.TryParse(Txtmob.Text.Trim(), out result))
        {
            LBLMessage.Text = "Please Enter Valid Member Mobile No [ in Numbers ] !!";
            return false;
        }
        else if (!Int64.TryParse(TxtAge.Value.Trim(), out result))
        {
            LBLMessage.Text = "Please Enter Valid Member Age [ in Numbers ] !!";
            return false;
        }
        else if (txtdob.Value.Trim().Length > 3)
        {
            if (!DateTime.TryParse(txtdob.Value.Trim(), culture, DateTimeStyles.None, out dt))
            {
                LBLMessage.Text = "Please Enter Valid Member DOB [ Format: DD/MM/YYYY ] !!";
                return false;
            }
        }

        return true;
    }

    private bool IsInteger(String text)
    {
        Int32 result;
        return (Int32.TryParse(text, out result));
    }

    private void FillBoard()
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            objBoardBAL = new BoardBAL();
            dt = objBoardBAL.GetAllBoard();
            if (dt.Rows.Count > 0)
            {
                ddlBoardName.DataSource = dt;
                ddlBoardName.DataValueField = dt.Columns["BOARDID"].ToString();
                ddlBoardName.DataTextField = dt.Columns["BOARDNAME"].ToString();
                ddlBoardName.DataBind();
            }
            ddlBoardName.Items.Insert(0, "Select Board");
            ddlBoardName.Items[0].Value = "0";
        }
        catch (Exception ex)
        {
            LBLMessage.Text = "There seems to be an Exception !!" + ex.ToString();
        }
        finally
        {
            if (dt != null) dt.Dispose();
        }
    }

    private void FillTaluk(string entitycode)
    {
        try
        {
            string cachekey = "";
            cachekey = entitycode + "_PayerTaluk";
            if (Cache[cachekey] == null)
            {
                objTalukBAL.GetEntityTaluk(entitycode);
            }
            DataTable dt = new DataTable();
            dt = (DataTable)Cache[cachekey];
            if (dt != null)
            {
                if (dt.Rows.Count > 0)
                {
                    ddlTaluk.DataSource = dt;
                    ddlTaluk.DataTextField = Convert.ToString(dt.Columns[0]);
                    ddlTaluk.DataValueField = Convert.ToString(dt.Columns[0]);
                    ddlTaluk.DataBind();
                    ddlTaluk.Items.Insert(0, "Select Taluk");
                    ddlTaluk.Items[0].Value = "0";
                }
            }
        }
        catch (Exception Ex)
        {
            throw;
        }
    }
    #endregion
}
