using System.Data;
namespace Problema1._5Guia.Datos.Contracts
{
    public interface IUnitOfWork : IDisposable
    {
        IDbConnection Connection { get; }
        IDbTransaction? Transaction { get; }

        IArticuloRepository Articulos { get; }
        IFacturaRepository Facturas { get; }
        void BeginTransaction();
        void Commit();
        void Rollback();
    }
}
