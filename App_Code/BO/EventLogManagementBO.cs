/*'**************************************************************************************************
'   File Name			: EventLogManagementBO.cs
'   Author Name		    : Rekha Singh
'   Date of creation	: 13/5/2011
'   Summary				: EventLog Management BO Details Page
'   Revision History
'   Date                Changed By              Summary
'--------------------------------------------------------------------------
'   [date changed]      [name]           		[summary of change made. You can place the 
'															Issue number if change is made against any
'															Issue else place a summary of change made.]
 * 
' **************************************************************************************************/

using System;

/// <summary>
/// Summary description for EventLogManagementBO
/// </summary>
public class EventLogManagementBO
{

	public EventLogManagementBO()
	{
		//
		// TODO: Add constructor logic here
		//
	}


    #region PRIVATE VARIABLE
    int _EventTransID;
    String _EventID= String.Empty;
    String _EventLogType= String.Empty;
    String _EventType= String.Empty;
    DateTime _EventTime;
    String _Location1 = String.Empty;
    String _Category1 = String.Empty;
    String _Source1 = String.Empty;
    String _Type1 = String.Empty;
    String _User1= String.Empty;
    String _Computer = String.Empty;
    String _Message = String.Empty;

    #endregion

    #region PROPERTY
    public int EventTransID
    {
        get { return _EventTransID; }
        set { _EventTransID = value; }
    }

    public string EventID
    {
        get { return _EventID; }
        set { _EventID = value; }
    }

    public string EventLogType
    {
        get { return _EventLogType; }
        set { _EventLogType = value; }
    }

    public string EventType
    {
        get { return _EventType; }
        set { _EventType = value; }
    }
    public DateTime EventTime
    {
        get { return _EventTime; }
        set { _EventTime = value; }
    }
    public string Location1
    {
        get { return _Location1; }
        set { _Location1 = value; }
    }

    public string Category1
    {
        get { return _Category1; }
        set { _Category1 = value; }
    }

    public string Source1
    {
        get { return _Source1; }
        set { _Source1 = value; }
    }
    public string Type1
    {
        get { return _Type1; }
        set { _Type1 = value; }
    }
    public string User1
    {
        get
        {          
            return _User1;
        }
        set { _User1 = value; }
    }
    public string Computer
    {
        get { return _Computer; }
        set { _Computer = value; }
    }

    public string Message
    {
        get { return _Message; }
        set { _Message = value; }
    }
    #endregion
}
