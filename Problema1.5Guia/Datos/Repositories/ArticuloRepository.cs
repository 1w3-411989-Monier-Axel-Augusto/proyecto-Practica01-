
using Microsoft.Data.SqlClient;  
using Problema1._5Guia.Datos.Contracts;
using Problema1._5Guia.Dominio;
using System.Collections.Generic;
using System.Data;

namespace Problema1._5Guia.Datos.Repositories;

public class ArticuloRepository : IArticuloRepository
{
    private readonly SqlConnection _conn;
    private readonly Func<SqlTransaction?> _tx;

    public ArticuloRepository(SqlConnection conn, Func<SqlTransaction?> tx)
    {
        _conn = conn;
        _tx = tx;
    }

    public IEnumerable<Articulo> Listar()
    {
        using var cmd = new SqlCommand("sp_Articulo_Listar", _conn, _tx());
        cmd.CommandType = CommandType.StoredProcedure;

        using var rd = cmd.ExecuteReader();
        while (rd.Read())
        {
            yield return new Articulo
            {
                IdArticulo = rd.GetInt32(0),
                Nombre = rd.GetString(1),
                PrecioUnitario = rd.GetDecimal(2)
            };
        }
    }

    public Articulo? ObtenerPorId(int id) => throw new NotImplementedException();
    public void Agregar(Articulo articulo) => throw new NotImplementedException();
    public void Actualizar(Articulo articulo) => throw new NotImplementedException();
    public void Eliminar(int id) => throw new NotImplementedException();
}


