using Problema1._5Guia.Datos.Contracts;
using System.Data;
using Microsoft.Data.SqlClient;
using Problema1._5Guia.Datos.Repositories;


namespace Problema1._5Guia.Datos
{
    
        public class UnitOfWork : IUnitOfWork
        {
            private readonly SqlConnection _conn;
            private SqlTransaction? _tx;

            public IArticuloRepository Articulos { get; }
            public IFacturaRepository Facturas { get; }

            public UnitOfWork(string connectionString)
            {
                _conn = new SqlConnection(connectionString);
                _conn.Open();

                Articulos = new ArticuloRepository(_conn, () => _tx);
                Facturas = new FacturaRepository(_conn, () => _tx);
            }

            public IDbConnection Connection => _conn;
            public IDbTransaction Transaction => _tx!;

            public void Begin() => _tx = _conn.BeginTransaction();
            public void Commit() { _tx?.Commit(); _tx = null; }
            public void Rollback() { _tx?.Rollback(); _tx = null; }

            public void Dispose()
            {
                _tx?.Dispose();
                _conn.Dispose();
            }
        }
}
