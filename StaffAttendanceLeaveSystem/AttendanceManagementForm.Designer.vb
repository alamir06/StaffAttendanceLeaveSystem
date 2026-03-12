<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class AttendanceManagementForm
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
        Me.components = New System.ComponentModel.Container()
        Me.layoutRoot = New System.Windows.Forms.TableLayoutPanel()
        Me.filterPanel = New System.Windows.Forms.Panel()
        Me.chkDateRange = New System.Windows.Forms.CheckBox()
        Me.btnReset = New System.Windows.Forms.Button()
        Me.btnSearch = New System.Windows.Forms.Button()
        Me.dtpTo = New System.Windows.Forms.DateTimePicker()
        Me.lblTo = New System.Windows.Forms.Label()
        Me.dtpFrom = New System.Windows.Forms.DateTimePicker()
        Me.lblFrom = New System.Windows.Forms.Label()
        Me.txtSearch = New System.Windows.Forms.TextBox()
        Me.lblSearch = New System.Windows.Forms.Label()
        Me.summaryPanel = New System.Windows.Forms.FlowLayoutPanel()
        Me.cardTotal = New System.Windows.Forms.Panel()
        Me.lblTotalValue = New System.Windows.Forms.Label()
        Me.lblTotalTitle = New System.Windows.Forms.Label()
        Me.cardPresent = New System.Windows.Forms.Panel()
        Me.lblPresentValue = New System.Windows.Forms.Label()
        Me.lblPresentTitle = New System.Windows.Forms.Label()
        Me.cardOther = New System.Windows.Forms.Panel()
        Me.lblOtherValue = New System.Windows.Forms.Label()
        Me.lblOtherTitle = New System.Windows.Forms.Label()
        Me.gridAttendance = New System.Windows.Forms.DataGridView()
        Me.attendanceBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.formPanel = New System.Windows.Forms.Panel()
        Me.formLayout = New System.Windows.Forms.TableLayoutPanel()
        Me.lblEmployee = New System.Windows.Forms.Label()
        Me.cmbEmployee = New System.Windows.Forms.ComboBox()
        Me.lblRecordDate = New System.Windows.Forms.Label()
        Me.dtpRecordDate = New System.Windows.Forms.DateTimePicker()
        Me.lblCheckIn = New System.Windows.Forms.Label()
        Me.dtpCheckIn = New System.Windows.Forms.DateTimePicker()
        Me.lblCheckOut = New System.Windows.Forms.Label()
        Me.dtpCheckOut = New System.Windows.Forms.DateTimePicker()
        Me.lblStatus = New System.Windows.Forms.Label()
        Me.cmbStatus = New System.Windows.Forms.ComboBox()
        Me.lblNotes = New System.Windows.Forms.Label()
        Me.txtNotes = New System.Windows.Forms.TextBox()
        Me.panelButtons = New System.Windows.Forms.Panel()
        Me.btnClearForm = New System.Windows.Forms.Button()
        Me.btnSaveAttendance = New System.Windows.Forms.Button()
        Me.lblFormStatus = New System.Windows.Forms.Label()
        Me.layoutRoot.SuspendLayout()
        Me.filterPanel.SuspendLayout()
        Me.summaryPanel.SuspendLayout()
        Me.cardTotal.SuspendLayout()
        Me.cardPresent.SuspendLayout()
        Me.cardOther.SuspendLayout()
        CType(Me.gridAttendance, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.attendanceBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.formPanel.SuspendLayout()
        Me.formLayout.SuspendLayout()
        Me.panelButtons.SuspendLayout()
        Me.SuspendLayout()
        '
        'layoutRoot
        '
        Me.layoutRoot.ColumnCount = 1
        Me.layoutRoot.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.layoutRoot.Controls.Add(Me.filterPanel, 0, 0)
        Me.layoutRoot.Controls.Add(Me.summaryPanel, 0, 1)
        Me.layoutRoot.Controls.Add(Me.gridAttendance, 0, 2)
        Me.layoutRoot.Controls.Add(Me.formPanel, 0, 3)
        Me.layoutRoot.Dock = System.Windows.Forms.DockStyle.Fill
        Me.layoutRoot.Location = New System.Drawing.Point(0, 0)
        Me.layoutRoot.Name = "layoutRoot"
        Me.layoutRoot.RowCount = 4
        Me.layoutRoot.RowStyles.Add(New System.Windows.Forms.RowStyle())
        Me.layoutRoot.RowStyles.Add(New System.Windows.Forms.RowStyle())
        Me.layoutRoot.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.layoutRoot.RowStyles.Add(New System.Windows.Forms.RowStyle())
        Me.layoutRoot.Size = New System.Drawing.Size(1100, 720)
        Me.layoutRoot.TabIndex = 0
        '
        'filterPanel
        '
        Me.filterPanel.BackColor = System.Drawing.Color.White
        Me.filterPanel.Controls.Add(Me.chkDateRange)
        Me.filterPanel.Controls.Add(Me.btnReset)
        Me.filterPanel.Controls.Add(Me.btnSearch)
        Me.filterPanel.Controls.Add(Me.dtpTo)
        Me.filterPanel.Controls.Add(Me.lblTo)
        Me.filterPanel.Controls.Add(Me.dtpFrom)
        Me.filterPanel.Controls.Add(Me.lblFrom)
        Me.filterPanel.Controls.Add(Me.txtSearch)
        Me.filterPanel.Controls.Add(Me.lblSearch)
        Me.filterPanel.Dock = System.Windows.Forms.DockStyle.Fill
        Me.filterPanel.Location = New System.Drawing.Point(15, 15)
        Me.filterPanel.Margin = New System.Windows.Forms.Padding(15, 15, 15, 10)
        Me.filterPanel.Name = "filterPanel"
        Me.filterPanel.Padding = New System.Windows.Forms.Padding(20)
        Me.filterPanel.Size = New System.Drawing.Size(1070, 110)
        Me.filterPanel.TabIndex = 0
        '
        'chkDateRange
        '
        Me.chkDateRange.AutoSize = True
        Me.chkDateRange.Location = New System.Drawing.Point(24, 72)
        Me.chkDateRange.Name = "chkDateRange"
        Me.chkDateRange.Size = New System.Drawing.Size(167, 24)
        Me.chkDateRange.TabIndex = 4
        Me.chkDateRange.Text = "Use date range filter"
        Me.chkDateRange.UseVisualStyleBackColor = True
        '
        'btnReset
        '
        Me.btnReset.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.btnReset.BackColor = System.Drawing.Color.WhiteSmoke
        Me.btnReset.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnReset.Location = New System.Drawing.Point(944, 30)
        Me.btnReset.Name = "btnReset"
        Me.btnReset.Size = New System.Drawing.Size(100, 36)
        Me.btnReset.TabIndex = 7
        Me.btnReset.Text = "Reset"
        Me.btnReset.UseVisualStyleBackColor = False
        '
        'btnSearch
        '
        Me.btnSearch.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.btnSearch.BackColor = System.Drawing.Color.FromArgb(35, 74, 128)
        Me.btnSearch.FlatAppearance.BorderSize = 0
        Me.btnSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnSearch.ForeColor = System.Drawing.Color.White
        Me.btnSearch.Location = New System.Drawing.Point(830, 30)
        Me.btnSearch.Name = "btnSearch"
        Me.btnSearch.Size = New System.Drawing.Size(108, 36)
        Me.btnSearch.TabIndex = 6
        Me.btnSearch.Text = "Apply"
        Me.btnSearch.UseVisualStyleBackColor = False
        '
        'dtpTo
        '
        Me.dtpTo.Enabled = False
        Me.dtpTo.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.dtpTo.Location = New System.Drawing.Point(648, 34)
        Me.dtpTo.Name = "dtpTo"
        Me.dtpTo.Size = New System.Drawing.Size(160, 26)
        Me.dtpTo.TabIndex = 5
        '
        'lblTo
        '
        Me.lblTo.AutoSize = True
        Me.lblTo.Location = New System.Drawing.Point(606, 38)
        Me.lblTo.Name = "lblTo"
        Me.lblTo.Size = New System.Drawing.Size(31, 20)
        Me.lblTo.TabIndex = 5
        Me.lblTo.Text = "To"
        '
        'dtpFrom
        '
        Me.dtpFrom.Enabled = False
        Me.dtpFrom.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.dtpFrom.Location = New System.Drawing.Point(420, 34)
        Me.dtpFrom.Name = "dtpFrom"
        Me.dtpFrom.Size = New System.Drawing.Size(160, 26)
        Me.dtpFrom.TabIndex = 4
        '
        'lblFrom
        '
        Me.lblFrom.AutoSize = True
        Me.lblFrom.Location = New System.Drawing.Point(368, 38)
        Me.lblFrom.Name = "lblFrom"
        Me.lblFrom.Size = New System.Drawing.Size(46, 20)
        Me.lblFrom.TabIndex = 3
        Me.lblFrom.Text = "From"
        '
        'txtSearch
        '
        Me.txtSearch.Location = New System.Drawing.Point(90, 34)
        Me.txtSearch.Name = "txtSearch"
        Me.txtSearch.Size = New System.Drawing.Size(250, 26)
        Me.txtSearch.TabIndex = 2
        '
        'lblSearch
        '
        Me.lblSearch.AutoSize = True
        Me.lblSearch.Location = New System.Drawing.Point(21, 38)
        Me.lblSearch.Name = "lblSearch"
        Me.lblSearch.Size = New System.Drawing.Size(63, 20)
        Me.lblSearch.TabIndex = 0
        Me.lblSearch.Text = "Search"
        '
        'summaryPanel
        '
        Me.summaryPanel.AutoSize = True
        Me.summaryPanel.Controls.Add(Me.cardTotal)
        Me.summaryPanel.Controls.Add(Me.cardPresent)
        Me.summaryPanel.Controls.Add(Me.cardOther)
        Me.summaryPanel.Dock = System.Windows.Forms.DockStyle.Fill
        Me.summaryPanel.Location = New System.Drawing.Point(15, 135)
        Me.summaryPanel.Margin = New System.Windows.Forms.Padding(15, 0, 15, 10)
        Me.summaryPanel.Name = "summaryPanel"
        Me.summaryPanel.Size = New System.Drawing.Size(1070, 140)
        Me.summaryPanel.TabIndex = 1
        '
        'cardTotal
        '
        Me.cardTotal.BackColor = System.Drawing.Color.FromArgb(26, 95, 180)
        Me.cardTotal.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.cardTotal.Controls.Add(Me.lblTotalValue)
        Me.cardTotal.Controls.Add(Me.lblTotalTitle)
        Me.cardTotal.Location = New System.Drawing.Point(0, 0)
        Me.cardTotal.Margin = New System.Windows.Forms.Padding(0, 0, 15, 0)
        Me.cardTotal.Name = "cardTotal"
        Me.cardTotal.Padding = New System.Windows.Forms.Padding(20)
        Me.cardTotal.Size = New System.Drawing.Size(200, 140)
        Me.cardTotal.TabIndex = 0
        '
        'lblTotalValue
        '
        Me.lblTotalValue.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblTotalValue.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Bold)
        Me.lblTotalValue.ForeColor = System.Drawing.Color.White
        Me.lblTotalValue.Location = New System.Drawing.Point(20, 62)
        Me.lblTotalValue.Name = "lblTotalValue"
        Me.lblTotalValue.Size = New System.Drawing.Size(158, 56)
        Me.lblTotalValue.TabIndex = 1
        Me.lblTotalValue.Text = "0"
        Me.lblTotalValue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblTotalTitle
        '
        Me.lblTotalTitle.AutoSize = True
        Me.lblTotalTitle.Dock = System.Windows.Forms.DockStyle.Top
        Me.lblTotalTitle.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.lblTotalTitle.ForeColor = System.Drawing.Color.White
        Me.lblTotalTitle.Location = New System.Drawing.Point(20, 20)
        Me.lblTotalTitle.Name = "lblTotalTitle"
        Me.lblTotalTitle.Size = New System.Drawing.Size(129, 25)
        Me.lblTotalTitle.TabIndex = 0
        Me.lblTotalTitle.Text = "Total Records"
        '
        'cardPresent
        '
        Me.cardPresent.BackColor = System.Drawing.Color.FromArgb(46, 125, 50)
        Me.cardPresent.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.cardPresent.Controls.Add(Me.lblPresentValue)
        Me.cardPresent.Controls.Add(Me.lblPresentTitle)
        Me.cardPresent.Location = New System.Drawing.Point(215, 0)
        Me.cardPresent.Margin = New System.Windows.Forms.Padding(0, 0, 15, 0)
        Me.cardPresent.Name = "cardPresent"
        Me.cardPresent.Padding = New System.Windows.Forms.Padding(20)
        Me.cardPresent.Size = New System.Drawing.Size(200, 140)
        Me.cardPresent.TabIndex = 1
        '
        'lblPresentValue
        '
        Me.lblPresentValue.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblPresentValue.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Bold)
        Me.lblPresentValue.ForeColor = System.Drawing.Color.White
        Me.lblPresentValue.Location = New System.Drawing.Point(20, 62)
        Me.lblPresentValue.Name = "lblPresentValue"
        Me.lblPresentValue.Size = New System.Drawing.Size(158, 56)
        Me.lblPresentValue.TabIndex = 1
        Me.lblPresentValue.Text = "0"
        Me.lblPresentValue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblPresentTitle
        '
        Me.lblPresentTitle.AutoSize = True
        Me.lblPresentTitle.Dock = System.Windows.Forms.DockStyle.Top
        Me.lblPresentTitle.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.lblPresentTitle.ForeColor = System.Drawing.Color.White
        Me.lblPresentTitle.Location = New System.Drawing.Point(20, 20)
        Me.lblPresentTitle.Name = "lblPresentTitle"
        Me.lblPresentTitle.Size = New System.Drawing.Size(129, 25)
        Me.lblPresentTitle.TabIndex = 0
        Me.lblPresentTitle.Text = "Present Days"
        '
        'cardOther
        '
        Me.cardOther.BackColor = System.Drawing.Color.FromArgb(123, 31, 162)
        Me.cardOther.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.cardOther.Controls.Add(Me.lblOtherValue)
        Me.cardOther.Controls.Add(Me.lblOtherTitle)
        Me.cardOther.Location = New System.Drawing.Point(430, 0)
        Me.cardOther.Margin = New System.Windows.Forms.Padding(0, 0, 15, 0)
        Me.cardOther.Name = "cardOther"
        Me.cardOther.Padding = New System.Windows.Forms.Padding(20)
        Me.cardOther.Size = New System.Drawing.Size(200, 140)
        Me.cardOther.TabIndex = 2
        '
        'lblOtherValue
        '
        Me.lblOtherValue.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblOtherValue.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Bold)
        Me.lblOtherValue.ForeColor = System.Drawing.Color.White
        Me.lblOtherValue.Location = New System.Drawing.Point(20, 62)
        Me.lblOtherValue.Name = "lblOtherValue"
        Me.lblOtherValue.Size = New System.Drawing.Size(158, 56)
        Me.lblOtherValue.TabIndex = 1
        Me.lblOtherValue.Text = "0"
        Me.lblOtherValue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblOtherTitle
        '
        Me.lblOtherTitle.AutoSize = True
        Me.lblOtherTitle.Dock = System.Windows.Forms.DockStyle.Top
        Me.lblOtherTitle.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.lblOtherTitle.ForeColor = System.Drawing.Color.White
        Me.lblOtherTitle.Location = New System.Drawing.Point(20, 20)
        Me.lblOtherTitle.Name = "lblOtherTitle"
        Me.lblOtherTitle.Size = New System.Drawing.Size(119, 25)
        Me.lblOtherTitle.TabIndex = 0
        Me.lblOtherTitle.Text = "Other Status"
        '
        'gridAttendance
        '
        Me.gridAttendance.AllowUserToAddRows = False
        Me.gridAttendance.AllowUserToDeleteRows = False
        Me.gridAttendance.AutoGenerateColumns = False
        Me.gridAttendance.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.gridAttendance.BackgroundColor = System.Drawing.Color.White
        Me.gridAttendance.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.gridAttendance.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.gridAttendance.DataSource = Me.attendanceBindingSource
        Me.gridAttendance.Dock = System.Windows.Forms.DockStyle.Fill
        Me.gridAttendance.Location = New System.Drawing.Point(15, 285)
        Me.gridAttendance.Margin = New System.Windows.Forms.Padding(15, 0, 15, 10)
        Me.gridAttendance.MultiSelect = False
        Me.gridAttendance.Name = "gridAttendance"
        Me.gridAttendance.ReadOnly = True
        Me.gridAttendance.RowHeadersVisible = False
        Me.gridAttendance.RowTemplate.Height = 28
        Me.gridAttendance.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.gridAttendance.Size = New System.Drawing.Size(1070, 325)
        Me.gridAttendance.TabIndex = 2
        '
        'formPanel
        '
        Me.formPanel.BackColor = System.Drawing.Color.White
        Me.formPanel.AutoSize = True
        Me.formPanel.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.formPanel.Controls.Add(Me.formLayout)
        Me.formPanel.Dock = System.Windows.Forms.DockStyle.Fill
        Me.formPanel.Location = New System.Drawing.Point(15, 620)
        Me.formPanel.Margin = New System.Windows.Forms.Padding(15, 0, 15, 15)
        Me.formPanel.Name = "formPanel"
        Me.formPanel.Padding = New System.Windows.Forms.Padding(20)
        Me.formPanel.MinimumSize = New System.Drawing.Size(0, 180)
        Me.formPanel.Size = New System.Drawing.Size(1070, 85)
        Me.formPanel.TabIndex = 3
        '
        'formLayout
        '
        Me.formLayout.ColumnCount = 4
        Me.formLayout.AutoSize = True
        Me.formLayout.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.formLayout.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle())
        Me.formLayout.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 35.0!))
        Me.formLayout.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle())
        Me.formLayout.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 65.0!))
        Me.formLayout.Controls.Add(Me.lblEmployee, 0, 0)
        Me.formLayout.Controls.Add(Me.cmbEmployee, 1, 0)
        Me.formLayout.Controls.Add(Me.lblRecordDate, 0, 1)
        Me.formLayout.Controls.Add(Me.dtpRecordDate, 1, 1)
        Me.formLayout.Controls.Add(Me.lblCheckIn, 0, 2)
        Me.formLayout.Controls.Add(Me.dtpCheckIn, 1, 2)
        Me.formLayout.Controls.Add(Me.lblCheckOut, 2, 2)
        Me.formLayout.Controls.Add(Me.dtpCheckOut, 3, 2)
        Me.formLayout.Controls.Add(Me.lblStatus, 2, 0)
        Me.formLayout.Controls.Add(Me.cmbStatus, 3, 0)
        Me.formLayout.Controls.Add(Me.lblNotes, 2, 1)
        Me.formLayout.Controls.Add(Me.txtNotes, 3, 1)
        Me.formLayout.Controls.Add(Me.panelButtons, 0, 3)
        Me.formLayout.Controls.Add(Me.lblFormStatus, 2, 3)
        Me.formLayout.Dock = System.Windows.Forms.DockStyle.Fill
        Me.formLayout.Location = New System.Drawing.Point(20, 20)
        Me.formLayout.Name = "formLayout"
        Me.formLayout.RowCount = 4
        Me.formLayout.RowStyles.Add(New System.Windows.Forms.RowStyle())
        Me.formLayout.RowStyles.Add(New System.Windows.Forms.RowStyle())
        Me.formLayout.RowStyles.Add(New System.Windows.Forms.RowStyle())
        Me.formLayout.RowStyles.Add(New System.Windows.Forms.RowStyle())
        Me.formLayout.Size = New System.Drawing.Size(1030, 45)
        Me.formLayout.TabIndex = 0
        '
        'lblEmployee
        '
        Me.lblEmployee.AutoSize = True
        Me.lblEmployee.Location = New System.Drawing.Point(3, 0)
        Me.lblEmployee.Name = "lblEmployee"
        Me.lblEmployee.Padding = New System.Windows.Forms.Padding(0, 6, 0, 6)
        Me.lblEmployee.Size = New System.Drawing.Size(79, 32)
        Me.lblEmployee.TabIndex = 0
        Me.lblEmployee.Text = "Employee"
        '
        'cmbEmployee
        '
        Me.cmbEmployee.DisplayMember = "FullName"
        Me.cmbEmployee.Dock = System.Windows.Forms.DockStyle.Fill
        Me.cmbEmployee.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDown
        Me.cmbEmployee.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cmbEmployee.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cmbEmployee.FormattingEnabled = True
        Me.cmbEmployee.IntegralHeight = False
        Me.cmbEmployee.DropDownHeight = 200
        Me.cmbEmployee.Location = New System.Drawing.Point(88, 3)
        Me.cmbEmployee.Name = "cmbEmployee"
        Me.cmbEmployee.Size = New System.Drawing.Size(263, 28)
        Me.cmbEmployee.TabIndex = 8
        Me.cmbEmployee.ValueMember = "EmployeeID"
        '
        'lblRecordDate
        '
        Me.lblRecordDate.AutoSize = True
        Me.lblRecordDate.Location = New System.Drawing.Point(3, 34)
        Me.lblRecordDate.Name = "lblRecordDate"
        Me.lblRecordDate.Padding = New System.Windows.Forms.Padding(0, 6, 0, 6)
        Me.lblRecordDate.Size = New System.Drawing.Size(97, 32)
        Me.lblRecordDate.TabIndex = 2
        Me.lblRecordDate.Text = "Record Date"
        '
        'dtpRecordDate
        '
        Me.dtpRecordDate.Dock = System.Windows.Forms.DockStyle.Left
        Me.dtpRecordDate.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.dtpRecordDate.Location = New System.Drawing.Point(88, 37)
        Me.dtpRecordDate.Name = "dtpRecordDate"
        Me.dtpRecordDate.Size = New System.Drawing.Size(150, 26)
        Me.dtpRecordDate.TabIndex = 9
        '
        'lblCheckIn
        '
        Me.lblCheckIn.AutoSize = True
        Me.lblCheckIn.Location = New System.Drawing.Point(3, 66)
        Me.lblCheckIn.Name = "lblCheckIn"
        Me.lblCheckIn.Padding = New System.Windows.Forms.Padding(0, 6, 0, 6)
        Me.lblCheckIn.Size = New System.Drawing.Size(70, 32)
        Me.lblCheckIn.TabIndex = 4
        Me.lblCheckIn.Text = "Check In"
        '
        'dtpCheckIn
        '
        Me.dtpCheckIn.CustomFormat = "hh:mm tt"
        Me.dtpCheckIn.Dock = System.Windows.Forms.DockStyle.Left
        Me.dtpCheckIn.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpCheckIn.Location = New System.Drawing.Point(88, 69)
        Me.dtpCheckIn.Name = "dtpCheckIn"
        Me.dtpCheckIn.ShowCheckBox = True
        Me.dtpCheckIn.Size = New System.Drawing.Size(150, 26)
        Me.dtpCheckIn.TabIndex = 10
        '
        'lblCheckOut
        '
        Me.lblCheckOut.AutoSize = True
        Me.lblCheckOut.Location = New System.Drawing.Point(357, 66)
        Me.lblCheckOut.Name = "lblCheckOut"
        Me.lblCheckOut.Padding = New System.Windows.Forms.Padding(0, 6, 0, 6)
        Me.lblCheckOut.Size = New System.Drawing.Size(82, 32)
        Me.lblCheckOut.TabIndex = 5
        Me.lblCheckOut.Text = "Check Out"
        '
        'dtpCheckOut
        '
        Me.dtpCheckOut.CustomFormat = "hh:mm tt"
        Me.dtpCheckOut.Dock = System.Windows.Forms.DockStyle.Left
        Me.dtpCheckOut.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpCheckOut.Location = New System.Drawing.Point(445, 69)
        Me.dtpCheckOut.Name = "dtpCheckOut"
        Me.dtpCheckOut.ShowCheckBox = True
        Me.dtpCheckOut.Size = New System.Drawing.Size(150, 26)
        Me.dtpCheckOut.TabIndex = 11
        '
        'lblStatus
        '
        Me.lblStatus.AutoSize = True
        Me.lblStatus.Location = New System.Drawing.Point(357, 0)
        Me.lblStatus.Name = "lblStatus"
        Me.lblStatus.Padding = New System.Windows.Forms.Padding(0, 6, 0, 6)
        Me.lblStatus.Size = New System.Drawing.Size(57, 32)
        Me.lblStatus.TabIndex = 6
        Me.lblStatus.Text = "Status"
        '
        'cmbStatus
        '
        Me.cmbStatus.Dock = System.Windows.Forms.DockStyle.Fill
        Me.cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbStatus.FormattingEnabled = True
        Me.cmbStatus.Items.AddRange(New Object() {"Present", "Absent", "Late", "Half Day", "Remote"})
        Me.cmbStatus.Location = New System.Drawing.Point(445, 3)
        Me.cmbStatus.Name = "cmbStatus"
        Me.cmbStatus.Size = New System.Drawing.Size(582, 28)
        Me.cmbStatus.TabIndex = 12
        '
        'lblNotes
        '
        Me.lblNotes.AutoSize = True
        Me.lblNotes.Location = New System.Drawing.Point(357, 34)
        Me.lblNotes.Name = "lblNotes"
        Me.lblNotes.Padding = New System.Windows.Forms.Padding(0, 6, 0, 6)
        Me.lblNotes.Size = New System.Drawing.Size(56, 32)
        Me.lblNotes.TabIndex = 7
        Me.lblNotes.Text = "Notes"
        '
        'txtNotes
        '
        Me.txtNotes.Dock = System.Windows.Forms.DockStyle.Fill
        Me.txtNotes.Location = New System.Drawing.Point(445, 37)
        Me.txtNotes.Multiline = True
        Me.txtNotes.Name = "txtNotes"
        Me.txtNotes.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.txtNotes.Size = New System.Drawing.Size(582, 26)
        Me.txtNotes.TabIndex = 13
        '
        'panelButtons
        '
        Me.formLayout.SetColumnSpan(Me.panelButtons, 2)
        Me.panelButtons.Controls.Add(Me.btnClearForm)
        Me.panelButtons.Controls.Add(Me.btnSaveAttendance)
        Me.panelButtons.Dock = System.Windows.Forms.DockStyle.Fill
        Me.panelButtons.Location = New System.Drawing.Point(3, 101)
        Me.panelButtons.Name = "panelButtons"
        Me.panelButtons.Size = New System.Drawing.Size(348, 34)
        Me.panelButtons.TabIndex = 14
        '
        'btnClearForm
        '
        Me.btnClearForm.BackColor = System.Drawing.Color.WhiteSmoke
        Me.btnClearForm.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnClearForm.Location = New System.Drawing.Point(111, 0)
        Me.btnClearForm.Name = "btnClearForm"
        Me.btnClearForm.Size = New System.Drawing.Size(100, 32)
        Me.btnClearForm.TabIndex = 15
        Me.btnClearForm.Text = "Clear"
        Me.btnClearForm.UseVisualStyleBackColor = False
        '
        'btnSaveAttendance
        '
        Me.btnSaveAttendance.BackColor = System.Drawing.Color.FromArgb(35, 74, 128)
        Me.btnSaveAttendance.FlatAppearance.BorderSize = 0
        Me.btnSaveAttendance.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnSaveAttendance.ForeColor = System.Drawing.Color.White
        Me.btnSaveAttendance.Location = New System.Drawing.Point(0, 0)
        Me.btnSaveAttendance.Name = "btnSaveAttendance"
        Me.btnSaveAttendance.Size = New System.Drawing.Size(105, 32)
        Me.btnSaveAttendance.TabIndex = 14
        Me.btnSaveAttendance.Text = "Save"
        Me.btnSaveAttendance.UseVisualStyleBackColor = False
        '
        'lblFormStatus
        '
        Me.lblFormStatus.AutoSize = True
        Me.lblFormStatus.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblFormStatus.ForeColor = System.Drawing.Color.FromArgb(211, 47, 47)
        Me.lblFormStatus.Location = New System.Drawing.Point(445, 98)
        Me.lblFormStatus.Margin = New System.Windows.Forms.Padding(3, 0, 3, 5)
        Me.lblFormStatus.Name = "lblFormStatus"
        Me.lblFormStatus.Size = New System.Drawing.Size(582, 37)
        Me.lblFormStatus.TabIndex = 15
        '
        'AttendanceManagementForm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.WhiteSmoke
        Me.ClientSize = New System.Drawing.Size(1100, 720)
        Me.Controls.Add(Me.layoutRoot)
        Me.Name = "AttendanceManagementForm"
        Me.Text = "Attendance Management"
        Me.layoutRoot.ResumeLayout(False)
        Me.layoutRoot.PerformLayout()
        Me.filterPanel.ResumeLayout(False)
        Me.filterPanel.PerformLayout()
        Me.summaryPanel.ResumeLayout(False)
        Me.cardTotal.ResumeLayout(False)
        Me.cardTotal.PerformLayout()
        Me.cardPresent.ResumeLayout(False)
        Me.cardPresent.PerformLayout()
        Me.cardOther.ResumeLayout(False)
        Me.cardOther.PerformLayout()
        CType(Me.gridAttendance, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.attendanceBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.formPanel.ResumeLayout(False)
        Me.formLayout.ResumeLayout(False)
        Me.formLayout.PerformLayout()
        Me.panelButtons.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents layoutRoot As TableLayoutPanel
    Friend WithEvents filterPanel As Panel
    Friend WithEvents btnReset As Button
    Friend WithEvents btnSearch As Button
    Friend WithEvents dtpTo As DateTimePicker
    Friend WithEvents lblTo As Label
    Friend WithEvents dtpFrom As DateTimePicker
    Friend WithEvents lblFrom As Label
    Friend WithEvents txtSearch As TextBox
    Friend WithEvents lblSearch As Label
    Friend WithEvents summaryPanel As FlowLayoutPanel
    Friend WithEvents cardTotal As Panel
    Friend WithEvents lblTotalValue As Label
    Friend WithEvents lblTotalTitle As Label
    Friend WithEvents cardPresent As Panel
    Friend WithEvents lblPresentValue As Label
    Friend WithEvents lblPresentTitle As Label
    Friend WithEvents cardOther As Panel
    Friend WithEvents lblOtherValue As Label
    Friend WithEvents lblOtherTitle As Label
    Friend WithEvents gridAttendance As DataGridView
    Friend WithEvents formPanel As Panel
    Friend WithEvents formLayout As TableLayoutPanel
    Friend WithEvents lblEmployee As Label
    Friend WithEvents cmbEmployee As ComboBox
    Friend WithEvents lblRecordDate As Label
    Friend WithEvents dtpRecordDate As DateTimePicker
    Friend WithEvents lblCheckIn As Label
    Friend WithEvents dtpCheckIn As DateTimePicker
    Friend WithEvents lblCheckOut As Label
    Friend WithEvents dtpCheckOut As DateTimePicker
    Friend WithEvents lblStatus As Label
    Friend WithEvents cmbStatus As ComboBox
    Friend WithEvents lblNotes As Label
    Friend WithEvents txtNotes As TextBox
    Friend WithEvents btnSaveAttendance As Button
    Friend WithEvents btnClearForm As Button
    Friend WithEvents lblFormStatus As Label
    Friend WithEvents attendanceBindingSource As BindingSource
    Friend WithEvents chkDateRange As CheckBox
    Friend WithEvents panelButtons As Panel
End Class
