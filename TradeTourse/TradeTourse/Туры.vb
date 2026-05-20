Public Class Туры
    Private Sub ToursBindingNavigatorSaveItem_Click(sender As Object, e As EventArgs) Handles ToursBindingNavigatorSaveItem.Click
        Me.Validate()
        Me.ToursBindingSource.EndEdit()
        Me.TableAdapterManager.UpdateAll(Me.TravelAgencyDataSet)

    End Sub

    Private Sub Туры_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'TODO: данная строка кода позволяет загрузить данные в таблицу "TravelAgencyDataSet.Tours". При необходимости она может быть перемещена или удалена.
        Me.ToursTableAdapter.Fill(Me.TravelAgencyDataSet.Tours)

    End Sub
End Class