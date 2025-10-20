using DataBase.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace BussinesLayer.IServices
{
    public interface IDGIIScrapperService
    {
        Task<Empresas> ConsultarPorRncAsync(string rnc);
    }
}
