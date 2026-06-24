using Tag;
using System.IO;
using System.Text;
// El programa deberá leer esta información, cargar en una instancia de una clase Id3v1Tag y luego
//mostrar por consola el título, artista, álbum y año de la canción.

string ruta = "../archivos/archivo.mp3";

if (File.Exists(ruta))
{
    using FileStream fs = File.OpenRead(ruta);
    // verificar que hayan al menos 128 bytes !!!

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
    } else
    {
        Console.WriteLine("No se pudo leer el Tag");
    }
} else
{
    Console.WriteLine("No existe el archivo.");
}

    

    /*-------------EJEMPLO-------------
            byte[] bytes = new byte[fsSource.Length];
            int numBytesToRead = (int)fsSource.Length;
            int numBytesRead = 0;
            while (numBytesToRead > 0)
            {
                // Read may return anything from 0 to numBytesToRead.
                int n = fsSource.Read(bytes, numBytesRead, numBytesToRead);

                // Break when the end of the file is reached.
                if (n == 0)
                    break;

                numBytesRead += n;
                numBytesToRead -= n;
            }
    */
    
    /* ----------EJEMPLO---------------
    byte[] b = new byte[1024];
    UTF8Encoding temp = new UTF8Encoding(true);
    int readLen;
    while ((readLen = fs.Read(b,0,b.Length)) > 0)
    {
        Console.WriteLine(temp.GetString(b,0,readLen));
    }
    */


//Para abrir el archivo en modo de lectura binaria: System.IO.FileStream
// Método crucial para posicionar el lector al final del archivo: FileStream.Seek()
//Para leer los bytes del archivo: System.IO.BinaryReader o FileStream.Read()
//Para convertir los arreglos de bytes a texto: System.Text.Encoding: (ej:Encoding.GetEncoding("latin1")).


/*----------------Ejemplo Encoding ----------------------
using System;
using System.Text;

class Example
{
   static void Main()
   {
      string unicodeString = "This string contains the unicode character Pi (\u03a0)";

      // Create two different encodings.
      Encoding ascii = Encoding.ASCII;
      Encoding unicode = Encoding.Unicode;

      // Convert the string into a byte array.
      byte[] unicodeBytes = unicode.GetBytes(unicodeString);

      // Perform the conversion from one encoding to the other.
      byte[] asciiBytes = Encoding.Convert(unicode, ascii, unicodeBytes);
         
      // Convert the new byte[] into a char[] and then into a string.
      char[] asciiChars = new char[ascii.GetCharCount(asciiBytes, 0, asciiBytes.Length)];
      ascii.GetChars(asciiBytes, 0, asciiBytes.Length, asciiChars, 0);
      string asciiString = new string(asciiChars);

      // Display the strings created before and after the conversion.
      Console.WriteLine("Original string: {0}", unicodeString);
      Console.WriteLine("Ascii converted string: {0}", asciiString);
   }
}
// The example displays the following output:
//    Original string: This string contains the unicode character Pi (Π)
//    Ascii converted string: This string contains the unicode character Pi (?)
*/