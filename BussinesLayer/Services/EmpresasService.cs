using BussinesLayer.IServices;
using DataBase.Models;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace BussinesLayer.Services
{
    public class EmpresasService : IEmpresasService
    {
        //Conexion a la base de datos
        private readonly COMPMGContext dbcontext;   
        public EmpresasService(COMPMGContext _dbcontext)
        {
            dbcontext = _dbcontext;
        }

        public async Task<IEnumerable<Empresas>> ObtenerEmpresasAsync()
        {
            return await dbcontext.Empresas.FromSqlRaw("EXEC SP_ObtenerEmpresas").ToListAsync();
        }

        public async Task<Empresas> CrearEmpresaAsync(Empresas empresa)
        {
            if (empresa == null) return null;

            var parametros = new[]
            {
                new SqlParameter("@RNC", empresa.Rnc),
                new SqlParameter("@NombreEmpresa", empresa.NombreEmpresa),
                new SqlParameter("@NombreComercial", empresa.NombreComercial),
                new SqlParameter("@Categoria", empresa.Categoria ?? (object)DBNull.Value),
                new SqlParameter("@EsquemaPago", empresa.EsquemaPago),
                new SqlParameter("@Estado", empresa.Estado),
                new SqlParameter("@ActividadEconomica", empresa.ActividadEconomica),
                new SqlParameter("@RamaGubernamental", empresa.RamaGubernamental)
            };

            await dbcontext.Database.ExecuteSqlRawAsync("EXEC SP_CrearEmpresa @RNC, @NombreEmpresa, @NombreComercial, @Categoria, @EsquemaPago, @Estado, @ActividadEconomica, @RamaGubernamental",
                parametros);

            return empresa;
        }


        public async Task<bool> ActualizarEmpresaAsync(Empresas empresa)
        {
            if (empresa == null) return false;

            var parametros = new[]
            {
                new SqlParameter("@Id", empresa.Id),
                new SqlParameter("@NombreEmpresa", empresa.NombreEmpresa),
                new SqlParameter("@NombreComercial", empresa.NombreComercial),
                new SqlParameter("@Categoria", empresa.Categoria ?? (object)DBNull.Value),
                new SqlParameter("@EsquemaPago", empresa.EsquemaPago),
                new SqlParameter("@Estado", empresa.Estado),
                new SqlParameter("@ActividadEconomica", empresa.ActividadEconomica),
                new SqlParameter("@RamaGubernamental", empresa.RamaGubernamental)
            };

            var resultado = await dbcontext.Database.ExecuteSqlRawAsync("EXEC SP_ActualizarEmpresa @Id, @NombreEmpresa, @NombreComercial, @Categoria, @EsquemaPago, @Estado, @ActividadEconomica, @RamaGubernamental",
                parametros);

            return resultado > 0; 
        }


        public async Task<bool> EliminarEmpresaAsync(int id)
        {
            var parametro = new SqlParameter("@Id", id);
            var resultado = await dbcontext.Database.ExecuteSqlRawAsync("EXEC SP_EliminarEmpresa @Id",
                parametro);

            return resultado > 0; 
        }


    }
}
