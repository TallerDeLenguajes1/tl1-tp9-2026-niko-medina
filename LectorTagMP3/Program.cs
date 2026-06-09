static class Id3v1Tag{
    string Header;
    string Titulo;
    string Artista;
    string Album;
    string Anio;
    string Comentario;
    string Genero;
}
// El programa deberá leer esta información, cargar en una instancia de una clase Id3v1Tag y luego
//mostrar por consola el título, artista, álbum y año de la canción.

string ruta = "../archivos/archivo.mp3";

using (FileStream fs = File.OpenRead(ruta))
{   // verificar que hayan al menos 128 bytes !!!

    fs.Seek(-128, SeekOrigin.End); // empezar a leer desde el final - 128 bytes
    byte[] buffer = new byte[128];
    
    Encoding ascii = Encoding.ASCII;
    
    fs.Read(buffer, 0, 128);

    string header = ascii.GetString(buffer, 0, 3);

    if(header == "TAG"){
        // leer los otros datos
        string titulo = ascii.GetString(buffer, 3, 30);
        string artista = ascii.GetString(buffer, 33, 30);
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
}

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