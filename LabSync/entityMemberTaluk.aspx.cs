/*'*****************************************************************************************************
'   File Name			: entityMemberTaluk.aspx.cs
'   Author Name		    :   
'   Date of creation	: 
'   Summary				: entityMemberTaluk form
'   Revision History
'   Date                Changed By              Summary
'-------------------------------------------------------------------------------------------------------
'   [date changed]      [name]           		[summary of change made. You can place the 
'															Issue number if change is made against any
'															Issue else place a summary of change made.]
 * 13/04/2011           Shilpa.V                Code managebility to 3-tier architecture.
 * 21/06/2011           Amit Dixit              Convert Oracal To Oledb 
' *****************************************************************************************************/

using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.OleDb;

public partial class LabSync_entityMemberTaluk : System.Web.UI.Page
{
    #region PRIVATE FIELD
    entityMemberTalukBAL TalkBal = new entityMemberTalukBAL();
    ENTITY_TALUK TalukBo = new ENTITY_TALUK();
    NewEntityBAL EntityBAL = new NewEntityBAL();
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
                ObjectDataSource1.SelectMethod = "Select";
                ObjectDataSource1.TypeName = "MemberTaluk";
                GridView1.DataSourceID = "ObjectDataSource1";

                if (!IsPostBack)
                {
                    TxtTaluk.Attributes.Add("OnKeyPress", "javascript:return CharacterValidate(event);");
                   // TxtTaluk.Attributes.Add("onpaste", "JavaScript:return false;");

                    DataTable EntitynameDT = new DataTable();

                    if (Application["AllTPA"] == null)
                    {
                        Application["AllTPA"] = EntityBAL.GetALLTPA();
                    }
                    EntitynameDT = (DataTable)Application["AllTPA"];

                    if (EntitynameDT != null)
                    {
                        if (EntitynameDT.Rows.Count > 0)
                        {
                            ddlEntity.DataSource = EntitynameDT;
                            ddlEntity.DataTextField = Convert.ToString(EntitynameDT.Columns[1]);
                            ddlEntity.DataValueField = Convert.ToString(EntitynameDT.Columns[0]);
                            ddlEntity.DataBind();
                        }
                    }
                    ddlEntity.Items.Insert(0, "Select");
                    ddlEntity.Items[0].Value = "0";
                    FillTaluk();

                    string userRole = Session["userrole"].ToString().Trim();
                    if (userRole.Contains("HS Power User") || userRole.Contains("Super"))
                    {
                        FillTaluk();
                    }
                    else
                    {
                        string entitycode = Session["entitycode"].ToString();
                        if (ddlEntity.Items.FindByValue(entitycode) != null)
                        {
                            ddlEntity.ClearSelection();
                            ddlEntity.Items.FindByValue(entitycode).Selected = true;
                            ddlEntity.Enabled = false;
                            FillTaluk();
                        }
                        else
                        {
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "popup_window=window.open('../hConnect/LoginPPN.aspx','_top','menubar=1,scrollbars=1,resizable=1');", true);
                        }
                    }
                }
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be a Network Problem. Please try again !!";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString();
        }
    }

    protected void BtnSave_Click(object sender, EventArgs e)
    {
        bool isUpdate = false;
        bool isDuplicate = false;
        string exisTingTaluk = "";
        try
        {
            if (ddlEntity.SelectedIndex > 0)
            {
                string entitycode = ddlEntity.SelectedValue;
                string newTaluk = TxtTaluk.Text.Trim().ToUpper();
                if (newTaluk.Length > 2)
                {
                    string Cachekey = "EntityTaluk_" + Session.SessionID;
                    if (Cache[Cachekey] == null)
                    {
                        FillTaluk();
                    }
                    DataTable Gdt = (DataTable)Cache[Cachekey];

                    foreach (DataRow Grow in Gdt.Rows)
                    {
                        if (Grow[0].ToString().Equals(entitycode))
                        {
                            exisTingTaluk = Grow[2].ToString().ToUpper();
                            isUpdate = false;
                            if (exisTingTaluk == newTaluk)
                            {
                                isDuplicate = true;
                                break;
                            }
                        }
                    }
                    if (isDuplicate)
                    {
                        Lblmsg.Text = "Taluk '" + newTaluk + "' is already Added to " + ddlEntity.SelectedItem.Text + " !!";
                    }
                    else
                    {
                        TalukBo.TalukName = newTaluk;
                        TalukBo.EntryBy = Convert.ToString(Session["userid"]);
                        TalukBo.EntityCode = entitycode;

                        TalkBal.SaveTaluk(TalukBo);
                        FillTaluk();
                        Lblmsg.Text = "Taluk " + newTaluk + " has been added to " + ddlEntity.SelectedItem.Text + " !!";
                        TalkBal.GetEntityTaluk(entitycode);
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "ResetFields();", true);
                    }
                }
                else
                {
                    Lblmsg.Text = "Please Enter Taluk !!";
                }
            }
            else
            {
                Lblmsg.Text = "Please Select Entity !!";
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be a Network Problem. Please try again !!";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString();
        }
    }

    protected void GV_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        try
        {
            string Cachekey = "EntityTaluk_" + Session.SessionID;
            if (Cache[Cachekey] == null)
            {
                FillTaluk();
            }
            DataTable dt = (DataTable)Cache[Cachekey];
            GridView1.PageIndex = e.NewPageIndex;
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be a Network Problem. Please try again !!";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString();
        }
    }

    protected void GridView1_SelectedIndexChanged(object sender, EventArgs e)
    {
        DataTable Gdt = null;
        try
        {
            string entitycode = GridView1.SelectedRow.Cells[1].Text;
            string Del_taluk = GridView1.SelectedRow.Cells[2].Text;
            string Cachekey = "EntityTaluk_" + Session.SessionID;
            if (Cache[Cachekey] == null)
            {
                FillTaluk();
            }
            Gdt = (DataTable)Cache[Cachekey];
            TalukBo.EntityCode = entitycode;
            TalukBo.TalukName = Del_taluk;
            TalkBal.DeleteTaluk(TalukBo);
            FillTaluk();
            Lblmsg.Text = "Taluk " + Del_taluk + " has been Deleted !!";
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be a Network Problem. Please try again !!";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString();
        }
        finally
        {
            Gdt.Dispose();
        }
    }

    protected void GV_OnRowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                LinkButton btn = (LinkButton)e.Row.Cells[3].Controls[0];
                string filename = e.Row.Cells[2].Text.Trim();
                btn.Attributes.Add("onclick", "javascript:return confirm('Are you sure to delete the Taluk " + filename + " ?');");
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be a network problem. Please try again !!";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString();
        }
    }
    #endregion

    #region PRIVATE METHOD
    private void FillTaluk()
    {
        string userRole = Session["userrole"].ToString().Trim();
        string entitycode = Session["entitycode"].ToString();

        DataTable TalukDt = new DataTable();
        TalukBo.EntityCode = entitycode;
        TalukBo.EntryBy = userRole;
        try
        {
            TalukDt = TalkBal.FillTaluk(TalukBo);
            string Cachekey = "EntityTaluk_" + Session.SessionID;
            Cache.Insert(Cachekey, TalukDt, null, DateTime.MaxValue, TimeSpan.FromMinutes(5));
            if (TalukDt.Rows.Count < 1)
            {
                Lblmsg.Text = "There is no Item to Show !!";
            }
        }
        finally
        {
            if (TalukDt != null) { TalukDt.Dispose(); }
        }
    }

    //private bool FieldVelidation()
    //{
    //    string[] specialchar = new string[] { "!","@","$","%","^","*","(",")","+","=","[","]","\","/","?","'",""",">","{","}","|",":", "*", "&", "," };
    //    var iChars = "!@#$%^&*()+=-[]\\\';,./{}|\":<>?";
    //    for (var i = 0; i < input.length; i++)
    //    {
    //        if (iChars.indexOf(input.charAt(i)) != -1)
    //        {
    //            alert("You are using special characters. \nThese are not allowed.\n Please remove them and try again.");
    //            return false;
    //        }
    //    }

    //    return true;
    //}
    #endregion
}
