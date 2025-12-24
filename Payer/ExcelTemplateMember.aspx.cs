/*'**************************************************************************************************
'   File Name			: ExcelTemplateMember.aspx.cs
'   Author Name		    :   
'   Date of creation	: 
'   Summary				: ExcelTemplate  Page
'   Revision History
'   Date                Changed By              Summary
'--------------------------------------------------------------------------
'   [date changed]      [name]           		[summary of change made. You can place the 
'															Issue number if change is made against any
'															Issue else place a summary of change made.]
 * 01/02/2011           Shilpa                  Change made in Update function, added the validation.
' **************************************************************************************************/

using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Configuration;

public partial class Payer_ExcelTemplateMember : System.Web.UI.Page
{
    #region PRIVATE FIELD
    NewEntityBAL objNewEntityBAL = new NewEntityBAL();
    
    ExcelTemplateMemberBAL objExcelTemplateMemberBAL = new ExcelTemplateMemberBAL();
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    UserBAL objUserBAL = new UserBAL();
    #endregion

    #region EVENTS METHODS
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
                    string userRole = Session["userRole"].ToString();
                    if (userRole.Contains("HS Power User") || userRole.Contains("Super"))
                    {


                        if (Application["AllTPA"] == null)
                        {
                            Application["AllTPA"] = objNewEntityBAL.GetALLTPA();
                        }
                        DataTable zonedt = (DataTable)Application["AllTPA"];
                        ddlTPA.DataSource = zonedt;
                        ddlTPA.DataTextField = Convert.ToString(zonedt.Columns[1]);
                        ddlTPA.DataValueField = Convert.ToString(zonedt.Columns[0]);
                        ddlTPA.DataBind();
                        ddlTPA.Items.Insert(0, "Select Payer");
                        ddlTPA.Items[0].Value = "0";

                        string columnname = "";
                        DdlexcelColumnNo.Items.Add((new ListItem("Select Column No", "0")));
                        for (int i = 1; i <= 60; i++)
                        {
                            columnname = "Column" + i.ToString();
                            DdlexcelColumnNo.Items.Add((new ListItem(columnname, columnname)));
                        }                     
                        DataTable columnDt = new DataTable();
                        columnDt = objExcelTemplateMemberBAL.GetColumns();
                        DdlMappedField.DataSource = columnDt;
                        DdlMappedField.DataTextField = Convert.ToString(columnDt.Columns[0]);
                        DdlMappedField.DataValueField = Convert.ToString(columnDt.Columns[0]);
                        DdlMappedField.DataBind();
                        DdlMappedField.Items.Insert(0, "Select Mapping Field");
                        DdlMappedField.Items[0].Value = "0";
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
            Lblmsg.Text = "There seems to be an HttpException. Please inform the IT Team.";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. Please inform the IT Team.";
        }
    }

    protected void BtnReset_Click(object sender, EventArgs e)
    {
        try
        {
            BTNUpdate.Text = "Save";
            DdlexcelColumnNo.Enabled = true;
            DdlexcelColumnNo.ClearSelection();
            DdlMappedField.ClearSelection();
            CBMandatory.Checked = false;
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be an HTTP Exception.";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an exception. Please inform the IT team.";
        }
    }

    protected void BTNUpdate_Click(object sender, EventArgs e)
    {
        string type = "";      
        try
        {
            if (ddlTPA.SelectedIndex > 0)
                {
                    if (DdlexcelColumnNo.SelectedIndex > 0)
                    {
                        if (DdlMappedField.SelectedIndex > 0)
                        {
                            HelperBAL objHelperBAL = new HelperBAL();
                            string specialCharError = "";
                            specialCharError = objHelperBAL.SpecialCharacterErrorMsg();
                            if (TxtHeader.Text.Trim().Length < 3)
                            {
                                Lblmsg.Text = "Please Enter Excel Column Header Name.";
                                return;
                            }
                            if (TxtHeader.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(TxtHeader.Text.Trim()))
                            {
                                Lblmsg.Text = specialCharError + " in Excel Column Header Name.";
                                return;
                            }

                        string payercode = ddlTPA.SelectedValue;
                            string excelcolumn = DdlexcelColumnNo.SelectedItem.Text.Trim();
                            string mapfield = DdlMappedField.SelectedItem.Text.Trim();
                            string mandatory = "N";
                            if (CBMandatory.Checked)
                            {
                                mandatory = "Y";
                            }
                            string header = TxtHeader.Text.Trim();


                            if (BTNUpdate.Text.Equals("Save"))
                            {
                                if (ValidateInsert())
                                {
                                    type = "Save";
                                    objExcelTemplateMemberBAL.CreateColumns(type, mapfield, mandatory, header, payercode, excelcolumn);                                
                                }
                            }
                            else
                            {
                                int rowselected = this.GVExcelTemplate.SelectedRow.RowIndex;
                                if (ValidateUpdate(rowselected))
                                {
                                    type = "Update";
                                    objExcelTemplateMemberBAL.CreateColumns("Update", mapfield, mandatory, header, payercode, excelcolumn);                                                                   
                                }
                            }

                            Lblmsg.Text = "Mapping of Excel Column: " + excelcolumn + "-" + header + " to Mapping Field: " + mapfield + " is "+  type+"ed.";
                            BTNUpdate.Text = "Save";
                            DdlMappedField.ClearSelection();
                            DdlexcelColumnNo.Enabled = true;
                            DdlexcelColumnNo.ClearSelection();
                            TxtHeader.Text = "";
                            FillTemplate();
                        }
                        else
                        {
                            Lblmsg.Text = "Please Select a Mapping Field.";
                        }
                    }
                    else
                    {
                        Lblmsg.Text = "Please Select a Excel column No.";
                    }
                }
                else
                {
                    Lblmsg.Text = "Please Select a Payer.";
                }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be an HTTP exception. Please inform the IT team.";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an exception. Please inform the IT team.";
        }
        finally
        {

            objExcelTemplateMemberBAL = null;
        }
    }

    protected void GVExcelTemplate_SelectedIndexChanged(object sender, EventArgs e)
    {
        BTNUpdate.Text = "Update";
        string excelcolmn = GVExcelTemplate.SelectedRow.Cells[0].Text;
        string mapfield = GVExcelTemplate.SelectedRow.Cells[2].Text;        
        string mandatory = GVExcelTemplate.SelectedRow.Cells[3].Text;
        try
        {
            DdlexcelColumnNo.ClearSelection();
            if (DdlexcelColumnNo.Items.FindByText(excelcolmn) != null)
            {
                DdlexcelColumnNo.Items.FindByText(excelcolmn).Selected = true;
            }
            DdlexcelColumnNo.Enabled = false;
            DdlMappedField.ClearSelection();
            if (DdlMappedField.Items.FindByText(mapfield) != null)
            {
                DdlMappedField.Items.FindByText(mapfield).Selected = true;
            }
            if (mandatory.Equals("Y"))
            {
                CBMandatory.Checked = true;
            }
            else
            {
                CBMandatory.Checked = false;
            }
            TxtHeader.Text = GVExcelTemplate.SelectedRow.Cells[1].Text.Replace("&nbsp;", "");
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be an HTTP Exception. Please inform the IT Team.";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an exception. Please inform the IT Team.";
        }
    }

    protected void ddlTPA_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            FillTemplate();
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be an HTTP exception.";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception.Please inform IT team.";
        }
    }
   #endregion

    #region PRIVATE METHODS
    private void FillTemplate()
    {
        string sql = "";      
        DataTable columnDt = new DataTable();
        try
        {
            if (ddlTPA.SelectedIndex > 0)
            {
                string payercode = ddlTPA.SelectedValue;    
                columnDt = objExcelTemplateMemberBAL.FillTemplate(payercode);

                if (columnDt.Rows.Count > 0)
                {
                    GVExcelTemplate.DataSource = columnDt;
                    GVExcelTemplate.DataBind();
                }
                else
                {
                    GVExcelTemplate.DataSource = "";
                    GVExcelTemplate.DataBind();
                    Lblmsg.Text = "No Item to Show.";
                }
            }
            else
            {
                GVExcelTemplate.DataSource = "";
                GVExcelTemplate.DataBind();
            }
        }
        finally
        {           
            if (columnDt != null) { columnDt.Dispose(); }
        }
    }

    private bool ValidateUpdate(int rowSelected)
    {
        bool result = true;
        string mapfield = DdlMappedField.SelectedItem.Text.Trim();

        for (int i = 0; i < GVExcelTemplate.Rows.Count; i++)
        {
            if (mapfield.Equals(GVExcelTemplate.Rows[i].Cells[2].Text.Trim()) && i != rowSelected)
            {
                result = false;
                Lblmsg.Text = " Field Name " + mapfield + " Already Exists.";
                break;
            }
        }

        return result;
    }

    private bool ValidateInsert()
    {
        bool result = true;
        string mapfield = DdlMappedField.SelectedItem.Text.Trim();

        for (int i = 0; i < GVExcelTemplate.Rows.Count; i++)
        {
            if (mapfield.Equals(GVExcelTemplate.Rows[i].Cells[2].Text.Trim()))
            {
                result = false;
                Lblmsg.Text = " Field Name " + mapfield + " Already Exists.";
                break;
            }
        }

        return result;
    }
    #endregion
}
