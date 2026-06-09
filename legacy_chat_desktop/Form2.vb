Option Strict Off
Option Explicit On
Friend Class Form2
    Inherits System.Windows.Forms.Form

#Region " Windows Form Designer generated code "
    Public Sub New()
        MyBase.New()
        If m_vb6FormDefInstance Is Nothing Then
            If m_InitializingDefInstance Then
                m_vb6FormDefInstance = Me
            Else
                Try
                    If System.Reflection.Assembly.GetExecutingAssembly.EntryPoint.DeclaringType Is Me.GetType Then
                        m_vb6FormDefInstance = Me
                    End If
                Catch
                End Try
            End If
        End If
        InitializeComponent()
    End Sub

    Protected Overloads Overrides Sub Dispose(ByVal Disposing As Boolean)
        If Disposing Then
            If Not components Is Nothing Then
                components.Dispose()
            End If
        End If
        MyBase.Dispose(Disposing)
    End Sub

    Private components As System.ComponentModel.IContainer
    Public ToolTip1 As System.Windows.Forms.ToolTip
    Public WithEvents Text1 As System.Windows.Forms.TextBox
    Public WithEvents Option1 As System.Windows.Forms.RadioButton
    Public WithEvents Option2 As System.Windows.Forms.RadioButton
    Public WithEvents Frame1 As System.Windows.Forms.GroupBox
    Public WithEvents Text2 As System.Windows.Forms.TextBox
    Public WithEvents Command1 As System.Windows.Forms.Button
    Public WithEvents Command2 As System.Windows.Forms.Button
    Public WithEvents Label1 As System.Windows.Forms.Label
    Public WithEvents Label2 As System.Windows.Forms.Label
    Public WithEvents Label3 As System.Windows.Forms.Label
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container
        Me.ToolTip1 = New System.Windows.Forms.ToolTip(Me.components)
        Me.Text1 = New System.Windows.Forms.TextBox
        Me.Frame1 = New System.Windows.Forms.GroupBox
        Me.Option1 = New System.Windows.Forms.RadioButton
        Me.Option2 = New System.Windows.Forms.RadioButton
        Me.Text2 = New System.Windows.Forms.TextBox
        Me.Command1 = New System.Windows.Forms.Button
        Me.Command2 = New System.Windows.Forms.Button
        Me.Label1 = New System.Windows.Forms.Label
        Me.Label2 = New System.Windows.Forms.Label
        Me.Label3 = New System.Windows.Forms.Label
        Me.Frame1.SuspendLayout()
        Me.SuspendLayout()
        Me.Text1.Location = New System.Drawing.Point(88, 40)
        Me.Text1.Name = "Text1"
        Me.Text1.Size = New System.Drawing.Size(128, 21)
        Me.Text1.TabIndex = 0
        Me.Frame1.Controls.Add(Me.Option1)
        Me.Frame1.Controls.Add(Me.Option2)
        Me.Frame1.Location = New System.Drawing.Point(8, 80)
        Me.Frame1.Name = "Frame1"
        Me.Frame1.Size = New System.Drawing.Size(336, 64)
        Me.Frame1.TabIndex = 4
        Me.Frame1.TabStop = False
        Me.Frame1.Text = "Connection Mode"
        Me.Option1.Checked = True
        Me.Option1.Location = New System.Drawing.Point(16, 24)
        Me.Option1.Name = "Option1"
        Me.Option1.Size = New System.Drawing.Size(128, 24)
        Me.Option1.TabIndex = 6
        Me.Option1.TabStop = True
        Me.Option1.Text = "Server"
        Me.Option2.Location = New System.Drawing.Point(176, 24)
        Me.Option2.Name = "Option2"
        Me.Option2.Size = New System.Drawing.Size(128, 24)
        Me.Option2.TabIndex = 5
        Me.Option2.Text = "Client"
        Me.Text2.Location = New System.Drawing.Point(112, 152)
        Me.Text2.Name = "Text2"
        Me.Text2.Size = New System.Drawing.Size(232, 21)
        Me.Text2.TabIndex = 3
        Me.Command1.Location = New System.Drawing.Point(248, 8)
        Me.Command1.Name = "Command1"
        Me.Command1.Size = New System.Drawing.Size(96, 28)
        Me.Command1.TabIndex = 2
        Me.Command1.Text = "Connect"
        Me.Command2.Location = New System.Drawing.Point(248, 44)
        Me.Command2.Name = "Command2"
        Me.Command2.Size = New System.Drawing.Size(96, 28)
        Me.Command2.TabIndex = 1
        Me.Command2.Text = "Exit"
        Me.Label1.Location = New System.Drawing.Point(16, 8)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(216, 24)
        Me.Label1.TabIndex = 9
        Me.Label1.Text = "Legacy Chat Session Setup"
        Me.Label2.Location = New System.Drawing.Point(8, 40)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(72, 24)
        Me.Label2.TabIndex = 8
        Me.Label2.Text = "Nickname"
        Me.Label3.Location = New System.Drawing.Point(8, 152)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(96, 24)
        Me.Label3.TabIndex = 7
        Me.Label3.Text = "Remote IP"
        Me.AcceptButton = Me.Command1
        Me.AutoScaleBaseSize = New System.Drawing.Size(6, 14)
        Me.BackColor = System.Drawing.Color.WhiteSmoke
        Me.ClientSize = New System.Drawing.Size(352, 190)
        Me.Controls.Add(Me.Text1)
        Me.Controls.Add(Me.Frame1)
        Me.Controls.Add(Me.Text2)
        Me.Controls.Add(Me.Command1)
        Me.Controls.Add(Me.Command2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label3)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "Form2"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Connect"
        Me.Frame1.ResumeLayout(False)
        Me.ResumeLayout(False)
    End Sub
