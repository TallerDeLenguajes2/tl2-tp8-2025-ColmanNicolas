using TP7.Models;

namespace tl2_tp8_2025_ColmanNicolas.Interfaces
{
    public interface IPresupuestoRepository
    {
        public void InsertarPresupuesto(Presupuesto presupuesto);
        public void EditarPresupuesto(Presupuesto presupuesto);
        public List<Presupuesto> ListarPresupuestos();
        Presupuesto BuscarPresupuestoPorId(int id);
        public void AgregarProductoAlPresupuesto(int idPresupuesto, PresupuestoDetalle presupuestoDetalle);
        public void EliminarPresupuesto(int id);
    }
}