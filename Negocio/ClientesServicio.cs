using SistemaMecanica.Datos;
using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;

namespace SistemaMecanica.Negocio
{
    internal class ClientesServicio     
    {
        public List<Cliente> Todos()
        {
            using var db = Conexion.Crear();
            return db.Clientes.ToList();
        }

        public Cliente Uno(int id)
        {
            using var db = Conexion.Crear();
            return db.Clientes.Find(id);
        }

        public bool Insertar(Cliente cliente)
        {
            using var db = Conexion.Crear();
            db.Clientes.Add(cliente);
            return db.SaveChanges() > 0;
        }

        public bool Editar(Cliente cliente)
        {
            using var db = Conexion.Crear();
            db.Clientes.Update(cliente);
            return db.SaveChanges() > 0;
        }
        public bool Eliminar(int id)
        {
            using var db = Conexion.Crear();
            var cliente = db.Clientes.Find(id);
            if (cliente == null)
                return false;
            db.Clientes.Remove(cliente);
            return db.SaveChanges() > 0;
        }
    }
}
