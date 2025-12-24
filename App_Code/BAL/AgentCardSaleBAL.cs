using System;
using System.Data;
using System.Collections;

/// <summary>
/// Summary description for AgentCardSaleBAL
/// </summary>
public class AgentCardSaleBAL
{
     #region PRIVATE FIELDS 
    DataTable Dt = null;
    AgentCardSaleDAL SCDAL = null;
     #endregion    
    #region CONSTRUCTOR
    public AgentCardSaleBAL()
    {
        SCDAL = new AgentCardSaleDAL();
    }
    #endregion

    #region PUBLIC METHODS
    public void GetInsertNewCardSalesDetails(CardSalesBO CSB0,string Flag)
    {
        SCDAL = new AgentCardSaleDAL();   
        try
        {
            SCDAL.InsertNewCardSalesDetails(CSB0, Flag);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            SCDAL = null;
        }
    }
    public DataTable FillCardSaleDetailBal(string searchstr, string userid)
    {
        SCDAL = new AgentCardSaleDAL();
         Dt = new DataTable();
        try
        {
            Dt = SCDAL.FillCardSaleDetailDal(searchstr, userid);
        }
        finally
        {
            SCDAL = null;
        }
        return Dt;
    }
    public DataTable GetPOlicyCardEtailBal(string TransId,string status)
    {
        SCDAL = new AgentCardSaleDAL();       
         Dt = new DataTable();
        try
        {
            Dt = SCDAL.GetPOlicyCardDetail(TransId, status);
        }
        finally
        {
            SCDAL = null;
        }
        return Dt;
    }
   
    public DataTable GetFillsoldANDunsoldCards(string AgentId, string CardStatus)
    {
        SCDAL = new AgentCardSaleDAL();
         Dt = new DataTable();
        try
        {
            Dt = SCDAL.FillsoldANDunsoldCards(AgentId, CardStatus);
        }
        finally
        {
            SCDAL = null;
        }
        return Dt;
    }
    public void GetUpdatePolicyCardNoDetails(CardSalesBO CSBO, string Transid)
    {
        SCDAL = new AgentCardSaleDAL();
        try
        {
            SCDAL.UpdatePolicyCardNoDetails(CSBO, Transid);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            SCDAL = null;
        }
      
    }
    public DataTable GetFillPolicyCardMIS(CardSalesBO CSBO,string CardType)
     {
         SCDAL = new AgentCardSaleDAL();
         Dt = new DataTable();
         try
        {
            Dt = SCDAL.FillPolicyCardMIS(CSBO, CardType);        
        }
        finally
        {
         SCDAL=null;
        }
        return Dt;
    }
    public DataTable GetFillSumPolicyCardMIS(CardSalesBO CSBO)
    {
        SCDAL = new AgentCardSaleDAL();      
         Dt = new DataTable();
        try
        {
            Dt = SCDAL.FillSumPolicyCardMIS(CSBO);
        }
        finally
        {
            SCDAL = null;
        }
        return Dt;
    }
    public DataTable GetFillUnsoldPolicyCardMIS(CardSalesBO CSBO)
    {
        SCDAL = new AgentCardSaleDAL();       
         Dt = new DataTable();
        try
        {
            Dt = SCDAL.FillUnsoldPolicyCardMIS(CSBO);
        }
        finally
        {
            SCDAL = null;
        }
        return Dt;
    }

    public string GetRenewDateValidation(string PolicyCardNo, string InsComp, string Policyid, string AgentId)
    {
        SCDAL = new AgentCardSaleDAL();
        string RenewDate = "";
        try
        {
            RenewDate = SCDAL.RenewDateValidation(PolicyCardNo, InsComp, Policyid, AgentId);
        }
        finally
        {
            SCDAL = null;
        }
        return RenewDate;

    }

    public string GetSoldCardExist(string PolicyCardno)
    { 
         SCDAL = new AgentCardSaleDAL();
         string Sold = "";
         try
         {
              Sold = SCDAL.SoldCardExist(PolicyCardno);
         }
         finally
         {
             SCDAL = null;
         }
         return Sold;
    }

  #endregion
}
