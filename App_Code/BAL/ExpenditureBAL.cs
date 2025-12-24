using System;
using System.Data; 
using System.Web.UI.WebControls; 

/// <summary>
/// Summary description for ExpenditureBAL
/// </summary>
public class ExpenditureBAL
{
    ExpenditureDAL objExpenDAL = null;
	public ExpenditureBAL()
	{
		//
		// TODO: Add constructor logic here
		//
	}

    public string Expenditure_Insert(ExpenditureInsertBO objExpenBO)
    {
        string refid = string.Empty;
        objExpenDAL = new ExpenditureDAL();
        try
        {
            refid = objExpenDAL.Expenditure_Insert(objExpenBO);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            objExpenDAL = null;
        }
        return refid;
    }

    public DataTable GetExpensesInbox(string userid, string entitycode, string hospcode, string category, string subcategory, string FromDate, string ToDate, string servicetype)
    {
        DataTable dt = null;
        objExpenDAL = new ExpenditureDAL();
        try
        {
            dt = objExpenDAL.GetExpensesInbox(userid, entitycode, hospcode, category, subcategory, FromDate, ToDate, servicetype);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objExpenDAL = null;
        }
        return dt;
    }
    public DataTable GetReportInbox(string userid, string entitycode, string hospCode, string reportType, string FromDate, string ToDate, string department, string service, string district, string groupid)
    {
        DataTable dt = null;
        objExpenDAL = new ExpenditureDAL();
        try
        {
            dt = objExpenDAL.GetReportInbox(userid, entitycode, hospCode, reportType, FromDate, ToDate, department, service, district, groupid);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objExpenDAL = null;
        }
        return dt;
    }
    public DataTable GetAffDepartment(string entitycode, string location, string service, string groupid, string hospcode)
    {
        objExpenDAL = new ExpenditureDAL();
        DataTable dt = null;
        try
        {

            dt = objExpenDAL.GetAffDepartment(entitycode, location, service, groupid, hospcode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objExpenDAL = null;
        }
        return dt;
    }
    public DataTable GetAffHospitals(string entitycode)
    {
        DataTable dt = null;
        objExpenDAL = new ExpenditureDAL();
        try
        {
            dt = new DataTable();
            dt = objExpenDAL.GetAffHospitals(entitycode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objExpenDAL = null;
        }
        return dt;
    }
    public void DeleteExpenses(String refno, string userid)
    {
        objExpenDAL = new ExpenditureDAL();
        try
        {
            objExpenDAL.DeleteExpenses(refno, userid);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objExpenDAL = null;
        }
    }

    public DataSet GetExpensesDisplay(string refno, string userid )
    {
        DataSet ds = null;
        objExpenDAL = new ExpenditureDAL();
        try
        {
            ds = objExpenDAL.GetExpensesDisplay( refno,  userid);

        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            objExpenDAL = null;
        }
        return ds;
    }
    public DataTable GetCurrentBedCount(string entitycode, string hospcode, string subcategory)
    {
        DataTable dt = null;
        objExpenDAL = new ExpenditureDAL();
        try
        {
            dt = objExpenDAL.GetCurrentBedCount(entitycode, hospcode,  subcategory);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            objExpenDAL = null;
        }
        return dt;
    }
    public DataTable getHospital(string hospcode)
    {
        DataTable dt = null;
        objExpenDAL = new ExpenditureDAL();
        try
        {
            dt = objExpenDAL.getHospital(hospcode);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            objExpenDAL = null;
        }
        return dt;
    }

    public DataTable getHospitalByLoc(string hospcode, string service, string entitycode,string groupid)
    {
        DataTable dt = null;
        objExpenDAL = new ExpenditureDAL();
        try
        {
            dt = objExpenDAL.getHospitalByLoc(hospcode, service, entitycode, groupid);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            objExpenDAL = null;
        }
        return dt;
    }

    public void SaveExpenditureFiles(string filenames, string refno)
    {
        objExpenDAL = new ExpenditureDAL();
        try
        {
            objExpenDAL.SaveExpenditureFiles(filenames, refno);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objExpenDAL = null;
        }
    }

    public DataTable GetHospitalZone(string userid)
    {
        DataTable dt = null;
        objExpenDAL = new ExpenditureDAL();
        try
        {
            dt = new DataTable();
            dt = objExpenDAL.GetHospitalZone(userid);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objExpenDAL = null;
        }
        return dt;
    }
    public DataTable GetAffMainHospitals(string entitycode, string service, string location, string entityType)
    {
        DataTable dt = null;
        objExpenDAL = new ExpenditureDAL();
        try
        {
            dt = new DataTable();
            dt = objExpenDAL.GetAffMainHospitals(entitycode, service, location, entityType);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objExpenDAL = null;
        }
        return dt;
    }


    public ListItem[] GetCategory()
    {
        ListItem[] Category = new ListItem[8];
        Category[0] = new ListItem("Select Category");
        Category[1] = new ListItem("Incentive");
        Category[2] = new ListItem("Consumables");
        Category[3] = new ListItem("Infrastructure");
        Category[4] = new ListItem("Funds Transfer");
        Category[5] = new ListItem("Bank Charges");
        Category[6] = new ListItem("Bank Interests");
        Category[7] = new ListItem("Others");
        return Category;
    }

    public ListItem[] GetConsumables()
    {
        ListItem[] Consumables = new ListItem[6];
        Consumables[0] = new ListItem("Select Sub Category");
        Consumables[1] = new ListItem("Manpower");
        Consumables[2] = new ListItem("Drugs");
        Consumables[3] = new ListItem("Implants");
        Consumables[4] = new ListItem("Proposals-TNMSC");
        Consumables[5] = new ListItem("Others");
        return Consumables;
    }

    public ListItem[] GetInfrastructure()
    {
        ListItem[] Infrastructure = new ListItem[6];
        Infrastructure[0] = new ListItem("Select Sub Category");
        Infrastructure[1] = new ListItem("Manpower");
        Infrastructure[2] = new ListItem("Beds");
        Infrastructure[3] = new ListItem("Proposals-PWD");
        Infrastructure[4] = new ListItem("Proposals-TNMSC");
        Infrastructure[5] = new ListItem("Others");
        return Infrastructure;
    }

    public ListItem[] GetBankInterest()
    {
        ListItem[] BankInterest = new ListItem[3];
        BankInterest[0] = new ListItem("Select Sub Category");
        BankInterest[1] = new ListItem("Interest Credited in Hospital Account");
        BankInterest[2] = new ListItem("Interest Sent to TNHSP"); 
        return BankInterest;
    }

    public ListItem[] GetOtherIncomeExpenses()
    {
        ListItem[] OtherIncomeExpenses = new ListItem[3];
        OtherIncomeExpenses[0] = new ListItem("Select Sub Category");
        OtherIncomeExpenses[1] = new ListItem("Income");
        OtherIncomeExpenses[2] = new ListItem("Expense");
        return OtherIncomeExpenses;
    }

    public ListItem[] GetOtherIncomeExpensesType()
    {
        ListItem[] OtherIncomeExpensesType = new ListItem[3];
        OtherIncomeExpensesType[0] = new ListItem("Select Category");
        OtherIncomeExpensesType[1] = new ListItem("JD");
        OtherIncomeExpensesType[2] = new ListItem("DEAN");
        return OtherIncomeExpensesType;
    }

    public void Expenditure_Delete(string entitycode, string userid, DataTable dt)
    {
        objExpenDAL = new ExpenditureDAL();
        try
        {
            objExpenDAL.Expenditure_Delete(entitycode, userid, dt);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            objExpenDAL = null;
        }
    }

    public DataSet FillExpenditureClosingBalance(string refno, string hid)
    {
        objExpenDAL = new ExpenditureDAL();
        DataSet ds = null;
        try
        {
            ds = objExpenDAL.FillExpenditureClosingBalance(refno, hid);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            objExpenDAL = null;
        }
        return ds;
    }

    public DataTable FillExpenditureClosingBalanceGrid(string entitycode, string hospcode)
    {
        objExpenDAL = new ExpenditureDAL();
        DataTable dt = null;
        try
        {           
            dt = objExpenDAL.FillExpenditureClosingBalanceGrid(entitycode, hospcode);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            objExpenDAL = null;
        }
        return dt;
    }
    public string[] InsertExpenditureClosingBalance(ExpenditureClosingBalanceBO BO, string userrole)
    {
        string[] strValue = new string[2];
        objExpenDAL = new ExpenditureDAL();
        try
        {
            strValue=objExpenDAL.InsertExpenditureClosingBalance(BO, userrole);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objExpenDAL = null;
        }
        return strValue;
    }

    public string[] InsertExpenditureClosingBalanceAccount(DataTable dtAccount, string refno, string hid)
    {
        string[] strValue = new string[1];
        objExpenDAL = new ExpenditureDAL();
        try
        {
            strValue = objExpenDAL.InsertExpenditureClosingBalanceAccount(dtAccount, refno, hid);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objExpenDAL = null;
        }
        return strValue;
    }
}