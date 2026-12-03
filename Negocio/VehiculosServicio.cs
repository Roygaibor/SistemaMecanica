using SistemaMecanica.Datos;
using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;

namespace SistemaMecanica.Negocio
{
    public class VehiculosServicio
    {
        public List<Vehiculo> Todos()
        {
            using var db = Conexion.Crear();
            return db.Vehiculos.ToList();
        }

        public Vehiculo Uno(int id)
        {
            using var db = Conexion.Crear();
            return db.Vehiculos.Find(id);
        }

        public bool Insertar(Vehiculo vehiculo)
        {
            using var db = Conexion.Crear();
            db.Vehiculos.Add(vehiculo);
            return db.SaveChanges() > 0;
        }

        public bool Editar(Vehiculo vehiculo)
        {
            using var db = Conexion.Crear();
            db.Vehiculos.Update(vehiculo);
            return db.SaveChanges() > 0;
        }

        public bool Eliminar(int id)
        {
            using var db = Conexion.Crear();
            var vehiculo = db.Vehiculos.Find(id);
            if (vehiculo == null)
                return false;
            db.Vehiculos.Remove(vehiculo);
            return db.SaveChanges() > 0;
        }
    }
}
