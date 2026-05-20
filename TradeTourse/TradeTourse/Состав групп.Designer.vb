<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Состав_групп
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Состав_групп))
        Dim SaleDateLabel As System.Windows.Forms.Label
        Dim TouristIDLabel As System.Windows.Forms.Label
        Dim GroupIDLabel As System.Windows.Forms.Label
        Dim TicketPriceLabel As System.Windows.Forms.Label
        Me.TravelAgencyDataSet = New TradeTourse.TravelAgencyDataSet()
        Me.GroupCompositionBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.GroupCompositionTableAdapter = New TradeTourse.TravelAgencyDataSetTableAdapters.GroupCompositionTableAdapter()
        Me.TableAdapterManager = New TradeTourse.TravelAgencyDataSetTableAdapters.TableAdapterManager()
        Me.GroupCompositionBindingNavigator = New System.Windows.Forms.BindingNavigator(Me.components)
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
        Me.GroupCompositionBindingNavigatorSaveItem = New System.Windows.Forms.ToolStripButton()
        Me.SaleDateDateTimePicker = New System.Windows.Forms.DateTimePicker()
        Me.TicketPriceTextBox = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.ComboBox1 = New System.Windows.Forms.ComboBox()
        Me.ComboBox2 = New System.Windows.Forms.ComboBox()
        Me.TouristsBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.TouristsTableAdapter = New TradeTourse.TravelAgencyDataSetTableAdapters.TouristsTableAdapter()
        Me.TourGroupsBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.TourGroupsTableAdapter = New TradeTourse.TravelAgencyDataSetTableAdapters.TourGroupsTableAdapter()
        SaleDateLabel = New System.Windows.Forms.Label()
        TouristIDLabel = New System.Windows.Forms.Label()
        GroupIDLabel = New System.Windows.Forms.Label()
        TicketPriceLabel = New System.Windows.Forms.Label()
        CType(Me.TravelAgencyDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GroupCompositionBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GroupCompositionBindingNavigator, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupCompositionBindingNavigator.SuspendLayout()
        CType(Me.TouristsBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TourGroupsBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'TravelAgencyDataSet
        '
        Me.TravelAgencyDataSet.DataSetName = "TravelAgencyDataSet"
        Me.TravelAgencyDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'GroupCompositionBindingSource
        '
        Me.GroupCompositionBindingSource.DataMember = "GroupComposition"
        Me.GroupCompositionBindingSource.DataSource = Me.TravelAgencyDataSet
        '
        'GroupCompositionTableAdapter
        '
        Me.GroupCompositionTableAdapter.ClearBeforeFill = True
        '
        'TableAdapterManager
        '
        Me.TableAdapterManager.BackupDataSetBeforeUpdate = False
        Me.TableAdapterManager.GroupCompositionTableAdapter = Me.GroupCompositionTableAdapter
        Me.TableAdapterManager.HotelsTableAdapter = Nothing
        Me.TableAdapterManager.SalesRegisterTableAdapter = Nothing
        Me.TableAdapterManager.TourGroupsTableAdapter = Me.TourGroupsTableAdapter
        Me.TableAdapterManager.TouristsTableAdapter = Me.TouristsTableAdapter
        Me.TableAdapterManager.ToursTableAdapter = Nothing
        Me.TableAdapterManager.UpdateOrder = TradeTourse.TravelAgencyDataSetTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete
        '
        'GroupCompositionBindingNavigator
        '
        Me.GroupCompositionBindingNavigator.AddNewItem = Me.BindingNavigatorAddNewItem
        Me.GroupCompositionBindingNavigator.BindingSource = Me.GroupCompositionBindingSource
        Me.GroupCompositionBindingNavigator.CountItem = Me.BindingNavigatorCountItem
        Me.GroupCompositionBindingNavigator.DeleteItem = Me.BindingNavigatorDeleteItem
        Me.GroupCompositionBindingNavigator.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.BindingNavigatorMoveFirstItem, Me.BindingNavigatorMovePreviousItem, Me.BindingNavigatorSeparator, Me.BindingNavigatorPositionItem, Me.BindingNavigatorCountItem, Me.BindingNavigatorSeparator1, Me.BindingNavigatorMoveNextItem, Me.BindingNavigatorMoveLastItem, Me.BindingNavigatorSeparator2, Me.BindingNavigatorAddNewItem, Me.BindingNavigatorDeleteItem, Me.GroupCompositionBindingNavigatorSaveItem})
        Me.GroupCompositionBindingNavigator.Location = New System.Drawing.Point(0, 0)
        Me.GroupCompositionBindingNavigator.MoveFirstItem = Me.BindingNavigatorMoveFirstItem
        Me.GroupCompositionBindingNavigator.MoveLastItem = Me.BindingNavigatorMoveLastItem
        Me.GroupCompositionBindingNavigator.MoveNextItem = Me.BindingNavigatorMoveNextItem
        Me.GroupCompositionBindingNavigator.MovePreviousItem = Me.BindingNavigatorMovePreviousItem
        Me.GroupCompositionBindingNavigator.Name = "GroupCompositionBindingNavigator"
        Me.GroupCompositionBindingNavigator.Padding = New System.Windows.Forms.Padding(0, 0, 2, 0)
        Me.GroupCompositionBindingNavigator.PositionItem = Me.BindingNavigatorPositionItem
        Me.GroupCompositionBindingNavigator.Size = New System.Drawing.Size(530, 25)
        Me.GroupCompositionBindingNavigator.TabIndex = 0
        Me.GroupCompositionBindingNavigator.Text = "BindingNavigator1"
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
        'GroupCompositionBindingNavigatorSaveItem
        '
        Me.GroupCompositionBindingNavigatorSaveItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.GroupCompositionBindingNavigatorSaveItem.Image = CType(resources.GetObject("GroupCompositionBindingNavigatorSaveItem.Image"), System.Drawing.Image)
        Me.GroupCompositionBindingNavigatorSaveItem.Name = "GroupCompositionBindingNavigatorSaveItem"
        Me.GroupCompositionBindingNavigatorSaveItem.Size = New System.Drawing.Size(23, 23)
        Me.GroupCompositionBindingNavigatorSaveItem.Text = "Сохранить данные"
        '
        'SaleDateLabel
        '
        SaleDateLabel.AutoSize = True
        SaleDateLabel.Location = New System.Drawing.Point(72, 133)
        SaleDateLabel.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        SaleDateLabel.Name = "SaleDateLabel"
        SaleDateLabel.Size = New System.Drawing.Size(123, 20)
        SaleDateLabel.TabIndex = 1
        SaleDateLabel.Text = "Дата продажи:"
        '
        'SaleDateDateTimePicker
        '
        Me.SaleDateDateTimePicker.DataBindings.Add(New System.Windows.Forms.Binding("Value", Me.GroupCompositionBindingSource, "SaleDate", True))
        Me.SaleDateDateTimePicker.Location = New System.Drawing.Point(203, 128)
        Me.SaleDateDateTimePicker.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.SaleDateDateTimePicker.Name = "SaleDateDateTimePicker"
        Me.SaleDateDateTimePicker.Size = New System.Drawing.Size(190, 26)
        Me.SaleDateDateTimePicker.TabIndex = 2
        '
        'TouristIDLabel
        '
        TouristIDLabel.AutoSize = True
        TouristIDLabel.Location = New System.Drawing.Point(129, 170)
        TouristIDLabel.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        TouristIDLabel.Name = "TouristIDLabel"
        TouristIDLabel.Size = New System.Drawing.Size(64, 20)
        TouristIDLabel.TabIndex = 3
        TouristIDLabel.Text = "Турист:"
        '
        'GroupIDLabel
        '
        GroupIDLabel.AutoSize = True
        GroupIDLabel.Location = New System.Drawing.Point(128, 206)
        GroupIDLabel.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        GroupIDLabel.Name = "GroupIDLabel"
        GroupIDLabel.Size = New System.Drawing.Size(65, 20)
        GroupIDLabel.TabIndex = 5
        GroupIDLabel.Text = "Группа:"
        '
        'TicketPriceLabel
        '
        TicketPriceLabel.AutoSize = True
        TicketPriceLabel.Location = New System.Drawing.Point(82, 245)
        TicketPriceLabel.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        TicketPriceLabel.Name = "TicketPriceLabel"
        TicketPriceLabel.Size = New System.Drawing.Size(111, 20)
        TicketPriceLabel.TabIndex = 7
        TicketPriceLabel.Text = "Цена билета:"
        '
        'TicketPriceTextBox
        '
        Me.TicketPriceTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.GroupCompositionBindingSource, "TicketPrice", True))
        Me.TicketPriceTextBox.Location = New System.Drawing.Point(201, 239)
        Me.TicketPriceTextBox.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.TicketPriceTextBox.Name = "TicketPriceTextBox"
        Me.TicketPriceTextBox.Size = New System.Drawing.Size(148, 26)
        Me.TicketPriceTextBox.TabIndex = 8
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.BackColor = System.Drawing.SystemColors.ButtonHighlight
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(204, Byte))
        Me.Label1.Location = New System.Drawing.Point(144, 57)
        Me.Label1.Margin = New System.Windows.Forms.Padding(6, 0, 6, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(249, 25)
        Me.Label1.TabIndex = 15
        Me.Label1.Text = "Таблица ""Состав групп"""
        '
        'ComboBox1
        '
        Me.ComboBox1.DataBindings.Add(New System.Windows.Forms.Binding("SelectedValue", Me.GroupCompositionBindingSource, "TouristID", True))
        Me.ComboBox1.DataSource = Me.TouristsBindingSource
        Me.ComboBox1.DisplayMember = "FullName"
        Me.ComboBox1.FormattingEnabled = True
        Me.ComboBox1.Location = New System.Drawing.Point(200, 167)
        Me.ComboBox1.Name = "ComboBox1"
        Me.ComboBox1.Size = New System.Drawing.Size(220, 28)
        Me.ComboBox1.TabIndex = 16
        Me.ComboBox1.ValueMember = "ID"
        '
        'ComboBox2
        '
        Me.ComboBox2.DataBindings.Add(New System.Windows.Forms.Binding("SelectedValue", Me.GroupCompositionBindingSource, "GroupID", True))
        Me.ComboBox2.DataSource = Me.TourGroupsBindingSource
        Me.ComboBox2.DisplayMember = "GroupName"
        Me.ComboBox2.FormattingEnabled = True
        Me.ComboBox2.Location = New System.Drawing.Point(200, 202)
        Me.ComboBox2.Name = "ComboBox2"
        Me.ComboBox2.Size = New System.Drawing.Size(220, 28)
        Me.ComboBox2.TabIndex = 17
        Me.ComboBox2.ValueMember = "ID"
        '
        'TouristsBindingSource
        '
        Me.TouristsBindingSource.DataMember = "Tourists"
        Me.TouristsBindingSource.DataSource = Me.TravelAgencyDataSet
        '
        'TouristsTableAdapter
        '
        Me.TouristsTableAdapter.ClearBeforeFill = True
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
        'Состав_групп
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(530, 557)
        Me.Controls.Add(Me.ComboBox2)
        Me.Controls.Add(Me.ComboBox1)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(TicketPriceLabel)
        Me.Controls.Add(Me.TicketPriceTextBox)
        Me.Controls.Add(GroupIDLabel)
        Me.Controls.Add(TouristIDLabel)
        Me.Controls.Add(SaleDateLabel)
        Me.Controls.Add(Me.SaleDateDateTimePicker)
        Me.Controls.Add(Me.GroupCompositionBindingNavigator)
        Me.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(204, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D
        Me.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "Состав_групп"
        Me.Text = "Состав Групп"
        CType(Me.TravelAgencyDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GroupCompositionBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GroupCompositionBindingNavigator, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupCompositionBindingNavigator.ResumeLayout(False)
        Me.GroupCompositionBindingNavigator.PerformLayout()
        CType(Me.TouristsBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TourGroupsBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents TravelAgencyDataSet As TravelAgencyDataSet
    Friend WithEvents GroupCompositionBindingSource As BindingSource
    Friend WithEvents GroupCompositionTableAdapter As TravelAgencyDataSetTableAdapters.GroupCompositionTableAdapter
    Friend WithEvents TableAdapterManager As TravelAgencyDataSetTableAdapters.TableAdapterManager
    Friend WithEvents GroupCompositionBindingNavigator As BindingNavigator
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
    Friend WithEvents GroupCompositionBindingNavigatorSaveItem As ToolStripButton
    Friend WithEvents SaleDateDateTimePicker As DateTimePicker
    Friend WithEvents TicketPriceTextBox As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents ComboBox1 As ComboBox
    Friend WithEvents TouristsTableAdapter As TravelAgencyDataSetTableAdapters.TouristsTableAdapter
    Friend WithEvents ComboBox2 As ComboBox
    Friend WithEvents TouristsBindingSource As BindingSource
    Friend WithEvents TourGroupsTableAdapter As TravelAgencyDataSetTableAdapters.TourGroupsTableAdapter
    Friend WithEvents TourGroupsBindingSource As BindingSource
End Class
