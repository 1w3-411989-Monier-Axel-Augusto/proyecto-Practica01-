namespace Problema1._5Guia.Dominio
{
    public class DetalleFactura
    {
        public int IdDetalleFactura { get; set; }
        public int IdArticulo { get; set; }
        public int Cantidad { get; set; }
        public Articulo? Articulo { get; set; }
    }

}
