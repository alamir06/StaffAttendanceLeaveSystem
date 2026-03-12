<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class AddEmployeeForm
    Inherits System.Windows.Forms.Form

    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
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
        Me.lblTitle = New System.Windows.Forms.Label()
        Me.contentLayout = New System.Windows.Forms.TableLayoutPanel()
        Me.leftLayout = New System.Windows.Forms.TableLayoutPanel()
        Me.lblEmployeeCode = New System.Windows.Forms.Label()
        Me.txtEmployeeCode = New System.Windows.Forms.TextBox()
        Me.lblFirstName = New System.Windows.Forms.Label()
        Me.txtFirstName = New System.Windows.Forms.TextBox()
        Me.lblLastName = New System.Windows.Forms.Label()
        Me.txtLastName = New System.Windows.Forms.TextBox()
        Me.lblEmail = New System.Windows.Forms.Label()
        Me.txtEmail = New System.Windows.Forms.TextBox()
        Me.lblPhone = New System.Windows.Forms.Label()
        Me.txtPhone = New System.Windows.Forms.TextBox()
        Me.lblHireDate = New System.Windows.Forms.Label()
        Me.dtpHireDate = New System.Windows.Forms.DateTimePicker()
        Me.rightLayout = New System.Windows.Forms.TableLayoutPanel()
        Me.lblDepartment = New System.Windows.Forms.Label()
        Me.txtDepartment = New System.Windows.Forms.TextBox()
        Me.lblPosition = New System.Windows.Forms.Label()
        Me.txtPosition = New System.Windows.Forms.TextBox()
        Me.lblSalary = New System.Windows.Forms.Label()
        Me.numSalary = New System.Windows.Forms.NumericUpDown()
        Me.lblUsername = New System.Windows.Forms.Label()
        Me.txtUsername = New System.Windows.Forms.TextBox()
        Me.lblPassword = New System.Windows.Forms.Label()
        Me.txtPassword = New System.Windows.Forms.TextBox()
        Me.lblRole = New System.Windows.Forms.Label()
        Me.cmbRole = New System.Windows.Forms.ComboBox()
        Me.chkIsActive = New System.Windows.Forms.CheckBox()
        Me.buttonLayout = New System.Windows.Forms.TableLayoutPanel()
        Me.btnReset = New System.Windows.Forms.Button()
        Me.btnSave = New System.Windows.Forms.Button()
        Me.mainLayout.SuspendLayout()
        Me.contentLayout.SuspendLayout()
        Me.leftLayout.SuspendLayout()
        Me.rightLayout.SuspendLayout()
        CType(Me.numSalary, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.buttonLayout.SuspendLayout()
        Me.SuspendLayout()
        '
        'mainLayout
        '
        Me.mainLayout.ColumnCount = 1
        Me.mainLayout.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.mainLayout.Controls.Add(Me.lblTitle, 0, 0)
        Me.mainLayout.Controls.Add(Me.contentLayout, 0, 1)
        Me.mainLayout.Controls.Add(Me.buttonLayout, 0, 2)
        Me.mainLayout.Dock = System.Windows.Forms.DockStyle.Fill
        Me.mainLayout.Location = New System.Drawing.Point(0, 0)
        Me.mainLayout.Name = "mainLayout"
        Me.mainLayout.Padding = New System.Windows.Forms.Padding(20)
        Me.mainLayout.RowCount = 3
        Me.mainLayout.RowStyles.Add(New System.Windows.Forms.RowStyle())
        Me.mainLayout.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.mainLayout.RowStyles.Add(New System.Windows.Forms.RowStyle())
        Me.mainLayout.Size = New System.Drawing.Size(820, 700)
        Me.mainLayout.TabIndex = 0
        '
        'lblTitle
        '
        Me.lblTitle.AutoSize = True
        Me.lblTitle.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblTitle.Font = New System.Drawing.Font("Times New Roman", 18.0!, System.Drawing.FontStyle.Bold)
        Me.lblTitle.Location = New System.Drawing.Point(23, 20)
        Me.lblTitle.Margin = New System.Windows.Forms.Padding(3, 0, 3, 15)
        Me.lblTitle.Name = "lblTitle"
        Me.lblTitle.Size = New System.Drawing.Size(774, 41)
        Me.lblTitle.TabIndex = 0
        Me.lblTitle.Text = "Add Employee"
        Me.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'contentLayout
        '
        Me.contentLayout.ColumnCount = 2
        Me.contentLayout.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.contentLayout.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.contentLayout.Controls.Add(Me.leftLayout, 0, 0)
        Me.contentLayout.Controls.Add(Me.rightLayout, 1, 0)
        Me.contentLayout.Dock = System.Windows.Forms.DockStyle.Fill
        Me.contentLayout.Location = New System.Drawing.Point(23, 79)
        Me.contentLayout.Name = "contentLayout"
        Me.contentLayout.RowCount = 1
        Me.contentLayout.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.contentLayout.Size = New System.Drawing.Size(774, 538)
        Me.contentLayout.TabIndex = 1
        '
        'leftLayout
        '
        Me.leftLayout.ColumnCount = 2
        Me.leftLayout.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 38.0!))
        Me.leftLayout.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 62.0!))
        Me.leftLayout.Controls.Add(Me.lblEmployeeCode, 0, 0)
        Me.leftLayout.Controls.Add(Me.txtEmployeeCode, 1, 0)
        Me.leftLayout.Controls.Add(Me.lblFirstName, 0, 1)
        Me.leftLayout.Controls.Add(Me.txtFirstName, 1, 1)
        Me.leftLayout.Controls.Add(Me.lblLastName, 0, 2)
        Me.leftLayout.Controls.Add(Me.txtLastName, 1, 2)
        Me.leftLayout.Controls.Add(Me.lblEmail, 0, 3)
        Me.leftLayout.Controls.Add(Me.txtEmail, 1, 3)
        Me.leftLayout.Controls.Add(Me.lblPhone, 0, 4)
        Me.leftLayout.Controls.Add(Me.txtPhone, 1, 4)
        Me.leftLayout.Controls.Add(Me.lblHireDate, 0, 5)
        Me.leftLayout.Controls.Add(Me.dtpHireDate, 1, 5)
        Me.leftLayout.Dock = System.Windows.Forms.DockStyle.Fill
        Me.leftLayout.Location = New System.Drawing.Point(0, 0)
        Me.leftLayout.Margin = New System.Windows.Forms.Padding(0, 0, 10, 0)
        Me.leftLayout.Name = "leftLayout"
        Me.leftLayout.RowCount = 6
        Me.leftLayout.RowStyles.Add(New System.Windows.Forms.RowStyle())
        Me.leftLayout.RowStyles.Add(New System.Windows.Forms.RowStyle())
        Me.leftLayout.RowStyles.Add(New System.Windows.Forms.RowStyle())
        Me.leftLayout.RowStyles.Add(New System.Windows.Forms.RowStyle())
        Me.leftLayout.RowStyles.Add(New System.Windows.Forms.RowStyle())
        Me.leftLayout.RowStyles.Add(New System.Windows.Forms.RowStyle())
        Me.leftLayout.Size = New System.Drawing.Size(377, 538)
        Me.leftLayout.TabIndex = 0
        '
        'lblEmployeeCode
        '
        Me.lblEmployeeCode.AutoSize = True
        Me.lblEmployeeCode.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblEmployeeCode.Font = New System.Drawing.Font("Times New Roman", 11.0!, System.Drawing.FontStyle.Bold)
        Me.lblEmployeeCode.Location = New System.Drawing.Point(3, 0)
        Me.lblEmployeeCode.Margin = New System.Windows.Forms.Padding(3, 0, 3, 10)
        Me.lblEmployeeCode.Name = "lblEmployeeCode"
        Me.lblEmployeeCode.Size = New System.Drawing.Size(138, 34)
        Me.lblEmployeeCode.TabIndex = 0
        Me.lblEmployeeCode.Text = "Code:"
        Me.lblEmployeeCode.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'txtEmployeeCode
        '
        Me.txtEmployeeCode.Dock = System.Windows.Forms.DockStyle.Fill
        Me.txtEmployeeCode.Font = New System.Drawing.Font("Times New Roman", 11.0!)
        Me.txtEmployeeCode.Location = New System.Drawing.Point(147, 3)
        Me.txtEmployeeCode.Margin = New System.Windows.Forms.Padding(3, 3, 3, 10)
        Me.txtEmployeeCode.Name = "txtEmployeeCode"
        Me.txtEmployeeCode.Size = New System.Drawing.Size(227, 34)
        Me.txtEmployeeCode.TabIndex = 1
        '
        'lblFirstName
        '
        Me.lblFirstName.AutoSize = True
        Me.lblFirstName.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblFirstName.Font = New System.Drawing.Font("Times New Roman", 11.0!, System.Drawing.FontStyle.Bold)
        Me.lblFirstName.Location = New System.Drawing.Point(3, 44)
        Me.lblFirstName.Margin = New System.Windows.Forms.Padding(3, 0, 3, 10)
        Me.lblFirstName.Name = "lblFirstName"
        Me.lblFirstName.Size = New System.Drawing.Size(138, 34)
        Me.lblFirstName.TabIndex = 2
        Me.lblFirstName.Text = "First Name:"
        Me.lblFirstName.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'txtFirstName
        '
        Me.txtFirstName.Dock = System.Windows.Forms.DockStyle.Fill
        Me.txtFirstName.Font = New System.Drawing.Font("Times New Roman", 11.0!)
        Me.txtFirstName.Location = New System.Drawing.Point(147, 47)
        Me.txtFirstName.Margin = New System.Windows.Forms.Padding(3, 3, 3, 10)
        Me.txtFirstName.Name = "txtFirstName"
        Me.txtFirstName.Size = New System.Drawing.Size(227, 34)
        Me.txtFirstName.TabIndex = 3
        '
        'lblLastName
        '
        Me.lblLastName.AutoSize = True
        Me.lblLastName.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblLastName.Font = New System.Drawing.Font("Times New Roman", 11.0!, System.Drawing.FontStyle.Bold)
        Me.lblLastName.Location = New System.Drawing.Point(3, 88)
        Me.lblLastName.Margin = New System.Windows.Forms.Padding(3, 0, 3, 10)
        Me.lblLastName.Name = "lblLastName"
        Me.lblLastName.Size = New System.Drawing.Size(138, 34)
        Me.lblLastName.TabIndex = 4
        Me.lblLastName.Text = "Last Name:"
        Me.lblLastName.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'txtLastName
        '
        Me.txtLastName.Dock = System.Windows.Forms.DockStyle.Fill
        Me.txtLastName.Font = New System.Drawing.Font("Times New Roman", 11.0!)
        Me.txtLastName.Location = New System.Drawing.Point(147, 91)
        Me.txtLastName.Margin = New System.Windows.Forms.Padding(3, 3, 3, 10)
        Me.txtLastName.Name = "txtLastName"
        Me.txtLastName.Size = New System.Drawing.Size(227, 34)
        Me.txtLastName.TabIndex = 5
        '
        'lblEmail
        '
        Me.lblEmail.AutoSize = True
        Me.lblEmail.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblEmail.Font = New System.Drawing.Font("Times New Roman", 11.0!, System.Drawing.FontStyle.Bold)
        Me.lblEmail.Location = New System.Drawing.Point(3, 132)
        Me.lblEmail.Margin = New System.Windows.Forms.Padding(3, 0, 3, 10)
        Me.lblEmail.Name = "lblEmail"
        Me.lblEmail.Size = New System.Drawing.Size(138, 34)
        Me.lblEmail.TabIndex = 6
        Me.lblEmail.Text = "Email:"
        Me.lblEmail.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'txtEmail
        '
        Me.txtEmail.Dock = System.Windows.Forms.DockStyle.Fill
        Me.txtEmail.Font = New System.Drawing.Font("Times New Roman", 11.0!)
        Me.txtEmail.Location = New System.Drawing.Point(147, 135)
        Me.txtEmail.Margin = New System.Windows.Forms.Padding(3, 3, 3, 10)
        Me.txtEmail.Name = "txtEmail"
        Me.txtEmail.Size = New System.Drawing.Size(227, 34)
        Me.txtEmail.TabIndex = 7
        '
        'lblPhone
        '
        Me.lblPhone.AutoSize = True
        Me.lblPhone.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblPhone.Font = New System.Drawing.Font("Times New Roman", 11.0!, System.Drawing.FontStyle.Bold)
        Me.lblPhone.Location = New System.Drawing.Point(3, 176)
        Me.lblPhone.Margin = New System.Windows.Forms.Padding(3, 0, 3, 10)
        Me.lblPhone.Name = "lblPhone"
        Me.lblPhone.Size = New System.Drawing.Size(138, 34)
        Me.lblPhone.TabIndex = 8
        Me.lblPhone.Text = "Phone:"
        Me.lblPhone.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'txtPhone
        '
        Me.txtPhone.Dock = System.Windows.Forms.DockStyle.Fill
        Me.txtPhone.Font = New System.Drawing.Font("Times New Roman", 11.0!)
        Me.txtPhone.Location = New System.Drawing.Point(147, 179)
        Me.txtPhone.Margin = New System.Windows.Forms.Padding(3, 3, 3, 10)
        Me.txtPhone.Name = "txtPhone"
        Me.txtPhone.Size = New System.Drawing.Size(227, 34)
        Me.txtPhone.TabIndex = 9
        '
        'lblHireDate
        '
        Me.lblHireDate.AutoSize = True
        Me.lblHireDate.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblHireDate.Font = New System.Drawing.Font("Times New Roman", 11.0!, System.Drawing.FontStyle.Bold)
        Me.lblHireDate.Location = New System.Drawing.Point(3, 220)
        Me.lblHireDate.Margin = New System.Windows.Forms.Padding(3, 0, 3, 10)
        Me.lblHireDate.Name = "lblHireDate"
        Me.lblHireDate.Size = New System.Drawing.Size(138, 34)
        Me.lblHireDate.TabIndex = 10
        Me.lblHireDate.Text = "Hire Date:"
        Me.lblHireDate.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'dtpHireDate
        '
        Me.dtpHireDate.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dtpHireDate.Font = New System.Drawing.Font("Times New Roman", 11.0!)
        Me.dtpHireDate.Location = New System.Drawing.Point(147, 223)
        Me.dtpHireDate.Name = "dtpHireDate"
        Me.dtpHireDate.Size = New System.Drawing.Size(227, 34)
        Me.dtpHireDate.TabIndex = 11
        '
        'rightLayout
        '
        Me.rightLayout.ColumnCount = 2
        Me.rightLayout.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 38.0!))
        Me.rightLayout.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 62.0!))
        Me.rightLayout.Controls.Add(Me.lblDepartment, 0, 0)
        Me.rightLayout.Controls.Add(Me.txtDepartment, 1, 0)
        Me.rightLayout.Controls.Add(Me.lblPosition, 0, 1)
        Me.rightLayout.Controls.Add(Me.txtPosition, 1, 1)
        Me.rightLayout.Controls.Add(Me.lblSalary, 0, 2)
        Me.rightLayout.Controls.Add(Me.numSalary, 1, 2)
        Me.rightLayout.Controls.Add(Me.lblUsername, 0, 3)
        Me.rightLayout.Controls.Add(Me.txtUsername, 1, 3)
        Me.rightLayout.Controls.Add(Me.lblPassword, 0, 4)
        Me.rightLayout.Controls.Add(Me.txtPassword, 1, 4)
        Me.rightLayout.Controls.Add(Me.lblRole, 0, 5)
        Me.rightLayout.Controls.Add(Me.cmbRole, 1, 5)
        Me.rightLayout.Controls.Add(Me.chkIsActive, 0, 6)
        Me.rightLayout.Dock = System.Windows.Forms.DockStyle.Fill
        Me.rightLayout.Location = New System.Drawing.Point(387, 0)
        Me.rightLayout.Margin = New System.Windows.Forms.Padding(10, 0, 0, 0)
        Me.rightLayout.Name = "rightLayout"
        Me.rightLayout.RowCount = 7
        Me.rightLayout.RowStyles.Add(New System.Windows.Forms.RowStyle())
        Me.rightLayout.RowStyles.Add(New System.Windows.Forms.RowStyle())
        Me.rightLayout.RowStyles.Add(New System.Windows.Forms.RowStyle())
        Me.rightLayout.RowStyles.Add(New System.Windows.Forms.RowStyle())
        Me.rightLayout.RowStyles.Add(New System.Windows.Forms.RowStyle())
        Me.rightLayout.RowStyles.Add(New System.Windows.Forms.RowStyle())
        Me.rightLayout.RowStyles.Add(New System.Windows.Forms.RowStyle())
        Me.rightLayout.Size = New System.Drawing.Size(387, 538)
        Me.rightLayout.TabIndex = 1
        '
        'lblDepartment
        '
        Me.lblDepartment.AutoSize = True
        Me.lblDepartment.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblDepartment.Font = New System.Drawing.Font("Times New Roman", 11.0!, System.Drawing.FontStyle.Bold)
        Me.lblDepartment.Location = New System.Drawing.Point(3, 0)
        Me.lblDepartment.Margin = New System.Windows.Forms.Padding(3, 0, 3, 10)
        Me.lblDepartment.Name = "lblDepartment"
        Me.lblDepartment.Size = New System.Drawing.Size(141, 34)
        Me.lblDepartment.TabIndex = 0
        Me.lblDepartment.Text = "Department:"
        Me.lblDepartment.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'txtDepartment
        '
        Me.txtDepartment.Dock = System.Windows.Forms.DockStyle.Fill
        Me.txtDepartment.Font = New System.Drawing.Font("Times New Roman", 11.0!)
        Me.txtDepartment.Location = New System.Drawing.Point(150, 3)
        Me.txtDepartment.Margin = New System.Windows.Forms.Padding(3, 3, 3, 10)
        Me.txtDepartment.Name = "txtDepartment"
        Me.txtDepartment.Size = New System.Drawing.Size(234, 34)
        Me.txtDepartment.TabIndex = 1
        '
        'lblPosition
        '
        Me.lblPosition.AutoSize = True
        Me.lblPosition.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblPosition.Font = New System.Drawing.Font("Times New Roman", 11.0!, System.Drawing.FontStyle.Bold)
        Me.lblPosition.Location = New System.Drawing.Point(3, 44)
        Me.lblPosition.Margin = New System.Windows.Forms.Padding(3, 0, 3, 10)
        Me.lblPosition.Name = "lblPosition"
        Me.lblPosition.Size = New System.Drawing.Size(141, 34)
        Me.lblPosition.TabIndex = 2
        Me.lblPosition.Text = "Position:"
        Me.lblPosition.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'txtPosition
        '
        Me.txtPosition.Dock = System.Windows.Forms.DockStyle.Fill
        Me.txtPosition.Font = New System.Drawing.Font("Times New Roman", 11.0!)
        Me.txtPosition.Location = New System.Drawing.Point(150, 47)
        Me.txtPosition.Margin = New System.Windows.Forms.Padding(3, 3, 3, 10)
        Me.txtPosition.Name = "txtPosition"
        Me.txtPosition.Size = New System.Drawing.Size(234, 34)
        Me.txtPosition.TabIndex = 3
        '
        'lblSalary
        '
        Me.lblSalary.AutoSize = True
        Me.lblSalary.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblSalary.Font = New System.Drawing.Font("Times New Roman", 11.0!, System.Drawing.FontStyle.Bold)
        Me.lblSalary.Location = New System.Drawing.Point(3, 88)
        Me.lblSalary.Margin = New System.Windows.Forms.Padding(3, 0, 3, 10)
        Me.lblSalary.Name = "lblSalary"
        Me.lblSalary.Size = New System.Drawing.Size(141, 34)
        Me.lblSalary.TabIndex = 4
        Me.lblSalary.Text = "Salary:"
        Me.lblSalary.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'numSalary
        '
        Me.numSalary.Dock = System.Windows.Forms.DockStyle.Fill
        Me.numSalary.Font = New System.Drawing.Font("Times New Roman", 11.0!)
        Me.numSalary.Location = New System.Drawing.Point(150, 91)
        Me.numSalary.Margin = New System.Windows.Forms.Padding(3, 3, 3, 10)
        Me.numSalary.Maximum = New Decimal(New Integer() {10000000, 0, 0, 0})
        Me.numSalary.Name = "numSalary"
        Me.numSalary.Size = New System.Drawing.Size(234, 34)
        Me.numSalary.TabIndex = 5
        '
        'lblUsername
        '
        Me.lblUsername.AutoSize = True
        Me.lblUsername.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblUsername.Font = New System.Drawing.Font("Times New Roman", 11.0!, System.Drawing.FontStyle.Bold)
        Me.lblUsername.Location = New System.Drawing.Point(3, 132)
        Me.lblUsername.Margin = New System.Windows.Forms.Padding(3, 0, 3, 10)
        Me.lblUsername.Name = "lblUsername"
        Me.lblUsername.Size = New System.Drawing.Size(141, 34)
        Me.lblUsername.TabIndex = 6
        Me.lblUsername.Text = "Username:"
        Me.lblUsername.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'txtUsername
        '
        Me.txtUsername.Dock = System.Windows.Forms.DockStyle.Fill
        Me.txtUsername.Font = New System.Drawing.Font("Times New Roman", 11.0!)
        Me.txtUsername.Location = New System.Drawing.Point(150, 135)
        Me.txtUsername.Margin = New System.Windows.Forms.Padding(3, 3, 3, 10)
        Me.txtUsername.Name = "txtUsername"
        Me.txtUsername.Size = New System.Drawing.Size(234, 34)
        Me.txtUsername.TabIndex = 7
        '
        'lblPassword
        '
        Me.lblPassword.AutoSize = True
        Me.lblPassword.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblPassword.Font = New System.Drawing.Font("Times New Roman", 11.0!, System.Drawing.FontStyle.Bold)
        Me.lblPassword.Location = New System.Drawing.Point(3, 176)
        Me.lblPassword.Margin = New System.Windows.Forms.Padding(3, 0, 3, 10)
        Me.lblPassword.Name = "lblPassword"
        Me.lblPassword.Size = New System.Drawing.Size(141, 34)
        Me.lblPassword.TabIndex = 8
        Me.lblPassword.Text = "Password:"
        Me.lblPassword.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'txtPassword
        '
        Me.txtPassword.Dock = System.Windows.Forms.DockStyle.Fill
        Me.txtPassword.Font = New System.Drawing.Font("Times New Roman", 11.0!)
        Me.txtPassword.Location = New System.Drawing.Point(150, 179)
        Me.txtPassword.Margin = New System.Windows.Forms.Padding(3, 3, 3, 10)
        Me.txtPassword.Name = "txtPassword"
        Me.txtPassword.Size = New System.Drawing.Size(234, 34)
        Me.txtPassword.TabIndex = 9
        '
        'lblRole
        '
        Me.lblRole.AutoSize = True
        Me.lblRole.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblRole.Font = New System.Drawing.Font("Times New Roman", 11.0!, System.Drawing.FontStyle.Bold)
        Me.lblRole.Location = New System.Drawing.Point(3, 220)
        Me.lblRole.Margin = New System.Windows.Forms.Padding(3, 0, 3, 10)
        Me.lblRole.Name = "lblRole"
        Me.lblRole.Size = New System.Drawing.Size(141, 34)
        Me.lblRole.TabIndex = 10
        Me.lblRole.Text = "Role:"
        Me.lblRole.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'cmbRole
        '
        Me.cmbRole.Dock = System.Windows.Forms.DockStyle.Fill
        Me.cmbRole.Font = New System.Drawing.Font("Times New Roman", 11.0!)
        Me.cmbRole.FormattingEnabled = True
        Me.cmbRole.Location = New System.Drawing.Point(150, 223)
        Me.cmbRole.Margin = New System.Windows.Forms.Padding(3, 3, 3, 10)
        Me.cmbRole.Name = "cmbRole"
        Me.cmbRole.Size = New System.Drawing.Size(234, 34)
        Me.cmbRole.TabIndex = 11
        '
        'chkIsActive
        '
        Me.chkIsActive.AutoSize = True
        Me.rightLayout.SetColumnSpan(Me.chkIsActive, 2)
        Me.chkIsActive.Font = New System.Drawing.Font("Times New Roman", 11.0!)
        Me.chkIsActive.Location = New System.Drawing.Point(3, 267)
        Me.chkIsActive.Margin = New System.Windows.Forms.Padding(3, 0, 3, 0)
        Me.chkIsActive.Name = "chkIsActive"
        Me.chkIsActive.Padding = New System.Windows.Forms.Padding(3, 8, 0, 0)
        Me.chkIsActive.Size = New System.Drawing.Size(137, 36)
        Me.chkIsActive.TabIndex = 12
        Me.chkIsActive.Text = "Is Active"
        Me.chkIsActive.UseVisualStyleBackColor = True
        '
        'buttonLayout
        '
        Me.buttonLayout.ColumnCount = 2
        Me.buttonLayout.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.buttonLayout.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.buttonLayout.Controls.Add(Me.btnReset, 0, 0)
        Me.buttonLayout.Controls.Add(Me.btnSave, 1, 0)
        Me.buttonLayout.Dock = System.Windows.Forms.DockStyle.Fill
        Me.buttonLayout.Location = New System.Drawing.Point(23, 637)
        Me.buttonLayout.Margin = New System.Windows.Forms.Padding(3, 20, 3, 0)
        Me.buttonLayout.Name = "buttonLayout"
        Me.buttonLayout.RowCount = 1
        Me.buttonLayout.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.buttonLayout.Size = New System.Drawing.Size(774, 43)
        Me.buttonLayout.TabIndex = 2
        '
        'btnReset
        '
        Me.btnReset.BackColor = System.Drawing.Color.Gainsboro
        Me.btnReset.Dock = System.Windows.Forms.DockStyle.Fill
        Me.btnReset.FlatAppearance.BorderSize = 0
        Me.btnReset.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnReset.Font = New System.Drawing.Font("Times New Roman", 11.0!)
        Me.btnReset.Location = New System.Drawing.Point(3, 3)
        Me.btnReset.Name = "btnReset"
        Me.btnReset.Size = New System.Drawing.Size(381, 37)
        Me.btnReset.TabIndex = 0
        Me.btnReset.Text = "Reset"
        Me.btnReset.UseVisualStyleBackColor = False
        '
        'btnSave
        '
        Me.btnSave.BackColor = System.Drawing.SystemColors.Highlight
        Me.btnSave.Dock = System.Windows.Forms.DockStyle.Fill
        Me.btnSave.FlatAppearance.BorderSize = 0
        Me.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnSave.Font = New System.Drawing.Font("Times New Roman", 11.0!, System.Drawing.FontStyle.Bold)
        Me.btnSave.ForeColor = System.Drawing.Color.White
        Me.btnSave.Location = New System.Drawing.Point(390, 3)
        Me.btnSave.Name = "btnSave"
        Me.btnSave.Size = New System.Drawing.Size(381, 37)
        Me.btnSave.TabIndex = 1
        Me.btnSave.Text = "Save"
        Me.btnSave.UseVisualStyleBackColor = False
        '
        'AddEmployeeForm
        '
        Me.AcceptButton = Me.btnSave
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(820, 700)
        Me.Controls.Add(Me.mainLayout)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "AddEmployeeForm"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "Employee"
        Me.mainLayout.ResumeLayout(False)
        Me.mainLayout.PerformLayout()
        Me.contentLayout.ResumeLayout(False)
        Me.leftLayout.ResumeLayout(False)
        Me.leftLayout.PerformLayout()
        Me.rightLayout.ResumeLayout(False)
        Me.rightLayout.PerformLayout()
        CType(Me.numSalary, System.ComponentModel.ISupportInitialize).EndInit()
        Me.buttonLayout.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents mainLayout As TableLayoutPanel
    Friend WithEvents lblTitle As Label
    Friend WithEvents contentLayout As TableLayoutPanel
    Friend WithEvents leftLayout As TableLayoutPanel
    Friend WithEvents rightLayout As TableLayoutPanel
    Friend WithEvents lblEmployeeCode As Label
    Friend WithEvents txtEmployeeCode As TextBox
    Friend WithEvents lblFirstName As Label
    Friend WithEvents txtFirstName As TextBox
    Friend WithEvents lblLastName As Label
    Friend WithEvents txtLastName As TextBox
    Friend WithEvents lblEmail As Label
    Friend WithEvents txtEmail As TextBox
    Friend WithEvents lblPhone As Label
    Friend WithEvents txtPhone As TextBox
    Friend WithEvents lblHireDate As Label
    Friend WithEvents dtpHireDate As DateTimePicker
    Friend WithEvents lblDepartment As Label
    Friend WithEvents txtDepartment As TextBox
    Friend WithEvents lblPosition As Label
    Friend WithEvents txtPosition As TextBox
    Friend WithEvents lblSalary As Label
    Friend WithEvents numSalary As NumericUpDown
    Friend WithEvents lblUsername As Label
    Friend WithEvents txtUsername As TextBox
    Friend WithEvents lblPassword As Label
    Friend WithEvents txtPassword As TextBox
    Friend WithEvents lblRole As Label
    Friend WithEvents cmbRole As ComboBox
    Friend WithEvents chkIsActive As CheckBox
    Friend WithEvents buttonLayout As TableLayoutPanel
    Friend WithEvents btnReset As Button
    Friend WithEvents btnSave As Button
End Class
