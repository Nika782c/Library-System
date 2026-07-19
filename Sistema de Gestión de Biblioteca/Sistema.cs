using System;
using System.Diagnostics;
using System.Numerics;
using Microsoft.Data.SqlClient;

class program
{
    public static void Main(string[] args)
    {
        var DB = new Base();
        bool continuar = true;

        while (continuar)
        {
            Libro l=new Libro();
            Usuario U=new Usuario();
            Prestamo P=new Prestamo();

            Console.WriteLine("Bienvenido a la Biblioteca que deceas hacer hoy");
            Console.WriteLine("Menu:\n1.Ver Libros\n2:Registra Usuarios\n3:Prestamo de libro\n4:Devolver libro\n5:Admin\n0:Exit\n");
            int elecion=Convert.ToInt32(Console.ReadLine());

            switch (elecion)
            {
                case 1:
                    Console.Clear();
                    List<Libro>libro=new List<Libro>();
                    DB.Abrir();
                    string query = "SELECT * FROM Libros";
                    SqlCommand cmd= new SqlCommand(query,DB.Connection);
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        libro.Add(new Libro
                        {
                           IdLibro = (int)reader["IdLibro"],
                           Titulo = reader["Titulo"].ToString(),
                           Autor= reader["Autor"].ToString(),
                           Disponible = Convert.ToBoolean(reader["Disponible"])
                        }); 
                    }
                    DB.Cerrar();
                    Console.WriteLine("Libros en inventario");
                    foreach (var L in libro)
                    {
                        string Disponibilidad = L.Disponible ? "Si" : "No";
                        Console.WriteLine($"ID: {L.IdLibro} | Name: {L.Titulo} | Autor: {L.Autor} | Stock: {Disponibilidad}");
                    }
                    break;
                case 2:
                    Console.Clear();
                    Console.WriteLine("Registar Nuevo Usuario");
                    Console.WriteLine("Ingresa el Nombre del Usuario");
                    U.Nombre = Console.ReadLine();
                    Console.WriteLine("Ingresa el Email");
                    U.Email = Console.ReadLine();

                    string agregar = "INSERT INTO Usuarios(Nombre,Email)" +
                                     "VALUES (@Nombre,@Email)";
                    try
                    {
                        DB.Abrir();
                        using(var add=new SqlCommand(agregar, DB.Connection))
                        {
                            add.Parameters.AddWithValue("@Nombre",U.Nombre);
                            add.Parameters.AddWithValue("@Email", U.Email);

                            int filasA = add.ExecuteNonQuery();
                            if (filasA > 0)
                            {
                                Console.WriteLine("Datos ingersados exitosamente");
                            }
                            else
                            {
                                Console.WriteLine("Error al agregar datos");
                            }

                        }
                    }
                    catch(Exception ex)
                    {
                        Console.WriteLine("Error adding data: " + ex.Message);
                    }
                    finally
                    {
                        DB.Cerrar();
                    }
                    break;
                case 3:
                    Console.Clear();
                    Console.WriteLine("ingresa el ID del libro");
                    int IdLibro=Convert.ToInt32(Console.ReadLine());

                    Console.WriteLine("ingresa el ID de usuario");
                    int IdUsuario=Convert.ToInt32(Console.ReadLine());

                    DB.Abrir();

                    string InsertPrestamo = "INSERT INTO Prestamos (IdLibro, IdUsuario, FechaPrestamo, FechaDevolucion) " +
                                            "VALUES (@IdLibro, @IdUsuario, GETDATE(), NULL)";

                    using (var insert=new SqlCommand(InsertPrestamo, DB.Connection))
                    {
                        insert.Parameters.AddWithValue("@IdLibro", IdLibro);
                        insert.Parameters.AddWithValue("@IdUsuario", IdUsuario);
                        insert.ExecuteNonQuery();
                    }

                    string updateLibro = "UPDATE Libros SET Disponible = 0 WHERE IdLibro = @IdLibro";

                    using (var update=new SqlCommand(updateLibro,DB.Connection))
                    {
                        update.Parameters.AddWithValue("@IdLibro", IdLibro);
                        update.ExecuteNonQuery();
                    }
                    DB.Cerrar();
                    Console.WriteLine("Préstamo registrado correctamente.");
                    break;
                case 4:
                    Console.Clear();
                    Console.WriteLine("ingresa el ID del libro que deseas devolver");
                    int idlibrodev=Convert.ToInt32(Console.ReadLine());

                    Console.WriteLine("ingresa el ID de usuario");
                    int idusuariodev=Convert.ToInt32(Console.ReadLine());

                    DB.Abrir();

                    string devolver = "UPDATE Prestamos SET FechaDevolucion = GETDATE() " +
                                      "WHERE IdLibro = @IdLibro AND IdUsuario = @IdUsuario AND FechaDevolucion IS NULL";

                    using (var back=new SqlCommand(devolver, DB.Connection))
                    {
                        back.Parameters.AddWithValue("@IdLibro", idlibrodev);
                        back.Parameters.AddWithValue("@IdUsuario", idusuariodev);
                        back.ExecuteNonQuery();
                    }

                    string UpdateLibro = "UPDATE Libros SET Disponible = 1 WHERE IdLibro = @IdLibro";

                    using (var updatel = new SqlCommand(UpdateLibro, DB.Connection))
                    {
                        updatel.Parameters.AddWithValue("@Idlibro", idlibrodev);
                        updatel.ExecuteNonQuery();
                    }
                    DB.Cerrar();
                    Console.WriteLine("Gracias por devolver el libro.");
                    break;
                case 5:
                    Console.Clear();
                    Console.WriteLine("Ingresa la contrseña:contraseña es 0");
                    int contraseña=Convert.ToInt32(Console.ReadLine());
                    if (contraseña ==0)
                    {
                        Console.Clear();
                        Console.WriteLine("Bienvenido Administrador");
                        List<Libro> Book = new List<Libro>();
                        DB.Abrir();
                        string consulta = "SELECT * FROM Libros";
                        SqlCommand Cmd = new SqlCommand(consulta, DB.Connection);
                        SqlDataReader Reader = Cmd.ExecuteReader();
                        while (Reader.Read())
                        {
                            Book.Add(new Libro
                            {
                                IdLibro = (int)Reader["IdLibro"],
                                Titulo = Reader["Titulo"].ToString(),
                                Autor = Reader["Autor"].ToString(),
                                Disponible = Convert.ToBoolean(Reader["Disponible"])
                            });
                        }
                        DB.Cerrar();
                        Console.WriteLine("Libros en inventario");
                        foreach (var L in Book)
                        {
                            string Disponibilidad = L.Disponible ? "Si" : "No";
                            Console.WriteLine($"ID: {L.IdLibro} | Name: {L.Titulo} | Autor: {L.Autor} | Stock: {Disponibilidad}");
                        }

                        List<Usuario> Usuarios = new List<Usuario>();
                        DB.Abrir();
                        string usu = "SELECT * FROM Usuarios";
                        SqlCommand Usu = new SqlCommand(usu, DB.Connection);
                        SqlDataReader usur= Usu.ExecuteReader();
                        while(usur.Read())
                        {
                            Usuarios.Add(new Usuario
                            {
                                IdUsuario = (int)usur["IdUsuario"],
                                Nombre = usur["Nombre"].ToString(),
                                Email= usur["Email"].ToString()
                            });

                        }
                        DB.Cerrar();
                        Console.WriteLine("Lista de Usuarios");
                        foreach(var us in Usuarios)
                        {
                            Console.WriteLine($"ID:{us.IdUsuario}| Nombre: {us.Nombre}| Email: {us.Email}");
                        }

                        List<PrestamoDetalle> prestamos = new List<PrestamoDetalle>();
                        DB.Abrir();
                        string pres = @"SELECT P.IdPrestamo, P.IdLibro, P.IdUsuario, L.Titulo, U.Nombre, 
                                      P.FechaPrestamo, P.FechaDevolucion
                                        FROM Prestamos P
                                        INNER JOIN Libros L ON P.IdLibro = L.IdLibro
                                        INNER JOIN Usuarios U ON P.IdUsuario = U.IdUsuario";
                        SqlCommand Pres = new SqlCommand(pres, DB.Connection);
                        SqlDataReader PRE= Pres.ExecuteReader();
                        while (PRE.Read())
                        {
                            prestamos.Add(new PrestamoDetalle
                            {        
                                IdPrestamo = (int)PRE["IdPrestamo"],
                                TituloLibro = PRE["Titulo"].ToString(),
                                NombreUsuario = PRE["Nombre"].ToString(),
                                FechaPrestamo = Convert.ToDateTime(PRE["FechaPrestamo"]),
                                FechaDevolucion = PRE["FechaDevolucion"] == DBNull.Value
                                                  ? (DateTime?)null
                                                   : Convert.ToDateTime(PRE["FechaDevolucion"])
                            });

                        }
                        DB.Cerrar();
                        Console.WriteLine("Lista de Prestamos");
                        foreach (var p in prestamos)
                        {
                            string devolucion = p.FechaDevolucion.HasValue ? p.FechaDevolucion.ToString() : "No devuelto";
                            Console.WriteLine($"ID Prestamo: {p.IdPrestamo} | Libro: {p.TituloLibro} | Usuario: {p.NombreUsuario} " +
                                              $"| Fecha Prestamo: {p.FechaPrestamo} | Fecha Devolucion: {devolucion}");
                        }

                    }
                    else
                    {
                        Console.WriteLine("Contreseña erronea");
                    }

                    break;
                case 0:
                    Console.WriteLine("Adios");
                    continuar = false;
                    break;
            }

            if (continuar)
            {
                Console.WriteLine("Volver s/n");
                string volver = Console.ReadLine().ToLower();
                if (volver == "s")
                {
                    continuar = true;
                    Console.Clear();
                }
                else
                {
                    continuar = false;
                }
            }
        }
        

    }

}
public class PrestamoDetalle
{
    public int IdPrestamo { get; set; }
    public string TituloLibro { get; set; }
    public string NombreUsuario { get; set; }
    public DateTime FechaPrestamo { get; set; }
    public DateTime? FechaDevolucion { get; set; }
}

public class Libro
{
    public int IdLibro{ get; set; }
    public string Titulo { get; set;}
    public string Autor {  get; set; }
    public bool Disponible { get; set; }
}
public class Usuario
{
    public int IdUsuario {  get; set; }
    public string Nombre { get; set; }
    public string Email {  get; set; }
}
public class Prestamo
{
    public int IdPrestamo { get; set; }
    public int IdLibro { get; set; }
    public int IdUsuario { get; set; }
    public DateTime FechaPrestamo { get; set;}
    public DateTime? FechaDevolucion { get; set;}
}
public class Base
{
    public SqlConnection Connection {  get;private set; }

    public void Abrir()
    {
        try
        {
            string cadena = @"Data Source=LAPTOP-CQ1SCR2U\SQLEXPRESS;Initial Catalog=BibliotecaDB;Integrated Security=True;TrustServerCertificate=True;";
            Connection = new SqlConnection(cadena);
            Connection.Open();
            
        }
        catch(Exception ex) 
        {
            Console.WriteLine("Error opening the connection: " + ex.Message);
        }

    }
    public void Cerrar()
    {
        try
        {
            Connection.Close();
            
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error closing connection: " + ex.Message);
        }
    }



}