using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using DataBase.Models;

namespace BussinesLayer.IServices
{
    public interface IEmpresasService
    {
        Task<Empresas> CrearEmpresaAsync(Empresas empresa);

        Task<IEnumerable<Empresas>> ObtenerEmpresasAsync();

        Task<bool> ActualizarEmpresaAsync(Empresas empresa);

        Task<bool> EliminarEmpresaAsync(int id);
    }
}
