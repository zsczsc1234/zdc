Public Class Form3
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
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents TxtURL As System.Windows.Forms.TextBox
    Friend WithEvents ButtonNavigate As System.Windows.Forms.Button
    Friend WithEvents StatusLabel As System.Windows.Forms.Label
    Friend WithEvents AxWebBrowser1 As AxSHDocVw.AxWebBrowser
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Dim resources As System.Resources.ResourceManager = New System.Resources.ResourceManager(GetType(Form3))
        Me.Label1 = New System.Windows.Forms.Label
        Me.TxtURL = New System.Windows.Forms.TextBox
        Me.ButtonNavigate = New System.Windows.Forms.Button
        Me.StatusLabel = New System.Windows.Forms.Label
        Me.AxWebBrowser1 = New AxSHDocVw.AxWebBrowser
        CType(Me.AxWebBrowser1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        Me.Label1.Location = New System.Drawing.Point(16, 16)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(48, 24)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "URL"
        Me.TxtURL.Location = New System.Drawing.Point(72, 16)
        Me.TxtURL.Name = "TxtURL"
        Me.TxtURL.Size = New System.Drawing.Size(312, 21)
        Me.TxtURL.TabIndex = 1
        Me.TxtURL.Text = "https://example.com"
        Me.ButtonNavigate.Location = New System.Drawing.Point(392, 12)
        Me.ButtonNavigate.Name = "ButtonNavigate"
        Me.ButtonNavigate.Size = New System.Drawing.Size(88, 28)
        Me.ButtonNavigate.TabIndex = 2
        Me.ButtonNavigate.Text = "Navigate"
        Me.StatusLabel.Location = New System.Drawing.Point(16, 48)
        Me.StatusLabel.Name = "StatusLabel"
        Me.StatusLabel.Size = New System.Drawing.Size(464, 24)
        Me.StatusLabel.TabIndex = 3
        Me.StatusLabel.Text = "Ready"
        Me.AxWebBrowser1.Enabled = True
        Me.AxWebBrowser1.Location = New System.Drawing.Point(16, 80)
        Me.AxWebBrowser1.Name = "AxWebBrowser1"
        Me.AxWebBrowser1.OcxState = CType(resources.GetObject("AxWebBrowser1.OcxState"), System.Windows.Forms.AxHost.State)
        Me.AxWebBrowser1.Size = New System.Drawing.Size(464, 360)
        Me.AxWebBrowser1.TabIndex = 4
        Me.AutoScaleBaseSize = New System.Drawing.Size(6, 14)
        Me.ClientSize = New System.Drawing.Size(496, 456)
        Me.Controls.Add(Me.AxWebBrowser1)
        Me.Controls.Add(Me.StatusLabel)
        Me.Controls.Add(Me.ButtonNavigate)
        Me.Controls.Add(Me.TxtURL)
        Me.Controls.Add(Me.Label1)
        Me.Name = "Form3"
        Me.Text = "Browser"
        CType(Me.AxWebBrowser1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
    End Sub

#End Region
    Private Sub Form3_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        AxWebBrowser1.Navigate(TxtURL.Text)
    End Sub

    Private Sub ButtonNavigate_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ButtonNavigate.Click
        AxWebBrowser1.Navigate(TxtURL.Text)
    End Sub

    Private Sub TxtURL_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles TxtURL.KeyPress
        If e.KeyChar = Microsoft.VisualBasic.ChrW(13) Then
            AxWebBrowser1.Navigate(TxtURL.Text)
        End If
    End Sub

    Private Sub AxWebBrowser1_NavigateComplete2(ByVal sender As Object, ByVal e As AxSHDocVw.DWebBrowserEvents2_NavigateComplete2Event) Handles AxWebBrowser1.NavigateComplete2
        TxtURL.Text = AxWebBrowser1.LocationURL
        StatusLabel.Text = AxWebBrowser1.LocationURL
    End Sub
End Class
