namespace ApiTenis.Models
{
    public class ImagenModelo
    {
        public Guid id { get; set; }
        public Guid id_modelo { get; set; }
        public Guid id_color { get; set; }
        public string ruta_imagen { get; set; }
        public string ruta_imagen_produccion { get; set; }
        public int orden { get; set; }
        public string orientacion { get; set; }

        public static List<ImagenModelo> GetImagesCover()
        {
            List<ImagenModelo> covers = new List<ImagenModelo>();

            string query = @"SELECT * FROM imagen_modelos WHERE orden = 0";

            DataBase db = new DataBase();

            covers = db.EjecutarSelect(query, r => new ImagenModelo
            {
                id = r.GetGuid(0),
                id_modelo = r.GetGuid(1),
                id_color = r.GetGuid(2),
                ruta_imagen = r.GetString(3),                
                orden = r.GetInt32(4),
                ruta_imagen_produccion = r.GetString(5)
            });

            return covers;
        }

        public static List<ImagenModelo> GetImagesModelColor(Guid id_modelo, Guid id_color)
        {
            List<ImagenModelo> images = new List<ImagenModelo>();
            string query = @"SELECT * FROM imagen_modelos WHERE id_modelo = @id_modelo AND id_color = @id_color AND orden > 0 ORDER BY orden";
            var parametros = new Dictionary<string, object>
            {
                { "@id_modelo", id_modelo },
                { "@id_color", id_color }
            };
            DataBase db = new DataBase();

            images = db.EjecutarSelectWithParams(query, parametros, r => new ImagenModelo
            {
                id = r.GetGuid(0),
                id_modelo = r.GetGuid(1),
                id_color = r.GetGuid(2),
                ruta_imagen = r.GetString(3),                
                orden = r.GetInt32(4),
                ruta_imagen_produccion = r.GetString(5),
                orientacion = r.GetString(6)
            });

            return images;
        }
    }
}
