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
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents TextBox1 As System.Windows.Forms.TextBox
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Me.Button1 = New System.Windows.Forms.Button
        Me.Label1 = New System.Windows.Forms.Label
        Me.Label2 = New System.Windows.Forms.Label
        Me.TextBox1 = New System.Windows.Forms.TextBox
        Me.SuspendLayout()
        Me.Button1.Location = New System.Drawing.Point(128, 248)
        Me.Button1.Name = "Button1"
        Me.Button1.TabIndex = 0
        Me.Button1.Text = "Select And Send"
        Me.Label1.Location = New System.Drawing.Point(48, 208)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(272, 24)
        Me.Label1.TabIndex = 1
        Me.Label1.Text = "Enter the receiver IP and select a file"
        Me.Label2.Location = New System.Drawing.Point(56, 40)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(72, 24)
        Me.Label2.TabIndex = 2
        Me.Label2.Text = "Remote IP"
        Me.TextBox1.Location = New System.Drawing.Point(136, 40)
        Me.TextBox1.Name = "TextBox1"
        Me.TextBox1.Size = New System.Drawing.Size(144, 21)
        Me.TextBox1.TabIndex = 3
        Me.TextBox1.Text = ""
        Me.AutoScaleBaseSize = New System.Drawing.Size(6, 14)
        Me.ClientSize = New System.Drawing.Size(416, 374)
        Me.Controls.Add(Me.TextBox1)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.Button1)
        Me.Name = "Form1"
        Me.Text = "Legacy Send"
        Me.ResumeLayout(False)
    End Sub

#End Region

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim remoteIp As String
        Dim dialog As OpenFileDialog
        Dim selectedFile As String
        Dim sendsocket As Socket
        Dim ipendpiont As IPEndPoint
        Dim fs As FileStream
        Dim buffer(4095) As Byte
        Dim bytesRead As Integer

        remoteIp = Trim(TextBox1.Text)
        If remoteIp = "" Then
            Label1.Text = "Enter a valid receiver IP first."
            Exit Sub
        End If

        dialog = New OpenFileDialog
        dialog.Filter = "All Files(*.*)|*.*"
        dialog.Title = "Select a file to send"
        If dialog.ShowDialog() <> DialogResult.OK Then Exit Sub

        selectedFile = dialog.FileName
        sendsocket = New Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp)
        ipendpiont = New IPEndPoint(IPAddress.Parse(remoteIp), 8888)
        fs = New FileStream(selectedFile, FileMode.Open, FileAccess.Read)

        Try
            sendsocket.Connect(ipendpiont)
            Do
                bytesRead = fs.Read(buffer, 0, buffer.Length)
                If bytesRead <= 0 Then Exit Do
                sendsocket.Send(buffer, 0, bytesRead, SocketFlags.None)
            Loop
            Label1.Text = "Send completed: " & Path.GetFileName(selectedFile)
        Catch ex As Exception
            Label1.Text = "Send failed: " & ex.Message
        Finally
            fs.Close()
            Try
                sendsocket.Shutdown(SocketShutdown.Send)
            Catch
            End Try
            sendsocket.Close()
        End Try
    End Sub
End Class
