using System.IO;

string ruta;
ruta  = "../archivos";
/*
do{
    // solicitar al usuario que ingrese el path de un directorio que desea analizar
    Console.WriteLine("Ingrese la ruta del directorio");
    ruta  = Console.ReadLine();
    // validar si el directorio ingresado existe.
    if(!Directory.Exists(ruta)){
    // Si no existe, deberá notificar al usuario y solicitarle que ingrese un path válido nuevamente    
        Console.WriteLine("No existe la ruta especificada.");
    }    
} while (!Directory.Exists(ruta));
*/
//listar en la consola Todas las carpetas que se encuentran en ese path (nombre)
Console.WriteLine("El directorio contiene los siguientes subdirectorios:");
string [] carpetas = Directory.GetDirectories(ruta);
foreach(string carpeta in carpetas){
    // listar carpetas
    Console.WriteLine(carpeta);
}
            
//listar los archivos que se encuentran directamente en esa carpeta (nombre de archivo y tamaño en kilobytes)
Console.WriteLine("El directorio contiene los siguientes archivos:");
DirectoryInfo di = new DirectoryInfo(ruta);
FileInfo[] archivos = di.GetFiles();
foreach(FileInfo archivo in archivos){
    // listar archivos
    double kb = archivo.Length / 1000;
    Console.WriteLine($"{archivo.Name}: {Math.Round(kb,2)} KB");
}

// crear un archivo con extensión csv, llamado "reporte_archivos.csv" en el mismo directorio que se está analizando
string rutaArchivo = Path.Combine(ruta, "reporte_archivos.csv");
// Este archivo CSV deberá contener la siguiente información en columnas separadas: 
// nombre del archivo con su extension
// tamanio del archivo en kb, redondeado a dos decimales
// fecha y hora de ultima modificacion
if (!File.Exists(rutaArchivo)){
    using (StreamWriter sw = new StreamWriter(rutaArchivo))
        {
            foreach(FileInfo archivo in archivos){
                // listar archivos
                double kb = archivo.Length / 1000;
                sw.WriteLine($"{archivo.Name};{Math.Round(kb,2)};{archivo.LastWriteTime}");
            }
        } 
}
