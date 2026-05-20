Public Class Гостиницы
    Private Sub HotelsBindingNavigatorSaveItem_Click(sender As Object, e As EventArgs) Handles HotelsBindingNavigatorSaveItem.Click
        Me.Validate()
        Me.HotelsBindingSource.EndEdit()
        Me.TableAdapterManager.UpdateAll(Me.TravelAgencyDataSet)

    End Sub

    Private Sub Гостиницы_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'TODO: данная строка кода позволяет загрузить данные в таблицу "TravelAgencyDataSet.Hotels". При необходимости она может быть перемещена или удалена.
        Me.HotelsTableAdapter.Fill(Me.TravelAgencyDataSet.Hotels)

    End Sub
End Class