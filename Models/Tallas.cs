namespace ApiTenis.Models
{
    public class Tallas
    {
        public Guid id { get; set; }
        public string medida { get; set; }
        public float precio_unitario { get; set; }

        public static List<Tallas> GetSizeModelColor(Guid id_modelo, Guid id_color)
        {
            List<Tallas> tallas = new List<Tallas>();

            string query = @"SELECT m.*, s.precio_unitario FROM stock s JOIN medida m ON m.id = s.id_medida WHERE s.id_color = @id_color AND s.id_modelo = @id_modelo AND s.cantidad > 0";
            var parametros = new Dictionary<string, object>
            {
                { "@id_modelo", id_modelo },
                { "@id_color", id_color }
            };
            DataBase db = new DataBase();

            tallas = db.EjecutarSelectWithParams(query, parametros, r => new Tallas
            {
                id = r.GetGuid(0),
                medida = r.GetString(1),
                precio_unitario = r.GetFloat(2)
            });

            return tallas;
        }

        public static List<Tallas> getSize()
        {
            List<Tallas> tallas = new List<Tallas>();

            string query = @"SELECT * FROM medida ORDER BY medida";
            DataBase db = new DataBase();

            tallas = db.EjecutarSelect(query, r => new Tallas
            {
                id = r.GetGuid(0),
                medida = r.GetString(1)
            });

            return tallas;
        }
    }

}
