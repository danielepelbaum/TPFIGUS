using Microsoft.Data.SqlClient;
using Dapper;

namespace TPFIGUS.Models;

public class BD
{
    private static string _connectionString = @"Server=localhost;Database=albumm;Integrated Security=true;TrustServerCertificate=true;";

    public static List<Jugador> SobreActual = new List<Jugador>();

    public static List<Jugador> ObtenerJugadores()
    {
        List<Jugador> lista = new List<Jugador>();

        using (SqlConnection connection = new SqlConnection(_connectionString))
        {
            string query = "SELECT * FROM Jugador";

            lista = connection.Query<Jugador>(query).ToList();
        }

        return lista;
    }

    public static List<Jugador> AbrirSobre()
    {
        List<Jugador> jugadores = ObtenerJugadores();
        List<Jugador> sobre = new List<Jugador>();

        Random random = new Random();

        for (int i = 0; i < 5; i++)
        {
            int posicion = random.Next(jugadores.Count);

            sobre.Add(jugadores[posicion]);

            jugadores.RemoveAt(posicion);
        }

        SobreActual = sobre;

        return sobre;
    }

    public static List<Figurita> ObtenerFiguritas()
    {
        List<Figurita> lista = new List<Figurita>();

        using (SqlConnection connection = new SqlConnection(_connectionString))
        {
            string query = "SELECT F.ID, F.idJugador, F.numero, F.cantidad, J.nombre, J.IdSeleccion, S.nombre AS seleccion FROM Figurita F INNER JOIN Jugador J ON F.idJugador = J.Id INNER JOIN Seleccion S ON J.IdSeleccion = S.ID ORDER BY J.IdSeleccion, F.numero";;

            lista = connection.Query<Figurita>(query).ToList();
        }

        return lista;
    }

    public static Figurita BuscarFigurita(int idJugador)
    {
        Figurita miFigurita = null;

        using (SqlConnection connection = new SqlConnection(_connectionString))
        {
            string query = "SELECT * FROM Figurita WHERE idJugador = @pId";

            miFigurita = connection.QueryFirstOrDefault<Figurita>(query, new { pId = idJugador });
        }

        return miFigurita;
    }

    public static void AgregarFigurita(Figurita figurita)
    {
        using (SqlConnection connection = new SqlConnection(_connectionString))
        {
            string query = "INSERT INTO Figurita(idJugador, numero, cantidad) VALUES (@pJugador,@pNumero,@pCantidad)";

            connection.Execute(query, new
            {
                pJugador = figurita.idJugador,
                pNumero = figurita.numero,
                pCantidad = figurita.cantidad
            });
        }
    }

    public static void ActualizarCantidad(int idJugador)
    {
        using (SqlConnection connection = new SqlConnection(_connectionString))
        {
            string query = "UPDATE Figurita SET cantidad = cantidad + 1 WHERE idJugador = @pId";

            connection.Execute(query, new { pId = idJugador });
        }
    }

    public static List<Figurita> ObtenerRepetidas()
    {
        List<Figurita> lista = new List<Figurita>();

        using (SqlConnection connection = new SqlConnection(_connectionString))
        {
            string query = "SELECT F.ID, F.idJugador, F.numero, F.cantidad, J.nombre, J.IdSeleccion, S.nombre AS seleccion FROM Figurita F INNER JOIN Jugador J ON F.idJugador = J.Id INNER JOIN Seleccion S ON J.IdSeleccion = S.ID WHERE F.cantidad > 1 ORDER BY J.IdSeleccion, F.numero";
            lista = connection.Query<Figurita>(query).ToList();
        }

        return lista;
    }
}