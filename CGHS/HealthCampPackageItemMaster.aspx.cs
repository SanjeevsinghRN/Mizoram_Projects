using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Collections;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;

public partial class CGHS_HealthCampPackageItemMaster : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    PackageitemMasterBAL objPackageitemMasterBAL = null;
    string PkgItemId = "";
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
                TxtCharge.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                TxtCharge.Attributes.Add("OnPaste", "javascript:return false;");

                ObjectDataSource1.SelectMethod = "Select";
                ObjectDataSource1.TypeName = "HCPackageItemMasterDt";
                GVPkgItem.DataSourceID = "ObjectDataSource1";

                if (!IsPostBack)
                {
                    string userrole = Convert.ToString(Session["userrole"]);
                    if ((userrole.Contains("Manager")) || (userrole.Contains("HealthCamp")) || (userrole.Contains("Finance")) || (userrole.Contains("Power")))
                    {
                        FillPkgItemMaster();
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
            LblMessage.Text = ex.ToString() + "There seems to be a Network Problem !!";
        }
        catch (Exception ex)
        {
            LblMessage.Text = ex.ToString();
        }    
    }

     protected void BtnSaveUpdate_Click(object sender, EventArgs e)
     {
        string entitycode = Convert.ToString(Session["entitycode"]);
       
        objPackageitemMasterBAL = new PackageitemMasterBAL();
        try
        {
            if (FinalValidation())
            {
                string userid = Convert.ToString(Session["userid"]);
                string PkgItem = TxtItem.Text.Trim();
                string Desc=TxtDesc.Text.Trim();
                double Charge =Convert.ToDouble(TxtCharge.Text.Trim());
                string Remark= TxtRemark.Text.Trim();
                string btnType = BtnSaveUpdate.Text;

                bool isValid = ExistsData(PkgItem,Desc,Charge,entitycode);
                if (!isValid)
                {
                    if (btnType == "Add New Item")
                    {
                        objPackageitemMasterBAL.SavePkgItemMaster(btnType, PkgItem, entitycode, Desc, Charge, Remark, userid, PkgItemId);
                        LblMessage.Text = "The Package Item Has Been " + "Saved!!";
                    }
                    else if (btnType == "Update")
                    {
                        PkgItemId = GVPkgItem.SelectedDataKey.Values[0].ToString();
                        objPackageitemMasterBAL.SavePkgItemMaster(BtnSaveUpdate.Text, PkgItem, entitycode, Desc, Charge, Remark, userid, PkgItemId);
                        LblMessage.Text = "The Package Item Has Been " + BtnSaveUpdate.Text + "d !!";
                    }
                    string cachkey = entitycode + "_HCPackageitemMaster";
                    if (Cache[cachkey] != null)
                    {
                        Cache.Remove(cachkey);
                    }
                    string cachkey1 = "HCCampPackagesItem" + entitycode;
                    if (Cache[cachkey1] != null)
                    {
                        Cache.Remove(cachkey1);
                    }
                    BtnSaveUpdate.Text = "Add New Item";
                }
                else
                {
                    LblMessage.Text = "Package Item " + TxtItem.Text + " Already Exists!!";
                }
            }
            FillPkgItemMaster();
            Clear();
        }
        catch (HttpException ex)
        {
            LblMessage.Text = ex.ToString() + "There seems to be a Network Problem !!";
        }
        catch (Exception ex)
        {
            LblMessage.Text = ex.ToString();
        }
        finally
        {
            objPackageitemMasterBAL = null;
        }
    }

     protected void BtnClear_Click(object sender, EventArgs e)
    {
        try
        {
            Clear();
        }
        catch (HttpException ex)
        {
            LblMessage.Text = ex.ToString() + "There seems to be a Network Problem !!";
        }
        catch (Exception ex)
        {
            LblMessage.Text = ex.ToString();
        }    
    }

     protected void GVPkgItem_SelectedIndexChanged(object sender, EventArgs e)
    {
        PkgItemId = GVPkgItem.SelectedDataKey.Values[0].ToString();
        objPackageitemMasterBAL = new PackageitemMasterBAL();
        try
        {
            BtnSaveUpdate.Text = "Update";
            string[] str = new string[4];
            str = objPackageitemMasterBAL.GetPkgItemMaster(PkgItemId);

            TxtItem.Text = str[0].ToString();
            TxtDesc.Text = str[1].ToString();
            TxtCharge.Text = str[2].ToString();
            TxtRemark.Text = str[3].ToString();
        }
        catch (HttpException ex)
        {
            LblMessage.Text = "There seems to be a Network Problem !!";
        }
        catch (Exception ex)
        {
            LblMessage.Text = ex.ToString();
        }
        finally
        {
            objPackageitemMasterBAL = null;
        }
    }
     #endregion

    #region PRIVATE METHODS
    private void FillPkgItemMaster()
    {
        string entitycode = Convert.ToString(Session["entitycode"]);
        DataTable dt = null;
        objPackageitemMasterBAL = new PackageitemMasterBAL();
        try
        {
            dt = new DataTable();            
            string cachkey = entitycode + "_HCPackageitemMaster";
            if (Cache[cachkey] == null)
            {
                dt = objPackageitemMasterBAL.FillPkgItemMaster(entitycode);
                Cache.Insert(cachkey, dt, null, DateTime.MaxValue, TimeSpan.FromDays(1));
            }
            dt = (DataTable)Cache[cachkey];
            if (dt.Rows.Count < 1)
            {
                LblMessage.Text = "No Item To Show !!";
            }
        }
        finally
        {
            if (dt != null) { dt.Dispose(); }
            objPackageitemMasterBAL = null;
        }
    }

    public void Clear()
    {
        TxtItem.Text = "";
        TxtDesc.Text = "";
        TxtCharge.Text = "";
        TxtRemark.Text = "";
        BtnSaveUpdate.Text = "Add New Item";
    }

    public bool FinalValidation()
    {
        if (TxtItem.Text.Trim().Length < 3)
        {
            LblMessage.Text = "Please Enter Package Item !!";
            return false;
        }
        else if (TxtDesc.Text.Trim().Length < 3)
        {
            LblMessage.Text = "Please Enter Description !!";
            return false;
        }
        else if (TxtCharge.Text.Trim().Length < 3)
        {
            LblMessage.Text = "Please Enter Item Charges !!";
            return false;
        }
        else
        {
            return true;
        }
    }

    private bool ExistsData(string packageItem, string Desc, double itemCharge,string entitycode)
    {
        bool flag = false;
        objPackageitemMasterBAL = new PackageitemMasterBAL();
        try
        {
            flag = objPackageitemMasterBAL.ExistsData(packageItem, Desc, itemCharge, entitycode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return flag;
    }
    #endregion
}
