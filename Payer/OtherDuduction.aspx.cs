/*'**************************************************************************************************
'   File Name			: OtherDuduction.aspx.cs
'   Author Name		    : Raj Kumar Sharma  
'   Date of creation	: 21/02/2013  
'   Summary				: Other Duduction Page
'   Revision History    : 1
'   Date                Changed By              Summary
'--------------------------------------------------------------------------
' [date changed]        [name]           		[summary of change made. You can place the 
'												 Issue number if change is made against any
'												 Issue else place a summary of change made.]
 * 21/02/2013            Raj Kumar Sharma        Page design and technical design and develop  
 * ' **************************************************************************************************/


using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;


public partial class Payer_OtherDuduction : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    NewEntityBAL ObjNewEntityBAL = null;
    OtherDuductionBO ObjOtherDuductionBO = null;
    OtherDuductionBAL ObjOtherDuductionBAL = null;
    #endregion

    #region EVENT METHODS

    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (Session["userid"] == null)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "popup_window=window.open('../hConnect/LoginPPN.aspx','_top','menubar=1,scrollbars=1,resizable=1');", true);
            }
            else
            {
                Lblmsg.Text = "";
                if (!IsPostBack)
                {
                    txtDuductionType.Visible = false;
                    DDLProviderOwnrType.Items.AddRange(GetProviderOwnrType());
                }
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be network problem. Please try again. " + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an exception. " + ex.ToString();
        }

    }

    protected void DDLProviderOwnrType_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            txtIDPrefix.Text = "";
            GridAff.DataSource = "";
            txtDeduction.Text = "";

            GridAff.DataBind();
            
            FillDeductionType();
            txtDuductionType.Visible = false;

            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "setTimeout('onUpdated()',100);", true);

        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be network problem. Please try again. " + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an exception. " + ex.ToString();
        }
    }

    protected void DDLDeductionType_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            //txtDeduction.Text = Convert.ToString(ViewState["DeductionPerc"]);
            txtIDPrefix.Text = "";
            txtDeduction.Text = "";
            ViewState["bindGrid"] = "bindGrid";
            FillHospitals();
            if (DDLDeductionType.SelectedItem.Text.Trim().Equals("Add new deduction type"))
            {
                txtDuductionType.Visible = true;
                txtDeduction.Text = "";
            }
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "setTimeout('onUpdated()',100);", true);

        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be network problem. Please try again. " + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an exception. " + ex.ToString();
        }
    }

    protected void GridAff_OnRowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            ObjOtherDuductionBAL = new OtherDuductionBAL();
            string entitycode = Convert.ToString(Session["entitycode"]);
            string deductionType = string.Empty;
            string ownership = DDLProviderOwnrType.SelectedItem.Text.Trim();
            if(DDLDeductionType.Visible==true)
            deductionType = DDLDeductionType.SelectedItem.Text.Trim();
            DataTable dt = new DataTable();
            dt = ObjOtherDuductionBAL.getHospCode(entitycode,Convert.ToString(ownership), deductionType);
            if (dt.Rows.Count > 0)
            {
                txtDeduction.Text = Convert.ToString(dt.Rows[0]["deductionPerc"]);
                txtIDPrefix.Text = Convert.ToString(dt.Rows[0]["RefnoPrefix"]);
                DataRow[] drs = dt.Select();
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    foreach (DataRow dr in drs)
                    {
                        if (GridAff.DataKeys[e.Row.RowIndex].Values[0].ToString().Equals(Convert.ToString(dr["PROVIDERCODE"])))
                        {
                            CheckBox chkbox = (CheckBox)e.Row.Cells[0].Controls[1];
                            chkbox.Checked = true;
                        }
                    }
                }
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be network problem. Please try again. " + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an exception. " + ex.ToString();
        }
    }

    protected void Updatebtn_Click(object sender, EventArgs e)
    {
        try
        {
             
            if (FinalValidation())
            {
                string entitycode = Convert.ToString(Session["entitycode"]);
                string deductionType = string.Empty;
                string ownership = DDLProviderOwnrType.SelectedItem.Text.Trim();

                if (txtDuductionType.Visible == true)
                    deductionType = Convert.ToString(txtDuductionType.Text);
                else
                    deductionType = DDLDeductionType.SelectedItem.Text.Trim();

                double deduction = 0;
                if (txtDeduction.Text.Length > 0)
                    deduction = Convert.ToDouble(txtDeduction.Text.Trim());

                string hospcode = string.Empty;
                ObjOtherDuductionBAL = new OtherDuductionBAL();
                ObjOtherDuductionBAL.DeleteOtherDeduction(entitycode, ownership, deductionType);

                ObjOtherDuductionBO = new OtherDuductionBO();
                ObjOtherDuductionBO.ProviderOwnership = Convert.ToString(ownership);
                ObjOtherDuductionBO.DeductionType = deductionType;
                ObjOtherDuductionBO.PayerCode = entitycode;
                ObjOtherDuductionBO.UpdatedBy = Convert.ToString(Session["userid"]);
                ObjOtherDuductionBO.DeductionPerc = deduction;
                ObjOtherDuductionBO.RefNoPrefix = Convert.ToString(txtIDPrefix.Text.Trim());
                bool isChecked = false;


                for (int i = 0; i < GridAff.Rows.Count; i++)
                {
                    GridViewRow row = GridAff.Rows[i];
                    isChecked = ((CheckBox)row.FindControl("chkSelect")).Checked;
                    if (isChecked)
                    {
                        //ObjOtherDuductionBO.ProviderCode = Convert.ToString(row.Cells[2].Text.Trim());
                        ObjOtherDuductionBO.ProviderCode = Convert.ToString(GridAff.DataKeys[i].Value);
                        ObjOtherDuductionBAL.SaveOtherDeduction(ObjOtherDuductionBO);

                    }
                }
                Lblmsg.Text = "Other deduction has been updated.";

                ClearControls();
            }
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "setTimeout('onUpdated()',100);", true);

        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be network problem. Please try again. " + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an exception. " + ex.ToString();
        }

    }

    #endregion

    #region PRIVATE METHODS
    
    private void FillDeductionType()
    {
        DataTable ProviderTypeDt = null;
        try
        {
            string entitycode = Convert.ToString(Session["entitycode"]);
            ProviderTypeDt = new DataTable();
            ObjOtherDuductionBAL = new OtherDuductionBAL();
            string provider = Convert.ToString(DDLProviderOwnrType.SelectedItem.Text).Trim();
            ProviderTypeDt = ObjOtherDuductionBAL.getDeductionType(entitycode, provider.ToUpper());

            DDLDeductionType.DataSource = "";
            DDLDeductionType.DataBind();
            if (ProviderTypeDt.Rows.Count > 0)
            {
                DDLDeductionType.Visible = true;
                DDLDeductionType.DataSource = ProviderTypeDt;
                DDLDeductionType.DataTextField = Convert.ToString(ProviderTypeDt.Columns[0]);
                DDLDeductionType.DataValueField = Convert.ToString(ProviderTypeDt.Columns[0]);
                DDLDeductionType.DataBind();
                //ViewState["DeductionPerc"] = Convert.ToString(ProviderTypeDt.Rows[0][1]);
                int count = (ProviderTypeDt.Rows.Count + 1);
                string countSting = Convert.ToString(count);
                DDLDeductionType.Items.Insert(0, new ListItem("Select deduction type", "0"));
                DDLDeductionType.Items.Insert(ProviderTypeDt.Rows.Count + 1, new ListItem("Add new deduction type", countSting));
               
            }
            else
            {
                DDLDeductionType.Items.Insert(0, new ListItem("Select deduction type", "0"));
                DDLDeductionType.Items.Insert(1, new ListItem("Add new deduction type", "1"));
                txtDeduction.Text = "";
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }

        finally
        {
            if (ObjOtherDuductionBAL != null) ObjOtherDuductionBAL = null;
            if (ProviderTypeDt != null) ProviderTypeDt.Dispose();
        }
    }

    private void FillHospitals()
    {
        DataTable dt = null;
       
        try
        {
            string entitycode = Convert.ToString(Session["entitycode"]);
            if (DDLProviderOwnrType.SelectedIndex > 0 && DDLDeductionType.SelectedIndex > 0)
            {
                ObjNewEntityBAL = new NewEntityBAL();

                dt = new DataTable();
                string provider = Convert.ToString(DDLProviderOwnrType.SelectedItem.Text).Trim();
                
                dt = ObjNewEntityBAL.GetProviderHospitals(entitycode, provider.ToUpper());
                txtDuductionType.Visible = false;
                if (dt.Rows.Count > 0)
                {

                    GridAff.DataSource = dt;
                    GridAff.DataBind();

                }
                else
                {
                    GridAff.DataSource = "";
                    GridAff.DataBind();
                    Lblmsg.Text = "No Data To Show!!";
                    
                }

            }
            else
            {
                txtDuductionType.Visible = false;
                GridAff.DataSource = "";
                GridAff.DataBind();
                txtDeduction.Text = "";
            }
          

           
        }

        catch (Exception ex)
        {
            throw ex;
        }

        finally
        {
            if (ObjNewEntityBAL != null) ObjNewEntityBAL = null;
            if (dt != null) dt.Dispose();
        }
    }

    private void ClearControls()
    {
        try
        {
            txtDeduction.Text = "";
            txtDuductionType.Text = "";
            DDLDeductionType.DataSource = "";
            DDLDeductionType.DataBind();
            DDLProviderOwnrType.DataSource = "";
            DDLProviderOwnrType.DataBind();
            GridAff.DataSource = "";
            txtIDPrefix.Text = "";
            GridAff.DataBind();
            DDLProviderOwnrType.Items.AddRange(GetProviderOwnrType());
        }
        catch (Exception ex)
        {
            throw ex;
        }

    }

    public ListItem[] GetProviderOwnrType()
    {
        ListItem[] ProviderOwnerType = new ListItem[11];

        ProviderOwnerType[0] = new ListItem("Please Select Provider Ownership");
        ProviderOwnerType[1] = new ListItem("Corporate");
        ProviderOwnerType[2] = new ListItem("Government");
        ProviderOwnerType[3] = new ListItem("Semi-Government");
        ProviderOwnerType[4] = new ListItem("Trust");
        ProviderOwnerType[5] = new ListItem("Proprietary");
        ProviderOwnerType[6] = new ListItem("Charitable Trust");
        ProviderOwnerType[7] = new ListItem("Private Limited");
        ProviderOwnerType[8] = new ListItem("Public Limited");
        ProviderOwnerType[9] = new ListItem("Leased");
        ProviderOwnerType[10] = new ListItem("Partnership");
        
        return ProviderOwnerType;

    }

    private bool FinalValidation()
    {
        try
        {

        ObjOtherDuductionBAL = new OtherDuductionBAL();
        string entitycode = Convert.ToString(Session["entitycode"]);
        //float deduction;
        //string deductiontyp = string.Empty;
        //if (txtDuductionType.Visible == true && txtDuductionType.Text.Length>0)
        //{
        //    deductiontyp = Convert.ToString(txtDuductionType.Text);
        //}
        //else if(DDLProviderOwnrType.SelectedIndex > 0)
        //{
        //    deductiontyp = Convert.ToString(DDLDeductionType.SelectedItem.Text.Trim());
        //}

        if (DDLProviderOwnrType.SelectedIndex < 1)
        {
            Lblmsg.Text = "Please select provider owner type.";
            return false;
        }
        else if ((txtDuductionType.Text.Length < 1) && txtDuductionType.Visible.Equals(true))
        {
            Lblmsg.Text = "Please enter deduction type.";
            return false;
        }
        else if (txtDeduction.Text.Length < 1)
        {
            Lblmsg.Text = "Please enter deduction.";
            return false;
        }
        else if (txtIDPrefix.Text.Length < 1)
        {
            Lblmsg.Text = "Please enter deduction ID prefix.";
            return false;
        }
        
        //else if (!float.TryParse(txtDeduction.Text.Trim(), NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out deduction))
        //{
        //    Lblmsg.Text = "Please enter decimal value for deduction.";
        //    return false;
        //}
        else if (ObjOtherDuductionBAL.IsExistDeductionType(entitycode, Convert.ToString(txtDuductionType.Text)))
        {
            Lblmsg.Text = "'" + txtDuductionType.Text + "'" + " Deduction type is already exist.";
            return false;
        }

        //else if (ObjOtherDuductionBAL.IsExistPrefix(entitycode,Convert.ToString(txtIDPrefix.Text.Trim())))
        //{
        //    Lblmsg.Text = " Deduction ID prefix is already exist.";
        //    return false;
        //}

        else
        {
            return true;
        }
    }
        catch (Exception ex)
    {
            throw ex;}
    }

    #endregion
}
