using Problema1._5Guia.Dominio;
using System.Collections.Generic;
using System.Data;
namespace Problema1._5Guia.Datos.Contracts
{
    public interface IArticuloRepository
    {
        IEnumerable<Articulo> Listar();
    }


}
