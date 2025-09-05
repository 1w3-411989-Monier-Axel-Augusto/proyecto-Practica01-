using Problema1._5Guia.Dominio;

namespace Problema1._5Guia.Datos.Contracts
{
    public interface IFacturaRepository
    {
        int InsertarFactura(DateTime fecha, string cliente, int idFormaPago);
        void UpsertDetalle(int nroFactura, int idArticulo, int cantidad);
        Factura? Obtener(int nroFactura);
    }
}
