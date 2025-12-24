using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class LabSync_TaxationMaster : System.Web.UI.Page
{
    #region Private Fields
    TaxationMasterBO TAXBO=null;
    TaxationMasterBAL TAXBAL = null;
    HelperBAL HelpBAL = new HelperBAL();
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    UserBAL objUserBAL = new UserBAL();
    #endregion

    #region Event Methods
    protected void Page_Load(object sender, EventArgs e)
    {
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
                Lblmsg.Text = "";
                if (!IsPostBack)
                {
                    string userRole = Session["userrole"].ToString().Trim();
                    if (userRole.Contains("HS Power User") || userRole.Contains("Super"))
                    {
                        TextBox[] TxtTax = new TextBox[] { Txt1, Txt2, TxtOthercess, Txt6, Txt9, Txt12, Txt15, Txt18, Txt21, Txt24, Txt27, Txt30, Txt33, Txt36, Txt39, Txt42, Txt45, Txt48, Txt51, Txt54, Txt57 };
                        TextBox[] TxtSlab = new TextBox[] { TxtAge, Txt3, Txt4, Txt5, Txt7, Txt8, Txt10, Txt11, Txt13, Txt14, Txt16, Txt17, Txt19, Txt20, Txt22, Txt23, Txt25, Txt26, Txt28, Txt29, Txt31, Txt32, Txt34, Txt35, Txt37, Txt38, Txt40, Txt41, Txt43, Txt44, Txt46, Txt47, Txt49, Txt50, Txt52, Txt53, Txt55, Txt56, Txt59, Txt62, Txt65, Txt68, Txt71 };

                        for (int i = 0; i < TxtTax.Length; i++)
                        {
                            TxtTax[i].Attributes.Add("OnKeyPress", "javascript:return FloatValidate(event);");
                            TxtTax[i].Attributes.Add("OnPaste", "javascript:return false;");
                        }
                        for (int i = 0; i < TxtSlab.Length; i++)
                        {
                            TxtSlab[i].Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                            TxtSlab[i].Attributes.Add("OnPaste", "javascript:return false;");
                        }
                        txtFromDate.Attributes.Add("OnPaste", "javascript:return false;");
                        txtToDate.Attributes.Add("OnPaste", "javascript:return false;");
                        DdlCountry.Items.AddRange(HelpBAL.GetCountryName());
                        FillTaxDate();
                    }
                    else
                    {
                        Response.Redirect(logoutUrl);
                    }
                }
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be a Network Problem.";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString();
        }

    }
    
    protected void BtnSave_Click(object sender, EventArgs e)
    {
        TAXBO=new TaxationMasterBO();
        TAXBAL=new TaxationMasterBAL();
        if (finalvalidation())
        {

            try
            {
                TAXBO.COUNTRY= DdlCountry.SelectedItem.Text;
                TAXBO.FIN_YEAR=txtFromDate.Value.Trim() + "-" + txtToDate.Value.Trim();
                if (TxtAge.Text.Trim() != "")
                {
                    TAXBO.SENIORAGE = Convert.ToDouble(TxtAge.Text.Trim());
                }
                else
                {
                    TAXBO.SENIORAGE = 0;
                }

                if (Txt3.Text.Trim() != "")
                {
                    TAXBO.HIGH_SLAB = Convert.ToDouble(Txt3.Text.Trim());
                }
                else
                {
                    TAXBO.HIGH_SLAB = 0;
                } 

                TAXBO.MALE_SLAB1=Txt4.Text.Trim() + "-" + Txt5.Text.Trim();
                TAXBO.MALE_SLAB2=Txt7.Text.Trim() + "-" + Txt8.Text.Trim();
                TAXBO.MALE_SLAB3=Txt10.Text.Trim() + "-" + Txt11.Text.Trim();
                TAXBO.MALE_SLAB4=Txt13.Text.Trim() + "-" + Txt14.Text.Trim();
                TAXBO.MALE_SLAB5=Txt16.Text.Trim() + "-" + Txt17.Text.Trim();
                TAXBO.MALE_SLAB6=Txt19.Text.Trim() + "-" + Txt20.Text.Trim();
                TAXBO.FEMALE_SLAB1=Txt22.Text.Trim() + "-" + Txt23.Text.Trim();
                TAXBO.FEMALE_SLAB2=Txt25.Text.Trim() + "-" + Txt26.Text.Trim();
                TAXBO.FEMALE_SLAB3=Txt28.Text.Trim() + "-" + Txt29.Text.Trim();
                TAXBO.FEMALE_SLAB4=Txt31.Text.Trim() + "-" + Txt32.Text.Trim();
                TAXBO.FEMALE_SLAB5=Txt34.Text.Trim() + "-" + Txt35.Text.Trim();
                TAXBO.FEMALE_SLAB6=Txt37.Text.Trim() + "-" + Txt38.Text.Trim();
                TAXBO.SENIOR_SLAB1=Txt40.Text.Trim() + "-" + Txt41.Text.Trim();
                TAXBO.SENIOR_SLAB2=Txt43.Text.Trim() + "-" + Txt44.Text.Trim();
                TAXBO.SENIOR_SLAB3=Txt46.Text.Trim() + "-" + Txt47.Text.Trim();
                TAXBO.SENIOR_SLAB4=Txt49.Text.Trim() + "-" + Txt50.Text.Trim();
               TAXBO.SENIOR_SLAB5=Txt52.Text.Trim() + "-" + Txt53.Text.Trim();
                TAXBO.SENIOR_SLAB6=Txt55.Text.Trim() + "-" + Txt56.Text.Trim();
                //TextBox[] TxtTax = new TextBox[] { Txt1, Txt2, TxtOthercess, Txt6, Txt9, Txt12, Txt15, Txt18, Txt21, Txt24, Txt27, Txt30, Txt33, Txt36, Txt39, Txt42, Txt45, Txt48, Txt51, Txt54, Txt57 };
                string[] StrTax = new string[21] { Txt1.Text.Trim(), Txt2.Text.Trim(), TxtOthercess.Text.Trim(), Txt6.Text.Trim(), Txt9.Text.Trim(), Txt12.Text.Trim(), Txt15.Text.Trim(), Txt18.Text.Trim(), Txt21.Text.Trim(), Txt24.Text.Trim(), Txt27.Text.Trim(), Txt30.Text.Trim(), Txt33.Text.Trim(), Txt36.Text.Trim(), Txt39.Text.Trim(), Txt42.Text.Trim(), Txt45.Text.Trim(), Txt48.Text.Trim(), Txt51.Text.Trim(), Txt54.Text.Trim(), Txt57.Text.Trim() };
                TAXBO.TAXDED_SEC1= Txt58.Text.Trim();
                TAXBO.TAXDED_SEC2= Txt61.Text.Trim();
                TAXBO.TAXDED_SEC3= Txt64.Text.Trim();
                TAXBO.TAXDED_SEC4 =Txt67.Text.Trim();
                TAXBO.TAXDED_SEC5 =Txt70.Text.Trim();

                if (Txt59.Text.Trim() != "")
                {
                    TAXBO.DEDLIMIT1 = Convert.ToDouble(Txt59.Text.Trim());
                }
                else
                {
                    TAXBO.DEDLIMIT1 = 0;
                }

                if (Txt62.Text.Trim() != "")
                {
                    TAXBO.DEDLIMIT2 = Convert.ToDouble(Txt62.Text.Trim());
                }
                else
                {
                    TAXBO.DEDLIMIT2 = 0;
                }

                if (Txt65.Text.Trim() != "")
                {
                    TAXBO.DEDLIMIT3 = Convert.ToDouble(Txt65.Text.Trim());
                }
                else
                {
                    TAXBO.DEDLIMIT3 = 0;
                }

                if (Txt68.Text.Trim() != "")
                {
                    TAXBO.DEDLIMIT4 = Convert.ToDouble(Txt68.Text.Trim());
                }
                else
                {
                    TAXBO.DEDLIMIT4 = 0;
                }

                if (Txt71.Text.Trim() != "")
                {
                    TAXBO.DEDLIMIT5 = Convert.ToDouble(Txt71.Text.Trim());
                }
                else
                {
                    TAXBO.DEDLIMIT5 = 0;
                }




                //TAXBO.DEDLIMIT1= Txt59.Text.Trim();
                //TAXBO.DEDLIMIT2 = Txt62.Text.Trim();
              // TAXBO.DEDLIMIT3 = Txt65.Text.Trim();
              // TAXBO.DEDLIMIT4= Txt68.Text.Trim();
               // TAXBO.DEDLIMIT5 = Txt71.Text.Trim();


                TAXBO.DESC1=Txt60.Text.Trim();
                TAXBO.DESC2=Txt63.Text.Trim();
                TAXBO.DESC3=Txt66.Text.Trim();
                TAXBO.DESC4=Txt69.Text.Trim();
                TAXBO.DESC5=Txt72.Text.Trim();

                if (BtnSave.Text == "Save")
                {
                    TAXBAL.GetSaveTax(TAXBO, StrTax);                   
                }
                else
                {
                    TAXBAL.GetSaveTax(TAXBO, StrTax);
                    BtnSave.Text = "Save";
                    HidRowindex.Value = "0";                   
                }
                Lblmsg.Text = "Tax Information for " + DdlCountry.SelectedItem.Text + " for Financial Year " + txtFromDate.Value.Trim() + "-" + txtToDate.Value.Trim() + " " +BtnSave.Text + "d.";
                FillTaxDate();
                resetfields();
            }

        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be a Network Problem.";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString();
        }
            finally
            {
                TAXBAL=null;
                TAXBO = null;
            }
        }
    }

    protected void GVTaxation_SelectedIndexChanged(object sender, EventArgs e)
    {
        TAXBAL = new TaxationMasterBAL();
         DataTable dt = null;
         try
         {
             BtnSave.Text = "Update";
             HidRowindex.Value = ((GVTaxation.SelectedIndex) + 1).ToString();
             string country = GVTaxation.SelectedRow.Cells[0].Text.Trim();
             string finyear = GVTaxation.SelectedRow.Cells[1].Text.Trim();
             dt = new DataTable();
             dt=TAXBAL.GetGVTaxation(country, finyear);
             if (dt.Rows.Count > 0)
             {
                 DataRow gvrow = dt.Rows[0];
                 if (DdlCountry.Items.FindByText(country) != null)
                 {
                     DdlCountry.ClearSelection();
                     DdlCountry.Items.FindByText(country).Selected = true;
                 }
                 string[] FinanceYear = finyear.Split('-');
                 txtFromDate.Value = FinanceYear[0];
                 txtToDate.Value = FinanceYear[1];
                 Txt1.Text = gvrow["EDU_CESS"].ToString();
                 TxtOthercess.Text = gvrow["OTHER_CESS"].ToString();
                 Txt2.Text = gvrow["SURCHARGE"].ToString();
                 Txt3.Text = gvrow["HIGH_SLAB"].ToString();

                 Txt4.Text = gvrow["MALE_SLAB1"].ToString().Split('-').GetValue(0).ToString();
                 Txt5.Text = gvrow["MALE_SLAB1"].ToString().Split('-').GetValue(1).ToString();
                 //if (gvrow["MALE_TAX1"].ToString() != "0.00")
                 //{
                     Txt6.Text = gvrow["MALE_TAX1"].ToString();
                 //}
                 //else
                 //{
                 //    Txt6.Text = "";
                 //}
                 Txt7.Text = gvrow["MALE_SLAB2"].ToString().Split('-').GetValue(0).ToString();
                 Txt8.Text = gvrow["MALE_SLAB2"].ToString().Split('-').GetValue(1).ToString();
                 Txt9.Text = gvrow["MALE_TAX2"].ToString();
                 Txt10.Text = gvrow["MALE_SLAB3"].ToString().Split('-').GetValue(0).ToString();
                 Txt11.Text = gvrow["MALE_SLAB3"].ToString().Split('-').GetValue(1).ToString();
                 Txt12.Text = gvrow["MALE_TAX3"].ToString();
                 Txt13.Text = gvrow["MALE_SLAB4"].ToString().Split('-').GetValue(0).ToString();
                 Txt14.Text = gvrow["MALE_SLAB4"].ToString().Split('-').GetValue(1).ToString();
                 Txt15.Text = gvrow["MALE_TAX4"].ToString();
                 Txt16.Text = gvrow["MALE_SLAB5"].ToString().Split('-').GetValue(0).ToString();
                 Txt17.Text = gvrow["MALE_SLAB5"].ToString().Split('-').GetValue(1).ToString();
                 Txt18.Text = gvrow["MALE_TAX5"].ToString();
                 Txt19.Text = gvrow["MALE_SLAB6"].ToString().Split('-').GetValue(0).ToString();
                 Txt20.Text = gvrow["MALE_SLAB6"].ToString().Split('-').GetValue(1).ToString();
                 Txt21.Text = gvrow["MALE_TAX6"].ToString();

                 Txt22.Text = gvrow["FEMALE_SLAB1"].ToString().Split('-').GetValue(0).ToString();
                 Txt23.Text = gvrow["FEMALE_SLAB1"].ToString().Split('-').GetValue(1).ToString();
                 Txt24.Text = gvrow["FEMALE_TAX1"].ToString();
                 Txt25.Text = gvrow["FEMALE_SLAB2"].ToString().Split('-').GetValue(0).ToString();
                 Txt26.Text = gvrow["FEMALE_SLAB2"].ToString().Split('-').GetValue(1).ToString();
                 Txt27.Text = gvrow["FEMALE_TAX2"].ToString();
                 Txt28.Text = gvrow["FEMALE_SLAB3"].ToString().Split('-').GetValue(0).ToString();
                 Txt29.Text = gvrow["FEMALE_SLAB3"].ToString().Split('-').GetValue(1).ToString();
                 Txt30.Text = gvrow["FEMALE_TAX3"].ToString();
                 Txt31.Text = gvrow["FEMALE_SLAB4"].ToString().Split('-').GetValue(0).ToString();
                 Txt32.Text = gvrow["FEMALE_SLAB4"].ToString().Split('-').GetValue(1).ToString();
                 Txt33.Text = gvrow["FEMALE_TAX4"].ToString();
                 Txt34.Text = gvrow["FEMALE_SLAB5"].ToString().Split('-').GetValue(0).ToString();
                 Txt35.Text = gvrow["FEMALE_SLAB5"].ToString().Split('-').GetValue(1).ToString();
                 Txt36.Text = gvrow["FEMALE_TAX5"].ToString();
                 Txt37.Text = gvrow["FEMALE_SLAB6"].ToString().Split('-').GetValue(0).ToString();
                 Txt38.Text = gvrow["FEMALE_SLAB6"].ToString().Split('-').GetValue(1).ToString();
                 Txt39.Text = gvrow["FEMALE_TAX6"].ToString();

                 Txt40.Text = gvrow["SENIOR_SLAB1"].ToString().Split('-').GetValue(0).ToString();
                 Txt41.Text = gvrow["SENIOR_SLAB1"].ToString().Split('-').GetValue(1).ToString();
                 Txt42.Text = gvrow["SENIOR_TAX1"].ToString();
                 Txt43.Text = gvrow["SENIOR_SLAB2"].ToString().Split('-').GetValue(0).ToString();
                 Txt44.Text = gvrow["SENIOR_SLAB2"].ToString().Split('-').GetValue(1).ToString();
                 Txt45.Text = gvrow["SENIOR_TAX2"].ToString();
                 Txt46.Text = gvrow["SENIOR_SLAB3"].ToString().Split('-').GetValue(0).ToString();
                 Txt47.Text = gvrow["SENIOR_SLAB3"].ToString().Split('-').GetValue(1).ToString();
                 Txt48.Text = gvrow["SENIOR_TAX3"].ToString();
                 Txt49.Text = gvrow["SENIOR_SLAB4"].ToString().Split('-').GetValue(0).ToString();
                 Txt50.Text = gvrow["SENIOR_SLAB4"].ToString().Split('-').GetValue(1).ToString();
                 Txt51.Text = gvrow["SENIOR_TAX4"].ToString();
                 Txt52.Text = gvrow["SENIOR_SLAB5"].ToString().Split('-').GetValue(0).ToString();
                 Txt53.Text = gvrow["SENIOR_SLAB5"].ToString().Split('-').GetValue(1).ToString();
                 Txt54.Text = gvrow["SENIOR_TAX5"].ToString();
                 Txt55.Text = gvrow["SENIOR_SLAB6"].ToString().Split('-').GetValue(0).ToString();
                 Txt56.Text = gvrow["SENIOR_SLAB6"].ToString().Split('-').GetValue(1).ToString();
                 Txt57.Text = gvrow["SENIOR_TAX6"].ToString();

                 TxtAge.Text = gvrow["SENIORAGE"].ToString();

                 Txt58.Text = gvrow["TAXDED_SEC1"].ToString();
                 Txt59.Text = gvrow["DEDLIMIT1"].ToString();
                 Txt60.Text = gvrow["DESC1"].ToString();
                 Txt61.Text = gvrow["TAXDED_SEC2"].ToString();
                 Txt62.Text = gvrow["DEDLIMIT2"].ToString();
                 Txt63.Text = gvrow["DESC2"].ToString();
                 Txt64.Text = gvrow["TAXDED_SEC3"].ToString();
                 Txt65.Text = gvrow["DEDLIMIT3"].ToString();
                 Txt66.Text = gvrow["DESC3"].ToString();
                 Txt67.Text = gvrow["TAXDED_SEC4"].ToString();
                 Txt68.Text = gvrow["DEDLIMIT4"].ToString();
                 Txt69.Text = gvrow["DESC4"].ToString();
                 Txt70.Text = gvrow["TAXDED_SEC5"].ToString();
                 Txt71.Text = gvrow["DEDLIMIT5"].ToString();
                 Txt72.Text = gvrow["DESC5"].ToString();
             }
         }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be a Network Problem.";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString();
        }
         finally 
         {
             if (dt != null) { dt.Dispose(); }
             TAXBAL = null;         
         }
     }
    #endregion

     #region Private Methods
     private void FillTaxDate()
    {
        TAXBAL = new TaxationMasterBAL();
        DataTable dt = null;
        try
        {
            dt = new DataTable();
             dt=TAXBAL.GetFillTaxDate();
            GVTaxation.DataSource = dt;
            GVTaxation.DataBind();
        }
        finally
        {
            if (dt != null) { dt.Dispose(); }
            TAXBAL = null;
        }

    }

    private bool finalvalidation()
    {
        TextBox[] TxtTax = new TextBox[] { Txt1, Txt2, TxtOthercess, Txt6, Txt9, Txt12, Txt15, Txt18, Txt21, Txt24, Txt27, Txt30, Txt33, Txt36, Txt39, Txt42, Txt45, Txt48, Txt51, Txt54, Txt57 };
        TextBox[] TxtSlab = new TextBox[] { TxtAge, Txt3, Txt4, Txt5, Txt7, Txt8, Txt10, Txt11, Txt13, Txt14, Txt16, Txt17, Txt19, Txt20, Txt22, Txt23, Txt25, Txt26, Txt28, Txt29, Txt31, Txt32, Txt34, Txt35, Txt37, Txt38, Txt40, Txt41, Txt43, Txt44, Txt46, Txt47, Txt49, Txt50, Txt52, Txt53, Txt55, Txt56, Txt59, Txt62, Txt65, Txt68, Txt71 };

        double result;
        long reslut1;
        bool retval = true;
        string specialCharError = "";
        specialCharError = HelpBAL.SpecialCharacterErrorMsg();
        if (DdlCountry.SelectedIndex < 1)
        {
            Lblmsg.Text = "Please Select Country.";
            return false;
        }
        if (txtFromDate.Value.Trim().Length != 10 && txtToDate.Value.Trim().Length != 10)
        {
            Lblmsg.Text = "Please Enter Financial Year.";
            return false;
        }
        if (txtFromDate.Value.Length == 10 && !HelpBAL.checkDate(txtFromDate.Value.Trim()))
        {
            Lblmsg.Text = "Date from format is wrong.";
            return false;
        }
        if (txtToDate.Value.Length == 10 && !HelpBAL.checkDate(txtToDate.Value.Trim()))
        {
            Lblmsg.Text = "Date to format is wrong.";
            return false;
        }

        for (int i = 0; i < TxtSlab.Length; i++)
        {
            if (TxtSlab[i].Text.Trim().Length > 0)
            {
                if (!Int64.TryParse(TxtSlab[i].Text.Trim(), out reslut1))
                {
                    retval = false;
                    Lblmsg.Text = "Please Enter Tax Rate in Numbers.";
                    break;
                }                
            }
        }
        for (int i = 0; i < TxtTax.Length; i++)
        {
            if (TxtTax[i].Text.Trim().Length > 0)
            {
                if (!Double.TryParse(TxtTax[i].Text.Trim(), out result))
                {
                    retval = false;
                    Lblmsg.Text = "Please Enter Slab Values in Numbers.";
                    break;
                }
                else if (result > 60)
                {
                    retval = false;
                    Lblmsg.Text = "Please Enter Tax Rate < 60.";
                    break;
                }
            }
        }
        if (Txt58.Text.Length >0  && !HelpBAL.checkSpecialChar(Txt58.Text.Trim()))
        {
            Lblmsg.Text = specialCharError + " in Tax Section 1.";
            return false;
        }
        if (Txt61.Text.Length > 0 && !HelpBAL.checkSpecialChar(Txt61.Text.Trim()))
        {
            Lblmsg.Text = specialCharError + " in Tax Section 2.";
            return false;
        }
        if (Txt64.Text.Length > 0 && !HelpBAL.checkSpecialChar(Txt64.Text.Trim()))
        {
            Lblmsg.Text = specialCharError + " in Tax Section 3.";
            return false;
        }
        if (Txt67.Text.Length > 0 && !HelpBAL.checkSpecialChar(Txt67.Text.Trim()))
        {
            Lblmsg.Text = specialCharError + " in Tax Section 4.";
            return false;
        }
        if (Txt70.Text.Length > 0 && !HelpBAL.checkSpecialChar(Txt70.Text.Trim()))
        {
            Lblmsg.Text = specialCharError + " in Tax Section 5.";
            return false;
        }
        if (Txt60.Text.Length > 0 && !HelpBAL.checkSpecialChar(Txt60.Text.Trim()))
        {
            Lblmsg.Text = specialCharError + " in Description 1.";
            return false;
        }
        if (Txt63.Text.Length > 0 && !HelpBAL.checkSpecialChar(Txt63.Text.Trim()))
        {
            Lblmsg.Text = specialCharError + " in Description 2.";
            return false;
        }
        if (Txt66.Text.Length > 0 && !HelpBAL.checkSpecialChar(Txt66.Text.Trim()))
        {
            Lblmsg.Text = specialCharError + " in Description 3.";
            return false;
        }
        if (Txt69.Text.Length > 0 && !HelpBAL.checkSpecialChar(Txt69.Text.Trim()))
        {
            Lblmsg.Text = specialCharError + " in Description 4.";
            return false;
        }
        if (Txt72.Text.Length > 0 && !HelpBAL.checkSpecialChar(Txt72.Text.Trim()))
        {
            Lblmsg.Text = specialCharError + " in Description 5.";
            return false;
        }
        return retval; 
    }

     private void resetfields()
    {
        TextBox[] TxtTax = new TextBox[] { Txt1, Txt2, TxtOthercess, Txt6, Txt9, Txt12, Txt15, Txt18, Txt21, Txt24, Txt27, Txt30, Txt33, Txt36, Txt39, Txt42, Txt45, Txt48, Txt51, Txt54, Txt57 };
        TextBox[] TxtSlab = new TextBox[] { TxtAge, Txt3, Txt4, Txt5, Txt7, Txt8, Txt10, Txt11, Txt13, Txt14, Txt16, Txt17, Txt19, Txt20, Txt22, Txt23, Txt25, Txt26, Txt28, Txt29, Txt31, Txt32, Txt34, Txt35, Txt37, Txt38, Txt40, Txt41, Txt43, Txt44, Txt46, Txt47, Txt49, Txt50, Txt52, Txt53, Txt55, Txt56, Txt59, Txt62, Txt65, Txt68, Txt71 };

        DdlCountry.ClearSelection();
        for (int i = 0; i < TxtTax.Length; i++)
        {
            TxtTax[i].Text = "";
        }
        for (int i = 0; i < TxtSlab.Length; i++)
        {
            TxtSlab[i].Text = "";
        }
        Txt58.Text = "";
        Txt60.Text = "";
        Txt61.Text = "";
        Txt63.Text = "";
        Txt64.Text = "";
        Txt66.Text = "";
        Txt67.Text = "";
        Txt69.Text = "";
        Txt70.Text = "";
        Txt72.Text = "";
        txtFromDate.Value = "";
        txtToDate.Value = "";
    }

     private bool IsDouble(String text)
    {
        double result;
        return (Double.TryParse(text, out result));
    }
     #endregion

}
