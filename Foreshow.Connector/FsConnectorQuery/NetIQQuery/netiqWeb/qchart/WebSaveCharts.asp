<!-- #include File="../adofunctions.inc"-->
<!-- #include File="../netiqole.inc" -->
<!-- #include File="../genericfunctions.inc" -->
<%
If Len (Session("QDB_RuntimeMachineName")) = 0 Then
'	Session("QDB_RuntimeMachineName") = "sjcnguyenq03"
'	Session("QDB_RuntimeUserName") = "sa"
'	Session("QDB_RuntimeDatabase") = "QDB"
'	Session("QDB_RuntimePassword") = ""
'	Session("NTAuthentication") = False
'	Session("HostQDB_RuntimeMachineName") = Session("QDB_RuntimeMachineName")
'	Session("HostQDB_RuntimeDatabase") = Session("QDB_RuntimeDatabase")
'	Session("CurrentQDB_MachineName") = Session("QDB_RuntimeMachineName")
'	Session("CurrentQDB_RuntimeDatabase") = Session("QDB_RuntimeDatabase")
End if


Function ProcessRequests()
	Dim szXML, szAllData
	Dim szBlob
	szBlob = Request("Blob")
	if Len(szBlob) > 0 Then
' The whole blob was received in this one request, so we can just save it
' to the QDB.
	    SaveToQDB(szBlob)
	    Exit Function
	End if
' The whole blob was divided into multiple fragments.  We need to retrieve
' those fragments and put humpty dumpty back together
        szBlob = Request("StartBlob")
	if Len(szBlob) > 0 Then
' This is our first fragment.  Set the session variable to this
            Session("Blob") = szBlob
	    Exit Function
	End if
	szBlob = Request("AppendBlob")
	if Len(szBlob) > 0 Then
' This is a fragment in the middle.  Append it to the session variable
            Session("Blob") = Session("Blob") & szBlob
	    Exit Function
	End if
	szBlob = Request("EndBlob")
	if Len(szBlob) > 0 Then
' This is the last fragment.  Append and submit
            szBlob = Session("Blob") & szBlob
'	    SaveToFile(szBlob)
            SaveToQDB(szBlob)
	    Exit Function
	End if
	Exit Function
End Function

Function SaveToQDB(ByVal szBlob)
	Dim AppObject
	Dim szInit, lBlobLen	
	Set appObject = GetHostAppObject
	szInit = AppObject.ProcessExInit(UCase(Session("HostQDB_RuntimeMachineName")),_
						Session("HostQDB_RuntimeDatabase"),_
						Session("QDB_RuntimeUserName"),_
						Session("QDB_RuntimePassword"),_
						Session("NTAuthentication") )
'Response.write szInit
'	szInit = Server.HTMLEncode(szInit)
	lBlobLen = Len(szBlob)
	szAllData = szInit & szBlob
'	SaveToFile(szAllData)
	appObject.WebSaveCharts szAllData, lBlobLen
End Function

Function SaveToFile(ByVal sz)
	ForReading = 1
	ForWriting = 2
	ForAppending = 8  

	TristateUseDefault = -2 
	TristateTrue = -1 
	TristateFalse = 0 

	szFile = "c:\WebSaveCharts.xml"
	Set fso = Server.CreateObject("Scripting.FileSystemObject")
	fso.CreateTextFile szFile
	Set f = fso.GetFile(szFile)
	Set ts = f.OpenAsTextStream(ForWriting, TristateUseDefault)
	ts.Write sz
	ts.Close
End Function

ProcessRequests
SwitchRepositoryFast Session("OriginalQDB_MachineName"), Session("OriginalQDB_RuntimeDatabase")
%>

