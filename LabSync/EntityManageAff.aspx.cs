using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Newtonsoft.Json;
using Org.BouncyCastle.Asn1.X509;
using RN.CLAIM_COMMON;
using RN.CLAIM_MODEL;

public partial class LabSync_EntityManageAff : System.Web.UI.Page
{
    #region ENTITY METHODS
    ManageAffBAL objManageAffBAL = null;
    BIS_MemberDetails_Model objModel_Member = new BIS_MemberDetails_Model();
    Common_Model objModel_Common = new Common_Model();
    RN.CLAIM_COMMON.Common objCommon = new RN.CLAIM_COMMON.Common();
    string Err_Text = ConfigurationManager.AppSettings["ERRORMSG"].ToString();
    Err_Log appErr = new Err_Log();
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    protected void Page_Load(object sender, EventArgs e)
    {

        try
        {
            if (this.Master != null)
            {
                var masterPage = this.Master as HS_TPA_User;
                if (masterPage != null)
                {
                    masterPage.MasterHeaderLabel.Text = "MUHCS - Admin control";
                }
            }
            if (Session["userid"] == null || Session["AuthToken"] == null || Request.Cookies["AuthToken"] == null)
            {
                Response.Redirect(logoutUrlSession);
            }
            else if (Session["AuthToken"] != null && Request.Cookies["AuthToken"] != null && !Session["AuthToken"].ToString().Equals(Request.Cookies["AuthToken"].Value))
            {
                Response.Redirect(logoutUrlSession);
            }
            else
            {
                if (!IsPostBack)
                {
                    string userRole = Session["userrole"].ToString().Trim();
                    if (userRole.Contains("Admin"))
                    {
                        gvbind();
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "popup_window=window.open('~/hConnect/LoginPPN_uictn.aspx','_top','menubar=1,scrollbars=1,resizable=1');", true);

                    }
                }

            }
        }
        catch (Exception Ex)
        {
            appErr.Err_Log_Write("Page_load ->  " + Ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
            //throw Ex;
            //lblMessage.Text = Ex.ToString();
        }
        //catch (HttpException ex)
        //{
        //    Lblmsg.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team!!";
        //}
        //catch (Exception ex)
        //{
        //    Lblmsg.Text = ex.ToString() + "There seems to be an Exception. Please inform the IT Team!!";
        //}
    }
    protected void gvbind()
    {
        Session["entitytype"] = "T";
        DataTable dt = null; //DataTable dtReason = null;
        string userRole = Session["userrole"].ToString().Trim();
        string entitytype = Convert.ToString(Session["entitytype"]);
        string entitycode = Convert.ToString(Session["entitycode"]);
        string searchKey = Textsearch.Text.Trim();

        string json = objModel_Common.GetEntityManageAff(entitytype, entitycode, userRole, searchKey);
        dt = objCommon.ConvertJsonToDataTable(json);


        //objManageAffBAL = new ManageAffBAL();
        // dt = objManageAffBAL.GetEntityManageAff(entitytype, entitycode, userRole);
        //try
        //{
        //    List<RN.CLAIM_COMMON.InputData> objinput = new List<InputData>();
        //    objinput.Add(new InputData { Category = "DEAFF_REASON" });



        //    //string jsonString = JsonConvert.SerializeObject(objinput, Newtonsoft.Json.Formatting.Indented);
        //    //List<TwoFieldData> objTwoFields = objModel_Member.BIS_Get_Category_Details(jsonString);
        //    //ViewState["DeaffiliationReasons"] = objTwoFields.Where(c => c.Type == "DEAFF_REASON").ToList();
        //}
        //catch (Exception Ex)
        //{

        //}

        //DataTable dtReason = GetDeaffiliationReasons();

        // Save reasons in ViewState to bind in RowDataBound later


        if (dt.Rows.Count > 0)
        {
            GridAff.DataSource = dt;
            GridAff.DataBind();
        }
    }
    //private void BindAllDropDownDetails()
    //{
    //    try
    //    {
    //        List<RN.CLAIM_COMMON.InputData> objinput = new List<InputData>();
    //        objinput.Add(new InputData { Category = "BIS_BENEFICIARY" });