#End Region

#Region " Upgrade Support "
    Private Shared m_vb6FormDefInstance As Form2
    Private Shared m_InitializingDefInstance As Boolean
    Public Shared Property DefInstance() As Form2
        Get
            If m_vb6FormDefInstance Is Nothing OrElse m_vb6FormDefInstance.IsDisposed Then
                m_InitializingDefInstance = True
                m_vb6FormDefInstance = New Form2()
                m_InitializingDefInstance = False
            End If
            DefInstance = m_vb6FormDefInstance
        End Get
        Set
            m_vb6FormDefInstance = Value
        End Set
    End Property
#End Region

    Private Sub Command1_Click(ByVal eventSender As System.Object, ByVal eventArgs As System.EventArgs) Handles Command1.Click
        If Trim(Text1.Text) = "" Then Exit Sub
        If Server = 1 Then
            Form1.DefInstance.Winsock1.LocalPort = 9999
            Form1.DefInstance.Winsock1.Listen()
            Form1.DefInstance.Label1(1).Text = "Local: " & Text1.Text
            Form1.DefInstance.Label1(3).Text = "Peer: Waiting"
            Form1.DefInstance.Label2.Text = "Listening"
        Else
            Form1.DefInstance.Winsock1.RemoteHost = Text2.Text
            Form1.DefInstance.Winsock1.RemotePort = 9999
            Form1.DefInstance.Winsock1.LocalPort = 0
            Form1.DefInstance.Winsock1.Connect()
            Form1.DefInstance.Label1(1).Text = "Local: " & Text1.Text
            Form1.DefInstance.Label1(3).Text = "Peer: Pending"
            Form1.DefInstance.Label2.Text = "Connecting"
        End If
        Form2.DefInstance.Close()
    End Sub

    Private Sub Command2_Click(ByVal eventSender As System.Object, ByVal eventArgs As System.EventArgs) Handles Command2.Click
        End
    End Sub

    Private Sub Form2_Load(ByVal eventSender As System.Object, ByVal eventArgs As System.EventArgs) Handles MyBase.Load
        CloseCom()
        Text1.Text = "user"
        Text2.Text = Form1.DefInstance.Winsock1.LocalIP
        Server = 1
    End Sub

    Private Sub Option1_CheckedChanged(ByVal eventSender As System.Object, ByVal eventArgs As System.EventArgs) Handles Option1.CheckedChanged
        If eventSender.Checked Then
            Text2.Text = Form1.DefInstance.Winsock1.LocalIP
            Server = 1
        End If
    End Sub

    Private Sub Option2_CheckedChanged(ByVal eventSender As System.Object, ByVal eventArgs As System.EventArgs) Handles Option2.CheckedChanged
        If eventSender.Checked Then
            Server = 2
        End If
    End Sub
End Class
