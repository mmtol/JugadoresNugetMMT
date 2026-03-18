using JugadoresNugetMMT.Models;
using System.Xml.Linq;

namespace JugadoresNugetMMT.Repositories
{
    public class RepositoryJugadores
    {
        private XDocument doc;

        public RepositoryJugadores()
        {
            //para leer un recurso incrustado necesitamos el namespace del proyecto y ç
            //si estuviera en una carpeta tambien el nombre de la carpeta y el file name
            string resourceName = "JugadoresNugetMMT.jugadores.xml";
            //los datos se recuperan mediante stream
            Stream stream = GetType().Assembly.GetManifestResourceStream(resourceName);
            //el fichero xml se almacena en doc mediante load
            doc = XDocument.Load(stream);
        }

        public List<Jugador> GetJugadores()
        {
            var consulta = from datos in doc.Descendants("jugador")
                           select datos;
            List<Jugador> jugadores = new List<Jugador>();
            foreach (var tag in consulta)
            {
                Jugador j = new Jugador();
                j.Numero = int.Parse(tag.Element("numero").Value);
                j.Nombre = tag.Element("nombre").Value;
                j.Posicion = tag.Element("posicion").Value;
                j.Edad = int.Parse(tag.Element("edad").Value);
                j.Imagen = tag.Element("imagen").Value;
                jugadores.Add(j);
            }

            return jugadores;
        }
    }
}
