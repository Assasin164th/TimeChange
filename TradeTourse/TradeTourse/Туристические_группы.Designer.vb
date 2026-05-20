<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Туристические_группы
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
        Dim GroupNameLabel As System.Windows.Forms.Label
        Dim DepartureDateLabel As System.Windows.Forms.Label
        Dim ArrivalDateLabel As System.Windows.Forms.Label
        Dim TourIDLabel As System.Windows.Forms.Label
        Dim TouristCountLabel As System.Windows.Forms.Label
        Dim StatusLabel As System.Windows.Forms.Label
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Туристические_группы))
        Me.Label1 = New System.Windows.Forms.Label()
        Me.TravelAgencyDataSet = New TradeTourse.TravelAgencyDataSet()
        Me.TourGroupsBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.TourGroupsTableAdapter = New TradeTourse.TravelAgencyDataSetTableAdapters.TourGroupsTableAdapter()
        Me.TableAdapterManager = New TradeTourse.TravelAgencyDataSetTableAdapters.TableAdapterManager()
        Me.GroupCompositionTableAdapter = New TradeTourse.TravelAgencyDataSetTableAdapters.GroupCompositionTableAdapter()
        Me.ToursTableAdapter = New TradeTourse.TravelAgencyDataSetTableAdapters.ToursTableAdapter()
        Me.TourGroupsBindingNavigator = New System.Windows.Forms.BindingNavigator(Me.components)
        Me.BindingNavigatorAddNewItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorCountItem = New System.Windows.Forms.ToolStripLabel()
        Me.BindingNavigatorDeleteItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorMoveFirstItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorMovePreviousItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorSeparator = New System.Windows.Forms.ToolStripSeparator()
        Me.BindingNavigatorPositionItem = New System.Windows.Forms.ToolStripTextBox()
        Me.BindingNavigatorSeparator1 = New System.Windows.Forms.ToolStripSeparator()
        Me.BindingNavigatorMoveNextItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorMoveLastItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorSeparator2 = New System.Windows.Forms.ToolStripSeparator()
        Me.TourGroupsBindingNavigatorSaveItem = New System.Windows.Forms.ToolStripButton()
        Me.GroupNameTextBox = New System.Windows.Forms.TextBox()
        Me.DepartureDateDateTimePicker = New System.Windows.Forms.DateTimePicker()
        Me.ArrivalDateDateTimePicker = New System.Windows.Forms.DateTimePicker()
        Me.TouristCountTextBox = New System.Windows.Forms.TextBox()
        Me.GroupCompositionBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.StatusComboBox = New System.Windows.Forms.ComboBox()
        Me.ComboBox1 = New System.Windows.Forms.ComboBox()
        Me.ToursBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        GroupNameLabel = New System.Windows.Forms.Label()
        DepartureDateLabel = New System.Windows.Forms.Label()
        ArrivalDateLabel = New System.Windows.Forms.Label()
        TourIDLabel = New System.Windows.Forms.Label()
        TouristCountLabel = New System.Windows.Forms.Label()
        StatusLabel = New System.Windows.Forms.Label()
        CType(Me.TravelAgencyDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TourGroupsBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TourGroupsBindingNavigator, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.TourGroupsBindingNavigator.SuspendLayout()
        CType(Me.GroupCompositionBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ToursBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'GroupNameLabel
        '
        GroupNameLabel.AutoSize = True
        GroupNameLabel.Location = New System.Drawing.Point(157, 105)
        GroupNameLabel.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        GroupNameLabel.Name = "GroupNameLabel"
        GroupNameLabel.Size = New System.Drawing.Size(87, 20)
        GroupNameLabel.TabIndex = 15
        GroupNameLabel.Text = "Название:"
        '
        'DepartureDateLabel
        '
        DepartureDateLabel.AutoSize = True
        DepartureDateLabel.Location = New System.Drawing.Point(88, 150)
        DepartureDateLabel.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        DepartureDateLabel.Name = "DepartureDateLabel"
        DepartureDateLabel.Size = New System.Drawing.Size(156, 20)
        DepartureDateLabel.TabIndex = 16
        DepartureDateLabel.Text = "Дата отправления:"
        '
        'ArrivalDateLabel
        '
        ArrivalDateLabel.AutoSize = True
        ArrivalDateLabel.Location = New System.Drawing.Point(114, 191)
        ArrivalDateLabel.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        ArrivalDateLabel.Name = "ArrivalDateLabel"
        ArrivalDateLabel.Size = New System.Drawing.Size(130, 20)
        ArrivalDateLabel.TabIndex = 17
        ArrivalDateLabel.Text = "Дата прибытия:"
        '
        'TourIDLabel
        '
        TourIDLabel.AutoSize = True
        TourIDLabel.Location = New System.Drawing.Point(203, 232)
        TourIDLabel.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        TourIDLabel.Name = "TourIDLabel"
        TourIDLabel.Size = New System.Drawing.Size(38, 20)
        TourIDLabel.TabIndex = 18
        TourIDLabel.Text = "Тур:"
        '
        'TouristCountLabel
        '
        TouristCountLabel.AutoSize = True
        TouristCountLabel.Location = New System.Drawing.Point(67, 273)
        TouristCountLabel.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        TouristCountLabel.Name = "TouristCountLabel"
        TouristCountLabel.Size = New System.Drawing.Size(177, 20)
        TouristCountLabel.TabIndex = 19
        TouristCountLabel.Text = "Количество туристов:"
        '
        'StatusLabel
        '
        StatusLabel.AutoSize = True
        StatusLabel.Location = New System.Drawing.Point(181, 313)
        StatusLabel.Name = "StatusLabel"
        StatusLabel.Size = New System.Drawing.Size(66, 20)
        StatusLabel.TabIndex = 20
        StatusLabel.Text = "Статус:"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.BackColor = System.Drawing.SystemColors.ButtonHighlight
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(204, Byte))
        Me.Label1.Location = New System.Drawing.Point(104, 49)
        Me.Label1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(343, 25)
        Me.Label1.TabIndex = 14
        Me.Label1.Text = "Таблица ""Туристические группы"""
        '
        'TravelAgencyDataSet
        '
        Me.TravelAgencyDataSet.DataSetName = "TravelAgencyDataSet"
        Me.TravelAgencyDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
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
        'TableAdapterManager
        '
        Me.TableAdapterManager.BackupDataSetBeforeUpdate = False
        Me.TableAdapterManager.GroupCompositionTableAdapter = Me.GroupCompositionTableAdapter
        Me.TableAdapterManager.HotelsTableAdapter = Nothing
        Me.TableAdapterManager.SalesRegisterTableAdapter = Nothing
        Me.TableAdapterManager.TourGroupsTableAdapter = Me.TourGroupsTableAdapter
        Me.TableAdapterManager.TouristsTableAdapter = Nothing
        Me.TableAdapterManager.ToursTableAdapter = Me.ToursTableAdapter
        Me.TableAdapterManager.UpdateOrder = TradeTourse.TravelAgencyDataSetTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete
        '
        'GroupCompositionTableAdapter
        '
        Me.GroupCompositionTableAdapter.ClearBeforeFill = True
        '
        'ToursTableAdapter
        '
        Me.ToursTableAdapter.ClearBeforeFill = True
        '
        'TourGroupsBindingNavigator
        '
        Me.TourGroupsBindingNavigator.AddNewItem = Me.BindingNavigatorAddNewItem
        Me.TourGroupsBindingNavigator.BindingSource = Me.TourGroupsBindingSource
        Me.TourGroupsBindingNavigator.CountItem = Me.BindingNavigatorCountItem
        Me.TourGroupsBindingNavigator.DeleteItem = Me.BindingNavigatorDeleteItem
        Me.TourGroupsBindingNavigator.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.BindingNavigatorMoveFirstItem, Me.BindingNavigatorMovePreviousItem, Me.BindingNavigatorSeparator, Me.BindingNavigatorPositionItem, Me.BindingNavigatorCountItem, Me.BindingNavigatorSeparator1, Me.BindingNavigatorMoveNextItem, Me.BindingNavigatorMoveLastItem, Me.BindingNavigatorSeparator2, Me.BindingNavigatorAddNewItem, Me.BindingNavigatorDeleteItem, Me.TourGroupsBindingNavigatorSaveItem})
        Me.TourGroupsBindingNavigator.Location = New System.Drawing.Point(0, 0)
        Me.TourGroupsBindingNavigator.MoveFirstItem = Me.BindingNavigatorMoveFirstItem
        Me.TourGroupsBindingNavigator.MoveLastItem = Me.BindingNavigatorMoveLastItem
        Me.TourGroupsBindingNavigator.MoveNextItem = Me.BindingNavigatorMoveNextItem
        Me.TourGroupsBindingNavigator.MovePreviousItem = Me.BindingNavigatorMovePreviousItem
        Me.TourGroupsBindingNavigator.Name = "TourGroupsBindingNavigator"
        Me.TourGroupsBindingNavigator.Padding = New System.Windows.Forms.Padding(0, 0, 2, 0)
        Me.TourGroupsBindingNavigator.PositionItem = Me.BindingNavigatorPositionItem
        Me.TourGroupsBindingNavigator.Size = New System.Drawing.Size(530, 25)
        Me.TourGroupsBindingNavigator.TabIndex = 15
        Me.TourGroupsBindingNavigator.Text = "BindingNavigator1"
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
        'BindingNavigatorCountItem
        '
        Me.BindingNavigatorCountItem.Name = "BindingNavigatorCountItem"
        Me.BindingNavigatorCountItem.Size = New System.Drawing.Size(43, 22)
        Me.BindingNavigatorCountItem.Text = "для {0}"
        Me.BindingNavigatorCountItem.ToolTipText = "Общее число элементов"
        '
        'BindingNavigatorDeleteItem
        '
        Me.BindingNavigatorDeleteItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.BindingNavigatorDeleteItem.Image = CType(resources.GetObject("BindingNavigatorDeleteItem.Image"), System.Drawing.Image)
        Me.BindingNavigatorDeleteItem.Name = "BindingNavigatorDeleteItem"
        Me.BindingNavigatorDeleteItem.RightToLeftAutoMirrorImage = True
        Me.BindingNavigatorDeleteItem.Size = New System.Drawing.Size(23, 22)
        Me.BindingNavigatorDeleteItem.Text = "Удалить"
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
        Me.BindingNavigatorPositionItem.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.BindingNavigatorPositionItem.Name = "BindingNavigatorPositionItem"
        Me.BindingNavigatorPositionItem.Size = New System.Drawing.Size(50, 23)
        Me.BindingNavigatorPositionItem.Text = "0"
        Me.BindingNavigatorPositionItem.ToolTipText = "Текущее положение"
        '
        'BindingNavigatorSeparator1
        '
        Me.BindingNavigatorSeparator1.Name = "BindingNavigatorSeparator1"
        Me.BindingNavigatorSeparator1.Size = New System.Drawing.Size(6, 25)
        '
        'BindingNavigatorMoveNextItem
        '
        Me.BindingNavigatorMoveNextItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.BindingNavigatorMoveNextItem.Image = CType(resources.GetObject("BindingNavigatorMoveNextItem.Image"), System.Drawing.Image)
        Me.BindingNavigatorMoveNextItem.Name = "BindingNavigatorMoveNextItem"
        Me.BindingNavigatorMoveNextItem.RightToLeftAutoMirrorImage = True
        Me.BindingNavigatorMoveNextItem.Size = New System.Drawing.Size(23, 22)
        Me.BindingNavigatorMoveNextItem.Text = "Переместить вперед"
        '
        'BindingNavigatorMoveLastItem
        '
        Me.BindingNavigatorMoveLastItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.BindingNavigatorMoveLastItem.Image = CType(resources.GetObject("BindingNavigatorMoveLastItem.Image"), System.Drawing.Image)
        Me.BindingNavigatorMoveLastItem.Name = "BindingNavigatorMoveLastItem"
        Me.BindingNavigatorMoveLastItem.RightToLeftAutoMirrorImage = True
        Me.BindingNavigatorMoveLastItem.Size = New System.Drawing.Size(23, 22)
        Me.BindingNavigatorMoveLastItem.Text = "Переместить в конец"
        '
        'BindingNavigatorSeparator2
        '
        Me.BindingNavigatorSeparator2.Name = "BindingNavigatorSeparator2"
        Me.BindingNavigatorSeparator2.Size = New System.Drawing.Size(6, 25)
        '
        'TourGroupsBindingNavigatorSaveItem
        '
        Me.TourGroupsBindingNavigatorSaveItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.TourGroupsBindingNavigatorSaveItem.Image = CType(resources.GetObject("TourGroupsBindingNavigatorSaveItem.Image"), System.Drawing.Image)
        Me.TourGroupsBindingNavigatorSaveItem.Name = "TourGroupsBindingNavigatorSaveItem"
        Me.TourGroupsBindingNavigatorSaveItem.Size = New System.Drawing.Size(23, 22)
        Me.TourGroupsBindingNavigatorSaveItem.Text = "Сохранить данные"
        '
        'GroupNameTextBox
        '
        Me.GroupNameTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TourGroupsBindingSource, "GroupName", True))
        Me.GroupNameTextBox.Location = New System.Drawing.Point(252, 102)
        Me.GroupNameTextBox.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.GroupNameTextBox.Name = "GroupNameTextBox"
        Me.GroupNameTextBox.Size = New System.Drawing.Size(169, 26)
        Me.GroupNameTextBox.TabIndex = 16
        '
        'DepartureDateDateTimePicker
        '
        Me.DepartureDateDateTimePicker.DataBindings.Add(New System.Windows.Forms.Binding("Value", Me.TourGroupsBindingSource, "DepartureDate", True))
        Me.DepartureDateDateTimePicker.Location = New System.Drawing.Point(252, 145)
        Me.DepartureDateDateTimePicker.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.DepartureDateDateTimePicker.Name = "DepartureDateDateTimePicker"
        Me.DepartureDateDateTimePicker.Size = New System.Drawing.Size(169, 26)
        Me.DepartureDateDateTimePicker.TabIndex = 17
        '
        'ArrivalDateDateTimePicker
        '
        Me.ArrivalDateDateTimePicker.DataBindings.Add(New System.Windows.Forms.Binding("Value", Me.TourGroupsBindingSource, "ArrivalDate", True))
        Me.ArrivalDateDateTimePicker.Location = New System.Drawing.Point(252, 191)
        Me.ArrivalDateDateTimePicker.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.ArrivalDateDateTimePicker.Name = "ArrivalDateDateTimePicker"
        Me.ArrivalDateDateTimePicker.Size = New System.Drawing.Size(169, 26)
        Me.ArrivalDateDateTimePicker.TabIndex = 18
        '
        'TouristCountTextBox
        '
        Me.TouristCountTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TourGroupsBindingSource, "TouristCount", True))
        Me.TouristCountTextBox.Location = New System.Drawing.Point(248, 273)
        Me.TouristCountTextBox.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.TouristCountTextBox.Name = "TouristCountTextBox"
        Me.TouristCountTextBox.Size = New System.Drawing.Size(65, 26)
        Me.TouristCountTextBox.TabIndex = 20
        '
        'GroupCompositionBindingSource
        '
        Me.GroupCompositionBindingSource.DataMember = "FK__GroupComp__Group__123EB7A3"
        Me.GroupCompositionBindingSource.DataSource = Me.TourGroupsBindingSource
        '
        'StatusComboBox
        '
        Me.StatusComboBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TourGroupsBindingSource, "Status", True))
        Me.StatusComboBox.FormattingEnabled = True
        Me.StatusComboBox.Items.AddRange(New Object() {"Формируется", "Сформирована", "Отменена", "Завершена"})
        Me.StatusComboBox.Location = New System.Drawing.Point(247, 310)
        Me.StatusComboBox.Name = "StatusComboBox"
        Me.StatusComboBox.Size = New System.Drawing.Size(121, 28)
        Me.StatusComboBox.TabIndex = 21
        '
        'ComboBox1
        '
        Me.ComboBox1.DataBindings.Add(New System.Windows.Forms.Binding("SelectedValue", Me.TourGroupsBindingSource, "TourID", True))
        Me.ComboBox1.DataSource = Me.ToursBindingSource
        Me.ComboBox1.DisplayMember = "Title"
        Me.ComboBox1.FormattingEnabled = True
        Me.ComboBox1.Location = New System.Drawing.Point(248, 229)
        Me.ComboBox1.Name = "ComboBox1"
        Me.ComboBox1.Size = New System.Drawing.Size(173, 28)
        Me.ComboBox1.TabIndex = 22
        Me.ComboBox1.ValueMember = "ID"
        '
        'ToursBindingSource
        '
        Me.ToursBindingSource.DataMember = "Tours"
        Me.ToursBindingSource.DataSource = Me.TravelAgencyDataSet
        '
        'Туристические_группы
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(530, 557)
        Me.Controls.Add(Me.ComboBox1)
        Me.Controls.Add(StatusLabel)
        Me.Controls.Add(Me.StatusComboBox)
        Me.Controls.Add(TouristCountLabel)
        Me.Controls.Add(Me.TouristCountTextBox)
        Me.Controls.Add(TourIDLabel)
        Me.Controls.Add(ArrivalDateLabel)
        Me.Controls.Add(Me.ArrivalDateDateTimePicker)
        Me.Controls.Add(DepartureDateLabel)
        Me.Controls.Add(Me.DepartureDateDateTimePicker)
        Me.Controls.Add(GroupNameLabel)
        Me.Controls.Add(Me.GroupNameTextBox)
        Me.Controls.Add(Me.TourGroupsBindingNavigator)
        Me.Controls.Add(Me.Label1)
        Me.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(204, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D
        Me.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "Туристические_группы"
        Me.Text = "Туристические Группы"
        CType(Me.TravelAgencyDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TourGroupsBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TourGroupsBindingNavigator, System.ComponentModel.ISupportInitialize).EndInit()
        Me.TourGroupsBindingNavigator.ResumeLayout(False)
        Me.TourGroupsBindingNavigator.PerformLayout()
        CType(Me.GroupCompositionBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ToursBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents TravelAgencyDataSet As TravelAgencyDataSet
    Friend WithEvents TourGroupsBindingSource As BindingSource
    Friend WithEvents TourGroupsTableAdapter As TravelAgencyDataSetTableAdapters.TourGroupsTableAdapter
    Friend WithEvents TableAdapterManager As TravelAgencyDataSetTableAdapters.TableAdapterManager
    Friend WithEvents TourGroupsBindingNavigator As BindingNavigator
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
    Friend WithEvents TourGroupsBindingNavigatorSaveItem As ToolStripButton
    Friend WithEvents GroupNameTextBox As TextBox
    Friend WithEvents GroupCompositionTableAdapter As TravelAgencyDataSetTableAdapters.GroupCompositionTableAdapter
    Friend WithEvents DepartureDateDateTimePicker As DateTimePicker
    Friend WithEvents ArrivalDateDateTimePicker As DateTimePicker
    Friend WithEvents TouristCountTextBox As TextBox
    Friend WithEvents GroupCompositionBindingSource As BindingSource
    Friend WithEvents ToursTableAdapter As TravelAgencyDataSetTableAdapters.ToursTableAdapter
    Friend WithEvents StatusComboBox As ComboBox
    Friend WithEvents ComboBox1 As ComboBox
    Friend WithEvents ToursBindingSource As BindingSource
End Class
