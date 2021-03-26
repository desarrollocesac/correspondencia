using System.Collections.Generic;

namespace Base.Web.Utilities
{
    public static class Permisos
    {
        public static List<string> GenerarPermisoPorModulo(string modulo)
        {
            return new List<string>()
            {
                $"Permiso.{modulo}.Crear",
                $"Permiso.{modulo}.Ver",
                $"Permiso.{modulo}.Editar",
                $"Permiso.{modulo}.Eliminar"
            };
        }

        public static class Sistema
        {
            public const string Ver = "Permiso.Sistemas.Ver";
            public const string Crear = "Permiso.Sistemas.Crear";
            public const string Editar = "Permiso.Sistemas.Editar";
            public const string Eliminar = "Permiso.Sistemas.Eliminar";
        }
    }
}
