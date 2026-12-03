using System;
using System.Collections.Generic;
using System.Text;

namespace SistemaMecanica.Datos
{
    public class Conexion
    {
        public static MecanicaContext Crear()
        {
            return new MecanicaContext();
        }
    }
}
