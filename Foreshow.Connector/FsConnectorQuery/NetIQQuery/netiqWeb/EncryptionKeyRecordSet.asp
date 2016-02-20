<!-- #include File="Resources.inc" -->
<!-- #include File="adofunctions.inc" -->
<!-- #include File="netiqole.inc" -->
<!-- #include File="sqlquery.inc" -->
<!-- #include File="cachedrecordset.inc" -->
<!-- #include File="genericfunctions.inc" -->

<%


// NOTE: this code is based off of xmlRecordset.asp.

Function PopulateRegisteredRepositoryArray
	Dim rsRegisteredQDB, szKeyName
	Set rsRegisteredQDB = GetRegisteredQDBRecordset()
	while not rsRegisteredQDB.EOF
		szKeyName = rsRegisteredQDB("KeyName")
		ReDim Preserve g_registeredRepositoryArray(UBound(g_registeredRepositoryArray) + 1)
		g_registeredRepositoryArray(UBound(g_registeredRepositoryArray)) = szKeyName
		rsRegisteredQDB.MoveNext
	Wend
	rsRegisteredQDB.Close
	Set rsRegisteredQDB = nothing
End Function


Dim szServer, szRepository, szOldServer, szOldRepository, szRequestedServer, szRequestedRepository, g_registeredRepositoryArray

g_registeredRepositoryArray = Array(Session("QDB_RuntimeMachineName") & ";" & Session("QDB_RuntimeDatabase") & ";0")
PopulateRegisteredRepositoryArray

szRequestedServer = Trim(Request("Server"))
szRequestedRepository = Trim(Request("Repository"))
if Len(szRequestedServer) > 0 and Len(szRequestedRepository) > 0 Then
	for i = LBound(g_registeredRepositoryArray) to UBound(g_registeredRepositoryArray)
		ParseRepositoryKey g_registeredRepositoryArray(i), szServer, szRepository
		if UCase(szServer) = UCase(szRequestedServer) and szRepository = szRequestedRepository Then
			bFound = True
			Exit For
		End if
	Next
Else
	szServer = Session("CurrentQDB_MachineName")
	szRepository = Session("CurrentQDB_RuntimeDatabase")
End if


szOldServer = Session("CurrentQDB_MachineName")
szOldRepository = Session("CurrentQDB_RuntimeDatabase")

SwitchRepositoryFast szServer, szRepository

// Get the Base64-encoded key. 
szEncryptionKey = GetUncachedRecordsetForEncryptionKey()

SwitchRepositoryFast szOldServer, szOldRepository


Response.Write (szEncryptionKey) 
Response.End

%>