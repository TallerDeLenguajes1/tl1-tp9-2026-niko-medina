using System.IO;

string ruta;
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

//listar en la consola Todas las carpetas que se encuentran en ese path (nombre)
// los archivos que se encuentran directamente en esa carpeta (nombre de archivo y tamaño en kilobytes)


// crear un archivo con extensión csv, llamado "reporte_archivos.csv" en el mismo directorio que se está analizando
// Este archivo CSV deberá contener la siguiente información en columnas separadas: 
// nombre del archivo con su extension
// tamanio del archivo en kb, redondeado a dos decimales
// fecha y hora de ultima modificacion
