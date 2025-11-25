namespace tl2_tp8_2025_ColmanNicolas.ViewModels;

public class ProductoViewModel
{
    string Descripcion { get; set; }
    double Precio { get; set; }

    public ProductoViewModel(string desc_,double prec_)
    {
        this.Descripcion = desc_;
        this.Precio = prec_;
    }

}