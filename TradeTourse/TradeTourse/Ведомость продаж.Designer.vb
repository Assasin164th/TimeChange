<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Ведомость_продаж
    Inherits System.Windows.Forms.Form

    'Форма переопределяет dispose для очистки списка компонентов.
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

    'Является обязательной для конструктора форм Windows Forms
    Private components As System.ComponentModel.IContainer

    'Примечание: следующая процедура является обязательной для конструктора форм Windows Forms
    'Для ее изменения используйте конструктор форм Windows Form.  
    'Не изменяйте ее в редакторе исходного кода.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Ведомость_продаж))
        Dim SaleDateLabel As System.Windows.Forms.Label
        Dim GroupIDLabel As System.Windows.Forms.Label
        Dim HotelIDLabel As System.Windows.Forms.Label
        Dim TotalCostLabel As System.Windows.Forms.Label
        Dim PaymentStatusLabel1 As System.Windows.Forms.Label
        Me.TravelAgencyDataSet = New TradeTourse.TravelAgencyDataSet()
        Me.SalesRegisterBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.SalesRegisterTableAdapter = New TradeTourse.TravelAgencyDataSetTableAdapters.SalesRegisterTableAdapter()
        Me.TableAdapterManager = New TradeTourse.TravelAgencyDataSetTableAdapters.TableAdapterManager()
        Me.SalesRegisterBindingNavigator = New System.Windows.Forms.BindingNavigator(Me.components)
        Me.BindingNavigatorMoveFirstItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorMovePreviousItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorSeparator = New System.Windows.Forms.ToolStripSeparator()
        Me.BindingNavigatorPositionItem = New System.Windows.Forms.ToolStripTextBox()
        Me.BindingNavigatorCountItem = New System.Windows.Forms.ToolStripLabel()
        Me.BindingNavigatorSeparator1 = New System.Windows.Forms.ToolStripSeparator()
        Me.BindingNavigatorMoveNextItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorMoveLastItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorSeparator2 = New System.Windows.Forms.ToolStripSeparator()
        Me.BindingNavigatorAddNewItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorDeleteItem = New System.Windows.Forms.ToolStripButton()
        Me.SalesRegisterBindingNavigatorSaveItem = New System.Windows.Forms.ToolStripButton()
        Me.SaleDateDateTimePicker = New System.Windows.Forms.DateTimePicker()
        Me.TotalCostTextBox = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.PaymentStatusComboBox = New System.Windows.Forms.ComboBox()
        Me.ComboBox1 = New System.Windows.Forms.ComboBox()
        Me.ComboBox2 = New System.Windows.Forms.ComboBox()
        Me.TourGroupsBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.TourGroupsTableAdapter = New TradeTourse.TravelAgencyDataSetTableAdapters.TourGroupsTableAdapter()
        Me.HotelsBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.HotelsTableAdapter = New TradeTourse.TravelAgencyDataSetTableAdapters.HotelsTableAdapter()
        SaleDateLabel = New System.Windows.Forms.Label()
        GroupIDLabel = New System.Windows.Forms.Label()
        HotelIDLabel = New System.Windows.Forms.Label()
        TotalCostLabel = New System.Windows.Forms.Label()
        PaymentStatusLabel1 = New System.Windows.Forms.Label()
        CType(Me.TravelAgencyDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SalesRegisterBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SalesRegisterBindingNavigator, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SalesRegisterBindingNavigator.SuspendLayout()
        CType(Me.TourGroupsBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.HotelsBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'TravelAgencyDataSet
        '
        Me.TravelAgencyDataSet.DataSetName = "TravelAgencyDataSet"
        Me.TravelAgencyDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'SalesRegisterBindingSource
        '
        Me.SalesRegisterBindingSource.DataMember = "SalesRegister"
        Me.SalesRegisterBindingSource.DataSource = Me.TravelAgencyDataSet
        '
        'SalesRegisterTableAdapter
        '
        Me.SalesRegisterTableAdapter.ClearBeforeFill = True
        '
        'TableAdapterManager
        '
        Me.TableAdapterManager.BackupDataSetBeforeUpdate = False
        Me.TableAdapterManager.GroupCompositionTableAdapter = Nothing
        Me.TableAdapterManager.HotelsTableAdapter = Me.HotelsTableAdapter
        Me.TableAdapterManager.SalesRegisterTableAdapter = Me.SalesRegisterTableAdapter
        Me.TableAdapterManager.TourGroupsTableAdapter = Me.TourGroupsTableAdapter
        Me.TableAdapterManager.TouristsTableAdapter = Nothing
        Me.TableAdapterManager.ToursTableAdapter = Nothing
        Me.TableAdapterManager.UpdateOrder = TradeTourse.TravelAgencyDataSetTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete
        '
        'SalesRegisterBindingNavigator
        '
        Me.SalesRegisterBindingNavigator.AddNewItem = Me.BindingNavigatorAddNewItem
        Me.SalesRegisterBindingNavigator.BindingSource = Me.SalesRegisterBindingSource
        Me.SalesRegisterBindingNavigator.CountItem = Me.BindingNavigatorCountItem
        Me.SalesRegisterBindingNavigator.DeleteItem = Me.BindingNavigatorDeleteItem
        Me.SalesRegisterBindingNavigator.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.BindingNavigatorMoveFirstItem, Me.BindingNavigatorMovePreviousItem, Me.BindingNavigatorSeparator, Me.BindingNavigatorPositionItem, Me.BindingNavigatorCountItem, Me.BindingNavigatorSeparator1, Me.BindingNavigatorMoveNextItem, Me.BindingNavigatorMoveLastItem, Me.BindingNavigatorSeparator2, Me.BindingNavigatorAddNewItem, Me.BindingNavigatorDeleteItem, Me.SalesRegisterBindingNavigatorSaveItem})
        Me.SalesRegisterBindingNavigator.Location = New System.Drawing.Point(0, 0)
        Me.SalesRegisterBindingNavigator.MoveFirstItem = Me.BindingNavigatorMoveFirstItem
        Me.SalesRegisterBindingNavigator.MoveLastItem = Me.BindingNavigatorMoveLastItem
        Me.SalesRegisterBindingNavigator.MoveNextItem = Me.BindingNavigatorMoveNextItem
        Me.SalesRegisterBindingNavigator.MovePreviousItem = Me.BindingNavigatorMovePreviousItem
        Me.SalesRegisterBindingNavigator.Name = "SalesRegisterBindingNavigator"
        Me.SalesRegisterBindingNavigator.Padding = New System.Windows.Forms.Padding(0, 0, 2, 0)
        Me.SalesRegisterBindingNavigator.PositionItem = Me.BindingNavigatorPositionItem
        Me.SalesRegisterBindingNavigator.Size = New System.Drawing.Size(539, 25)
        Me.SalesRegisterBindingNavigator.TabIndex = 0
        Me.SalesRegisterBindingNavigator.Text = "BindingNavigator1"
        '
        'BindingNavigatorMoveFirstItem
        '
        Me.BindingNavigatorMoveFirstItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.BindingNavigatorMoveFirstItem.Image = CType(resources.GetObject("BindingNavigatorMoveFirstItem.Image"), System.Drawing.Image)
        Me.BindingNavigatorMoveFirstItem.Name = "BindingNavigatorMoveFirstItem"
        Me.BindingNavigatorMoveFirstItem.RightToLeftAutoMirrorImage = True
        Me.BindingNavigatorMoveFirstItem.Size = New System.Drawing.Size(23, 22)
        Me.BindingNavigatorMoveFirstItem.Text = "Переместить в начало"
        '
        'BindingNavigatorMovePreviousItem
        '
        Me.BindingNavigatorMovePreviousItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.BindingNavigatorMovePreviousItem.Image = CType(resources.GetObject("BindingNavigatorMovePreviousItem.Image"), System.Drawing.Image)
        Me.BindingNavigatorMovePreviousItem.Name = "BindingNavigatorMovePreviousItem"
        Me.BindingNavigatorMovePreviousItem.RightToLeftAutoMirrorImage = True
        Me.BindingNavigatorMovePreviousItem.Size = New System.Drawing.Size(23, 22)
        Me.BindingNavigatorMovePreviousItem.Text = "Переместить назад"
        '
        'BindingNavigatorSeparator
        '
        Me.BindingNavigatorSeparator.Name = "BindingNavigatorSeparator"
        Me.BindingNavigatorSeparator.Size = New System.Drawing.Size(6, 25)
        '
        'BindingNavigatorPositionItem
        '
        Me.BindingNavigatorPositionItem.AccessibleName = "Положение"
        Me.BindingNavigatorPositionItem.AutoSize = False
        Me.BindingNavigatorPositionItem.Name = "BindingNavigatorPositionItem"
        Me.BindingNavigatorPositionItem.Size = New System.Drawing.Size(50, 23)
        Me.BindingNavigatorPositionItem.Text = "0"
        Me.BindingNavigatorPositionItem.ToolTipText = "Текущее положение"
        '
        'BindingNavigatorCountItem
        '
        Me.BindingNavigatorCountItem.Name = "BindingNavigatorCountItem"
        Me.BindingNavigatorCountItem.Size = New System.Drawing.Size(43, 15)
        Me.BindingNavigatorCountItem.Text = "для {0}"
        Me.BindingNavigatorCountItem.ToolTipText = "Общее число элементов"
        '
        'BindingNavigatorSeparator1
        '
        Me.BindingNavigatorSeparator1.Name = "BindingNavigatorSeparator"
        Me.BindingNavigatorSeparator1.Size = New System.Drawing.Size(6, 6)
        '
        'BindingNavigatorMoveNextItem
        '
        Me.BindingNavigatorMoveNextItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.BindingNavigatorMoveNextItem.Image = CType(resources.GetObject("BindingNavigatorMoveNextItem.Image"), System.Drawing.Image)
        Me.BindingNavigatorMoveNextItem.Name = "BindingNavigatorMoveNextItem"
        Me.BindingNavigatorMoveNextItem.RightToLeftAutoMirrorImage = True
        Me.BindingNavigatorMoveNextItem.Size = New System.Drawing.Size(23, 20)
        Me.BindingNavigatorMoveNextItem.Text = "Переместить вперед"
        '
        'BindingNavigatorMoveLastItem
        '
        Me.BindingNavigatorMoveLastItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.BindingNavigatorMoveLastItem.Image = CType(resources.GetObject("BindingNavigatorMoveLastItem.Image"), System.Drawing.Image)
        Me.BindingNavigatorMoveLastItem.Name = "BindingNavigatorMoveLastItem"
        Me.BindingNavigatorMoveLastItem.RightToLeftAutoMirrorImage = True
        Me.BindingNavigatorMoveLastItem.Size = New System.Drawing.Size(23, 20)
        Me.BindingNavigatorMoveLastItem.Text = "Переместить в конец"
        '
        'BindingNavigatorSeparator2
        '
        Me.BindingNavigatorSeparator2.Name = "BindingNavigatorSeparator"
        Me.BindingNavigatorSeparator2.Size = New System.Drawing.Size(6, 6)
        '
        'BindingNavigatorAddNewItem
        '
        Me.BindingNavigatorAddNewItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.BindingNavigatorAddNewItem.Image = CType(resources.GetObject("BindingNavigatorAddNewItem.Image"), System.Drawing.Image)
        Me.BindingNavigatorAddNewItem.Name = "BindingNavigatorAddNewItem"
        Me.BindingNavigatorAddNewItem.RightToLeftAutoMirrorImage = True
        Me.BindingNavigatorAddNewItem.Size = New System.Drawing.Size(23, 22)
        Me.BindingNavigatorAddNewItem.Text = "Добавить"
        '
        'BindingNavigatorDeleteItem
        '
        Me.BindingNavigatorDeleteItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.BindingNavigatorDeleteItem.Image = CType(resources.GetObject("BindingNavigatorDeleteItem.Image"), System.Drawing.Image)
        Me.BindingNavigatorDeleteItem.Name = "BindingNavigatorDeleteItem"
        Me.BindingNavigatorDeleteItem.RightToLeftAutoMirrorImage = True
        Me.BindingNavigatorDeleteItem.Size = New System.Drawing.Size(23, 20)
        Me.BindingNavigatorDeleteItem.Text = "Удалить"
        '
        'SalesRegisterBindingNavigatorSaveItem
        '
        Me.SalesRegisterBindingNavigatorSaveItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.SalesRegisterBindingNavigatorSaveItem.Image = CType(resources.GetObject("SalesRegisterBindingNavigatorSaveItem.Image"), System.Drawing.Image)
        Me.SalesRegisterBindingNavigatorSaveItem.Name = "SalesRegisterBindingNavigatorSaveItem"
        Me.SalesRegisterBindingNavigatorSaveItem.Size = New System.Drawing.Size(23, 23)
        Me.SalesRegisterBindingNavigatorSaveItem.Text = "Сохранить данные"
        '
        'SaleDateLabel
        '
        SaleDateLabel.AutoSize = True
        SaleDateLabel.Location = New System.Drawing.Point(115, 116)
        SaleDateLabel.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        SaleDateLabel.Name = "SaleDateLabel"
        SaleDateLabel.Size = New System.Drawing.Size(123, 20)
        SaleDateLabel.TabIndex = 1
        SaleDateLabel.Text = "Дата продажи:"
        '
        'SaleDateDateTimePicker
        '
        Me.SaleDateDateTimePicker.DataBindings.Add(New System.Windows.Forms.Binding("Value", Me.SalesRegisterBindingSource, "SaleDate", True))
        Me.SaleDateDateTimePicker.Location = New System.Drawing.Point(246, 116)
        Me.SaleDateDateTimePicker.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.SaleDateDateTimePicker.Name = "SaleDateDateTimePicker"
        Me.SaleDateDateTimePicker.Size = New System.Drawing.Size(174, 26)
        Me.SaleDateDateTimePicker.TabIndex = 2
        '
        'GroupIDLabel
        '
        GroupIDLabel.AutoSize = True
        GroupIDLabel.Location = New System.Drawing.Point(115, 155)
        GroupIDLabel.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        GroupIDLabel.Name = "GroupIDLabel"
        GroupIDLabel.Size = New System.Drawing.Size(65, 20)
        GroupIDLabel.TabIndex = 3
        GroupIDLabel.Text = "Группа:"
        '
        'HotelIDLabel
        '
        HotelIDLabel.AutoSize = True
        HotelIDLabel.Location = New System.Drawing.Point(115, 191)
        HotelIDLabel.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        HotelIDLabel.Name = "HotelIDLabel"
        HotelIDLabel.Size = New System.Drawing.Size(93, 20)
        HotelIDLabel.TabIndex = 5
        HotelIDLabel.Text = "Гостиница:"
        HotelIDLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'TotalCostLabel
        '
        TotalCostLabel.AutoSize = True
        TotalCostLabel.Location = New System.Drawing.Point(115, 227)
        TotalCostLabel.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        TotalCostLabel.Name = "TotalCostLabel"
        TotalCostLabel.Size = New System.Drawing.Size(150, 20)
        TotalCostLabel.TabIndex = 7
        TotalCostLabel.Text = "Общая стоимость:"
        '
        'TotalCostTextBox
        '
        Me.TotalCostTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.SalesRegisterBindingSource, "TotalCost", True))
        Me.TotalCostTextBox.Location = New System.Drawing.Point(273, 224)
        Me.TotalCostTextBox.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.TotalCostTextBox.Name = "TotalCostTextBox"
        Me.TotalCostTextBox.Size = New System.Drawing.Size(147, 26)
        Me.TotalCostTextBox.TabIndex = 8
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.BackColor = System.Drawing.SystemColors.ButtonHighlight
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(204, Byte))
        Me.Label1.Location = New System.Drawing.Point(114, 48)
        Me.Label1.Margin = New System.Windows.Forms.Padding(9, 0, 9, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(307, 25)
        Me.Label1.TabIndex = 17
        Me.Label1.Text = "Таблица ""Ведомость продаж"""
        '
        'PaymentStatusLabel1
        '
        PaymentStatusLabel1.AutoSize = True
        PaymentStatusLabel1.Location = New System.Drawing.Point(115, 261)
        PaymentStatusLabel1.Name = "PaymentStatusLabel1"
        PaymentStatusLabel1.Size = New System.Drawing.Size(127, 20)
        PaymentStatusLabel1.TabIndex = 17
        PaymentStatusLabel1.Text = "Статус оплаты:"
        '
        'PaymentStatusComboBox
        '
        Me.PaymentStatusComboBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.SalesRegisterBindingSource, "PaymentStatus", True))
        Me.PaymentStatusComboBox.FormattingEnabled = True
        Me.PaymentStatusComboBox.Items.AddRange(New Object() {"Оплачено", "Частично", "Не оплачено"})
        Me.PaymentStatusComboBox.Location = New System.Drawing.Point(248, 258)
        Me.PaymentStatusComboBox.Name = "PaymentStatusComboBox"
        Me.PaymentStatusComboBox.Size = New System.Drawing.Size(172, 28)
        Me.PaymentStatusComboBox.TabIndex = 18
        '
        'ComboBox1
        '
        Me.ComboBox1.DataBindings.Add(New System.Windows.Forms.Binding("SelectedValue", Me.SalesRegisterBindingSource, "GroupID", True))
        Me.ComboBox1.DataSource = Me.TourGroupsBindingSource
        Me.ComboBox1.DisplayMember = "GroupName"
        Me.ComboBox1.FormattingEnabled = True
        Me.ComboBox1.Location = New System.Drawing.Point(188, 153)
        Me.ComboBox1.Name = "ComboBox1"
        Me.ComboBox1.Size = New System.Drawing.Size(232, 28)
        Me.ComboBox1.TabIndex = 19
        Me.ComboBox1.ValueMember = "ID"
        '
        'ComboBox2
        '
        Me.ComboBox2.DataBindings.Add(New System.Windows.Forms.Binding("SelectedValue", Me.SalesRegisterBindingSource, "HotelID", True))
        Me.ComboBox2.DataSource = Me.HotelsBindingSource
        Me.ComboBox2.DisplayMember = "HotelName"
        Me.ComboBox2.FormattingEnabled = True
        Me.ComboBox2.Location = New System.Drawing.Point(216, 189)
        Me.ComboBox2.Name = "ComboBox2"
        Me.ComboBox2.Size = New System.Drawing.Size(204, 28)
        Me.ComboBox2.TabIndex = 20
        Me.ComboBox2.ValueMember = "ID"
        '
        'TourGroupsBindingSource
        '
        Me.TourGroupsBindingSource.DataMember = "TourGroups"
        Me.TourGroupsBindingSource.DataSource = Me.TravelAgencyDataSet
        '
        'TourGroupsTableAdapter
        '
        Me.TourGroupsTableAdapter.ClearBeforeFill = True
        '
        'HotelsBindingSource
        '
        Me.HotelsBindingSource.DataMember = "Hotels"
        Me.HotelsBindingSource.DataSource = Me.TravelAgencyDataSet
        '
        'HotelsTableAdapter
        '
        Me.HotelsTableAdapter.ClearBeforeFill = True
        '
        'Ведомость_продаж
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(539, 557)
        Me.Controls.Add(Me.ComboBox2)
        Me.Controls.Add(Me.ComboBox1)
        Me.Controls.Add(PaymentStatusLabel1)
        Me.Controls.Add(Me.PaymentStatusComboBox)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(TotalCostLabel)
        Me.Controls.Add(Me.TotalCostTextBox)
        Me.Controls.Add(HotelIDLabel)
        Me.Controls.Add(GroupIDLabel)
        Me.Controls.Add(SaleDateLabel)
        Me.Controls.Add(Me.SaleDateDateTimePicker)
        Me.Controls.Add(Me.SalesRegisterBindingNavigator)
        Me.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(204, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D
        Me.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "Ведомость_продаж"
        Me.Text = "Ведомость Продаж"
        CType(Me.TravelAgencyDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SalesRegisterBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SalesRegisterBindingNavigator, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SalesRegisterBindingNavigator.ResumeLayout(False)
        Me.SalesRegisterBindingNavigator.PerformLayout()
        CType(Me.TourGroupsBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.HotelsBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents TravelAgencyDataSet As TravelAgencyDataSet
    Friend WithEvents SalesRegisterBindingSource As BindingSource
    Friend WithEvents SalesRegisterTableAdapter As TravelAgencyDataSetTableAdapters.SalesRegisterTableAdapter
    Friend WithEvents TableAdapterManager As TravelAgencyDataSetTableAdapters.TableAdapterManager
    Friend WithEvents SalesRegisterBindingNavigator As BindingNavigator
    Friend WithEvents BindingNavigatorAddNewItem As ToolStripButton
    Friend WithEvents BindingNavigatorCountItem As ToolStripLabel
    Friend WithEvents BindingNavigatorDeleteItem As ToolStripButton
    Friend WithEvents BindingNavigatorMoveFirstItem As ToolStripButton
    Friend WithEvents BindingNavigatorMovePreviousItem As ToolStripButton
    Friend WithEvents BindingNavigatorSeparator As ToolStripSeparator
    Friend WithEvents BindingNavigatorPositionItem As ToolStripTextBox
    Friend WithEvents BindingNavigatorSeparator1 As ToolStripSeparator
    Friend WithEvents BindingNavigatorMoveNextItem As ToolStripButton
    Friend WithEvents BindingNavigatorMoveLastItem As ToolStripButton
    Friend WithEvents BindingNavigatorSeparator2 As ToolStripSeparator
    Friend WithEvents SalesRegisterBindingNavigatorSaveItem As ToolStripButton
    Friend WithEvents SaleDateDateTimePicker As DateTimePicker
    Friend WithEvents TotalCostTextBox As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents PaymentStatusComboBox As ComboBox
    Friend WithEvents ComboBox1 As ComboBox
    Friend WithEvents ComboBox2 As ComboBox
    Friend WithEvents TourGroupsTableAdapter As TravelAgencyDataSetTableAdapters.TourGroupsTableAdapter
    Friend WithEvents TourGroupsBindingSource As BindingSource
    Friend WithEvents HotelsTableAdapter As TravelAgencyDataSetTableAdapters.HotelsTableAdapter
    Friend WithEvents HotelsBindingSource As BindingSource
End Class
