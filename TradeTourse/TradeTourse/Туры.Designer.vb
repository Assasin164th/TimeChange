<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Туры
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Туры))
        Dim TitleLabel As System.Windows.Forms.Label
        Dim CountryLabel As System.Windows.Forms.Label
        Dim CitiesLabel As System.Windows.Forms.Label
        Dim TransportTypeLabel As System.Windows.Forms.Label
        Dim FoodTypeLabel As System.Windows.Forms.Label
        Dim TourPriceLabel As System.Windows.Forms.Label
        Dim AccommodationTypeLabel As System.Windows.Forms.Label
        Dim IsActiveLabel As System.Windows.Forms.Label
        Me.Label1 = New System.Windows.Forms.Label()
        Me.TravelAgencyDataSet = New TradeTourse.TravelAgencyDataSet()
        Me.ToursBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.ToursTableAdapter = New TradeTourse.TravelAgencyDataSetTableAdapters.ToursTableAdapter()
        Me.TableAdapterManager = New TradeTourse.TravelAgencyDataSetTableAdapters.TableAdapterManager()
        Me.ToursBindingNavigator = New System.Windows.Forms.BindingNavigator(Me.components)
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
        Me.ToursBindingNavigatorSaveItem = New System.Windows.Forms.ToolStripButton()
        Me.TitleTextBox = New System.Windows.Forms.TextBox()
        Me.CountryTextBox = New System.Windows.Forms.TextBox()
        Me.CitiesTextBox = New System.Windows.Forms.TextBox()
        Me.TransportTypeTextBox = New System.Windows.Forms.TextBox()
        Me.FoodTypeTextBox = New System.Windows.Forms.TextBox()
        Me.TourPriceTextBox = New System.Windows.Forms.TextBox()
        Me.AccommodationTypeTextBox = New System.Windows.Forms.TextBox()
        Me.IsActiveCheckBox = New System.Windows.Forms.CheckBox()
        TitleLabel = New System.Windows.Forms.Label()
        CountryLabel = New System.Windows.Forms.Label()
        CitiesLabel = New System.Windows.Forms.Label()
        TransportTypeLabel = New System.Windows.Forms.Label()
        FoodTypeLabel = New System.Windows.Forms.Label()
        TourPriceLabel = New System.Windows.Forms.Label()
        AccommodationTypeLabel = New System.Windows.Forms.Label()
        IsActiveLabel = New System.Windows.Forms.Label()
        CType(Me.TravelAgencyDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ToursBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ToursBindingNavigator, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.ToursBindingNavigator.SuspendLayout()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.BackColor = System.Drawing.SystemColors.ButtonHighlight
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(204, Byte))
        Me.Label1.Location = New System.Drawing.Point(186, 61)
        Me.Label1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(168, 25)
        Me.Label1.TabIndex = 14
        Me.Label1.Text = "Таблица ""Туры"""
        '
        'TravelAgencyDataSet
        '
        Me.TravelAgencyDataSet.DataSetName = "TravelAgencyDataSet"
        Me.TravelAgencyDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'ToursBindingSource
        '
        Me.ToursBindingSource.DataMember = "Tours"
        Me.ToursBindingSource.DataSource = Me.TravelAgencyDataSet
        '
        'ToursTableAdapter
        '
        Me.ToursTableAdapter.ClearBeforeFill = True
        '
        'TableAdapterManager
        '
        Me.TableAdapterManager.BackupDataSetBeforeUpdate = False
        Me.TableAdapterManager.GroupCompositionTableAdapter = Nothing
        Me.TableAdapterManager.HotelsTableAdapter = Nothing
        Me.TableAdapterManager.SalesRegisterTableAdapter = Nothing
        Me.TableAdapterManager.TourGroupsTableAdapter = Nothing
        Me.TableAdapterManager.TouristsTableAdapter = Nothing
        Me.TableAdapterManager.ToursTableAdapter = Me.ToursTableAdapter
        Me.TableAdapterManager.UpdateOrder = TradeTourse.TravelAgencyDataSetTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete
        '
        'ToursBindingNavigator
        '
        Me.ToursBindingNavigator.AddNewItem = Me.BindingNavigatorAddNewItem
        Me.ToursBindingNavigator.BindingSource = Me.ToursBindingSource
        Me.ToursBindingNavigator.CountItem = Me.BindingNavigatorCountItem
        Me.ToursBindingNavigator.DeleteItem = Me.BindingNavigatorDeleteItem
        Me.ToursBindingNavigator.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.BindingNavigatorMoveFirstItem, Me.BindingNavigatorMovePreviousItem, Me.BindingNavigatorSeparator, Me.BindingNavigatorPositionItem, Me.BindingNavigatorCountItem, Me.BindingNavigatorSeparator1, Me.BindingNavigatorMoveNextItem, Me.BindingNavigatorMoveLastItem, Me.BindingNavigatorSeparator2, Me.BindingNavigatorAddNewItem, Me.BindingNavigatorDeleteItem, Me.ToursBindingNavigatorSaveItem})
        Me.ToursBindingNavigator.Location = New System.Drawing.Point(0, 0)
        Me.ToursBindingNavigator.MoveFirstItem = Me.BindingNavigatorMoveFirstItem
        Me.ToursBindingNavigator.MoveLastItem = Me.BindingNavigatorMoveLastItem
        Me.ToursBindingNavigator.MoveNextItem = Me.BindingNavigatorMoveNextItem
        Me.ToursBindingNavigator.MovePreviousItem = Me.BindingNavigatorMovePreviousItem
        Me.ToursBindingNavigator.Name = "ToursBindingNavigator"
        Me.ToursBindingNavigator.Padding = New System.Windows.Forms.Padding(0, 0, 2, 0)
        Me.ToursBindingNavigator.PositionItem = Me.BindingNavigatorPositionItem
        Me.ToursBindingNavigator.Size = New System.Drawing.Size(530, 25)
        Me.ToursBindingNavigator.TabIndex = 15
        Me.ToursBindingNavigator.Text = "BindingNavigator1"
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
        Me.BindingNavigatorPositionItem.Size = New System.Drawing.Size(73, 23)
        Me.BindingNavigatorPositionItem.Text = "0"
        Me.BindingNavigatorPositionItem.ToolTipText = "Текущее положение"
        '
        'BindingNavigatorCountItem
        '
        Me.BindingNavigatorCountItem.Name = "BindingNavigatorCountItem"
        Me.BindingNavigatorCountItem.Size = New System.Drawing.Size(43, 22)
        Me.BindingNavigatorCountItem.Text = "для {0}"
        Me.BindingNavigatorCountItem.ToolTipText = "Общее число элементов"
        '
        'BindingNavigatorSeparator1
        '
        Me.BindingNavigatorSeparator1.Name = "BindingNavigatorSeparator"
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
        Me.BindingNavigatorSeparator2.Name = "BindingNavigatorSeparator"
        Me.BindingNavigatorSeparator2.Size = New System.Drawing.Size(6, 25)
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
        Me.BindingNavigatorDeleteItem.Size = New System.Drawing.Size(23, 22)
        Me.BindingNavigatorDeleteItem.Text = "Удалить"
        '
        'ToursBindingNavigatorSaveItem
        '
        Me.ToursBindingNavigatorSaveItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.ToursBindingNavigatorSaveItem.Image = CType(resources.GetObject("ToursBindingNavigatorSaveItem.Image"), System.Drawing.Image)
        Me.ToursBindingNavigatorSaveItem.Name = "ToursBindingNavigatorSaveItem"
        Me.ToursBindingNavigatorSaveItem.Size = New System.Drawing.Size(23, 22)
        Me.ToursBindingNavigatorSaveItem.Text = "Сохранить данные"
        '
        'TitleLabel
        '
        TitleLabel.AutoSize = True
        TitleLabel.Location = New System.Drawing.Point(120, 136)
        TitleLabel.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        TitleLabel.Name = "TitleLabel"
        TitleLabel.Size = New System.Drawing.Size(87, 20)
        TitleLabel.TabIndex = 15
        TitleLabel.Text = "Название:"
        '
        'TitleTextBox
        '
        Me.TitleTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.ToursBindingSource, "Title", True))
        Me.TitleTextBox.Location = New System.Drawing.Point(215, 133)
        Me.TitleTextBox.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.TitleTextBox.Name = "TitleTextBox"
        Me.TitleTextBox.Size = New System.Drawing.Size(180, 26)
        Me.TitleTextBox.TabIndex = 16
        '
        'CountryLabel
        '
        CountryLabel.AutoSize = True
        CountryLabel.Location = New System.Drawing.Point(139, 172)
        CountryLabel.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        CountryLabel.Name = "CountryLabel"
        CountryLabel.Size = New System.Drawing.Size(69, 20)
        CountryLabel.TabIndex = 16
        CountryLabel.Text = "Страна:"
        '
        'CountryTextBox
        '
        Me.CountryTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.ToursBindingSource, "Country", True))
        Me.CountryTextBox.Location = New System.Drawing.Point(215, 169)
        Me.CountryTextBox.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.CountryTextBox.Name = "CountryTextBox"
        Me.CountryTextBox.Size = New System.Drawing.Size(148, 26)
        Me.CountryTextBox.TabIndex = 17
        '
        'CitiesLabel
        '
        CitiesLabel.AutoSize = True
        CitiesLabel.Location = New System.Drawing.Point(138, 208)
        CitiesLabel.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        CitiesLabel.Name = "CitiesLabel"
        CitiesLabel.Size = New System.Drawing.Size(69, 20)
        CitiesLabel.TabIndex = 17
        CitiesLabel.Text = "Города:"
        '
        'CitiesTextBox
        '
        Me.CitiesTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.ToursBindingSource, "Cities", True))
        Me.CitiesTextBox.Location = New System.Drawing.Point(215, 205)
        Me.CitiesTextBox.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.CitiesTextBox.Name = "CitiesTextBox"
        Me.CitiesTextBox.Size = New System.Drawing.Size(180, 26)
        Me.CitiesTextBox.TabIndex = 18
        '
        'TransportTypeLabel
        '
        TransportTypeLabel.AutoSize = True
        TransportTypeLabel.Location = New System.Drawing.Point(51, 244)
        TransportTypeLabel.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        TransportTypeLabel.Name = "TransportTypeLabel"
        TransportTypeLabel.Size = New System.Drawing.Size(156, 20)
        TransportTypeLabel.TabIndex = 18
        TransportTypeLabel.Text = "Тип передвижения:"
        '
        'TransportTypeTextBox
        '
        Me.TransportTypeTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.ToursBindingSource, "TransportType", True))
        Me.TransportTypeTextBox.Location = New System.Drawing.Point(215, 241)
        Me.TransportTypeTextBox.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.TransportTypeTextBox.Name = "TransportTypeTextBox"
        Me.TransportTypeTextBox.Size = New System.Drawing.Size(148, 26)
        Me.TransportTypeTextBox.TabIndex = 19
        '
        'FoodTypeLabel
        '
        FoodTypeLabel.AutoSize = True
        FoodTypeLabel.Location = New System.Drawing.Point(100, 280)
        FoodTypeLabel.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        FoodTypeLabel.Name = "FoodTypeLabel"
        FoodTypeLabel.Size = New System.Drawing.Size(107, 20)
        FoodTypeLabel.TabIndex = 19
        FoodTypeLabel.Text = "Тип питания:"
        '
        'FoodTypeTextBox
        '
        Me.FoodTypeTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.ToursBindingSource, "FoodType", True))
        Me.FoodTypeTextBox.Location = New System.Drawing.Point(215, 277)
        Me.FoodTypeTextBox.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.FoodTypeTextBox.Name = "FoodTypeTextBox"
        Me.FoodTypeTextBox.Size = New System.Drawing.Size(148, 26)
        Me.FoodTypeTextBox.TabIndex = 20
        '
        'TourPriceLabel
        '
        TourPriceLabel.AutoSize = True
        TourPriceLabel.Location = New System.Drawing.Point(117, 316)
        TourPriceLabel.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        TourPriceLabel.Name = "TourPriceLabel"
        TourPriceLabel.Size = New System.Drawing.Size(90, 20)
        TourPriceLabel.TabIndex = 20
        TourPriceLabel.Text = "Цена тура:"
        '
        'TourPriceTextBox
        '
        Me.TourPriceTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.ToursBindingSource, "TourPrice", True))
        Me.TourPriceTextBox.Location = New System.Drawing.Point(215, 313)
        Me.TourPriceTextBox.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.TourPriceTextBox.Name = "TourPriceTextBox"
        Me.TourPriceTextBox.Size = New System.Drawing.Size(148, 26)
        Me.TourPriceTextBox.TabIndex = 21
        '
        'AccommodationTypeLabel
        '
        AccommodationTypeLabel.AutoSize = True
        AccommodationTypeLabel.Location = New System.Drawing.Point(71, 352)
        AccommodationTypeLabel.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        AccommodationTypeLabel.Name = "AccommodationTypeLabel"
        AccommodationTypeLabel.Size = New System.Drawing.Size(136, 20)
        AccommodationTypeLabel.TabIndex = 21
        AccommodationTypeLabel.Text = "Тип проживания:"
        '
        'AccommodationTypeTextBox
        '
        Me.AccommodationTypeTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.ToursBindingSource, "AccommodationType", True))
        Me.AccommodationTypeTextBox.Location = New System.Drawing.Point(215, 349)
        Me.AccommodationTypeTextBox.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.AccommodationTypeTextBox.Name = "AccommodationTypeTextBox"
        Me.AccommodationTypeTextBox.Size = New System.Drawing.Size(148, 26)
        Me.AccommodationTypeTextBox.TabIndex = 22
        '
        'IsActiveLabel
        '
        IsActiveLabel.AutoSize = True
        IsActiveLabel.Location = New System.Drawing.Point(104, 392)
        IsActiveLabel.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        IsActiveLabel.Name = "IsActiveLabel"
        IsActiveLabel.Size = New System.Drawing.Size(104, 20)
        IsActiveLabel.TabIndex = 22
        IsActiveLabel.Text = "Тур активен:"
        '
        'IsActiveCheckBox
        '
        Me.IsActiveCheckBox.DataBindings.Add(New System.Windows.Forms.Binding("CheckState", Me.ToursBindingSource, "IsActive", True))
        Me.IsActiveCheckBox.Location = New System.Drawing.Point(216, 385)
        Me.IsActiveCheckBox.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.IsActiveCheckBox.Name = "IsActiveCheckBox"
        Me.IsActiveCheckBox.Size = New System.Drawing.Size(19, 37)
        Me.IsActiveCheckBox.TabIndex = 23
        Me.IsActiveCheckBox.UseVisualStyleBackColor = True
        '
        'Туры
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(530, 557)
        Me.Controls.Add(IsActiveLabel)
        Me.Controls.Add(Me.IsActiveCheckBox)
        Me.Controls.Add(AccommodationTypeLabel)
        Me.Controls.Add(Me.AccommodationTypeTextBox)
        Me.Controls.Add(TourPriceLabel)
        Me.Controls.Add(Me.TourPriceTextBox)
        Me.Controls.Add(FoodTypeLabel)
        Me.Controls.Add(Me.FoodTypeTextBox)
        Me.Controls.Add(TransportTypeLabel)
        Me.Controls.Add(Me.TransportTypeTextBox)
        Me.Controls.Add(CitiesLabel)
        Me.Controls.Add(Me.CitiesTextBox)
        Me.Controls.Add(CountryLabel)
        Me.Controls.Add(Me.CountryTextBox)
        Me.Controls.Add(TitleLabel)
        Me.Controls.Add(Me.TitleTextBox)
        Me.Controls.Add(Me.ToursBindingNavigator)
        Me.Controls.Add(Me.Label1)
        Me.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(204, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D
        Me.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "Туры"
        Me.Text = "Туры"
        CType(Me.TravelAgencyDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ToursBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ToursBindingNavigator, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ToursBindingNavigator.ResumeLayout(False)
        Me.ToursBindingNavigator.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents TravelAgencyDataSet As TravelAgencyDataSet
    Friend WithEvents ToursBindingSource As BindingSource
    Friend WithEvents ToursTableAdapter As TravelAgencyDataSetTableAdapters.ToursTableAdapter
    Friend WithEvents TableAdapterManager As TravelAgencyDataSetTableAdapters.TableAdapterManager
    Friend WithEvents ToursBindingNavigator As BindingNavigator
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
    Friend WithEvents ToursBindingNavigatorSaveItem As ToolStripButton
    Friend WithEvents TitleTextBox As TextBox
    Friend WithEvents CountryTextBox As TextBox
    Friend WithEvents CitiesTextBox As TextBox
    Friend WithEvents TransportTypeTextBox As TextBox
    Friend WithEvents FoodTypeTextBox As TextBox
    Friend WithEvents TourPriceTextBox As TextBox
    Friend WithEvents AccommodationTypeTextBox As TextBox
    Friend WithEvents IsActiveCheckBox As CheckBox
End Class
