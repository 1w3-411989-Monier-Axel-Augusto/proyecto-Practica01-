using Microsoft.Data.SqlClient;
using Problema1._5Guia.Datos.Contracts;
using Problema1._5Guia.Dominio;
using System.Data;


namespace Problema1._5Guia.Datos.Repositories
{
    public class FacturaRepository : IFacturaRepository
    {
        private readonly SqlConnection _conn;
        private readonly Func<SqlTransaction?> _tx;

        public FacturaRepository(SqlConnection conn, Func<SqlTransaction?> tx)
        {
            _conn = conn;
            _tx = tx;
        }

        public int InsertarFactura(DateTime fecha, string cliente, int idFormaPago)
        {
            using var cmd = new SqlCommand("sp_Factura_Insertar", _conn, _tx());
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Fecha", fecha);
            cmd.Parameters.AddWithValue("@Cliente", cliente);
            cmd.Parameters.AddWithValue("@IdFormaPago", idFormaPago);

            var pOut = new SqlParameter("@NroFactura", SqlDbType.Int)
            {
                Direction = ParameterDirection.Output
            };
            cmd.Parameters.Add(pOut);

            cmd.ExecuteNonQuery();
            return (int)pOut.Value;
        }

        public void UpsertDetalle(int nroFactura, int idArticulo, int cantidad)
        {
            using var cmd = new SqlCommand("sp_DetalleFactura_Upsert", _conn, _tx());
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@NroFactura", nroFactura);
            cmd.Parameters.AddWithValue("@IdArticulo", idArticulo);
            cmd.Parameters.AddWithValue("@Cantidad", cantidad);
            cmd.ExecuteNonQuery();
        }

        public Factura? Obtener(int nroFactura)
        {
            using var cmd = new SqlCommand("sp_Factura_Obtener", _conn, _tx());
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@NroFactura", nroFactura);

            using var ds = new DataSet();
            using var da = new SqlDataAdapter(cmd);
            da.Fill(ds);

            if (ds.Tables.Count < 2 || ds.Tables[0].Rows.Count == 0) return null;

            var row = ds.Tables[0].Rows[0];
            var factura = new Factura
            {
                NroFactura = (int)row["NroFactura"],
                Fecha = (DateTime)row["Fecha"],
                Cliente = (string)row["Cliente"],
                IdFormaPago = (int)row["ID_FormaPago"]
            };

            foreach (DataRow dr in ds.Tables[1].Rows)
            {
                factura.Detalles.Add(new DetalleFactura
                {
                    IdDetalleFactura = (int)dr["ID_DetalleFactura"],
                    IdArticulo = (int)dr["ID_Articulo"],
                    Cantidad = (int)dr["Cantidad"],
                    Articulo = new Articulo
                    {
                        IdArticulo = (int)dr["ID_Articulo"],
                        Nombre = (string)dr["Nombre"],
                        PrecioUnitario = (decimal)dr["PrecioUnitario"]
                    }
                });
            }
            return factura;
        }
    }

}
