<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class LoginForm
    Inherits System.Windows.Forms.Form

    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.mainLayout = New System.Windows.Forms.TableLayoutPanel()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.leftLayout = New System.Windows.Forms.TableLayoutPanel()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.rightWrapper = New System.Windows.Forms.TableLayoutPanel()
        Me.formLayout = New System.Windows.Forms.TableLayoutPanel()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.txtUsername = New System.Windows.Forms.TextBox()
        Me.txtPassword = New System.Windows.Forms.Label()
        Me.TextBox2 = New System.Windows.Forms.TextBox()
        Me.forgotBtn = New System.Windows.Forms.LinkLabel()
        Me.loginBtn = New System.Windows.Forms.Button()
        Me.checkBtn = New System.Windows.Forms.CheckBox()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.mainLayout.SuspendLayout()
        Me.Panel1.SuspendLayout()
        Me.leftLayout.SuspendLayout()
        Me.Panel2.SuspendLayout()
        Me.rightWrapper.SuspendLayout()
        Me.formLayout.SuspendLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'mainLayout
        '
        Me.mainLayout.ColumnCount = 2
        Me.mainLayout.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.mainLayout.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.mainLayout.Controls.Add(Me.Panel1, 0, 0)
        Me.mainLayout.Controls.Add(Me.Panel2, 1, 0)
        Me.mainLayout.Dock = System.Windows.Forms.DockStyle.Fill
        Me.mainLayout.Location = New System.Drawing.Point(0, 0)
        Me.mainLayout.Name = "mainLayout"
        Me.mainLayout.RowCount = 1
        Me.mainLayout.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.mainLayout.Size = New System.Drawing.Size(1282, 575)
        Me.mainLayout.TabIndex = 0
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.RoyalBlue
        Me.Panel1.Controls.Add(Me.leftLayout)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel1.Location = New System.Drawing.Point(3, 3)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(635, 569)
        Me.Panel1.TabIndex = 0
        '
        'leftLayout
        '
        Me.leftLayout.ColumnCount = 1
        Me.leftLayout.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.leftLayout.Controls.Add(Me.PictureBox1, 0, 1)
        Me.leftLayout.Controls.Add(Me.Label1, 0, 2)
        Me.leftLayout.Dock = System.Windows.Forms.DockStyle.Fill
        Me.leftLayout.Location = New System.Drawing.Point(0, 0)
        Me.leftLayout.Name = "leftLayout"
        Me.leftLayout.Padding = New System.Windows.Forms.Padding(40, 30, 40, 30)
        Me.leftLayout.RowCount = 4
        Me.leftLayout.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 40.0!))
        Me.leftLayout.RowStyles.Add(New System.Windows.Forms.RowStyle())
        Me.leftLayout.RowStyles.Add(New System.Windows.Forms.RowStyle())
        Me.leftLayout.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 60.0!))
        Me.leftLayout.Size = New System.Drawing.Size(635, 569)
        Me.leftLayout.TabIndex = 0
        '
        'Label1
        '
        Me.Label1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Label1.Font = New System.Drawing.Font("Times New Roman", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.White
        Me.Label1.Location = New System.Drawing.Point(40, 314)
        Me.Label1.Margin = New System.Windows.Forms.Padding(0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(555, 128)
        Me.Label1.TabIndex = 1
        Me.Label1.Text = "Staff Attendance" & Global.Microsoft.VisualBasic.ChrW(10) & "and" & Global.Microsoft.VisualBasic.ChrW(10) & "Leave Management System"
        Me.Label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Panel2
        '
        Me.Panel2.BackColor = System.Drawing.Color.White
        Me.Panel2.Controls.Add(Me.rightWrapper)
        Me.Panel2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel2.Font = New System.Drawing.Font("Times New Roman", 20.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Panel2.Location = New System.Drawing.Point(644, 3)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(635, 569)
        Me.Panel2.TabIndex = 1
        '
        'rightWrapper
        '
        Me.rightWrapper.ColumnCount = 1
        Me.rightWrapper.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.rightWrapper.Controls.Add(Me.formLayout, 0, 1)
        Me.rightWrapper.Dock = System.Windows.Forms.DockStyle.Fill
        Me.rightWrapper.Location = New System.Drawing.Point(0, 0)
        Me.rightWrapper.Name = "rightWrapper"
        Me.rightWrapper.Padding = New System.Windows.Forms.Padding(20)
        Me.rightWrapper.RowCount = 3
        Me.rightWrapper.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.rightWrapper.RowStyles.Add(New System.Windows.Forms.RowStyle())
        Me.rightWrapper.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.rightWrapper.Size = New System.Drawing.Size(635, 569)
        Me.rightWrapper.TabIndex = 0
        '
        'formLayout
        '
        Me.formLayout.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.formLayout.AutoSize = True
        Me.formLayout.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.formLayout.ColumnCount = 1
        Me.formLayout.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.formLayout.Controls.Add(Me.Label2, 0, 0)
        Me.formLayout.Controls.Add(Me.Label3, 0, 1)
        Me.formLayout.Controls.Add(Me.Label4, 0, 2)
        Me.formLayout.Controls.Add(Me.txtUsername, 0, 3)
        Me.formLayout.Controls.Add(Me.txtPassword, 0, 4)
        Me.formLayout.Controls.Add(Me.TextBox2, 0, 5)
        Me.formLayout.Controls.Add(Me.forgotBtn, 0, 7)
        Me.formLayout.Controls.Add(Me.loginBtn, 0, 8)
        Me.formLayout.Controls.Add(Me.checkBtn, 0, 6)
        Me.formLayout.Location = New System.Drawing.Point(107, 76)
        Me.formLayout.Margin = New System.Windows.Forms.Padding(0)
        Me.formLayout.MaximumSize = New System.Drawing.Size(520, 0)
        Me.formLayout.Name = "formLayout"
        Me.formLayout.Padding = New System.Windows.Forms.Padding(10)
        Me.formLayout.RowCount = 9
        Me.formLayout.RowStyles.Add(New System.Windows.Forms.RowStyle())
        Me.formLayout.RowStyles.Add(New System.Windows.Forms.RowStyle())
        Me.formLayout.RowStyles.Add(New System.Windows.Forms.RowStyle())
        Me.formLayout.RowStyles.Add(New System.Windows.Forms.RowStyle())
        Me.formLayout.RowStyles.Add(New System.Windows.Forms.RowStyle())
        Me.formLayout.RowStyles.Add(New System.Windows.Forms.RowStyle())
        Me.formLayout.RowStyles.Add(New System.Windows.Forms.RowStyle())
        Me.formLayout.RowStyles.Add(New System.Windows.Forms.RowStyle())
        Me.formLayout.RowStyles.Add(New System.Windows.Forms.RowStyle())
        Me.formLayout.Size = New System.Drawing.Size(420, 416)
        Me.formLayout.TabIndex = 0
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(13, 10)
        Me.Label2.Margin = New System.Windows.Forms.Padding(3, 0, 3, 5)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(118, 45)
        Me.Label2.TabIndex = 0
        Me.Label2.Text = "Login"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Times New Roman", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(13, 60)
        Me.Label3.Margin = New System.Windows.Forms.Padding(3, 0, 3, 15)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(338, 22)
        Me.Label3.TabIndex = 1
        Me.Label3.Text = "wellcome,Login to Access the Dashboard"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Times New Roman", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(13, 97)
        Me.Label4.Margin = New System.Windows.Forms.Padding(3, 0, 3, 5)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(123, 26)
        Me.Label4.TabIndex = 2
        Me.Label4.Text = "Username:"
        '
        'txtUsername
        '
        Me.txtUsername.AutoSize = False
        Me.txtUsername.Dock = System.Windows.Forms.DockStyle.Fill
        Me.txtUsername.Font = New System.Drawing.Font("Times New Roman", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtUsername.Location = New System.Drawing.Point(13, 131)
        Me.txtUsername.Margin = New System.Windows.Forms.Padding(3, 3, 3, 15)
        Me.txtUsername.MinimumSize = New System.Drawing.Size(0, 45)
        Me.txtUsername.Multiline = False
        Me.txtUsername.Name = "txtUsername"
        Me.txtUsername.Size = New System.Drawing.Size(394, 45)
        Me.txtUsername.TabIndex = 3
        '
        'txtPassword
        '
        Me.txtPassword.AutoSize = True
        Me.txtPassword.Font = New System.Drawing.Font("Times New Roman", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtPassword.Location = New System.Drawing.Point(13, 191)
        Me.txtPassword.Margin = New System.Windows.Forms.Padding(3, 0, 3, 5)
        Me.txtPassword.Name = "txtPassword"
        Me.txtPassword.Size = New System.Drawing.Size(118, 26)
        Me.txtPassword.TabIndex = 2
        Me.txtPassword.Text = "Password:"
        '
        'TextBox2
        '
        Me.TextBox2.AutoSize = False
        Me.TextBox2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TextBox2.Font = New System.Drawing.Font("Times New Roman", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBox2.Location = New System.Drawing.Point(13, 225)
        Me.TextBox2.Margin = New System.Windows.Forms.Padding(3, 3, 3, 15)
        Me.TextBox2.MinimumSize = New System.Drawing.Size(0, 45)
        Me.TextBox2.Multiline = False
        Me.TextBox2.Name = "TextBox2"
        Me.TextBox2.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.TextBox2.Size = New System.Drawing.Size(394, 45)
        Me.TextBox2.TabIndex = 4
        Me.TextBox2.UseSystemPasswordChar = True
        '
        'forgotBtn
        '
        Me.forgotBtn.Anchor = System.Windows.Forms.AnchorStyles.Right
        Me.forgotBtn.AutoSize = True
        Me.forgotBtn.Font = New System.Drawing.Font("Times New Roman", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.forgotBtn.Location = New System.Drawing.Point(253, 314)
        Me.forgotBtn.Margin = New System.Windows.Forms.Padding(3, 0, 3, 15)
        Me.forgotBtn.Name = "forgotBtn"
        Me.forgotBtn.Size = New System.Drawing.Size(154, 22)
        Me.forgotBtn.TabIndex = 8
        Me.forgotBtn.TabStop = True
        Me.forgotBtn.Text = "Forgot Password?"
        '
        'loginBtn
        '
        Me.loginBtn.BackColor = System.Drawing.SystemColors.Highlight
        Me.loginBtn.Dock = System.Windows.Forms.DockStyle.Fill
        Me.loginBtn.Location = New System.Drawing.Point(13, 351)
        Me.loginBtn.Margin = New System.Windows.Forms.Padding(3, 0, 3, 0)
        Me.loginBtn.MinimumSize = New System.Drawing.Size(0, 55)
        Me.loginBtn.Name = "loginBtn"
        Me.loginBtn.Size = New System.Drawing.Size(394, 55)
        Me.loginBtn.TabIndex = 6
        Me.loginBtn.Text = "Login"
        Me.loginBtn.UseVisualStyleBackColor = False
        '
        'checkBtn
        '
        Me.checkBtn.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.checkBtn.AutoSize = True
        Me.checkBtn.Font = New System.Drawing.Font("Times New Roman", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.checkBtn.Location = New System.Drawing.Point(13, 285)
        Me.checkBtn.Margin = New System.Windows.Forms.Padding(3, 0, 3, 5)
        Me.checkBtn.Name = "checkBtn"
        Me.checkBtn.Size = New System.Drawing.Size(146, 24)
        Me.checkBtn.TabIndex = 7
        Me.checkBtn.Text = "ShowPassword"
        Me.checkBtn.UseVisualStyleBackColor = True
        '
        'PictureBox1
        '
        Me.PictureBox1.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.PictureBox1.Image = Global.StaffAttendanceLeaveSystem.My.Resources.Resources.Untitled_11
        Me.PictureBox1.Location = New System.Drawing.Point(137, 94)
        Me.PictureBox1.Margin = New System.Windows.Forms.Padding(0, 0, 0, 20)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(360, 200)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.PictureBox1.TabIndex = 0
        Me.PictureBox1.TabStop = False
        '
        'LoginForm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1282, 575)
        Me.Controls.Add(Me.mainLayout)
        Me.Name = "LoginForm"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Login Form"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.mainLayout.ResumeLayout(False)
        Me.Panel1.ResumeLayout(False)
        Me.leftLayout.ResumeLayout(False)
        Me.Panel2.ResumeLayout(False)
        Me.rightWrapper.ResumeLayout(False)
        Me.rightWrapper.PerformLayout()
        Me.formLayout.ResumeLayout(False)
        Me.formLayout.PerformLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents mainLayout As TableLayoutPanel
    Friend WithEvents Panel1 As Panel
    Friend WithEvents Panel2 As Panel
    Friend WithEvents leftLayout As TableLayoutPanel
    Friend WithEvents rightWrapper As TableLayoutPanel
    Friend WithEvents formLayout As TableLayoutPanel
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents txtUsername As TextBox
    Friend WithEvents TextBox2 As TextBox
    Friend WithEvents txtPassword As Label
    Friend WithEvents loginBtn As Button
    Friend WithEvents forgotBtn As LinkLabel
    Friend WithEvents checkBtn As CheckBox
End Class
