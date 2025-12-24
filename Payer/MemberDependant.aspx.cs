using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Payer_MemberDependant : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    HelperBAL objHelperBAL = null;
    MemberBAL objMemberBAL = null;
    #endregion

    #region EVENT METHODS

    protected void Page_Load(object sender, EventArgs e)
    {
        objHelperBAL = new HelperBAL();
        try
        {
            if (Session["userid"] == null)
            {
                Response.Redirect("../hConnect/SessionExpiredhCon.htm");
            }
            else
            {
                LblMessage.Text = "";

                if (!IsPostBack)
                {
                    
                    BtnSaveUpdate.Attributes.Add("OnClick", "javascript:return FormFieldValidate();");
                    TxtAge.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");

                    DdlIdCard.Items.AddRange(objHelperBAL.GetCustomerIdcard());
                    DdlRelation.Items.AddRange(objHelperBAL.GetRelation());

                    if (Request.QueryString["memberid"] != null)
                    {
                        string memberid = Convert.ToString(Request.QueryString["memberid"]);
                        if (objHelperBAL.CheckBlackList(memberid))
                        {
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Invalid MemberID !!');window.close();", true);
                        }
                        else
                        {
                            FillDependants();
                        }
                    }
                }

                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "parent.resizeCaller();", true);
            }
        }
        catch (HttpException ex)
        {
            LblMessage.Text = "There seems to be Network Exception. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            LblMessage.Text = "There seems to be an Exception. Please inform the IT Team!!" + ex.Message;
        }
    }

    protected void GVDependants_OnSelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            BtnSaveUpdate.Text = "Update";
            TxtName.Text = GVDependants.SelectedRow.Cells[0].Text.Trim();

            string relation = GVDependants.SelectedRow.Cells[1].Text.Trim();
            if (DdlRelation.Items.FindByText(relation) != null)
            {
                DdlRelation.ClearSelection();
                DdlRelation.Items.FindByText(relation).Selected = true;
            }

            TxtAge.Text = GVDependants.SelectedRow.Cells[2].Text.Replace("&nbsp;", "");

            string idcard = GVDependants.SelectedRow.Cells[3].Text.Trim();
            if (idcard.Contains("-"))
            {
                string[] idcardArr = idcard.Split('-');
                string cardtype = Convert.ToString(idcardArr.GetValue(0));
                string cardno = Convert.ToString(idcardArr.GetValue(1));
                if (DdlIdCard.Items.FindByText(cardtype) != null)
                {
                    DdlIdCard.ClearSelection();
                    DdlIdCard.Items.FindByText(cardtype).Selected = true;
                }
                TxtIdCard.Text = cardno;
            }

            TxtPhone.Text = GVDependants.SelectedRow.Cells[4].Text.Replace("&nbsp;", "");
            TxtAddress.Text = ((Label)GVDependants.SelectedRow.FindControl("LblAddress")).Text.Replace("&nbsp;", "");
            TxtGuardian.Text = GVDependants.SelectedRow.Cells[6].Text.Replace("&nbsp;", "");
        }
        catch (HttpException ex)
        {
            LblMessage.Text = "There seems to be Network Exception. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            LblMessage.Text = "There seems to be an Exception. Please inform the IT Team!!" + ex.Message;
        }
    }

    protected void BtnSaveUpdate_OnClick(object sender, EventArgs e)
    {
        PayerMembDependantBO objNomineeBO = null;
        
        if (FinalValidation())
        {
            string msg = "";
            int flag = 2;
            bool fldsizecheck = true;
            try
            {
                objNomineeBO = new PayerMembDependantBO();
                objMemberBAL = new MemberBAL();
            
                string memberid = Convert.ToString(Request.QueryString["memberid"]);
                string name = "";
                string relation = "";
                string age = "";
                string idcard = "";
                string phone = "";
                string address = "";
                string guardian = "";
                string addstr = TxtAddress.Text.Trim();
                if (addstr.Length > 100)
                {
                    addstr = addstr.Substring(0, 100);
                }

                int cnt = GVDependants.Rows.Count;
                string dependant = TxtName.Text.Trim();

                if (cnt > 0)
                {
                    if (BtnSaveUpdate.Text == "Save")
                    {
                        msg = "Dependant " + dependant + " has been added !!";

                        for (int i = 0; i < cnt; i++)
                        {
                            name = name + "|" + GVDependants.Rows[i].Cells[0].Text.Trim();
                            relation = relation + "|" + GVDependants.Rows[i].Cells[1].Text.Trim();
                            age = age + "|" + GVDependants.Rows[i].Cells[2].Text.Trim().Replace("&nbsp;", "");
                            idcard = idcard + "|" + GVDependants.Rows[i].Cells[3].Text.Trim();
                            phone = phone + "|" + GVDependants.Rows[i].Cells[4].Text.Trim().Replace("&nbsp;", "");
                            address = address + "|" + ((Label)GVDependants.Rows[i].FindControl("LblAddress")).Text.Replace("&nbsp;", "");
                            guardian = guardian + "|" + GVDependants.Rows[i].Cells[6].Text.Trim().Replace("&nbsp;", "");
                        }

                        name = name + "|" + TxtName.Text.Trim();
                        if (DdlRelation.SelectedIndex > 0)
                        {
                            relation = relation + "|" + DdlRelation.SelectedItem.Text.Trim();
                        }
                        else
                        {
                            relation = relation + "|";
                        }
                        age = age + "|" + TxtAge.Text.Trim();
                        idcard = idcard + "|" + DdlIdCard.SelectedItem.Text.Trim() + "-" + TxtIdCard.Text.Trim();
                        phone = phone + "|" + TxtPhone.Text.Trim();
                        address = address + "|" + addstr;
                        guardian = guardian + "|" + TxtGuardian.Text.Trim();
                    }
                    else
                    {
                        msg = "Dependant " + dependant + "'s details has been Updated !!";
                        int rowindex = GVDependants.SelectedIndex;

                        for (int j = 0; j < cnt; j++)
                        {
                            if (j != rowindex)
                            {
                                name = name + "|" + GVDependants.Rows[j].Cells[0].Text.Trim();
                                relation = relation + "|" + GVDependants.Rows[j].Cells[1].Text.Trim();
                                age = age + "|" + GVDependants.Rows[j].Cells[2].Text.Trim().Replace("&nbsp;", "");
                                idcard = idcard + "|" + GVDependants.Rows[j].Cells[3].Text.Trim();
                                phone = phone + "|" + GVDependants.Rows[j].Cells[4].Text.Trim().Replace("&nbsp;", "");
                                address = address + "|" + ((Label)GVDependants.Rows[j].FindControl("LblAddress")).Text.Replace("&nbsp;", "");
                                guardian = guardian + "|" + GVDependants.Rows[j].Cells[6].Text.Trim().Replace("&nbsp;", "");
                            }
                            else
                            {
                                name = name + "|" + TxtName.Text.Trim();
                                if (DdlRelation.SelectedIndex > 0)
                                {
                                    relation = relation + "|" + DdlRelation.SelectedItem.Text.Trim();
                                }
                                else
                                {
                                    relation = relation + "|";
                                }
                                age = age + "|" + TxtAge.Text.Trim();
                                idcard = idcard + "|" + DdlIdCard.SelectedItem.Text.Trim() + "-" + TxtIdCard.Text.Trim();
                                phone = phone + "|" + TxtPhone.Text.Trim();
                                address = address + "|" + addstr;
                                guardian = guardian + "|" + TxtGuardian.Text.Trim();
                            }
                        }
                    }
                    name = name.Remove(0, 1);
                    relation = relation.Remove(0, 1);
                    age = age.Remove(0, 1);
                    idcard = idcard.Remove(0, 1);
                    phone = phone.Remove(0, 1);
                    address = address.Remove(0, 1);
                    guardian = guardian.Remove(0, 1);
                }
                else
                {
                    msg = "Dependant " + dependant + " has been added !!";

                    name = TxtName.Text.Trim();
                    if (DdlRelation.SelectedIndex > 0)
                    {
                        relation = DdlRelation.SelectedItem.Text.Trim();
                    }
                    else
                    {
                        relation = "";
                    }
                    age = TxtAge.Text.Trim();
                    idcard = DdlIdCard.SelectedItem.Text.Trim() + "-" + TxtIdCard.Text.Trim();
                    phone = TxtPhone.Text.Trim();
                    address = addstr;
                    guardian = TxtGuardian.Text.Trim();
                }

                if (name.Length > 4000)
                {
                    fldsizecheck = false;
                }
                else if (relation.Length > 4000)
                {
                    fldsizecheck = false;
                }
                else if (age.Length > 4000)
                {
                    fldsizecheck = false;
                }
                else if (idcard.Length > 4000)
                {
                    fldsizecheck = false;
                }
                else if (phone.Length > 4000)
                {
                    fldsizecheck = false;
                }
                else if (address.Length > 4000)
                {
                    fldsizecheck = false;
                }
                else if (guardian.Length > 4000)
                {
                    fldsizecheck = false;
                }

                if (fldsizecheck)
                {
                    objNomineeBO.MEMBERID = memberid;
                    objNomineeBO.DEPENDANT = name;
                    objNomineeBO.DEP_RELATION = relation;
                    objNomineeBO.DEP_AGE = age;
                    objNomineeBO.DEP_IDCARD = idcard;
                    objNomineeBO.DEP_PHONE = phone;
                    objNomineeBO.DEP_ADDRESS = address;
                    objNomineeBO.DEP_GUARDIAN = guardian;
                    objMemberBAL.PayerNomineeDepentUpdate(objNomineeBO, flag);
                }
                else
                {
                    msg = "You cannot Add/Update any more Dependants !!";
                }

                LblMessage.Text = msg;
                ClearFields();
                FillDependants();
            }
            finally
            {
                objMemberBAL = null;
                objNomineeBO= null;
            }
        }
    }

    protected void GVDependants_OnRowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        string memberid = Convert.ToString(Request.QueryString["memberid"]);
        PayerMembDependantBO objNomineeBO = null;

        int flag = 2;

        string name = "";
        string relation = "";
        string age = "";
        string idcard = "";
        string phone = "";
        string address = "";
        string guardian = "";

        int cnt = GVDependants.Rows.Count;
        string dependant = "";

        try
        {
            for (int j = 0; j < cnt; j++)
            {
                if (j != e.RowIndex)
                {
                    name = name + "|" + GVDependants.Rows[j].Cells[0].Text.Trim();
                    relation = relation + "|" + GVDependants.Rows[j].Cells[1].Text.Trim();
                    age = age + "|" + GVDependants.Rows[j].Cells[2].Text.Trim().Replace("&nbsp;", "");
                    idcard = idcard + "|" + GVDependants.Rows[j].Cells[3].Text.Trim();
                    phone = phone + "|" + GVDependants.Rows[j].Cells[4].Text.Trim().Replace("&nbsp;", "");
                    address = address + "|" + ((Label)GVDependants.Rows[j].FindControl("LblAddress")).Text.Replace("&nbsp;", "");
                    guardian = guardian + "|" + GVDependants.Rows[j].Cells[6].Text.Trim().Replace("&nbsp;", "");
                }
                else
                {
                    dependant = GVDependants.Rows[j].Cells[0].Text.Trim();
                }
            }
            if (name.Length > 2)
            {
                name = name.Remove(0, 1);
                relation = relation.Remove(0, 1);
                age = age.Remove(0, 1);
                idcard = idcard.Remove(0, 1);
                phone = phone.Remove(0, 1);
                address = address.Remove(0, 1);
                guardian = guardian.Remove(0, 1);
            }
            objNomineeBO = new PayerMembDependantBO();
            objMemberBAL = new MemberBAL();
     
            objNomineeBO.MEMBERID = memberid;
            objNomineeBO.DEPENDANT = name;
            objNomineeBO.DEP_RELATION = relation;
            objNomineeBO.DEP_AGE = age;
            objNomineeBO.DEP_IDCARD = idcard;
            objNomineeBO.DEP_PHONE = phone;
            objNomineeBO.DEP_ADDRESS = address;
            objNomineeBO.DEP_GUARDIAN = guardian;
            objMemberBAL.PayerNomineeDepentUpdate(objNomineeBO, flag);

            LblMessage.Text = "Dependant " + dependant + " has been deleted !!";
            FillDependants();
            ClearFields();
        }
        catch (HttpException ex)
        {
            LblMessage.Text = "There seems to be Network Exception. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            LblMessage.Text = "There seems to be an Exception. Please inform the IT Team!!" + ex.Message;
        }
        finally
        {
            objMemberBAL = null;
            objNomineeBO = null;
        }
    }

    protected void GVDependants_OnRowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                LinkButton btn = (LinkButton)e.Row.Cells[8].Controls[0];
                string dependant = e.Row.Cells[0].Text.Trim();
                btn.Attributes.Add("onclick", "javascript:return confirm('Are you sure you want to delete the dependant " + dependant + " ?');");
            }
        }
        catch (HttpException ex)
        {
            LblMessage.Text = "There seems to be Network Exception. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            LblMessage.Text = "There seems to be an Exception. Please inform the IT Team!!" + ex.Message;
        }
    }

    protected void BtnClear_OnClick(object sender, EventArgs e)
    {
        ClearFields();
    }
    #endregion

    #region PRIVATE METHODS
    private void ClearFields()
    {
        BtnSaveUpdate.Text = "Save";
        TxtName.Text = "";
        DdlRelation.ClearSelection();
        TxtAge.Text = "";
        DdlIdCard.ClearSelection();
        TxtIdCard.Text = "";
        TxtPhone.Text = "";
        TxtAddress.Text = "";
        TxtGuardian.Text = "";
    }

    private bool FinalValidation()
    {
        long result = 0;

        if (TxtName.Text.Length < 3)
        {
            LblMessage.Text = "Please Enter Dependant Name !!";
            return false;
        }
        else if (DdlRelation.SelectedIndex < 1)
        {
            LblMessage.Text = "Please Select Dependant's Relation with Member !!";
            return false;
        }
        else if (TxtAge.Text.Trim().Length > 1)
        {
            if (!Int64.TryParse(TxtAge.Text.Trim(), out result))
            {
                LblMessage.Text = "Please Enter Age in Numbers !!";
                return false;
            }
        }

        return true;
    }
    
    private void FillDependants()
    {
        string memberid = Convert.ToString(Request.QueryString["memberid"]);
        DataTable dt = null;
        try
        {
            if (memberid != null)
            {
                if (memberid.Length > 2 && memberid.Length < 50)
                {
                    dt = new DataTable();
                    objMemberBAL = new MemberBAL();
                    dt = objMemberBAL.FillDependants(memberid);
                    if (dt.Rows.Count > 0)
                    {
                        DataRow dr = dt.Rows[0];

                        string dependant = Convert.ToString(dr["DEPENDANT"]);
                        string relation = Convert.ToString(dr["DEP_RELATION"]);
                        string age = Convert.ToString(dr["DEP_AGE"]);
                        string idcard = Convert.ToString(dr["DEP_IDCARD"]);
                        string phone = Convert.ToString(dr["DEP_PHONE"]);
                        string address = Convert.ToString(dr["DEP_ADDRESS"]);
                        string guardian = Convert.ToString(dr["DEP_GUARDIAN"]);

                        DataTable newdt = dt.Clone();
                        dr = null;

                        if (dependant.Contains("|"))
                        {
                            char[] ch = new char[] { '|' };
                            string[] dependantArr = dependant.Split(ch);
                            string[] relationArr = relation.Split(ch);
                            string[] ageArr = age.Split(ch);
                            string[] idcardArr = idcard.Split(ch);
                            string[] phoneArr = phone.Split(ch);
                            string[] addressArr = address.Split(ch);
                            string[] guardianArr = guardian.Split(ch);
                            int cnt = dependantArr.Length;

                            for (int i = 0; i < cnt; i++)
                            {
                                dr = newdt.NewRow();
                                dr["DEPENDANT"] = Convert.ToString(dependantArr[i]);
                                dr["DEP_RELATION"] = Convert.ToString(relationArr[i]);
                                dr["DEP_AGE"] = Convert.ToString(ageArr[i]);
                                dr["DEP_IDCARD"] = Convert.ToString(idcardArr[i]);
                                dr["DEP_PHONE"] = Convert.ToString(phoneArr[i]);
                                if (addressArr[i].Length > 100)
                                {
                                    addressArr[i] = addressArr[i].Substring(0, 100);
                                }
                                dr["ADDRESS"] = Convert.ToString(addressArr[i]);
                                if (addressArr[i].Length > 50)
                                {
                                    addressArr[i] = addressArr[i].Substring(0, 50);
                                }
                                dr["DEP_ADDRESS"] = Convert.ToString(addressArr[i]);
                                dr["DEP_GUARDIAN"] = Convert.ToString(guardianArr[i]);

                                newdt.Rows.Add(dr);
                            }
                        }
                        else if (dependant.Length > 2 && relation.Length > 2)
                        {
                            dr = newdt.NewRow();
                            dr["DEPENDANT"] = dependant;
                            dr["DEP_RELATION"] = relation;
                            dr["DEP_AGE"] = age;
                            dr["DEP_IDCARD"] = idcard;
                            dr["DEP_PHONE"] = phone;
                            if (address.Length > 100)
                            {
                                address = address.Substring(0, 100);
                            }
                            dr["ADDRESS"] = address;
                            if (address.Length > 50)
                            {
                                address = address.Substring(0, 50);
                            }
                            dr["DEP_ADDRESS"] = address;
                            dr["DEP_GUARDIAN"] = guardian;

                            newdt.Rows.Add(dr);
                        }

                        GVDependants.DataSource = newdt;
                        GVDependants.DataBind();
                    }
                }
            }
        }
        finally
        {
            if (dt != null) dt.Dispose();
            objMemberBAL = null;
        }
    }
    #endregion
}
