using System;
using System.Data;
using System.Web;

/// <summary>
/// Summary description for BankACDataPayerBAL
/// </summary>
public class PayerBankAccountBAL
{
    #region Constructor
    public PayerBankAccountBAL()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    #endregion

    #region PublicMethods
    public void InsertPayerAccDetails(PayerBankAccountBO BankBO,int h2hm, string status)
    {
        PayerBankAccountDAL BankDAL = new PayerBankAccountDAL();
        try
        {
            BankDAL.InsertPayerAccDetails(BankBO,h2hm, status);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            BankDAL = null;
        }
    }

    public void InsertPayerAccDetails2(PayerBankAccountBO BankBO,int h2hm1 ,string status)
    {
        PayerBankAccountDAL BankDAL = new PayerBankAccountDAL();
        try
        {
            BankDAL.InsertPayerAccDetails2(BankBO,h2hm1, status);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            BankDAL = null;
        }
    }

    public void InsertPayerAccDetails3(PayerBankAccountBO BankBO, int h2hm2, string status)
    {
        PayerBankAccountDAL BankDAL = new PayerBankAccountDAL();
        try
        {
            BankDAL.InsertPayerAccDetails3(BankBO,h2hm2, status);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            BankDAL = null;
        }
    }

    public void InsertPayerAccDetails4(PayerBankAccountBO BankBO, int h2hm3, string status)
    {
        PayerBankAccountDAL BankDAL = new PayerBankAccountDAL();
        try
        {
            BankDAL.InsertPayerAccDetails4(BankBO,h2hm3, status);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            BankDAL = null;
        }
    }

    public void InsertPayerAccDetails5(PayerBankAccountBO BankBO, int h2hm4, string status)
    {
        PayerBankAccountDAL BankDAL = new PayerBankAccountDAL();
        try
        {
            BankDAL.InsertPayerAccDetails5(BankBO,h2hm4, status);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            BankDAL = null;
        }
    }

