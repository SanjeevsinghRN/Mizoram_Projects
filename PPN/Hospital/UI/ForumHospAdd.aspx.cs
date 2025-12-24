using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class ForumHospAdd : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    ForumBAL objForumBAL = null;
    public string refno;   
    public String message= "";
    int CacheExp = 10;
    #endregion

    #region EVENT METHODS
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (Session["userid"] == null)
            {
                Response.Redirect("~/hConnect/LoginPPN.aspx");
            }
            else
            { 
                string userid = Session["userid"].ToString();
               
                if (!IsPostBack)
                {
                    objForumBAL = new ForumBAL();
		    Message_entry.Attributes.Add("maxlength", Message_entry.MaxLength.ToString());  	
                    try
                    {                        
                        GetAffiliatedProvider();                      
                    }
                    catch (System.Exception ex)
                    {
                        Response.Write("ERROR" + ex.Message);
                    }
                }
            }
        }
        catch (HttpException ex)
        {
            lblmsg.Text = ex.ToString() + " There seems to be network problem. Please try again !!";
        }
        catch (Exception ex)
        {
            lblmsg.Text = ex.ToString();
        }
        finally
        {
            objForumBAL = null;
        }    
    }

   
    protected void DdlProvider_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            string entitycode = DdlProvider.SelectedValue.ToString();
            FillSubjects(entitycode);
        }
        catch (HttpException ex)
        {
          
        }
        catch (Exception ex)
        {
            
        }
    }

    private void FillSubjects(string entitycode)
    {
        ddlForumSubject.Items.Clear();
        objForumBAL = new ForumBAL();
        DataTable dtSubject = objForumBAL.FillForumSubject(entitycode);
        ddlForumSubject.DataSource = dtSubject;
        if (dtSubject.Rows.Count > 0)
        {
            ddlForumSubject.DataTextField = Convert.ToString(dtSubject.Columns["SubjectName"]);
            ddlForumSubject.DataValueField = Convert.ToString(dtSubject.Columns["SubjectCode"]);
            ddlForumSubject.DataBind();
            //DdlPkgCategory.Items.Insert(0, "Select Category");
            //DdlPkgCategory.Items[0].Value = "0";
        }
    }

    private bool FinalValidation()
    {
        if (DdlProvider.SelectedIndex == 0)
        {
            lblmsg.Text = "Please select provider";
            return false;
        }

        //if (ddlForumSubject.SelectedIndex == 0)
        //{
        //    lblmsg.Text = "Please select subject";
        //    return false;
        //}

        if (Message_entry.Text.Trim().Length < 5 || Message_entry.Text.Trim().Length > 1000)
        {
            lblmsg.Text = "Please enter post message (length should be greater than 5 and less than 1000 characters)";
            return false;
        }

        return true;
    }

    protected void submitbutton_Click(object sender, ImageClickEventArgs e)
    {
        objForumBAL = new ForumBAL();       
       
        try
        {
            if (FinalValidation())
            {

                string message = Message_entry.Text.ToString();
                string entitycode = DdlProvider.SelectedValue.ToString();
                string userId = Session["userid"].ToString();
                string userrole = Session["userrole"].ToString();
                string hospCode = Session["entitycode"].ToString();
                int subjectCode = Convert.ToInt32(ddlForumSubject.SelectedValue);

                objForumBAL.InsertForumDetails(entitycode, userId, message, subjectCode, hospCode, userrole, "Hospital");
                Server.Transfer("ForumHosp.aspx");
            }
          
        }
        catch (HttpException ex)
        {
            lblmsg.Text = ex.ToString() + " There seems to be network problem. Please try again !!";
        }
        catch (Exception ex)
        {
            lblmsg.Text = ex.ToString();
        }
        finally
        {
            objForumBAL = null;
            Message_entry.Text = "";
        }       

    }

    protected void cancelbutton_Click(object sender, ImageClickEventArgs e)
    {
        Server.Transfer("ForumHosp.aspx");
    }
    #endregion

    #region PRIVATE METHODS

    private void GetAffiliatedProvider()
    {
        DataTable AffInsDT = null;
        DataTable getAffTPAdT = null;
        NewEntityBAL objNewEntityBAL = new NewEntityBAL();
        try
        {

            string entitycode = Session["entitycode"].ToString();
            string keyEntityCodeCahe = entitycode + "_AFF";

            if (Cache[keyEntityCodeCahe] == null)
            {
                getAffTPAdT = objNewEntityBAL.getaffTPA(entitycode);
                Cache.Insert(keyEntityCodeCahe, getAffTPAdT, null, DateTime.MaxValue, TimeSpan.FromMinutes(30));
            }
            getAffTPAdT = new DataTable();
            getAffTPAdT = (DataTable)Cache[keyEntityCodeCahe];
            DdlProvider.DataSource = getAffTPAdT;
            DdlProvider.DataTextField = Convert.ToString(getAffTPAdT.Columns[1]);
            DdlProvider.DataValueField = Convert.ToString(getAffTPAdT.Columns[0]);
            DdlProvider.DataBind();
            DdlProvider.Items.Insert(0, "Select TPA");
            DdlProvider.Items[0].Value = "0";

            if (DdlProvider.Items.Count < 3)
            {
                DdlProvider.ClearSelection();
                DdlProvider.Enabled = false;
                DdlProvider.SelectedIndex = 1;
                
                FillSubjects(DdlProvider.SelectedValue.ToString());
            }           
        }
        finally
        {
            if (getAffTPAdT != null) getAffTPAdT.Dispose();
            if (AffInsDT != null) AffInsDT.Dispose();
            objNewEntityBAL = null;
        }
    }
       
    #endregion
}