    //        string jsonString = JsonConvert.SerializeObject(objinput, Newtonsoft.Json.Formatting.Indented);
    //        List<TwoFieldData> objTwoFields = objModel_Member.BIS_Get_Category_Details(jsonString);


    //    }
    //    catch (Exception Ex)
    //    {
    //        appErr.Err_Log_Write("BindAllDropDownDetails ->  " + Ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
    //        //throw Ex;
    //        //lblMessage.Text = Ex.ToString();
    //    }
    //}
    protected void GridAff_OnRowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                //DropDownList ddlReason = (DropDownList)e.Row.FindControl("ddlReason");
                //if (ddlReason != null && ViewState["DeaffiliationReasons"] != null)
                //{
                //    var reasonList = ViewState["DeaffiliationReasons"] as List<TwoFieldData>;
                //    ddlReason.DataSource = reasonList;
                //    ddlReason.DataTextField = "Text";
                //    ddlReason.DataValueField = "Value";
                //    ddlReason.DataBind();

                //    ddlReason.Items.Insert(0, new ListItem("--Select--", "0"));
                //}
                if (GridAff.DataKeys[e.Row.RowIndex].Values[2].ToString().Equals("1"))
                {
                    CheckBox chkbox = (CheckBox)e.Row.Cells[0].Controls[1];
                    chkbox.Checked = true;

                    LinkButton lnkbutton = (LinkButton)e.Row.Cells[5].Controls[1];
                    lnkbutton.Text = "DeAffiliate";
                    lnkbutton.CssClass = "btn btn-danger btn-sm";
                }
                else
                {
                    LinkButton lnkbutton = (LinkButton)e.Row.Cells[5].Controls[1];
                    lnkbutton.Text = "Affiliate";
                    lnkbutton.CssClass = "btn btn-success btn-sm";
                }
                DropDownList ddlReason = (DropDownList)e.Row.FindControl("ddlReason");
                if (ddlReason != null)
                {
                    // Example condition: If DataKey value == "1", select "Opt-out"
                    // string reason = GridAff.DataKeys[e.Row.RowIndex].Values["REASON"].ToString();
                    string reason = "0";
                    object reasonObj = DataBinder.Eval(e.Row.DataItem, "REASON");
                    if (reasonObj != null)
                    {
                        reason = reasonObj.ToString();
                    }
                    if (!string.IsNullOrEmpty(reason))
                    {
                        if (ddlReason.Items.FindByValue(reason) != null)
                        {
                            ddlReason.SelectedValue = reason;
                        }
                    }
                    else
                    {
                        ddlReason.SelectedValue = "0"; // Default "Select"
                    }

                }


            }

        }
        catch (HttpException ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team!!";
        }
        catch (Exception Ex)
        {
            appErr.Err_Log_Write("GridAff_OnRowDataBound ->  " + Ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
            //throw Ex;
            //lblMessage.Text = Ex.ToString();
        }

        //catch (Exception ex)
        //{
        //    Lblmsg.Text = ex.ToString() + "There seems to be an Exception. Please inform the IT Team!!";
        //}
    }

    private void ShowMessage(string strSuccess, string strInfo, string strWarning, string strDanger)
    {
        if (strSuccess != "")
        {
            Div_AlertSuccess.Visible = true;
            StringBuilder sb = new StringBuilder();
            sb.Append("<ul style='list-style-type:none;padding:0px;'>");
            foreach (string strValue in strSuccess.Split('~'))
            {
                sb.Append("<li>");
                sb.Append("<i class='fa fa-info-circle' style='padding-top: -1%;'></i>");
                sb.Append("<span Class='form-label small'>" + strValue.Trim() + "</span>");
                sb.Append("</li>");
            }
            sb.Append("</ul>");
            Div_AlertSuccess.InnerHtml = sb.ToString();
        }
        else
        {
            Div_AlertSuccess.Visible = false;
        }

        if (strInfo != "")
        {
            Div_AlertInfo.Visible = true;
            StringBuilder sb = new StringBuilder();
            sb.Append("<ul style='list-style-type:none;padding:0px;'>");
            foreach (string strValue in strInfo.Split('~'))
            {
                sb.Append("<li>");
                sb.Append("<i class='fa fa-info-circle' style='padding-top: -1%;'></i>");
                sb.Append("<span Class='form-label small'>" + strValue.Trim() + "</span>");
                sb.Append("</li>");
            }
            sb.Append("</ul>");
            Div_AlertInfo.InnerHtml = sb.ToString();
        }
        else
        {
            Div_AlertInfo.Visible = false;
        }

        if (strWarning != "")
        {
            Div_AlertWarning.Visible = true;
            StringBuilder sb = new StringBuilder();
            sb.Append("<ul style='list-style-type:none;padding:0px;'>");
            foreach (string strValue in strWarning.Split('~'))
            {
                sb.Append("<li>");
                sb.Append("<i class='fa fa-info-circle' style='padding-top: -1%;'></i>");
                sb.Append("<span Class='form-label small'>" + strValue.Trim() + "</span>");
                sb.Append("</li>");
            }
            sb.Append("</ul>");
            Div_AlertWarning.InnerHtml = sb.ToString();
        }
        else
        {
            Div_AlertWarning.Visible = false;
        }

        if (strDanger != "")
        {
            Div_AlertDanger.Visible = true;
            StringBuilder sb = new StringBuilder();
            sb.Append("<ul style='list-style-type:none;padding:0px;'>");
            foreach (string strValue in strDanger.Split('~'))
            {
                sb.Append("<li>");
                sb.Append("<i class='fa fa-info-circle' style='padding-top: -1%;'></i>");
                sb.Append("<span Class='form-label small'>" + strValue.Trim() + "</span>");
                sb.Append("</li>");
            }
            sb.Append("</ul>");
            Div_AlertDanger.InnerHtml = sb.ToString();
        }
        else
        {
            Div_AlertDanger.Visible = false;
        }
        ScriptManager.RegisterStartupScript(this, this.GetType(), "ViewPopupScript", "showMessage('message');", true);
        Upl_Message.Update();
    }
    protected void Updatebtn_Click(object sender, EventArgs e)
    {

        ManageAffBAL BAL = new ManageAffBAL();

        string entitytype = Convert.ToString(Session["entitytype"]);
        string entitycode = Convert.ToString(Session["entitycode"]);
        try
        {

            string[] prev_aff = new string[10000];
            string[] new_aff = new string[10000];
            string[] del_aff = new string[10000];
            string[] update_aff = new string[10000];

            DataTable table = new DataTable("temp");
            DataColumn HOSPCODE = new DataColumn("HOSPCODE", System.Type.GetType("System.String"));
            DataColumn TPACODE = new DataColumn("TPACODE", System.Type.GetType("System.String"));
            table.Columns.Add(HOSPCODE);
            table.Columns.Add(TPACODE);

            DataTable dt = BAL.CheckManageAffEntity(entitytype, entitycode);
            int prev_aff_count = 0;
            int count = dt.Rows.Count;
            while (count > 0)
            {
                prev_aff[prev_aff_count] = dt.Rows[prev_aff_count][0].ToString();
                prev_aff_count++;
                count = count - 1;
            }
            int new_aff_count = 0;
            bool isChecked = false;
            for (int i = 0; i < GridAff.Rows.Count; i++)
            {
                GridViewRow row = GridAff.Rows[i];
                isChecked = ((CheckBox)row.FindControl("chkSelect")).Checked;
                if (isChecked)
                {
                    new_aff[new_aff_count] = row.Cells[2].Text.ToString();
                    new_aff_count++;
                }
            }
            bool flag = false;
            int del_aff_count = 0;
            int update_aff_count = 0;
            if (prev_aff_count > 0)
            {
                for (int i = 0; i < prev_aff_count; i++)
                {
                    flag = false;
                    int j;
                    for (j = 0; j < new_aff_count; j++)
                    {
                        if (prev_aff[i].Equals(new_aff[j]))
                        {
                            flag = true;
                            break;
                        }
                    }
                    if (!flag)
                    {
                        del_aff[del_aff_count] = prev_aff[i];
                        DataRow drow = table.NewRow();
                        drow[0] = prev_aff[i].ToString();
                        drow[1] = entitycode.ToString();
                        table.Rows.Add(drow);
                        del_aff_count++;
                    }
                }
                if (del_aff[0] != null)
                {
                    BAL.DeleteManageAffEntityNames(entitytype, entitycode, table);
                }
                table.Clear();
            }
            if (new_aff_count > 0)
            {
                for (int i = 0; i < new_aff_count; i++)
                {
                    flag = false;
                    for (int j = 0; j < prev_aff_count; j++)
                    {
                        if (new_aff[i].Equals(prev_aff[j]))
                        {
                            flag = true;
                            break;
                        }
                    }

                    if (!flag)
                    {
                        update_aff[update_aff_count] = new_aff[i];
                        DataRow drow = table.NewRow();
                        drow[0] = new_aff[i].ToString();
                        drow[1] = entitycode.ToString();
                        table.Rows.Add(drow);
                        update_aff_count++;
                    }
                }
                if (update_aff[0] != null)
                {
                    BAL.UpdateManageAffEntityNames(entitytype, table);
                }
                table.Clear();
            }

            BAL.RefreshManageAffEntityNames(entitytype, entitycode);
            Lblmsg.Text = "Affiliation Details has been Updated !!";
            table.Dispose();
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception Ex)
        {
            appErr.Err_Log_Write("Updatebtn_Click ->  " + Ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
            //throw Ex;
            //lblMessage.Text = Ex.ToString();
        }
        finally
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "setTimeout('onUpdated()',200); ", true);
        }
    }

    #endregion
    public List<AffiliatedEntityDto> ConvertDataTableToEntityList(DataTable table)
    {
        var list = new List<AffiliatedEntityDto>();
        foreach (DataRow row in table.Rows)
        {
            list.Add(new AffiliatedEntityDto
            {
                HOSPCODE = row["HOSPCODE"].ToString(),
                TPACODE = row["TPACODE"].ToString(),
                USERID = row["USERID"].ToString(),
                Deaff_Reason = row["Deaff_Reason"].ToString()
            });
        }
        return list;
    }

    protected void Update_Click(object sender, EventArgs e)
    {
        string entitytype = Convert.ToString(Session["entitytype"]);
        string entitycode = Convert.ToString(Session["entitycode"]);

        GridViewRow grdrow = (GridViewRow)((LinkButton)sender).NamingContainer;
        string hospcode = grdrow.Cells[3].Text;
        string hospname = grdrow.Cells[2].Text;
        // CheckBox isChecked = (CheckBox) grdrow.Cells[0].Controls[1];
        DropDownList ddlReason = (DropDownList)grdrow.Cells[4].Controls[1];
        //DropDownList ddlReason = (DropDownList)FindControl(ddlReason);
        LinkButton lnkbutton = (LinkButton)grdrow.Cells[5].Controls[1];
        DataTable table = new DataTable("temp");
        DataColumn HOSPCODE = new DataColumn("HOSPCODE", System.Type.GetType("System.String"));
        DataColumn TPACODE = new DataColumn("TPACODE", System.Type.GetType("System.String"));
        DataColumn USERID = new DataColumn("USERID", System.Type.GetType("System.String"));
        DataColumn Deaff_Reason = new DataColumn("Deaff_Reason", System.Type.GetType("System.String"));
        table.Columns.Add(HOSPCODE);
        table.Columns.Add(TPACODE);
        table.Columns.Add(USERID);
        table.Columns.Add(Deaff_Reason);

        //string[] update_aff = new string[1];
        DataRow drow = table.NewRow();
        drow[0] = hospcode.ToString();
        drow[1] = entitycode.ToString();
        drow[2] = Convert.ToString(Session["userid"]);
        drow[3] = Convert.ToString(ddlReason.SelectedValue);
        table.Rows.Add(drow);

        ManageAffBAL BAL = new ManageAffBAL();

        if (lnkbutton.Text.ToString().Trim().Equals("Affiliate"))
        {
            //if (isChecked.Checked == true)
            // if (ddlReason.SelectedValue  != "0")
            {
                // BAL.UpdateManageAffEntityNames(entitytype, table);


                var requestObject = new UpdateAffiliationRequest
                {
                    EntityType = entitytype,
                    EntityCode = entitycode,
                    Entities = ConvertDataTableToEntityList(table)
                };
                string jsonBody = JsonConvert.SerializeObject(requestObject);
                string response = objModel_Common.UpdateManageAffEntityNames(jsonBody);
                if (response == "Updated")
                    ShowMessage(hospname + " - " + hospcode + " has been Affiliated!!!", "", "", "");
                else
                    ShowMessage("", "", "Something went wrong please inform IT Team !!!", "");
                //ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('" + hospname + " - " + hospcode + " has been Affiliated!!!');", true);
            }
            // else
            //  ShowMessage("", "",  " Please select the Deaffiliation Reason for "+ hospname + "!!!", "");
            //ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please select the Deaffiliation Reason');", true);
        }
        else if (lnkbutton.Text.ToString().Trim().Equals("DeAffiliate"))
        {
            //  if (isChecked.Checked == false)
            if (ddlReason.SelectedValue != "0")
            {
                // BAL.DeleteManageAffEntityNames(entitytype, entitycode, table);

                var requestObject = new UpdateAffiliationRequest
                {
                    EntityType = entitytype,
                    EntityCode = entitycode,
                    Entities = ConvertDataTableToEntityList(table)
                };
                string jsonBody = JsonConvert.SerializeObject(requestObject);
                string response = objModel_Common.DeleteManageAffEntityNames(jsonBody);

                if (response == "Updated")
                    ShowMessage(hospname + " - " + hospcode + " has been DeAffiliated!!!", "", "", "");
                else
                    ShowMessage("", "", "Something went wrong please inform IT Team !!!", "");
                // ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('" + hospname + " - " + hospcode + " has been DeAffiliated!!!');", true);
            }
            else
                ShowMessage("", "", " Please select the Deaffiliation Reason for " + hospname + "!!!", "");
            // else
            //   ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please unselect the checkbox to DeAffiliate !!!');", true);

        }
        table.Clear();
        gvbind();
    }



    protected void GridAff_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        try
        {

            GridAff.PageIndex = e.NewPageIndex;
            gvbind();
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            ShowMessage("", "", "", "Error while process the request. Error : " + Err_Text);
            appErr.Err_Log_Write("GridAff_PageIndexChanging ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            ShowMessage("", "", "", "Error while process the request. Error : " + Err_Text);
            appErr.Err_Log_Write("GridAff_PageIndexChanging ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    protected void Btnsearch_Click(object sender, EventArgs e)
    {
        try
        {
            string serachkey = Textsearch.Text.Trim();
            //string cachekey = Session.SessionID + "_HSPOWERadmininbox";
            //Cache.Remove(cachekey);

            string specialCharError = "";
            HelperBAL objHelperBAL = new HelperBAL();
            specialCharError = objHelperBAL.SpecialCharacterErrorMsg();
            if (serachkey.Length > 0 && !objHelperBAL.checkSpecialChar(serachkey))
            {
                Lblmsg.Text = specialCharError + " in Search Input.";
                return;
            }

            gvbind();

        }
        catch (HttpException ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be an Exception. Please inform the IT Team!!";
        }
    }
    protected void Page_Changed(object sender, RepeaterCommandEventArgs e)
    {
        try
        {
            int newPageIndex = Convert.ToInt32(e.CommandArgument) - 1;
            GridAff.PageIndex = newPageIndex;
            GridAff.DataBind();
        }
        catch
        {

        }
    }

}


// End 