    public DataTable GetBankAccountDetails(string payerCode)
    {
        DataTable Dt = null;
        PayerBankAccountDAL BankDAL = new PayerBankAccountDAL();
        try
        {
            Dt = new DataTable();
            Dt = BankDAL.GetBankAccountDetails(payerCode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            BankDAL = null;
        }
        return Dt;
    }

    public DataTable SelectMemberBankInformation(string entitycode, string UserId, string UserZoneGroupAffEnable)
    {
        DataTable dt = null;
        PayerBankAccountDAL BankDAL = new PayerBankAccountDAL();
        try
        {
            dt = new DataTable();
            dt = BankDAL.SelectMemberBankInformation(entitycode, UserId, UserZoneGroupAffEnable);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            BankDAL = null;
        }
        return dt;
    }

    public DataTable GetPayerBankExtraInfo(string EntityCode,string bankCode,string accountno)
    {
        PayerBankAccountDAL BankDAL = new PayerBankAccountDAL();
        DataTable dt = null;
        try
        {
            dt=BankDAL.GetPayerBankExtraInfo(EntityCode, bankCode, accountno);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            BankDAL = null;
        }
        return dt;
    }
    
   #region EFT Template
    public void GetEFTBankCodeDescription()
    {
        PayerBankAccountDAL BankDAL = new PayerBankAccountDAL();
        DataTable dt = null;
        try
        {
            dt = BankDAL.GetEFTBankCodeDescription();
            string cacheKey = "EFTBANKCODEDESCRIPTION";
            HttpRuntime.Cache.Insert(cacheKey, dt, null, DateTime.Now.AddDays(1), TimeSpan.Zero);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (BankDAL != null)
            {
                BankDAL = null;
            }
        }
    }

    public void SaveEFTTemplateData(string BankCode, string EFTBankCode, string Entitycode, string Userid)
    {
        PayerBankAccountDAL BankDAL = new PayerBankAccountDAL();
        try
        {
            BankDAL.SaveEFTTemplateData(BankCode,EFTBankCode,Entitycode,Userid);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            BankDAL = null;
        }
    }

    public void FillEFtTemplateGride(string entitycode)
    {
        PayerBankAccountDAL BankDAL = new PayerBankAccountDAL();
        DataTable dt = null;
        try
        {
            string cacheKey = entitycode+"_EFTTEMPLATEFILL";
            dt = BankDAL.FillEFtTemplateGride(entitycode);
            HttpRuntime.Cache.Insert(cacheKey, dt, null, DateTime.Now.AddDays(1), TimeSpan.Zero);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            BankDAL = null;
        }
    }

    public void DeleteEFtTemplateAff(string bankcode, string Eftbankcode, string Entitycode)
    {
        PayerBankAccountDAL BankDAL = new PayerBankAccountDAL();
        try
        {
            BankDAL.DeleteEFtTemplateAff(bankcode, Eftbankcode, Entitycode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            BankDAL = null;
        }
    }

    public bool EFTBankExistingData(string entitycode, string bankCode, string EFTbankcode)
    {
        bool bankexist;
        PayerBankAccountDAL BankDAL = new PayerBankAccountDAL();
        try
        {
            bankexist = BankDAL.EFTBankExistingData(entitycode, bankCode, EFTbankcode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            BankDAL = null;
        }
        return bankexist;
    }

    public DataTable GetEFTBankcode1(string entitycode, string bankcode)
    {
        PayerBankAccountDAL BankDAL = new PayerBankAccountDAL();
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = BankDAL.GetEFTBankcode1(entitycode, bankcode);

        }
        catch (Exception ex)
        {
            
            throw ex;
        }
        finally
        {
            BankDAL = null;
        }
        return dt;
    }
    #endregion
    public bool EftInformationExits(string accountno, string bankCode, string EntityCode, int tabno)
    {
        bool isenable = false;
        PayerBankAccountDAL BankDAL = new PayerBankAccountDAL();
        try
        {
            isenable = BankDAL.EftInformationExits(accountno, bankCode, EntityCode,tabno);
        }
        catch(Exception ex)
        {
            throw ex;
        }
        return isenable;
    }

    public bool CheckzonGroupDubli(string EntityCode, Int64 zonegroupid, int tabno)
    {
        bool isenable = false;
        PayerBankAccountDAL BankDAL = new PayerBankAccountDAL();
        try
        {
            isenable = BankDAL.CheckzonGroupDubli(EntityCode, zonegroupid, tabno);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return isenable;
    }

    public bool IndividualByEpayment(string EntityCode)
    {
        bool isenable = false;
        PayerBankAccountDAL BankDAL = new PayerBankAccountDAL();
        try
        {
            isenable = BankDAL.IndividualByEpayment(EntityCode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return isenable;
    }

    #region ftpserver
    public DataTable getbankcode_accountinfo(string entitycode)
    {
        DataTable dt = new DataTable();
        PayerBankAccountDAL BankDAL = new PayerBankAccountDAL();
        try
        {
            dt = BankDAL.getbankcode_accountinfo(entitycode);
        }
        finally
        {
            if (BankDAL != null)
            {
                BankDAL = null;
            }
        }
        return dt;
    }

    public void Fill_Ftpserverdetail(FtpServersettingBO objFtpServersettingBO, string userid, string Btntext, string Hid)
    {
         PayerBankAccountDAL BankDAL = new PayerBankAccountDAL();
        try
        {
            BankDAL.Fill_Ftpserverdetail(objFtpServersettingBO, userid, Btntext, Hid);


        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public bool Existingdetail(string entitycode, string bankcode, string Bankaccount,string Btntext)
    {
        bool isenable = false;
        PayerBankAccountDAL BankDAL = new PayerBankAccountDAL();
        try
        {
            if (Btntext.Equals("Save"))
            {
                isenable = BankDAL.Existingdetail(entitycode, bankcode, Bankaccount);
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return isenable;
    }

    public void GetFtpdeatail()
    {
        DataTable dt = new DataTable();
        PayerBankAccountDAL objBankDAL = new PayerBankAccountDAL();
        string cacheKey = "FtpTpaDetail";
        try
        {
            dt = objBankDAL.GetFtpdeatail();
            HttpRuntime.Cache.Insert(cacheKey, dt, null, DateTime.Now.AddDays(1), TimeSpan.Zero);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (dt != null)
            {
                dt.Dispose();
            }
        }
    }

    public DataTable Getdetailforcopyfile(string entitycode, string bankcode, string Bankaccount)
    {
        DataTable dt = new DataTable();
        PayerBankAccountDAL BankDAL = new PayerBankAccountDAL();
        try
        {
            dt = BankDAL.Getdetailforcopyfile(entitycode, bankcode, Bankaccount);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }

    public DataTable CheckBankkUserZineGruop(string userid, string entitycode, string zonegroupName)
    {
        DataTable Dt = null;
        PayerBankAccountDAL BankDAL = new PayerBankAccountDAL();
        try
        {
            Dt = new DataTable();
            Dt = BankDAL.CheckBankkUserZineGruop(userid,entitycode,zonegroupName);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            BankDAL = null;
        }
        return Dt;
    }

    #endregion
    #endregion
}
