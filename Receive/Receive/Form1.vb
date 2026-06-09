Imports System
Imports System.IO
Imports System.Net
Imports System.Net.Sockets
Public Class Form1
    Inherits System.Windows.Forms.Form

#Region " Windows Form Designer generated code "

    Public Sub New()
        MyBase.New()
        InitializeComponent()
    End Sub

    Protected Overloads Overrides Sub Dispose(ByVal disposing As Boolean)
        If disposing Then
            If Not (components Is Nothing) Then
                components.Dispose()
            End If
        End If
        MyBase.Dispose(disposing)
    End Sub

    Private components As System.ComponentModel.IContainer

    Friend WithEvents Button1 As System.Windows.Forms.Button
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents TextBox1 As System.Windows.Forms.TextBox
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Me.Button1 = New System.Windows.Forms.Button
        Me.Label1 = New System.Windows.Forms.Label
        Me.TextBox1 = New System.Windows.Forms.TextBox
        Me.SuspendLayout()
        Me.Button1.Location = New System.Drawing.Point(104, 128)
        Me.Button1.Name = "Button1"
        Me.Button1.TabIndex = 0
        Me.Button1.Text = "Receive File"
        Me.Label1.Location = New System.Drawing.Point(32, 32)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(88, 16)
        Me.Label1.TabIndex = 1
        Me.Label1.Text = "Bind IP"
        Me.TextBox1.Location = New System.Drawing.Point(120, 24)
        Me.TextBox1.Name = "TextBox1"
        Me.TextBox1.Size = New System.Drawing.Size(160, 21)
        Me.TextBox1.TabIndex = 2
        Me.TextBox1.Text = ""
        Me.AutoScaleBaseSize = New System.Drawing.Size(6, 14)
        Me.ClientSize = New System.Drawing.Size(352, 342)
        Me.Controls.Add(Me.TextBox1)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.Button1)
        Me.Name = "Form1"
        Me.Text = "Legacy Receive"
        Me.ResumeLayout(False)
    End Sub

#End Region
    Private receivesocket As Socket
    Private listenerStarted As Boolean

    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        TextBox1.Text = "0.0.0.0"
    End Sub

    Private Sub Button1_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim bindIp As IPAddress
        Dim saveDialog As SaveFileDialog
        Dim targetFile As String
        Dim recfs As FileStream
        Dim hostsocket As Socket
        Dim buffer(4095) As Byte
        Dim bytesRead As Integer

        Try
            bindIp = IPAddress.Parse(Trim(TextBox1.Text))
        Catch
            MessageBox.Show("Enter a valid bind IP such as 0.0.0.0.", "Notice")
            Exit Sub
        End Try

        If Not listenerStarted Then
            receivesocket = New Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp)
            receivesocket.Bind(New IPEndPoint(bindIp, 8888))
            receivesocket.Listen(2)
            listenerStarted = True
        End If

        saveDialog = New SaveFileDialog
        saveDialog.Filter = "All Files(*.*)|*.*"
        saveDialog.Title = "Select a destination file"
        If saveDialog.ShowDialog() <> DialogResult.OK Then Exit Sub

        targetFile = saveDialog.FileName
        recfs = New FileStream(targetFile, FileMode.Create, FileAccess.Write)
        hostsocket = receivesocket.Accept()

        Try
            Do
                bytesRead = hostsocket.Receive(buffer, 0, buffer.Length, SocketFlags.None)
                If bytesRead <= 0 Then Exit Do
                recfs.Write(buffer, 0, bytesRead)
            Loop
            MessageBox.Show("Receive completed: " & Path.GetFileName(targetFile), "Notice")
        Finally
            recfs.Close()
            Try
                hostsocket.Shutdown(SocketShutdown.Receive)
            Catch
            End Try
            hostsocket.Close()
        End Try
    End Sub
End Class
