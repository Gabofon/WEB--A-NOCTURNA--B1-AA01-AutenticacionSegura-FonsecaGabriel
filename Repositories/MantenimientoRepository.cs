using AutoCareIdentity.Models;
using Microsoft.Data.SqlClient;

namespace AutoCareIdentity.Repositories
{
    public interface IMantenimientoRepository
    {
        List<Vehiculo> ObtenerVehiculos();
        List<TipoMantenimiento> ObtenerTiposMantenimiento();
        bool ExisteVehiculo(int idVehiculo);
        bool ExisteTipoMantenimiento(int idTipo);
        List<Mantenimiento> ListarTodos();
        Mantenimiento? ObtenerPorId(int id);
        void Crear(Mantenimiento m);
        void Actualizar(Mantenimiento m);
        void Eliminar(int id);
        void CambiarEstado(int id, string nuevoEstado);
    }

    public class MantenimientoRepository : IMantenimientoRepository
    {
        private readonly string _connectionString;

        public MantenimientoRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("MantenimientoConnection")!;
        }

        public List<Vehiculo> ObtenerVehiculos()
        {
            var lista = new List<Vehiculo>();
            using var cn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("SELECT Id, Placa, Marca, Modelo, Anio, Kilometraje FROM Vehiculos ORDER BY Placa", cn);
            cn.Open();
            using var dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                lista.Add(new Vehiculo
                {
                    Id = dr.GetInt32(0),
                    Placa = dr.GetString(1),
                    Marca = dr.GetString(2),
                    Modelo = dr.GetString(3),
                    Anio = dr.GetInt32(4),
                    Kilometraje = dr.GetInt32(5)
                });
            }
            return lista;
        }

        public List<TipoMantenimiento> ObtenerTiposMantenimiento()
        {
            var lista = new List<TipoMantenimiento>();
            using var cn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("SELECT Id, Nombre, Descripcion FROM TiposMantenimiento ORDER BY Nombre", cn);
            cn.Open();
            using var dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                lista.Add(new TipoMantenimiento
                {
                    Id = dr.GetInt32(0),
                    Nombre = dr.GetString(1),
                    Descripcion = dr.GetString(2)
                });
            }
            return lista;
        }

        public bool ExisteVehiculo(int idVehiculo)
        {
            using var cn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("SELECT COUNT(1) FROM Vehiculos WHERE Id = @Id", cn);
            cmd.Parameters.AddWithValue("@Id", idVehiculo);
            cn.Open();
            return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
        }

        public bool ExisteTipoMantenimiento(int idTipo)
        {
            using var cn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("SELECT COUNT(1) FROM TiposMantenimiento WHERE Id = @Id", cn);
            cmd.Parameters.AddWithValue("@Id", idTipo);
            cn.Open();
            return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
        }

        public List<Mantenimiento> ListarTodos()
        {
            var lista = new List<Mantenimiento>();
            string sql = @"
                SELECT m.Id, m.IdVehiculo, m.IdTipoMantenimiento, m.Fecha, m.Hora,
                       m.Kilometraje, m.Estado, m.Observaciones,
                       v.Placa, CONCAT(v.Marca, ' ', v.Modelo, ' (', v.Anio, ')') AS VehiculoDetalle,
                       t.Nombre AS NombreTipo
                FROM Mantenimientos m
                INNER JOIN Vehiculos v ON m.IdVehiculo = v.Id
                INNER JOIN TiposMantenimiento t ON m.IdTipoMantenimiento = t.Id
                ORDER BY m.Fecha DESC, m.Hora DESC";

            using var cn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(sql, cn);
            cn.Open();
            using var dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                lista.Add(new Mantenimiento
                {
                    Id = dr.GetInt32(0),
                    IdVehiculo = dr.GetInt32(1),
                    IdTipoMantenimiento = dr.GetInt32(2),
                    Fecha = dr.GetDateTime(3),
                    Hora = dr.GetTimeSpan(4),
                    Kilometraje = dr.GetInt32(5),
                    Estado = dr.GetString(6),
                    Observaciones = dr.IsDBNull(7) ? null : dr.GetString(7),
                    PlacaVehiculo = dr.GetString(8),
                    VehiculoDetalle = dr.GetString(9),
                    NombreTipoMantenimiento = dr.GetString(10)
                });
            }
            return lista;
        }

        public Mantenimiento? ObtenerPorId(int id)
        {
            string sql = "SELECT Id, IdVehiculo, IdTipoMantenimiento, Fecha, Hora, Kilometraje, Estado, Observaciones FROM Mantenimientos WHERE Id = @Id";
            using var cn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(sql, cn);
            cmd.Parameters.AddWithValue("@Id", id);
            cn.Open();
            using var dr = cmd.ExecuteReader();
            if (dr.Read())
            {
                return new Mantenimiento
                {
                    Id = dr.GetInt32(0),
                    IdVehiculo = dr.GetInt32(1),
                    IdTipoMantenimiento = dr.GetInt32(2),
                    Fecha = dr.GetDateTime(3),
                    Hora = dr.GetTimeSpan(4),
                    Kilometraje = dr.GetInt32(5),
                    Estado = dr.GetString(6),
                    Observaciones = dr.IsDBNull(7) ? null : dr.GetString(7)
                };
            }
            return null;
        }

        public void Crear(Mantenimiento m)
        {
            string sql = @"INSERT INTO Mantenimientos (IdVehiculo, IdTipoMantenimiento, Fecha, Hora, Kilometraje, Estado, Observaciones)
                           VALUES (@IdVehiculo, @IdTipoMantenimiento, @Fecha, @Hora, @Kilometraje, @Estado, @Observaciones)";
            using var cn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(sql, cn);
            cmd.Parameters.AddWithValue("@IdVehiculo", m.IdVehiculo);
            cmd.Parameters.AddWithValue("@IdTipoMantenimiento", m.IdTipoMantenimiento);
            cmd.Parameters.AddWithValue("@Fecha", m.Fecha.Date);
            cmd.Parameters.AddWithValue("@Hora", m.Hora);
            cmd.Parameters.AddWithValue("@Kilometraje", m.Kilometraje);
            cmd.Parameters.AddWithValue("@Estado", m.Estado);
            cmd.Parameters.AddWithValue("@Observaciones", (object?)m.Observaciones ?? DBNull.Value);
            cn.Open();
            cmd.ExecuteNonQuery();
        }

        public void Actualizar(Mantenimiento m)
        {
            string sql = @"UPDATE Mantenimientos
                           SET IdVehiculo = @IdVehiculo,
                               IdTipoMantenimiento = @IdTipoMantenimiento,
                               Fecha = @Fecha,
                               Hora = @Hora,
                               Kilometraje = @Kilometraje,
                               Estado = @Estado,
                               Observaciones = @Observaciones
                           WHERE Id = @Id";
            using var cn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(sql, cn);
            cmd.Parameters.AddWithValue("@Id", m.Id);
            cmd.Parameters.AddWithValue("@IdVehiculo", m.IdVehiculo);
            cmd.Parameters.AddWithValue("@IdTipoMantenimiento", m.IdTipoMantenimiento);
            cmd.Parameters.AddWithValue("@Fecha", m.Fecha.Date);
            cmd.Parameters.AddWithValue("@Hora", m.Hora);
            cmd.Parameters.AddWithValue("@Kilometraje", m.Kilometraje);
            cmd.Parameters.AddWithValue("@Estado", m.Estado);
            cmd.Parameters.AddWithValue("@Observaciones", (object?)m.Observaciones ?? DBNull.Value);
            cn.Open();
            cmd.ExecuteNonQuery();
        }

        public void Eliminar(int id)
        {
            using var cn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("DELETE FROM Mantenimientos WHERE Id = @Id", cn);
            cmd.Parameters.AddWithValue("@Id", id);
            cn.Open();
            cmd.ExecuteNonQuery();
        }

        public void CambiarEstado(int id, string nuevoEstado)
        {
            using var cn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("UPDATE Mantenimientos SET Estado = @Estado WHERE Id = @Id", cn);
            cmd.Parameters.AddWithValue("@Id", id);
            cmd.Parameters.AddWithValue("@Estado", nuevoEstado);
            cn.Open();
            cmd.ExecuteNonQuery();
        }
    }
}