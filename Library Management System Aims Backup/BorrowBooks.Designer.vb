<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class BorrowBooks
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        lblStudentID = New Label()
        Label2 = New Label()
        lblStudentName = New Label()
        lblDateTitle = New Label()
        Label1 = New Label()
        lblAccessionNumber = New Label()
        lblBookTitle = New Label()
        btnConfirmBorrow = New Button()
        btnClearFields = New Button()
        txtStudentID = New TextBox()
        txtStudentName = New TextBox()
        txtAccessionNumber = New TextBox()
        txtBookTitle = New TextBox()
        dgvBorrowTransactions = New DataGridView()
        btnBack = New Button()
        dtpBorrowDate = New DateTimePicker()
        dgvAvailableBooks = New DataGridView()
        Label3 = New Label()
        CType(dgvBorrowTransactions, ComponentModel.ISupportInitialize).BeginInit()
        CType(dgvAvailableBooks, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' lblStudentID
        ' 
        lblStudentID.AutoSize = True
        lblStudentID.Font = New Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblStudentID.Location = New Point(99, 131)
        lblStudentID.Name = "lblStudentID"
        lblStudentID.Size = New Size(88, 20)
        lblStudentID.TabIndex = 0
        lblStudentID.Text = "Student ID:"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.BackColor = Color.Maroon
        Label2.BorderStyle = BorderStyle.FixedSingle
        Label2.Font = New Font("Segoe UI Black", 15.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label2.ForeColor = SystemColors.ButtonFace
        Label2.Location = New Point(83, 52)
        Label2.Name = "Label2"
        Label2.Size = New Size(348, 32)
        Label2.TabIndex = 1
        Label2.Text = "BORROW TRANSACTION ENTRY"
        ' 
        ' lblStudentName
        ' 
        lblStudentName.AutoSize = True
        lblStudentName.Font = New Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblStudentName.Location = New Point(99, 189)
        lblStudentName.Name = "lblStudentName"
        lblStudentName.Size = New Size(114, 20)
        lblStudentName.TabIndex = 2
        lblStudentName.Text = "Student Name:"
        ' 
        ' lblDateTitle
        ' 
        lblDateTitle.AutoSize = True
        lblDateTitle.Font = New Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblDateTitle.Location = New Point(99, 244)
        lblDateTitle.Name = "lblDateTitle"
        lblDateTitle.Size = New Size(46, 20)
        lblDateTitle.TabIndex = 3
        lblDateTitle.Text = "Date:"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.BackColor = Color.Maroon
        Label1.BorderStyle = BorderStyle.FixedSingle
        Label1.Font = New Font("Segoe UI Black", 15.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = SystemColors.ButtonFace
        Label1.Location = New Point(83, 315)
        Label1.Name = "Label1"
        Label1.Size = New Size(284, 32)
        Label1.TabIndex = 4
        Label1.Text = "BORROW TRANSACTIONS"
        ' 
        ' lblAccessionNumber
        ' 
        lblAccessionNumber.AutoSize = True
        lblAccessionNumber.Font = New Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblAccessionNumber.Location = New Point(571, 131)
        lblAccessionNumber.Name = "lblAccessionNumber"
        lblAccessionNumber.Size = New Size(145, 20)
        lblAccessionNumber.TabIndex = 5
        lblAccessionNumber.Text = "Accession Number:"
        ' 
        ' lblBookTitle
        ' 
        lblBookTitle.AutoSize = True
        lblBookTitle.Font = New Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblBookTitle.Location = New Point(571, 189)
        lblBookTitle.Name = "lblBookTitle"
        lblBookTitle.Size = New Size(84, 20)
        lblBookTitle.TabIndex = 6
        lblBookTitle.Text = "Book Title:"
        ' 
        ' btnConfirmBorrow
        ' 
        btnConfirmBorrow.BackColor = Color.MediumSeaGreen
        btnConfirmBorrow.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnConfirmBorrow.Location = New Point(571, 229)
        btnConfirmBorrow.Name = "btnConfirmBorrow"
        btnConfirmBorrow.Size = New Size(262, 35)
        btnConfirmBorrow.TabIndex = 7
        btnConfirmBorrow.Text = "Confirm Borrow"
        btnConfirmBorrow.UseVisualStyleBackColor = False
        ' 
        ' btnClearFields
        ' 
        btnClearFields.BackColor = SystemColors.ActiveCaption
        btnClearFields.CausesValidation = False
        btnClearFields.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnClearFields.ForeColor = SystemColors.ActiveCaptionText
        btnClearFields.Location = New Point(839, 229)
        btnClearFields.Name = "btnClearFields"
        btnClearFields.Size = New Size(191, 35)
        btnClearFields.TabIndex = 8
        btnClearFields.Text = "Clear Fields"
        btnClearFields.UseVisualStyleBackColor = False
        ' 
        ' txtStudentID
        ' 
        txtStudentID.BorderStyle = BorderStyle.FixedSingle
        txtStudentID.CharacterCasing = CharacterCasing.Upper
        txtStudentID.Location = New Point(246, 128)
        txtStudentID.Name = "txtStudentID"
        txtStudentID.Size = New Size(266, 23)
        txtStudentID.TabIndex = 9
        ' 
        ' txtStudentName
        ' 
        txtStudentName.BorderStyle = BorderStyle.FixedSingle
        txtStudentName.CharacterCasing = CharacterCasing.Upper
        txtStudentName.Location = New Point(246, 186)
        txtStudentName.Name = "txtStudentName"
        txtStudentName.Size = New Size(266, 23)
        txtStudentName.TabIndex = 10
        ' 
        ' txtAccessionNumber
        ' 
        txtAccessionNumber.BorderStyle = BorderStyle.FixedSingle
        txtAccessionNumber.CharacterCasing = CharacterCasing.Upper
        txtAccessionNumber.Location = New Point(764, 128)
        txtAccessionNumber.Name = "txtAccessionNumber"
        txtAccessionNumber.Size = New Size(266, 23)
        txtAccessionNumber.TabIndex = 12
        ' 
        ' txtBookTitle
        ' 
        txtBookTitle.BorderStyle = BorderStyle.FixedSingle
        txtBookTitle.CharacterCasing = CharacterCasing.Upper
        txtBookTitle.Location = New Point(764, 186)
        txtBookTitle.Name = "txtBookTitle"
        txtBookTitle.Size = New Size(266, 23)
        txtBookTitle.TabIndex = 13
        ' 
        ' dgvBorrowTransactions
        ' 
        dgvBorrowTransactions.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvBorrowTransactions.BackgroundColor = Color.White
        dgvBorrowTransactions.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvBorrowTransactions.Location = New Point(52, 364)
        dgvBorrowTransactions.Name = "dgvBorrowTransactions"
        dgvBorrowTransactions.ReadOnly = True
        dgvBorrowTransactions.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvBorrowTransactions.Size = New Size(619, 313)
        dgvBorrowTransactions.TabIndex = 14
        ' 
        ' btnBack
        ' 
        btnBack.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnBack.Location = New Point(34, 711)
        btnBack.Name = "btnBack"
        btnBack.Size = New Size(117, 23)
        btnBack.TabIndex = 15
        btnBack.Text = "<-- Back"
        btnBack.UseVisualStyleBackColor = True
        ' 
        ' dtpBorrowDate
        ' 
        dtpBorrowDate.Location = New Point(246, 241)
        dtpBorrowDate.Name = "dtpBorrowDate"
        dtpBorrowDate.Size = New Size(212, 23)
        dtpBorrowDate.TabIndex = 16
        ' 
        ' dgvAvailableBooks
        ' 
        dgvAvailableBooks.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvAvailableBooks.BackgroundColor = SystemColors.ButtonHighlight
        dgvAvailableBooks.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvAvailableBooks.Location = New Point(688, 364)
        dgvAvailableBooks.Name = "dgvAvailableBooks"
        dgvAvailableBooks.ReadOnly = True
        dgvAvailableBooks.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvAvailableBooks.Size = New Size(342, 313)
        dgvAvailableBooks.TabIndex = 17
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.BackColor = Color.Maroon
        Label3.BorderStyle = BorderStyle.FixedSingle
        Label3.Font = New Font("Segoe UI Black", 15.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label3.ForeColor = SystemColors.ButtonFace
        Label3.Location = New Point(688, 315)
        Label3.Name = "Label3"
        Label3.Size = New Size(213, 32)
        Label3.TabIndex = 18
        Label3.Text = "AVAILABLE BOOKS"
        ' 
        ' BorrowBooks
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.Azure
        ClientSize = New Size(1084, 761)
        Controls.Add(Label3)
        Controls.Add(dgvAvailableBooks)
        Controls.Add(dtpBorrowDate)
        Controls.Add(btnBack)
        Controls.Add(dgvBorrowTransactions)
        Controls.Add(txtBookTitle)
        Controls.Add(txtAccessionNumber)
        Controls.Add(txtStudentName)
        Controls.Add(txtStudentID)
        Controls.Add(btnClearFields)
        Controls.Add(btnConfirmBorrow)
        Controls.Add(lblBookTitle)
        Controls.Add(lblAccessionNumber)
        Controls.Add(Label1)
        Controls.Add(lblDateTitle)
        Controls.Add(lblStudentName)
        Controls.Add(Label2)
        Controls.Add(lblStudentID)
        FormBorderStyle = FormBorderStyle.FixedSingle
        Name = "BorrowBooks"
        StartPosition = FormStartPosition.CenterScreen
        Text = "BorrowBooks"
        CType(dgvBorrowTransactions, ComponentModel.ISupportInitialize).EndInit()
        CType(dgvAvailableBooks, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lblStudentID As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents lblStudentName As Label
    Friend WithEvents lblDateTitle As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents lblAccessionNumber As Label
    Friend WithEvents lblBookTitle As Label
    Friend WithEvents btnConfirmBorrow As Button
    Friend WithEvents btnClearFields As Button
    Friend WithEvents txtStudentID As TextBox
    Friend WithEvents txtStudentName As TextBox
    Friend WithEvents txtAccessionNumber As TextBox
    Friend WithEvents txtBookTitle As TextBox
    Friend WithEvents dgvBorrowTransactions As DataGridView
    Friend WithEvents btnBack As Button
    Friend WithEvents dtpBorrowDate As DateTimePicker
    Friend WithEvents dgvAvailableBooks As DataGridView
    Friend WithEvents Label3 As Label
End Class
