Imports System
Imports System.IO
Imports System.Net
Imports System.Net.Sockets

Friend Class Form5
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
    Friend WithEvents TextBox1 As System.Windows.Forms.TextBox
    Friend WithEvents Button3 As System.Windows.Forms.Button
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Me.Button1 = New System.Windows.Forms.Button
        Me.TextBox1 = New System.Windows.Forms.TextBox
        Me.Button3 = New System.Windows.Forms.Button
        Me.SuspendLayout()
        Me.Button1.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(134, Byte))
        Me.Button1.Location = New System.Drawing.Point(16, 24)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(104, 32)
        Me.Button1.TabIndex = 0
        Me.Button1.Text = "Select File"
        Me.TextBox1.Location = New System.Drawing.Point(128, 24)
        Me.TextBox1.Multiline = True
        Me.TextBox1.Name = "TextBox1"
        Me.TextBox1.Size = New System.Drawing.Size(320, 32)
        Me.TextBox1.TabIndex = 2
        Me.TextBox1.Text = ""
        Me.Button3.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(134, Byte))
        Me.Button3.Location = New System.Drawing.Point(456, 24)
        Me.Button3.Name = "Button3"
        Me.Button3.Size = New System.Drawing.Size(88, 32)
        Me.Button3.TabIndex = 4
        Me.Button3.Text = "Send"
        Me.AutoScaleBaseSize = New System.Drawing.Size(6, 14)
        Me.BackColor = System.Drawing.SystemColors.Info
        Me.ClientSize = New System.Drawing.Size(560, 102)
        Me.Controls.Add(Me.Button3)
        Me.Controls.Add(Me.TextBox1)
        Me.Controls.Add(Me.Button1)
        Me.Name = "Form5"
        Me.Text = "File Transfer"
        Me.ResumeLayout(False)
    End Sub
    Private Shared m_vb6FormDefInstance As Form5
    Private Shared m_InitializingDefInstance As Boolean
    Public Shared Property DefInstance() As Form5
        Get
            If m_vb6FormDefInstance Is Nothing OrElse m_vb6FormDefInstance.IsDisposed Then
                m_InitializingDefInstance = True
                m_vb6FormDefInstance = New Form5
                m_InitializingDefInstance = False
            End If
            DefInstance = m_vb6FormDefInstance
        End Get
        Set(ByVal Value As Form5)
            m_vb6FormDefInstance = Value
        End Set
    End Property

#End Region
    Private Sub Form5_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Load
        EnsureReceiveSocketListening()
    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim f As OpenFileDialog
        f = New OpenFileDialog
        f.Filter = "All Files(*.*)|*.*"
        f.RestoreDirectory = True

        If f.ShowDialog() = DialogResult.OK Then
            TextBox1.Text = f.FileName
        End If
    End Sub

    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click
        Dim filePath As String
        Dim remoteHostIp As String
        Dim sendsocket As Socket
        Dim ipendpiont As IPEndPoint
        Dim fs As FileStream
        Dim buffer(4095) As Byte
        Dim bytesRead As Integer
        Dim fileInfo As FileInfo

        filePath = Trim(TextBox1.Text)
        If filePath = "" Then
            MsgBox("Select a file first.", MsgBoxStyle.Information, "Notice")
            Exit Sub
        End If

        If Not File.Exists(filePath) Then
            MsgBox("The selected file does not exist.", MsgBoxStyle.Exclamation, "Notice")
            Exit Sub
        End If

        remoteHostIp = Trim(Form1.DefInstance.Winsock1.RemoteHostIP)
        If remoteHostIp = "" Then
            MsgBox("No active remote session is available.", MsgBoxStyle.Exclamation, "Notice")
            Exit Sub
        End If

        fileInfo = New FileInfo(filePath)
        Send("4|" & Path.GetFileName(filePath) & "|" & CStr(fileInfo.Length))
        System.Threading.Thread.Sleep(200)

        sendsocket = New Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp)
        ipendpiont = New IPEndPoint(IPAddress.Parse(remoteHostIp), 8888)
        fs = New FileStream(filePath, FileMode.Open, FileAccess.Read)

        Try
            sendsocket.Connect(ipendpiont)
            Do
                bytesRead = fs.Read(buffer, 0, buffer.Length)
                If bytesRead <= 0 Then Exit Do
                sendsocket.Send(buffer, 0, bytesRead, SocketFlags.None)
            Loop
        Finally
            fs.Close()
            Try
                sendsocket.Shutdown(SocketShutdown.Send)
            Catch
            End Try
            sendsocket.Close()
        End Try

        MsgBox("File transfer completed.", MsgBoxStyle.Information, "Notice")
    End Sub
End Class
