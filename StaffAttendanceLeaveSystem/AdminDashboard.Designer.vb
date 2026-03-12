<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class AdminDashboard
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
        Me.components = New System.ComponentModel.Container()
        Me.layoutRoot = New System.Windows.Forms.TableLayoutPanel()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.navLayout = New System.Windows.Forms.TableLayoutPanel()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.btnDashboard = New System.Windows.Forms.Button()
        Me.btnEmployee = New System.Windows.Forms.Button()
        Me.btnAttendance = New System.Windows.Forms.Button()
        Me.btnLeave = New System.Windows.Forms.Button()
        Me.btnReport = New System.Windows.Forms.Button()
        Me.btnSettings = New System.Windows.Forms.Button()
        Me.navSpacer = New System.Windows.Forms.Panel()
        Me.Button5 = New System.Windows.Forms.Button()
        Me.contentLayout = New System.Windows.Forms.TableLayoutPanel()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.headerLayout = New System.Windows.Forms.TableLayoutPanel()
        Me.ellText = New System.Windows.Forms.Label()
        Me.lblDateTime = New System.Windows.Forms.Label()
        Me.Panel3 = New System.Windows.Forms.Panel()
        Me.dateTimer = New System.Windows.Forms.Timer(Me.components)
        Me.layoutRoot.SuspendLayout()
        Me.Panel1.SuspendLayout()
        Me.navLayout.SuspendLayout()
        Me.contentLayout.SuspendLayout()
        Me.Panel2.SuspendLayout()
        Me.headerLayout.SuspendLayout()
        Me.SuspendLayout()
        '
        'layoutRoot
        '
        Me.layoutRoot.ColumnCount = 2
        Me.layoutRoot.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 280.0!))
        Me.layoutRoot.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.layoutRoot.Controls.Add(Me.Panel1, 0, 0)
        Me.layoutRoot.Controls.Add(Me.contentLayout, 1, 0)
        Me.layoutRoot.Dock = System.Windows.Forms.DockStyle.Fill
        Me.layoutRoot.Location = New System.Drawing.Point(0, 0)
        Me.layoutRoot.Name = "layoutRoot"
        Me.layoutRoot.RowCount = 1
        Me.layoutRoot.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.layoutRoot.Size = New System.Drawing.Size(1282, 675)
        Me.layoutRoot.TabIndex = 0
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(76, Byte), Integer))
        Me.Panel1.Controls.Add(Me.navLayout)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel1.Location = New System.Drawing.Point(0, 0)
        Me.Panel1.Margin = New System.Windows.Forms.Padding(0)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Padding = New System.Windows.Forms.Padding(20, 30, 20, 30)
        Me.Panel1.Size = New System.Drawing.Size(280, 675)
        Me.Panel1.TabIndex = 0
        '
        'navLayout
        '
        Me.navLayout.ColumnCount = 1
        Me.navLayout.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.navLayout.Controls.Add(Me.Label1, 0, 0)
        Me.navLayout.Controls.Add(Me.btnDashboard, 0, 1) ' New button added
        Me.navLayout.Controls.Add(Me.btnEmployee, 0, 2)
        Me.navLayout.Controls.Add(Me.btnAttendance, 0, 3)
        Me.navLayout.Controls.Add(Me.btnLeave, 0, 4)
        Me.navLayout.Controls.Add(Me.btnReport, 0, 5)
        Me.navLayout.Controls.Add(Me.btnSettings, 0, 6)
        Me.navLayout.Controls.Add(Me.navSpacer, 0, 7)
        Me.navLayout.Controls.Add(Me.Button5, 0, 8)
        Me.navLayout.Dock = System.Windows.Forms.DockStyle.Fill
        Me.navLayout.Location = New System.Drawing.Point(20, 30)
        Me.navLayout.Name = "navLayout"
        Me.navLayout.RowCount = 9
        Me.navLayout.RowStyles.Add(New System.Windows.Forms.RowStyle())
        Me.navLayout.RowStyles.Add(New System.Windows.Forms.RowStyle())
        Me.navLayout.RowStyles.Add(New System.Windows.Forms.RowStyle())
        Me.navLayout.RowStyles.Add(New System.Windows.Forms.RowStyle())
        Me.navLayout.RowStyles.Add(New System.Windows.Forms.RowStyle())
        Me.navLayout.RowStyles.Add(New System.Windows.Forms.RowStyle())
        Me.navLayout.RowStyles.Add(New System.Windows.Forms.RowStyle())
        Me.navLayout.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.navLayout.RowStyles.Add(New System.Windows.Forms.RowStyle())
        Me.navLayout.Size = New System.Drawing.Size(240, 615)
        Me.navLayout.TabIndex = 0
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Label1.Font = New System.Drawing.Font("Times New Roman", 18.0!, System.Drawing.FontStyle.Bold)
        Me.Label1.ForeColor = System.Drawing.Color.White
        Me.Label1.Location = New System.Drawing.Point(0, 0)
        Me.Label1.Margin = New System.Windows.Forms.Padding(0, 0, 0, 20)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(240, 41)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Admin Menu"
        '
        'btnDashboard
        '
        Me.btnDashboard.BackColor = System.Drawing.Color.FromArgb(CType(CType(35, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.btnDashboard.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnDashboard.Dock = System.Windows.Forms.DockStyle.Fill
        Me.btnDashboard.FlatAppearance.BorderSize = 0
        Me.btnDashboard.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(CType(CType(55, Byte), Integer), CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer))
        Me.btnDashboard.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnDashboard.Font = New System.Drawing.Font("Times New Roman", 12.0!, System.Drawing.FontStyle.Bold)
        Me.btnDashboard.ForeColor = System.Drawing.Color.White
        Me.btnDashboard.Location = New System.Drawing.Point(0, 41)
        Me.btnDashboard.Margin = New System.Windows.Forms.Padding(0, 0, 0, 10)
        Me.btnDashboard.MinimumSize = New System.Drawing.Size(0, 48)
        Me.btnDashboard.Name = "btnDashboard"
        Me.btnDashboard.Padding = New System.Windows.Forms.Padding(16, 0, 0, 0)
        Me.btnDashboard.Size = New System.Drawing.Size(240, 50)
        Me.btnDashboard.TabIndex = 1
        Me.btnDashboard.Text = "Dashboard"
        Me.btnDashboard.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnDashboard.UseVisualStyleBackColor = False
        '
        'btnEmployee
        '
        Me.btnEmployee.BackColor = System.Drawing.Color.FromArgb(CType(CType(35, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.btnEmployee.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnEmployee.Dock = System.Windows.Forms.DockStyle.Fill
        Me.btnEmployee.FlatAppearance.BorderSize = 0
        Me.btnEmployee.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(CType(CType(55, Byte), Integer), CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer))
        Me.btnEmployee.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnEmployee.Font = New System.Drawing.Font("Times New Roman", 12.0!, System.Drawing.FontStyle.Bold)
        Me.btnEmployee.ForeColor = System.Drawing.Color.White
        Me.btnEmployee.Location = New System.Drawing.Point(0, 61)
        Me.btnEmployee.Margin = New System.Windows.Forms.Padding(0, 0, 0, 10)
        Me.btnEmployee.MinimumSize = New System.Drawing.Size(0, 48)
        Me.btnEmployee.Name = "btnEmployee"
        Me.btnEmployee.Padding = New System.Windows.Forms.Padding(16, 0, 0, 0)
        Me.btnEmployee.Size = New System.Drawing.Size(240, 50)
        Me.btnEmployee.TabIndex = 2
        Me.btnEmployee.Text = "Employee"
        Me.btnEmployee.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnEmployee.UseVisualStyleBackColor = False
        '
        'btnAttendance
        '
        Me.btnAttendance.BackColor = System.Drawing.Color.FromArgb(CType(CType(35, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.btnAttendance.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnAttendance.Dock = System.Windows.Forms.DockStyle.Fill
        Me.btnAttendance.FlatAppearance.BorderSize = 0
        Me.btnAttendance.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(CType(CType(55, Byte), Integer), CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer))
        Me.btnAttendance.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnAttendance.Font = New System.Drawing.Font("Times New Roman", 12.0!, System.Drawing.FontStyle.Bold)
        Me.btnAttendance.ForeColor = System.Drawing.Color.White
        Me.btnAttendance.Location = New System.Drawing.Point(0, 121)
        Me.btnAttendance.Margin = New System.Windows.Forms.Padding(0, 0, 0, 10)
        Me.btnAttendance.MinimumSize = New System.Drawing.Size(0, 48)
        Me.btnAttendance.Name = "btnAttendance"
        Me.btnAttendance.Padding = New System.Windows.Forms.Padding(16, 0, 0, 0)
        Me.btnAttendance.Size = New System.Drawing.Size(240, 50)
        Me.btnAttendance.TabIndex = 3
        Me.btnAttendance.Text = "Attendance"
        Me.btnAttendance.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnAttendance.UseVisualStyleBackColor = False
        '
        'btnLeave
        '
        Me.btnLeave.BackColor = System.Drawing.Color.FromArgb(CType(CType(35, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.btnLeave.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnLeave.Dock = System.Windows.Forms.DockStyle.Fill
        Me.btnLeave.FlatAppearance.BorderSize = 0
        Me.btnLeave.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(CType(CType(55, Byte), Integer), CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer))
        Me.btnLeave.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnLeave.Font = New System.Drawing.Font("Times New Roman", 12.0!, System.Drawing.FontStyle.Bold)
        Me.btnLeave.ForeColor = System.Drawing.Color.White
        Me.btnLeave.Location = New System.Drawing.Point(0, 181)
        Me.btnLeave.Margin = New System.Windows.Forms.Padding(0, 0, 0, 10)
        Me.btnLeave.MinimumSize = New System.Drawing.Size(0, 48)
        Me.btnLeave.Name = "btnLeave"
        Me.btnLeave.Padding = New System.Windows.Forms.Padding(16, 0, 0, 0)
        Me.btnLeave.Size = New System.Drawing.Size(240, 50)
        Me.btnLeave.TabIndex = 4
        Me.btnLeave.Text = "Leave"
        Me.btnLeave.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnLeave.UseVisualStyleBackColor = False
        '
        'btnReport
        '
        Me.btnReport.BackColor = System.Drawing.Color.FromArgb(CType(CType(35, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.btnReport.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnReport.Dock = System.Windows.Forms.DockStyle.Fill
        Me.btnReport.FlatAppearance.BorderSize = 0
        Me.btnReport.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(CType(CType(55, Byte), Integer), CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer))
        Me.btnReport.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnReport.Font = New System.Drawing.Font("Times New Roman", 12.0!, System.Drawing.FontStyle.Bold)
        Me.btnReport.ForeColor = System.Drawing.Color.White
        Me.btnReport.Location = New System.Drawing.Point(0, 241)
        Me.btnReport.Margin = New System.Windows.Forms.Padding(0, 0, 0, 10)
        Me.btnReport.MinimumSize = New System.Drawing.Size(0, 48)
        Me.btnReport.Name = "btnReport"
        Me.btnReport.Padding = New System.Windows.Forms.Padding(16, 0, 0, 0)
        Me.btnReport.Size = New System.Drawing.Size(240, 50)
        Me.btnReport.TabIndex = 5
        Me.btnReport.Text = "Report"
        Me.btnReport.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnReport.UseVisualStyleBackColor = False

        'btnSettings

        Me.btnSettings.BackColor = System.Drawing.Color.FromArgb(CType(CType(35, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.btnSettings.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnSettings.Dock = System.Windows.Forms.DockStyle.Fill
        Me.btnSettings.FlatAppearance.BorderSize = 0
        Me.btnSettings.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(CType(CType(55, Byte), Integer), CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer))
        Me.btnSettings.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnSettings.Font = New System.Drawing.Font("Times New Roman", 12.0!, System.Drawing.FontStyle.Bold)
        Me.btnSettings.ForeColor = System.Drawing.Color.White
        Me.btnSettings.Location = New System.Drawing.Point(0, 361)
        Me.btnSettings.Margin = New System.Windows.Forms.Padding(0, 0, 0, 10)
        Me.btnSettings.MinimumSize = New System.Drawing.Size(0, 48)
        Me.btnSettings.Name = "btnSettings"
        Me.btnSettings.Padding = New System.Windows.Forms.Padding(16, 0, 0, 0)
        Me.btnSettings.Size = New System.Drawing.Size(240, 50)
        Me.btnSettings.TabIndex = 6
        Me.btnSettings.Text = "Settings"
        Me.btnSettings.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnSettings.UseVisualStyleBackColor = False
        '
        'navSpacer
        '
        Me.navSpacer.Dock = System.Windows.Forms.DockStyle.Fill
        Me.navSpacer.Location = New System.Drawing.Point(0, 301)
        Me.navSpacer.Margin = New System.Windows.Forms.Padding(0)
        Me.navSpacer.Name = "navSpacer"
        Me.navSpacer.Size = New System.Drawing.Size(240, 257)
        Me.navSpacer.TabIndex = 5
        '
        'Button5
        '
        Me.Button5.BackColor = System.Drawing.Color.FromArgb(CType(CType(211, Byte), Integer), CType(CType(47, Byte), Integer), CType(CType(47, Byte), Integer))
        Me.Button5.Cursor = System.Windows.Forms.Cursors.Hand
        Me.Button5.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Button5.FlatAppearance.BorderSize = 0
        Me.Button5.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(CType(CType(229, Byte), Integer), CType(CType(115, Byte), Integer), CType(CType(115, Byte), Integer))
        Me.Button5.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Button5.Font = New System.Drawing.Font("Times New Roman", 12.0!, System.Drawing.FontStyle.Bold)
        Me.Button5.ForeColor = System.Drawing.Color.White
        Me.Button5.Location = New System.Drawing.Point(0, 558)
        Me.Button5.Margin = New System.Windows.Forms.Padding(0)
        Me.Button5.MinimumSize = New System.Drawing.Size(0, 48)
        Me.Button5.Name = "Button5"
        Me.Button5.Padding = New System.Windows.Forms.Padding(16, 0, 0, 0)
        Me.Button5.Size = New System.Drawing.Size(240, 57)
        Me.Button5.TabIndex = 7
        Me.Button5.Text = "Logout"
        Me.Button5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Button5.UseVisualStyleBackColor = False
        '
        'contentLayout
        '
        Me.contentLayout.ColumnCount = 1
        Me.contentLayout.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.contentLayout.Controls.Add(Me.Panel2, 0, 0)
        Me.contentLayout.Controls.Add(Me.Panel3, 0, 1)
        Me.contentLayout.Dock = System.Windows.Forms.DockStyle.Fill
        Me.contentLayout.Location = New System.Drawing.Point(280, 0)
        Me.contentLayout.Margin = New System.Windows.Forms.Padding(0)
        Me.contentLayout.Name = "contentLayout"
        Me.contentLayout.RowCount = 2
        Me.contentLayout.RowStyles.Add(New System.Windows.Forms.RowStyle())
        Me.contentLayout.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.contentLayout.Size = New System.Drawing.Size(1002, 675)
        Me.contentLayout.TabIndex = 1
        '
        'Panel2
        '
        Me.Panel2.BackColor = System.Drawing.Color.FromArgb(CType(CType(248, Byte), Integer), CType(CType(250, Byte), Integer), CType(CType(252, Byte), Integer))
        Me.Panel2.Controls.Add(Me.headerLayout)
        Me.Panel2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel2.Location = New System.Drawing.Point(20, 20)
        Me.Panel2.Margin = New System.Windows.Forms.Padding(20, 20, 20, 10)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Padding = New System.Windows.Forms.Padding(30, 20, 30, 20)
        Me.Panel2.Size = New System.Drawing.Size(962, 150)
        Me.Panel2.MinimumSize = New System.Drawing.Size(0, 150)
        Me.Panel2.TabIndex = 0
        '
        'headerLayout
        '
        Me.headerLayout.ColumnCount = 2
        Me.headerLayout.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.headerLayout.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle())
        Me.headerLayout.Controls.Add(Me.ellText, 0, 0)
        Me.headerLayout.Controls.Add(Me.lblDateTime, 1, 0)
        Me.headerLayout.Dock = System.Windows.Forms.DockStyle.Fill
        Me.headerLayout.Location = New System.Drawing.Point(30, 20)
        Me.headerLayout.Name = "headerLayout"
        Me.headerLayout.RowCount = 1
        Me.headerLayout.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.headerLayout.Size = New System.Drawing.Size(902, 80)
        Me.headerLayout.TabIndex = 0
        '
        'ellText
        '
        Me.ellText.AutoSize = True
        Me.ellText.Dock = System.Windows.Forms.DockStyle.Fill
        Me.ellText.Font = New System.Drawing.Font("Times New Roman", 20.0!, System.Drawing.FontStyle.Bold)
        Me.ellText.ForeColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(76, Byte), Integer))
        Me.ellText.Location = New System.Drawing.Point(0, 0)
        Me.ellText.Margin = New System.Windows.Forms.Padding(0)
        Me.ellText.Name = "ellText"
        Me.ellText.Size = New System.Drawing.Size(711, 80)
        Me.ellText.TabIndex = 0
        Me.ellText.Text = "Welcome back, Admin"
        Me.ellText.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblDateTime
        '
        Me.lblDateTime.AutoSize = True
        Me.lblDateTime.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblDateTime.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Regular)
        Me.lblDateTime.ForeColor = System.Drawing.Color.FromArgb(CType(CType(95, Byte), Integer), CType(CType(95, Byte), Integer), CType(CType(95, Byte), Integer))
        Me.lblDateTime.Location = New System.Drawing.Point(711, 0)
        Me.lblDateTime.Margin = New System.Windows.Forms.Padding(0)
        Me.lblDateTime.Name = "lblDateTime"
        Me.lblDateTime.Size = New System.Drawing.Size(191, 80)
        Me.lblDateTime.TabIndex = 1
        Me.lblDateTime.Text = "Monday, 11 Mar 2026  10:00 AM"
        Me.lblDateTime.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'Panel3
        '
        Me.Panel3.BackColor = System.Drawing.Color.White
        Me.Panel3.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel3.Location = New System.Drawing.Point(20, 160)
        Me.Panel3.Margin = New System.Windows.Forms.Padding(20, 10, 20, 20)
        Me.Panel3.Name = "Panel3"
        Me.Panel3.Padding = New System.Windows.Forms.Padding(25)
        Me.Panel3.Size = New System.Drawing.Size(962, 495)
        Me.Panel3.TabIndex = 1
        '
        'dateTimer
        '
        Me.dateTimer.Interval = 60000
        '
        'AdminDashboard
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.WhiteSmoke
        Me.ClientSize = New System.Drawing.Size(1282, 675)
        Me.Controls.Add(Me.layoutRoot)
        Me.Name = "AdminDashboard"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Admin Dashboard"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.layoutRoot.ResumeLayout(False)
        Me.Panel1.ResumeLayout(False)
        Me.navLayout.ResumeLayout(False)
        Me.navLayout.PerformLayout()
        Me.contentLayout.ResumeLayout(False)
        Me.Panel2.ResumeLayout(False)
        Me.headerLayout.ResumeLayout(False)
        Me.headerLayout.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents layoutRoot As TableLayoutPanel
    Friend WithEvents Panel1 As Panel
    Friend WithEvents navLayout As TableLayoutPanel
    Friend WithEvents Label1 As Label
    Friend WithEvents btnDashboard As Button
    Friend WithEvents btnEmployee As Button
    Friend WithEvents btnAttendance As Button
    Friend WithEvents btnLeave As Button
    Friend WithEvents btnReport As Button
    Friend WithEvents btnSettings As Button
    Friend WithEvents navSpacer As Panel
    Friend WithEvents Button5 As Button
    Friend WithEvents contentLayout As TableLayoutPanel
    Friend WithEvents Panel2 As Panel
    Friend WithEvents headerLayout As TableLayoutPanel
    Friend WithEvents ellText As Label
    Friend WithEvents lblDateTime As Label
    Friend WithEvents Panel3 As Panel
    Friend WithEvents dateTimer As Timer
End Class
