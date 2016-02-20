<%

Function SetPref(QDB, ByVal keyName, ByVal value)

	sectionname = "Web Preferences"
	machinename = Session("QDB_RuntimeMachineName")
	username = Session("QDB_RuntimeUserName")
	query = "DELETE Preference where MachineName='"&machinename&"' and UserID=SUSER_ID('"&username&"') and SectionName='"&sectionname&"' and KeyName='"&keyname&"'"
	QDB.execute(query)
	query = "INSERT Preference(MachineName,UserID,SectionName,KeyName,Value) VALUES('"&machinename&"',SUSER_ID('"&username&"'),'"&sectionname&"','"&keyname&"','"&value&"')"
	QDB.execute(query)
End Function

Function SetPrefByKey(QDB, ByVal keyName)
  SetPref QDB, keyName, Session(keyName) 
End Function

action = Request("action")
graph_type = Request("type")
if (action = "store") then
	Session("graph_type") = graph_type
	Response.write("type: "&graph_type&"<p>")
'	if (session("graph_persist")) then
'	    Set QDB = Server.CreateObject("ADODB.Connection")
'	    QDB.Open Session("QDB_ConnectionString"), Session("QDB_RuntimeUserName"), Session("QDB_RuntimePassword")
'	    SetPrefByKey QDB, "graph_type"
'	    QDB.Close
'	    Set QDB = nothing
'	End if
elseif (action = "retrieve") then
	Response.write(Session("graph_type"))
else
        Response.write("Graph Type: ")
        Response.write(Session("graph_type"))
end if
%>
<p>