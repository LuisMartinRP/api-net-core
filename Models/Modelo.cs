using System.Text.Json;

namespace ApiTenis.Models
{
    public class Modelo
    {
        public Guid id { get; set; }
        public string nombre_modelo { get; set; }
        public string marca { get; set; }
        public string descripcion { get; set; }
        public double precio_min { get; set; }
        public double precio_max { get; set; }
        public List<ColorDto> colores { get; set; }
        public List<TallaDto> tallas { get; set; }


        public static List<Modelo> GetModels()
        {
            List<Modelo> models = new List<Modelo>();

            string query = @"SELECT m.id, m.nombre_modelo, m.marca, m.descripcion,MIN(s.precio_unitario) AS precio_min, MAX(s.precio_unitario) AS precio_max, json_agg(
                                DISTINCT jsonb_build_object(
                                    'id', c.id,
                                    'nombre', c.color
                                )
                            )  AS colores, json_agg(
                                DISTINCT jsonb_build_object(
                                    'id', me.id,
                                    'nombre', me.medida
                                )
                            )  AS tallas FROM modelo m 
                            INNER JOIN stock s ON s.id_modelo = m.id 
                            JOIN color c ON c.id = s.id_color 
                            JOIN medida me ON me.id = s.id_medida
                            WHERE s.cantidad > 0 GROUP BY m.id, m.nombre_modelo, m.marca, m.descripcion";

            DataBase db = new DataBase();

            models = db.EjecutarSelect(query, r => new Modelo
            {
                id = r.GetGuid(0),
                nombre_modelo = r.GetString(1),
                marca = r.GetString(2),
                descripcion = r.GetString(3),
                precio_min = r.GetDouble(4),
                precio_max = r.GetDouble(5),
                colores = JsonSerializer.Deserialize<List<ColorDto>>(
                    r.GetString(6)
                ),
                tallas = JsonSerializer.Deserialize<List<TallaDto>>(
                    r.GetString(7)
                )
            });

            return models;
        }
    }

    public class ColorDto
    {
        public Guid id { get; set; }
        public string nombre { get; set; }
    }

    public class TallaDto
    {
        public Guid id { get; set; }
        public string nombre { get; set; }
    }
}
