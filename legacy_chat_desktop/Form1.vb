Option Strict Off
Option Explicit On
Friend Class Form1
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
    Public WithEvents Command1 As System.Windows.Forms.Button
    Public WithEvents Check2 As System.Windows.Forms.CheckBox
    Public WithEvents Text1 As System.Windows.Forms.TextBox
    Public WithEvents Combo1 As System.Windows.Forms.ComboBox
    Public WithEvents _Com1_0 As System.Windows.Forms.Button
    Public WithEvents _Com1_1 As System.Windows.Forms.Button
    Public WithEvents Check1 As System.Windows.Forms.CheckBox
    Public WithEvents Winsock1 As AxMSWinsockLib.AxWinsock
    Public WithEvents _Label1_1 As System.Windows.Forms.Label
    Public WithEvents _Label1_3 As System.Windows.Forms.Label
    Public WithEvents Label2 As System.Windows.Forms.Label
    Public WithEvents Com1 As Microsoft.VisualBasic.Compatibility.VB6.ButtonArray
    Public WithEvents Label1 As Microsoft.VisualBasic.Compatibility.VB6.LabelArray
    Friend WithEvents Button1 As System.Windows.Forms.Button
    Friend WithEvents Button2 As System.Windows.Forms.Button
    Friend WithEvents Button3 As System.Windows.Forms.Button
    Friend WithEvents Button4 As System.Windows.Forms.Button
    Friend WithEvents FontDialog1 As System.Windows.Forms.FontDialog
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container
        Dim resources As System.Resources.ResourceManager = New System.Resources.ResourceManager(GetType(Form1))
        Me.ToolTip1 = New System.Windows.Forms.ToolTip(Me.components)
        Me.Command1 = New System.Windows.Forms.Button
        Me.Check2 = New System.Windows.Forms.CheckBox
        Me.Text1 = New System.Windows.Forms.TextBox
        Me.Combo1 = New System.Windows.Forms.ComboBox
        Me._Com1_0 = New System.Windows.Forms.Button
        Me._Com1_1 = New System.Windows.Forms.Button
        Me.Check1 = New System.Windows.Forms.CheckBox
        Me.Winsock1 = New AxMSWinsockLib.AxWinsock
        Me._Label1_1 = New System.Windows.Forms.Label
        Me._Label1_3 = New System.Windows.Forms.Label
        Me.Label2 = New System.Windows.Forms.Label
        Me.Com1 = New Microsoft.VisualBasic.Compatibility.VB6.ButtonArray(Me.components)
        Me.Label1 = New Microsoft.VisualBasic.Compatibility.VB6.LabelArray(Me.components)
        Me.Button1 = New System.Windows.Forms.Button
        Me.Button2 = New System.Windows.Forms.Button
        Me.Button3 = New System.Windows.Forms.Button
        Me.Button4 = New System.Windows.Forms.Button
        Me.FontDialog1 = New System.Windows.Forms.FontDialog
        CType(Me.Winsock1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Com1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        Me.Command1.Location = New System.Drawing.Point(624, 72)
        Me.Command1.Name = "Command1"
        Me.Command1.Size = New System.Drawing.Size(120, 32)
        Me.Command1.TabIndex = 9
        Me.Command1.Text = "Clear History"
        Me.Check2.Location = New System.Drawing.Point(520, 44)
        Me.Check2.Name = "Check2"
        Me.Check2.Size = New System.Drawing.Size(104, 24)
        Me.Check2.TabIndex = 8
        Me.Check2.Text = "Away"
        Me.Text1.BackColor = System.Drawing.Color.White
        Me.Text1.Location = New System.Drawing.Point(8, 112)
        Me.Text1.Multiline = True
        Me.Text1.Name = "Text1"
        Me.Text1.ReadOnly = True
        Me.Text1.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.Text1.Size = New System.Drawing.Size(736, 288)
        Me.Text1.TabIndex = 7
        Me.Combo1.Location = New System.Drawing.Point(8, 88)
        Me.Combo1.Name = "Combo1"
        Me.Combo1.Size = New System.Drawing.Size(552, 22)
        Me.Combo1.Sorted = True
        Me.Combo1.TabIndex = 3
        Me.Com1.SetIndex(Me._Com1_0, CType(0, Short))
        Me._Com1_0.Location = New System.Drawing.Point(568, 72)
        Me._Com1_0.Name = "_Com1_0"
        Me._Com1_0.Size = New System.Drawing.Size(56, 32)
        Me._Com1_0.TabIndex = 2
        Me._Com1_0.Text = "Send"
        Me.Com1.SetIndex(Me._Com1_1, CType(1, Short))
        Me._Com1_1.Location = New System.Drawing.Point(640, 0)
        Me._Com1_1.Name = "_Com1_1"
        Me._Com1_1.Size = New System.Drawing.Size(104, 32)
        Me._Com1_1.TabIndex = 1
        Me._Com1_1.Text = "Exit Session"
        Me.Check1.Checked = True
        Me.Check1.CheckState = System.Windows.Forms.CheckState.Checked
        Me.Check1.Location = New System.Drawing.Point(520, 8)
        Me.Check1.Name = "Check1"
        Me.Check1.Size = New System.Drawing.Size(107, 24)
        Me.Check1.TabIndex = 0
        Me.Check1.Text = "Enable Sound"
        Me.Winsock1.Enabled = True
        Me.Winsock1.Location = New System.Drawing.Point(456, 200)
        Me.Winsock1.Name = "Winsock1"
        Me.Winsock1.OcxState = CType(resources.GetObject("Winsock1.OcxState"), System.Windows.Forms.AxHost.State)
        Me.Winsock1.Size = New System.Drawing.Size(28, 28)
        Me.Winsock1.TabIndex = 10
        Me.Label1.SetIndex(Me._Label1_1, CType(1, Short))
        Me._Label1_1.Location = New System.Drawing.Point(88, 48)
        Me._Label1_1.Name = "_Label1_1"
        Me._Label1_1.Size = New System.Drawing.Size(160, 24)
        Me._Label1_1.TabIndex = 6
        Me._Label1_1.Text = "Local: Unknown"
        Me._Label1_1.TextAlign = System.Drawing.ContentAlignment.TopCenter
        Me.Label1.SetIndex(Me._Label1_3, CType(3, Short))
        Me._Label1_3.Location = New System.Drawing.Point(304, 48)
        Me._Label1_3.Name = "_Label1_3"
        Me._Label1_3.Size = New System.Drawing.Size(176, 24)
        Me._Label1_3.TabIndex = 5
        Me._Label1_3.Text = "Peer: Not Connected"
        Me._Label1_3.TextAlign = System.Drawing.ContentAlignment.TopCenter
        Me.Label2.Location = New System.Drawing.Point(8, 8)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(160, 24)
        Me.Label2.TabIndex = 4
        Me.Label2.Text = "Idle"
        Me.Button1.Location = New System.Drawing.Point(232, 0)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(88, 32)
        Me.Button1.TabIndex = 11
        Me.Button1.Text = "Browser"
        Me.Button2.Location = New System.Drawing.Point(320, 0)
        Me.Button2.Name = "Button2"
        Me.Button2.Size = New System.Drawing.Size(88, 32)
        Me.Button2.TabIndex = 12
        Me.Button2.Text = "Media"
        Me.Button3.Location = New System.Drawing.Point(408, 0)
        Me.Button3.Name = "Button3"
        Me.Button3.Size = New System.Drawing.Size(88, 32)
        Me.Button3.TabIndex = 13
        Me.Button3.Text = "File Transfer"
        Me.Button4.Location = New System.Drawing.Point(624, 36)
        Me.Button4.Name = "Button4"
        Me.Button4.Size = New System.Drawing.Size(120, 32)
        Me.Button4.TabIndex = 14
        Me.Button4.Text = "Theme"
        Me.AcceptButton = Me._Com1_0
        Me.AutoScaleBaseSize = New System.Drawing.Size(6, 14)
        Me.BackColor = System.Drawing.Color.Gainsboro
        Me.ClientSize = New System.Drawing.Size(752, 410)
        Me.Controls.Add(Me.Button4)
        Me.Controls.Add(Me.Button3)
        Me.Controls.Add(Me.Button2)
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Me.Winsock1)
        Me.Controls.Add(Me.Command1)
        Me.Controls.Add(Me.Check2)
        Me.Controls.Add(Me.Text1)
        Me.Controls.Add(Me.Check1)
        Me.Controls.Add(Me.Combo1)
        Me.Controls.Add(Me._Com1_0)
        Me.Controls.Add(Me._Com1_1)
        Me.Controls.Add(Me._Label1_1)
        Me.Controls.Add(Me._Label1_3)
        Me.Controls.Add(Me.Label2)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Name = "Form1"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Legacy Chat Desktop"
        CType(Me.Winsock1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Com1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
    End Sub
#End Region

#Region " Upgrade Support "
    Private Shared m_vb6FormDefInstance As Form1
    Private Shared m_InitializingDefInstance As Boolean
    Public Shared Property DefInstance() As Form1
        Get
            If m_vb6FormDefInstance Is Nothing OrElse m_vb6FormDefInstance.IsDisposed Then
                m_InitializingDefInstance = True
                m_vb6FormDefInstance = New Form1()
                m_InitializingDefInstance = False
            End If
            DefInstance = m_vb6FormDefInstance
        End Get
        Set
            m_vb6FormDefInstance = Value
        End Set
    End Property
#End Region

    Private Sub Check2_CheckStateChanged(ByVal eventSender As System.Object, ByVal eventArgs As System.EventArgs) Handles Check2.CheckStateChanged
        Select Case Check2.CheckState
            Case 0
                Send("A Available")
            Case 1
                Send("B Away")
        End Select
    End Sub

    Private Sub Com1_Click(ByVal eventSender As System.Object, ByVal eventArgs As System.EventArgs) Handles Com1.Click
        Dim Index As Short = Com1.GetIndex(eventSender)
        Select Case Index
            Case 0
                If Trim(Combo1.Text) = "" Then Exit Sub
                Text1.Text = Format(Now, "yyyy-MM-dd HH:mm:ss") & " " & Mid(Label1(1).Text, 7) & ": " & Combo1.Text & Chr(13) & Chr(10) & Text1.Text
                Send("1" & Combo1.Text)
                Combo1.Text = ""
            Case 1
                If MsgBox("Exit the current session?", MsgBoxStyle.YesNoCancel, "Confirm") <> MsgBoxResult.Yes Then Exit Sub
                If Label2.Text = "Connected" Then
                    Send("2")
                End If
                Winsock1.Close()
                End
        End Select
    End Sub

    Private Sub Command1_Click(ByVal eventSender As System.Object, ByVal eventArgs As System.EventArgs) Handles Command1.Click
        If MsgBox("Clear chat history from the current window?", MsgBoxStyle.YesNoCancel, "Confirm") = MsgBoxResult.Yes Then
            Text1.Text = ""
        End If
    End Sub

    Private Sub Form1_Load(ByVal eventSender As System.Object, ByVal eventArgs As System.EventArgs) Handles MyBase.Load
        Form2.DefInstance.ShowDialog()
        Form1.DefInstance.Show()
    End Sub

    Private Sub Form1_Resize(ByVal eventSender As System.Object, ByVal eventArgs As System.EventArgs) Handles MyBase.Resize
        On Error Resume Next
        Text1.Width = VB6.TwipsToPixelsX(VB6.PixelsToTwipsX(Me.Width) - 120)
        Text1.Height = VB6.TwipsToPixelsY(VB6.PixelsToTwipsY(Me.Height) - VB6.PixelsToTwipsY(Text1.Top) - 360)
    End Sub

    Private Sub Winsock1_ConnectionRequest(ByVal eventSender As System.Object, ByVal eventArgs As AxMSWinsockLib.DMSWinsockControlEvents_ConnectionRequestEvent) Handles Winsock1.ConnectionRequest
        If Winsock1.CtlState <> MSWinsockLib.StateConstants.sckClosed Then Winsock1.Close()
        Winsock1.Accept(eventArgs.requestID)
        Label2.Text = "Connected"
        OpenCom()
    End Sub

    Private Sub Winsock1_DataArrival(ByVal eventSender As System.Object, ByVal eventArgs As AxMSWinsockLib.DMSWinsockControlEvents_DataArrivalEvent) Handles Winsock1.DataArrival
        GetMyData(eventArgs.bytesTotal)
    End Sub

    Private Sub Winsock1_ConnectEvent(ByVal eventSender As System.Object, ByVal eventArgs As System.EventArgs) Handles Winsock1.ConnectEvent
        Label2.Text = "Connected"
        Send("3" & Mid(Label1(1).Text, 7))
        OpenCom()
    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim browserForm As New Form3
        browserForm.Show()
    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        Dim mediaForm As New Form4
        mediaForm.Show()
    End Sub

    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click
        Dim transferForm As New Form5
        transferForm.Show()
    End Sub

    Private Sub Button4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button4.Click
        FontDialog1.ShowColor = True
        If (FontDialog1.ShowDialog = DialogResult.OK) Then
            Combo1.Font = FontDialog1.Font
            Text1.Font = FontDialog1.Font
            Text1.ForeColor = FontDialog1.Color
            Combo1.ForeColor = FontDialog1.Color
        End If
    End Sub
End Class
