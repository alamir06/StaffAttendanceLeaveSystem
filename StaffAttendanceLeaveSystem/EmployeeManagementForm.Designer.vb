<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class EmployeeManagementForm
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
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
        Me.mainLayout = New System.Windows.Forms.TableLayoutPanel()
        Me.headerPanel = New System.Windows.Forms.Panel()
        Me.lblHeader = New System.Windows.Forms.Label()
        Me.btnRefresh = New System.Windows.Forms.Button()
        Me.btnAddEmployee = New System.Windows.Forms.Button()
        Me.filterPanel = New System.Windows.Forms.Panel()
        Me.lblSearch = New System.Windows.Forms.Label()
        Me.txtSearch = New System.Windows.Forms.TextBox()
        Me.btnClearSearch = New System.Windows.Forms.Button()
        Me.lblRecords = New System.Windows.Forms.Label()
        Me.dgvEmployees = New System.Windows.Forms.DataGridView()
        Me.employeesBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.mainLayout.SuspendLayout()
        Me.headerPanel.SuspendLayout()
        Me.filterPanel.SuspendLayout()
        CType(Me.dgvEmployees, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.employeesBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'mainLayout
        '
        Me.mainLayout.ColumnCount = 1
        Me.mainLayout.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.mainLayout.Controls.Add(Me.headerPanel, 0, 0)
        Me.mainLayout.Controls.Add(Me.filterPanel, 0, 1)
        Me.mainLayout.Controls.Add(Me.dgvEmployees, 0, 2)
        Me.mainLayout.Dock = System.Windows.Forms.DockStyle.Fill
        Me.mainLayout.Location = New System.Drawing.Point(0, 0)
        Me.mainLayout.Name = "mainLayout"
        Me.mainLayout.RowCount = 3
        Me.mainLayout.RowStyles.Add(New System.Windows.Forms.RowStyle())
        Me.mainLayout.RowStyles.Add(New System.Windows.Forms.RowStyle())
        Me.mainLayout.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.mainLayout.Size = New System.Drawing.Size(1180, 720)
        Me.mainLayout.TabIndex = 0
        '
        'headerPanel
        '
        Me.headerPanel.BackColor = System.Drawing.Color.White
        Me.headerPanel.Controls.Add(Me.lblHeader)
        Me.headerPanel.Controls.Add(Me.btnRefresh)
        Me.headerPanel.Controls.Add(Me.btnAddEmployee)
        Me.headerPanel.Dock = System.Windows.Forms.DockStyle.Fill
        Me.headerPanel.Location = New System.Drawing.Point(0, 0)
        Me.headerPanel.Margin = New System.Windows.Forms.Padding(0)
        Me.headerPanel.Name = "headerPanel"
        Me.headerPanel.Padding = New System.Windows.Forms.Padding(20)
        Me.headerPanel.Size = New System.Drawing.Size(1180, 86)
        Me.headerPanel.TabIndex = 0
        '
        'lblHeader
        '
        Me.lblHeader.AutoSize = True
        Me.lblHeader.Dock = System.Windows.Forms.DockStyle.Left
        Me.lblHeader.Font = New System.Drawing.Font("Times New Roman", 18.0!, System.Drawing.FontStyle.Bold)
        Me.lblHeader.Location = New System.Drawing.Point(20, 20)
        Me.lblHeader.Name = "lblHeader"
        Me.lblHeader.Size = New System.Drawing.Size(321, 41)
        Me.lblHeader.TabIndex = 0
        Me.lblHeader.Text = "Employee Directory"
        '
        'btnRefresh
        '
        Me.btnRefresh.Anchor = System.Windows.Forms.AnchorStyles.Right
        Me.btnRefresh.BackColor = System.Drawing.Color.Gainsboro
        Me.btnRefresh.FlatAppearance.BorderSize = 0
        Me.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnRefresh.Font = New System.Drawing.Font("Times New Roman", 11.0!)
        Me.btnRefresh.Location = New System.Drawing.Point(908, 24)
        Me.btnRefresh.Name = "btnRefresh"
        Me.btnRefresh.Size = New System.Drawing.Size(110, 38)
        Me.btnRefresh.TabIndex = 2
        Me.btnRefresh.Text = "Refresh"
        Me.btnRefresh.UseVisualStyleBackColor = False
        '
        'btnAddEmployee
        '
        Me.btnAddEmployee.Anchor = System.Windows.Forms.AnchorStyles.Right
        Me.btnAddEmployee.BackColor = System.Drawing.SystemColors.Highlight
        Me.btnAddEmployee.FlatAppearance.BorderSize = 0
        Me.btnAddEmployee.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnAddEmployee.Font = New System.Drawing.Font("Times New Roman", 11.0!, System.Drawing.FontStyle.Bold)
        Me.btnAddEmployee.ForeColor = System.Drawing.Color.White
        Me.btnAddEmployee.Location = New System.Drawing.Point(1024, 24)
        Me.btnAddEmployee.Name = "btnAddEmployee"
        Me.btnAddEmployee.Size = New System.Drawing.Size(136, 38)
        Me.btnAddEmployee.TabIndex = 1
        Me.btnAddEmployee.Text = "+ Add"
        Me.btnAddEmployee.UseVisualStyleBackColor = False
        '
        'filterPanel
        '
        Me.filterPanel.BackColor = System.Drawing.Color.WhiteSmoke
        Me.filterPanel.Controls.Add(Me.lblSearch)
        Me.filterPanel.Controls.Add(Me.txtSearch)
        Me.filterPanel.Controls.Add(Me.btnClearSearch)
        Me.filterPanel.Controls.Add(Me.lblRecords)
        Me.filterPanel.Dock = System.Windows.Forms.DockStyle.Fill
        Me.filterPanel.Location = New System.Drawing.Point(0, 86)
        Me.filterPanel.Margin = New System.Windows.Forms.Padding(0)
        Me.filterPanel.Name = "filterPanel"
        Me.filterPanel.Padding = New System.Windows.Forms.Padding(20, 10, 20, 10)
        Me.filterPanel.Size = New System.Drawing.Size(1180, 74)
        Me.filterPanel.TabIndex = 1
        '
        'lblSearch
        '
        Me.lblSearch.AutoSize = True
        Me.lblSearch.Font = New System.Drawing.Font("Times New Roman", 11.0!, System.Drawing.FontStyle.Bold)
        Me.lblSearch.Location = New System.Drawing.Point(23, 25)
        Me.lblSearch.Name = "lblSearch"
        Me.lblSearch.Size = New System.Drawing.Size(83, 25)
        Me.lblSearch.TabIndex = 0
        Me.lblSearch.Text = "Search:"
        '
        'txtSearch
        '
        Me.txtSearch.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtSearch.Font = New System.Drawing.Font("Times New Roman", 11.0!)
        Me.txtSearch.Location = New System.Drawing.Point(113, 22)
        Me.txtSearch.Name = "txtSearch"
        Me.txtSearch.Size = New System.Drawing.Size(748, 33)
        Me.txtSearch.TabIndex = 1
        '
        'btnClearSearch
        '
        Me.btnClearSearch.Anchor = System.Windows.Forms.AnchorStyles.Right
        Me.btnClearSearch.BackColor = System.Drawing.Color.Gainsboro
        Me.btnClearSearch.FlatAppearance.BorderSize = 0
        Me.btnClearSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnClearSearch.Font = New System.Drawing.Font("Times New Roman", 11.0!)
        Me.btnClearSearch.Location = New System.Drawing.Point(867, 21)
        Me.btnClearSearch.Name = "btnClearSearch"
        Me.btnClearSearch.Size = New System.Drawing.Size(110, 35)
        Me.btnClearSearch.TabIndex = 2
        Me.btnClearSearch.Text = "Clear"
        Me.btnClearSearch.UseVisualStyleBackColor = False
        '
        'lblRecords
        '
        Me.lblRecords.Anchor = System.Windows.Forms.AnchorStyles.Right
        Me.lblRecords.AutoSize = True
        Me.lblRecords.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblRecords.ForeColor = System.Drawing.Color.DimGray
        Me.lblRecords.Location = New System.Drawing.Point(999, 28)
        Me.lblRecords.Name = "lblRecords"
        Me.lblRecords.Size = New System.Drawing.Size(110, 22)
        Me.lblRecords.TabIndex = 3
        Me.lblRecords.Text = "0 employee(s)"
        '
        'dgvEmployees
        '
        Me.dgvEmployees.AllowUserToAddRows = False
        Me.dgvEmployees.AllowUserToDeleteRows = False
        Me.dgvEmployees.AutoGenerateColumns = False
        Me.dgvEmployees.BackgroundColor = System.Drawing.Color.White
        Me.dgvEmployees.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvEmployees.DataSource = Me.employeesBindingSource
        Me.dgvEmployees.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dgvEmployees.Location = New System.Drawing.Point(20, 170)
        Me.dgvEmployees.Margin = New System.Windows.Forms.Padding(20, 10, 20, 20)
        Me.dgvEmployees.MultiSelect = False
        Me.dgvEmployees.Name = "dgvEmployees"
        Me.dgvEmployees.ReadOnly = True
        Me.dgvEmployees.RowHeadersVisible = False
        Me.dgvEmployees.RowHeadersWidth = 62
        Me.dgvEmployees.RowTemplate.Height = 28
        Me.dgvEmployees.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvEmployees.Size = New System.Drawing.Size(1140, 530)
        Me.dgvEmployees.TabIndex = 2
        '
        'EmployeeManagementForm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.WhiteSmoke
        Me.ClientSize = New System.Drawing.Size(1180, 720)
        Me.Controls.Add(Me.mainLayout)
        Me.Name = "EmployeeManagementForm"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "Employee Management"
        Me.mainLayout.ResumeLayout(False)
        Me.headerPanel.ResumeLayout(False)
        Me.headerPanel.PerformLayout()
        Me.filterPanel.ResumeLayout(False)
        Me.filterPanel.PerformLayout()
        CType(Me.dgvEmployees, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.employeesBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents mainLayout As TableLayoutPanel
    Friend WithEvents headerPanel As Panel
    Friend WithEvents lblHeader As Label
    Friend WithEvents btnRefresh As Button
    Friend WithEvents btnAddEmployee As Button
    Friend WithEvents filterPanel As Panel
    Friend WithEvents lblSearch As Label
    Friend WithEvents txtSearch As TextBox
    Friend WithEvents btnClearSearch As Button
    Friend WithEvents lblRecords As Label
    Friend WithEvents dgvEmployees As DataGridView
    Friend WithEvents employeesBindingSource As BindingSource
End Class
