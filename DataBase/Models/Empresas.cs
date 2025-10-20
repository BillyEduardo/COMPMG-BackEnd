using System;
using System.Collections.Generic;

// Code scaffolded by EF Core assumes nullable reference types (NRTs) are not used or disabled.
// If you have enabled NRTs for your project, then un-comment the following line:
// #nullable disable

namespace DataBase.Models
{
    public partial class Empresas
    {
        public int Id { get; set; }
        public string Rnc { get; set; }
        public string NombreEmpresa { get; set; }
        public string NombreComercial { get; set; }
        public string Categoria { get; set; }
        public string EsquemaPago { get; set; }
        public string Estado { get; set; }
        public string ActividadEconomica { get; set; }
        public string RamaGubernamental { get; set; }
        public DateTime? FechaCreacion { get; set; }
        public DateTime? UltimaActualizacion { get; set; }
    }
}
