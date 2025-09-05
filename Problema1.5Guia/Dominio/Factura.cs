namespace Problema1._5Guia.Dominio
{
    public class Factura
    {
        public int NroFactura { get; set; }
        public DateTime Fecha { get; set; }
        public string Cliente { get; set; } = "";
        public int IdFormaPago { get; set; }

        public List<DetalleFactura> Detalles { get; set; } = new();
    }

}
