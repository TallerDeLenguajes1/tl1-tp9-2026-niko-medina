using Tag;
using System.Text;

// El programa deberá leer esta información, cargar en una instancia de una clase Id3v1Tag y luego
//mostrar por consola el título, artista, álbum y año de la canción.

string ruta = "../archivos/archivo.mp3";

if (File.Exists(ruta))
{
    using FileStream fs = File.OpenRead(ruta);

    fs.Seek(-128, SeekOrigin.End); // empezar a leer desde el final - 128 bytes
    byte[] buffer = new byte[128];

    Encoding ascii = Encoding.ASCII;

    int v = fs.Read(buffer, 0, 128);

    string header = ascii.GetString(buffer, 0, 3);

    if (header == "TAG")
    {
        // leer los otros datos
        Id3v1Tag mp3 = new Id3v1Tag
        {
            Titulo = ascii.GetString(buffer, 3, 30),
            Artista = ascii.GetString(buffer, 33, 30),
            Album = ascii.GetString(buffer, 63, 30),
            Anio = ascii.GetString(buffer, 93, 4),
            Comentario = ascii.GetString(buffer, 97, 30),
            Genero = buffer[127]
        };

        // mostrar datos
        Console.WriteLine($"Título: {mp3.Titulo}");
        Console.WriteLine($"Artista: {mp3.Artista}");
        Console.WriteLine($"Album: {mp3.Album}");
        Console.WriteLine($"Año: {mp3.Anio}");
    } else
    {
        Console.WriteLine("No se pudo leer el Tag");
    }
} else
{
    Console.WriteLine("No existe el archivo.");
}
