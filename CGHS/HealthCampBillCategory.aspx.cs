using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;

public partial class CGHS_HealthCampBillCategory : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    BillCategoryBAL objBillCategoryBAL = null;
    #endregion

    #region EVENT METHODS
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            string logOutURL = "~/hConnect/SessionExpiredhCon.htm";
            if (Session["userid"] == null)
            {
                Response.Redirect(logOutURL);
            }
            else
            {
                Lblmsg.Text = "";
                string HealthCampBillDocumentCatergoryType = Convert.ToString(Request.QueryString["Type"]);

                ObjectDataSource1.SelectMethod = "Select";
                if (HealthCampBillDocumentCatergoryType == "BDC")
                {
                    ObjectDataSource1.TypeName = "HCBillDocumentCategoryDt";
                    lblheader.Text = "  HealthCamp Bill Document Master ";
                    lblsubheader.Text = "Document Category";
                    GVDocType.Columns[1].HeaderText = "Document Category";
                }
                else
                {
                    ObjectDataSource1.TypeName = "HCBillCategoryDt";
                    lblheader.Text = "  HealthCamp Bill Category Master ";
                    lblsubheader.Text = "Bill Category";
                    GVDocType.Columns[1].HeaderText = "Bill Category";
                }
                GVDocType.DataSourceID = "ObjectDataSource1";

                if (!IsPostBack)
                {
                    string userrole = Convert.ToString(Session["userrole"]);
                    if ((userrole.Contains("Manager")) || (userrole.Contains("HealthCamp")) || (userrole.Contains("Finance")) || (userrole.Contains("Power")))
                    {
                        FillHCBillCategory();
                    }
                    else
                    {
                        Response.Redirect(logOutURL);
                    }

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

    }

    protected void BtnClear_Click(object sender, EventArgs e)
    {
        try
        {
            TxtDocType.Text = "";
            BtnSaveUpdate.Text = "Save";
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be an HttpException. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. Please inform the IT Team!!" + ex.ToString();
        }

    }

    protected void BtnSaveUpdate_Click(object sender, EventArgs e)
    {
        objBillCategoryBAL = new BillCategoryBAL();
        string cachkey = "";
        string cachkey2 = "";
        try
        {
            if (FinalValidation())
            {
                string BtnType = BtnSaveUpdate.Text.Trim();
                string entitycode = Convert.ToString(Session["entitycode"]);
                string userid = Convert.ToString(Session["userid"]);
                string category = TxtDocType.Text.ToUpper().Trim();
                string billcategoryid = "";
                string HealthCampBillDocumnentCatergoryType = Convert.ToString(Request.QueryString["Type"]);
                if (TxtDocType.Text.Length >= 2)
                {                    
                    bool isValid = ExistsData(entitycode, category, HealthCampBillDocumnentCatergoryType);         
                    if (isValid)
                    {
                        if (HealthCampBillDocumnentCatergoryType == "BDC")
                        {
                            Lblmsg.Text = "Bill Document Category " + TxtDocType.Text + " Already Exists!!";
                        }
                        else
                        {
                            Lblmsg.Text = "Bill Category " + TxtDocType.Text + " Already Exists!!";
                        }
                        
                        TxtDocType.Text = "";
                    }
                    else
                    {
                        if (BtnType.Equals("Save"))
                        {                            
                                objBillCategoryBAL.SaveBillCategory(BtnSaveUpdate.Text, entitycode, category, userid, billcategoryid, HealthCampBillDocumnentCatergoryType);                            
                        }
                        else
                        {
                            billcategoryid = GVDocType.SelectedDataKey.Values[0].ToString();
                            objBillCategoryBAL.SaveBillCategory(BtnSaveUpdate.Text, entitycode, category, userid, billcategoryid, HealthCampBillDocumnentCatergoryType);                            
                        }
                        
                        if (HealthCampBillDocumnentCatergoryType == "BDC")
                        {
                            cachkey = entitycode + "_HCBillDocumentCategory";
                            cachkey2 = entitycode + "_BillDocumentCategory";
                        }
                        else
                        {
                            cachkey = entitycode + "_HCBillCategory";
                            cachkey2 = entitycode + "_BillCategory";
                        }                        
                        if (Cache[cachkey] != null)
                        {
                            Cache.Remove(cachkey);
                        }
                        if (Cache[cachkey2] != null)
                        {
                            Cache.Remove(cachkey2);
                        }

                        if (HealthCampBillDocumnentCatergoryType == "BDC")
                        {
                            Lblmsg.Text = "The Bill Document Category Has Been " + BtnSaveUpdate.Text + "d !!";
                        }
                        else
                        {
                            Lblmsg.Text = "The Bill Category Has Been " + BtnSaveUpdate.Text + "d !!";
                        }
                        BtnSaveUpdate.Text = "Save";
                    }
                }
                FillHCBillCategory();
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
            TxtDocType.Text = "";
            objBillCategoryBAL = null;
        }
    }

    protected void GVDocType_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            BtnSaveUpdate.Text = "Update";
            TxtDocType.Text = GVDocType.SelectedRow.Cells[1].Text.Replace("&lt;", "<").Replace("&gt;", ">").Replace("&amp;", "&");
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be an HttpException. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. Please inform the IT Team!!" + ex.ToString();
        }
    }
    #endregion

    #region PRIVATE METHODS
    private void FillHCBillCategory()
    {
        DataTable dt = null;
        objBillCategoryBAL = new BillCategoryBAL();
        string cachkey = "";
        try
        {
            dt = new DataTable();
            string entitycode = Convert.ToString(Session["entitycode"]);
            string HealthCampBillDocumnentCatergoryType = Convert.ToString(Request.QueryString["Type"]);
           
            if (HealthCampBillDocumnentCatergoryType == "BDC")
            {
                cachkey = entitycode + "_HCBillDocumentCategory";
            }
            else
            {
               cachkey = entitycode + "_HCBillCategory";
            }            
            if (Cache[cachkey] == null)
            {
               dt = objBillCategoryBAL.FillBillCategory(entitycode,HealthCampBillDocumnentCatergoryType);
               Cache.Insert(cachkey, dt, null, DateTime.MaxValue, TimeSpan.FromDays(1));
            }
            dt = (DataTable)Cache[cachkey];
            if (dt.Rows.Count < 1)
            {
                Lblmsg.Text = "No Item To Show !!";
            }
        }
       catch (HttpException ex)
        {
            throw ex;
        }
        finally
        {
            if (dt != null) { dt.Dispose(); }
            objBillCategoryBAL = null;
        }
    }
    
    private bool CheckBillCategory(string Category)
    {

        bool isValid = false;
        try
        {
            for (int i = 0; i < GVDocType.Rows.Count; i++)
            {
                if (GVDocType.Rows[i].Cells[1].Text == Category)
                {
                    isValid = true;
                }
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return isValid;
    }

    private bool FinalValidation()
    {
        if (TxtDocType.Text.Trim().Length < 3)
        {
            Lblmsg.Text = "Please Enter Document Type !!";
            return false;
        }
        else
        {
            return true;
        }
    }

    private bool ExistsData(string entitcode, string category, string HealthCampCatergoryType)
    {
        bool flag = false;
        objBillCategoryBAL = new BillCategoryBAL();
        try
        {
            flag = objBillCategoryBAL.ExistsData(entitcode, category, HealthCampCatergoryType);
        }
        catch (Exception ex)
        {
            throw ex;
        }        
        return flag;
    }
    #endregion
}
