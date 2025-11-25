namespace tl2_tp8_2025_ColmanNicolas.ViewModels;

public class PresupuestoViewModel
{
      public string NombreDestinatario { get; set; }
      public DateOnly FechaCreacion { get; set; }

    public PresupuestoViewModel(string nom_, DateOnly fec_)
    {
        this.NombreDestinatario = nom_;
        this.FechaCreacion = fec_;
    }

}