using MiWebAPI.Models;
using System.Data;
using System.Data.SqlClient;

namespace MiWebAPI.Data
{
    public class UsuarioData
    {
        private readonly string _cadenaSQL;
        private readonly ILogger<UsuarioData> _logger;

        public UsuarioData(IConfiguration configuration, ILogger<UsuarioData> logger)
        {
            _cadenaSQL = configuration.GetConnectionString("CadenaSQL")
                ?? throw new InvalidOperationException("La cadena de conexión 'CadenaSQL' no está configurada.");
            _logger = logger;
        }

        public async Task<List<USUARIO>> Lista()
        {
            var lista = new List<USUARIO>();

            try
            {
                using var conexion = new SqlConnection(_cadenaSQL);
                using var cmd = new SqlCommand("sp_Usuario_Consultar", conexion)
                {
                    CommandType = CommandType.StoredProcedure
                };

                await conexion.OpenAsync();
                using var dr = await cmd.ExecuteReaderAsync();

                while (await dr.ReadAsync())
                {
                    lista.Add(MapearUsuario(dr));
                }
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "Error al listar los usuarios.");
                throw;
            }

            return lista;
        }

        public async Task<USUARIO?> Obtener(int id)
        {
            try
            {
                using var conexion = new SqlConnection(_cadenaSQL);
                using var cmd = new SqlCommand("sp_Usuario_Consultar", conexion)
                {
                    CommandType = CommandType.StoredProcedure
                };

                cmd.Parameters.Add("@ID_USUARIO", SqlDbType.Int).Value = id;

                await conexion.OpenAsync();
                using var dr = await cmd.ExecuteReaderAsync();

                if (await dr.ReadAsync())
                {
                    return MapearUsuario(dr);
                }

                return null;
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "Error al obtener el usuario con ID {Id}.", id);
                throw;
            }
        }

        public async Task<RespuestaOperacion> Crear(USUARIO objeto)
        {
            var respuesta = new RespuestaOperacion();

            try
            {
                using var conexion = new SqlConnection(_cadenaSQL);
                using var cmd = new SqlCommand("sp_Usuario_Guardar", conexion)
                {
                    CommandType = CommandType.StoredProcedure
                };

                cmd.Parameters.Add("@ID_USUARIO", SqlDbType.Int).Value = DBNull.Value;
                cmd.Parameters.Add("@NOMBRE", SqlDbType.VarChar, 100).Value = (object?)objeto.Nombre ?? DBNull.Value;
                cmd.Parameters.Add("@CORREO", SqlDbType.VarChar, 100).Value = (object?)objeto.Correo ?? DBNull.Value;
                cmd.Parameters.Add("@CONTRASEÑA", SqlDbType.VarChar, 255).Value = (object?)objeto.Contrasena ?? DBNull.Value;

                await conexion.OpenAsync();
                using var dr = await cmd.ExecuteReaderAsync();

                if (await dr.ReadAsync())
                {
                    respuesta.Exito = true;
                    respuesta.Mensaje = "Usuario creado correctamente";
                    respuesta.Objeto = Convert.ToInt32(dr["ID_USUARIO"]);
                }
                else
                {
                    respuesta.Exito = false;
                    respuesta.Mensaje = "No se pudo obtener el ID del usuario generado.";
                }
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "Error SQL al crear el usuario.");
                respuesta.Exito = false;
                respuesta.Mensaje = ex.Message;
            }

            return respuesta;
        }

        public async Task<RespuestaOperacion> Editar(USUARIO objeto)
        {
            var respuesta = new RespuestaOperacion();

            try
            {
                using var conexion = new SqlConnection(_cadenaSQL);
                using var cmd = new SqlCommand("sp_Usuario_Guardar", conexion)
                {
                    CommandType = CommandType.StoredProcedure
                };

                cmd.Parameters.Add("@ID_USUARIO", SqlDbType.Int).Value = objeto.IdUsuario;
                cmd.Parameters.Add("@NOMBRE", SqlDbType.VarChar, 100).Value = (object?)objeto.Nombre ?? DBNull.Value;
                cmd.Parameters.Add("@CORREO", SqlDbType.VarChar, 100).Value = (object?)objeto.Correo ?? DBNull.Value;
                cmd.Parameters.Add("@CONTRASEÑA", SqlDbType.VarChar, 255).Value = string.IsNullOrEmpty(objeto.Contrasena)
                    ? DBNull.Value
                    : objeto.Contrasena;

                await conexion.OpenAsync();
                await cmd.ExecuteNonQueryAsync();

                respuesta.Exito = true;
                respuesta.Mensaje = "Usuario actualizado correctamente";
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "Error SQL al editar el usuario {IdUsuario}.", objeto.IdUsuario);
                respuesta.Exito = false;
                respuesta.Mensaje = ex.Message;
            }

            return respuesta;
        }

        public async Task<RespuestaOperacion> Eliminar(int id)
        {
            var respuesta = new RespuestaOperacion();

            try
            {
                using var conexion = new SqlConnection(_cadenaSQL);
                using var cmd = new SqlCommand("sp_Usuario_Eliminar", conexion)
                {
                    CommandType = CommandType.StoredProcedure
                };

                cmd.Parameters.Add("@ID_USUARIO", SqlDbType.Int).Value = id;

                await conexion.OpenAsync();
                await cmd.ExecuteNonQueryAsync();

                respuesta.Exito = true;
                respuesta.Mensaje = "Usuario eliminado correctamente";
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "Error SQL al eliminar el usuario {Id}.", id);
                respuesta.Exito = false;
                respuesta.Mensaje = ex.Message;
            }

            return respuesta;
        }

        private static USUARIO MapearUsuario(SqlDataReader dr)
        {
            return new USUARIO
            {
                IdUsuario = Convert.ToInt32(dr["ID_USUARIO"]),
                Nombre = dr["NOMBRE"] != DBNull.Value ? dr["NOMBRE"].ToString()! : string.Empty,
                Correo = dr["CORREO"] != DBNull.Value ? dr["CORREO"].ToString()! : string.Empty,
                FechaUltimaModificacion = dr["FECHA_ULTIMA_MODIFICACION"] != DBNull.Value
                    ? Convert.ToDateTime(dr["FECHA_ULTIMA_MODIFICACION"])
                    : null
            };
        }
    }
}