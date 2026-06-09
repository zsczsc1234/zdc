Option Strict Off
Option Explicit On
Imports System.IO
Imports System.Net
Imports System.Net.Sockets
Module Module1
	Declare Function sndPlaySound Lib "winmm.dll" Alias "sndPlaySoundA" (ByVal SoundName As String, ByVal flags As Integer) As Integer
	Declare Function ShellExecute Lib "shell32.dll" Alias "ShellExecuteA" (ByVal hwnd As Integer, ByVal lpOperation As String, ByVal lpFile As String, ByVal lpParameters As String, ByVal lpDirectory As String, ByVal nShowCmd As Integer) As Integer

	Private Const FileTransferPort As Integer = 8888
	Private Const HistoryFileName As String = "history.log"
	Public receivesocket As Socket
	Public Const srccopy As Integer = &HCC0020
	Public Const srcand As Integer = &H8800C6
	Public Const srcor As Integer = &HEE0086
	Public Server As Integer

	Sub Send(ByRef mydata As String)
		If Form1.DefInstance.Winsock1 Is Nothing Then Exit Sub
		Form1.DefInstance.Winsock1.SendData(mydata)
		If Left(mydata, 1) = "1" Then
			AppendHistoryLine(BuildSelfChatLine(Mid(mydata, 2)))
		End If
	End Sub

	Sub GetMyData(ByRef Size As Object)
		Dim mydata As String
		mydata = ""
		Form1.DefInstance.Winsock1.GetData(mydata, VariantType.String)
		If Len(mydata) = 0 Then Exit Sub

		Select Case Left(mydata, 1)
			Case "1"
				Dim chatLine As String
				chatLine = BuildPeerChatLine(Mid(mydata, 2, Len(mydata) - 1))
				PrependLogLine(chatLine)
				If Form1.DefInstance.Check1.CheckState = 1 Then Call sndPlaySound(VB6.GetPath & "\hi.wav", 0)
			Case "2"
				Form1.DefInstance.Label2.Text = "Disconnected"
				AppendSystemMessage("Remote peer disconnected")
				CloseCom()
				Form1.DefInstance.Winsock1.Close()
			Case "3"
				Form1.DefInstance.Label1(3).Text = "Peer: " & Mid(mydata, 2, Len(mydata) - 1)
				AppendSystemMessage("Connected to " & Mid(mydata, 2, Len(mydata) - 1))
				If Form1.DefInstance.Check1.CheckState = 1 Then Call sndPlaySound(VB6.GetPath & "\i am comming.wav", 0)
				If Server = 1 Then
					Send("3" & Mid(Form1.DefInstance.Label1(1).Text, 7))
				End If
				OpenCom()
			Case "4"
				HandleIncomingFileTransfer(mydata)
			Case "A"
				Dim onlineStatus As String
				onlineStatus = Trim(Mid(mydata, 2))
				Form1.DefInstance.Label2.Text = onlineStatus
				AppendSystemMessage("Remote status: " & onlineStatus)
			Case "B"
				Dim awayStatus As String
				awayStatus = Trim(Mid(mydata, 2))
				Form1.DefInstance.Label2.Text = awayStatus
				AppendSystemMessage("Remote status: " & awayStatus)
		End Select
	End Sub

	Sub CloseCom()
		Form1.DefInstance.Com1(0).Enabled = False
		Form1.DefInstance.Button3.Enabled = False
	End Sub

	Sub OpenCom()
		EnsureReceiveSocketListening()
		Form1.DefInstance.Com1(0).Enabled = True
		Form1.DefInstance.Button3.Enabled = True
	End Sub

	Sub EnsureReceiveSocketListening()
		Try
			If Not receivesocket Is Nothing Then
				If receivesocket.IsBound Then Exit Sub
			End If
			receivesocket = New Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp)
			receivesocket.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReuseAddress, 1)
			receivesocket.Bind(New IPEndPoint(IPAddress.Any, FileTransferPort))
			receivesocket.Listen(5)
		Catch ex As Exception
			MsgBox("File transfer listener start failed: " & ex.Message, MsgBoxStyle.Exclamation, "Notice")
		End Try
	End Sub

	Private Sub HandleIncomingFileTransfer(ByVal controlMessage As String)
		Dim messageParts() As String
		Dim fileName As String
		Dim expectedSize As Long
		Dim saveDialog As SaveFileDialog
		Dim targetPath As String
		Dim acceptedSocket As Socket

		messageParts = Split(controlMessage, "|")
		fileName = "received.bin"
		expectedSize = 0

		If UBound(messageParts) >= 1 Then
			If Trim(messageParts(1)) <> "" Then
				fileName = messageParts(1)
			End If
		End If

		If UBound(messageParts) >= 2 Then
			Try
				expectedSize = CLng(messageParts(2))
			Catch
				expectedSize = 0
			End Try
		End If

		EnsureReceiveSocketListening()
		saveDialog = New SaveFileDialog
		saveDialog.FileName = fileName
		saveDialog.Filter = "All Files(*.*)|*.*"
		saveDialog.RestoreDirectory = True
		saveDialog.Title = "Save incoming file"

		If saveDialog.ShowDialog() <> DialogResult.OK Then
			acceptedSocket = receivesocket.Accept()
			DiscardIncomingFile(acceptedSocket, expectedSize)
			acceptedSocket.Close()
			AppendSystemMessage("Incoming file rejected: " & fileName)
			Exit Sub
		End If

		targetPath = saveDialog.FileName
		acceptedSocket = receivesocket.Accept()
		ReceiveIncomingFile(acceptedSocket, targetPath, expectedSize)
		acceptedSocket.Close()
		AppendSystemMessage("Incoming file saved: " & fileName)
	End Sub

	Private Sub ReceiveIncomingFile(ByVal acceptedSocket As Socket, ByVal targetPath As String, ByVal expectedSize As Long)
		Dim recfs As FileStream
		Dim buffer(4095) As Byte
		Dim bytesRead As Integer
		Dim totalRead As Long
		Dim bytesToRead As Integer
		Dim parentDirectory As String

		parentDirectory = Path.GetDirectoryName(targetPath)
		If parentDirectory <> "" Then
			If Not Directory.Exists(parentDirectory) Then
				Directory.CreateDirectory(parentDirectory)
			End If
		End If

		recfs = New FileStream(targetPath, FileMode.Create, FileAccess.Write)
		Try
			Do
				bytesToRead = buffer.Length
				If expectedSize > 0 Then
					If expectedSize - totalRead < buffer.Length Then
						bytesToRead = CInt(expectedSize - totalRead)
					End If
					If bytesToRead <= 0 Then Exit Do
				End If

				bytesRead = acceptedSocket.Receive(buffer, 0, bytesToRead, SocketFlags.None)
				If bytesRead <= 0 Then Exit Do
				recfs.Write(buffer, 0, bytesRead)
				totalRead = totalRead + bytesRead
			Loop
		Finally
			recfs.Close()
			Try
				acceptedSocket.Shutdown(SocketShutdown.Receive)
			Catch
			End Try
		End Try
	End Sub

	Private Sub DiscardIncomingFile(ByVal acceptedSocket As Socket, ByVal expectedSize As Long)
		Dim buffer(4095) As Byte
		Dim bytesRead As Integer
		Dim totalRead As Long
		Dim bytesToRead As Integer

		Try
			Do
				bytesToRead = buffer.Length
				If expectedSize > 0 Then
					If expectedSize - totalRead < buffer.Length Then
						bytesToRead = CInt(expectedSize - totalRead)
					End If
					If bytesToRead <= 0 Then Exit Do
				End If

				bytesRead = acceptedSocket.Receive(buffer, 0, bytesToRead, SocketFlags.None)
				If bytesRead <= 0 Then Exit Do
				totalRead = totalRead + bytesRead
			Loop
		Finally
			Try
				acceptedSocket.Shutdown(SocketShutdown.Receive)
			Catch
			End Try
		End Try
	End Sub

	Private Function BuildSelfChatLine(ByVal message As String) As String
		Return Format(Now, "yyyy-MM-dd HH:mm:ss") & " " & Mid(Form1.DefInstance.Label1(1).Text, 7) & ": " & message
	End Function

	Private Function BuildPeerChatLine(ByVal message As String) As String
		Return Format(Now, "yyyy-MM-dd HH:mm:ss") & " " & Mid(Form1.DefInstance.Label1(3).Text, 7) & ": " & message
	End Function

	Private Sub PrependLogLine(ByVal lineText As String)
		If Trim(lineText) = "" Then Exit Sub
		Form1.DefInstance.Text1.Text = lineText & Chr(13) & Chr(10) & Form1.DefInstance.Text1.Text
		AppendHistoryLine(lineText)
	End Sub

	Private Sub AppendSystemMessage(ByVal message As String)
		PrependLogLine(Format(Now, "yyyy-MM-dd HH:mm:ss") & " System: " & message)
	End Sub

	Private Sub AppendHistoryLine(ByVal lineText As String)
		Dim writer As StreamWriter
		writer = New StreamWriter(GetHistoryFilePath(), True, System.Text.Encoding.UTF8)
		Try
			writer.WriteLine(lineText)
		Finally
			writer.Close()
		End Try
	End Sub

	Private Function GetHistoryFilePath() As String
		Return Path.Combine(VB6.GetPath, HistoryFileName)
	End Function
End Module
