using Microsoft.Data.SqlClient;
using Dapper;
namespace TPFIGUS.Models;

public class BD
{
private static string connectionString = @"Server=localhost;Database=figus;Integrated Security=true;TrustServerCertificate=true";


public static List<Jugador> ObtenerJugadores()
{
    List<Jugador> lista = new List<Jugador>();

    using(SqlConnection connection = new SqlConnection(_connectionString))
    {
        string query = "SELECT * FROM Jugadores";

        lista = connection.Query<Jugador>(query).ToList();
    }

    return lista;
}

public static List<Jugador> AbrirSobre()
{
    List<Jugador> jugadores = ObtenerJugadores();
    List<Jugador> sobre = new List<Jugador>();
    Random rnd = new Random();
    for(int i = 0; i < 5; i++)
    {
        int nro = rnd.Next(0, jugadores.Count);
        sobre.Add(jugadores[nro]);
        jugadores.RemoveAt(nro);
    }
    return sobre;
}

public static List<Figurita> ObtenerFiguritas()
{
    List<Figurita> lista = new List<Figurita>();

    using(SqlConnection connection = new SqlConnection(_connectionString))
    {
        string query = "SELECT * FROM Figurita";

        lista = connection.Query<Figurita>(query).ToList();
    }

    return lista;
}

public static Figurita BuscarFigurita(int idJugador)
{
    Figurita miFigurita = null;

    using(SqlConnection connection = new SqlConnection(_connectionString))
    {
        string query = "SELECT * FROM Figurita WHERE IdJugador = @pId";

        miFigurita = connection.QueryFirstOrDefault<Figurita>(query, new{pId = idJugador});
    }

    return miFigurita;
}

public static void AgregarFigurita(Figurita figurita)
{
    using(SqlConnection connection = new SqlConnection(_connectionString))
    {
        string query = "INSERT INTO Figurita(IdJugador, Numero, Cantidad) VALUES (@pJugador,@pNumero,@pCantidad)";

        connection.Execute(query, new{pJugador = figurita.IdJugador, pNumero = figurita.Numero, pCantidad = figurita.Cantidad});
    }
}

public static void ActualizarCantidad(int idJugador)
{
    using(SqlConnection connection = new SqlConnection(_connectionString))
    {
        string query ="UPDATE FiguritasUsuario SET Cantidad = Cantidad + 1 WHERE IdJugador = @pId";

        connection.Execute(query, new{pId = idJugador});
    }
}
}

