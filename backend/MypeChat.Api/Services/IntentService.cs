namespace MypeChat.Api.Services
{
    public class IntentService
    {
        public string ProcesarMensaje(string mensaje)
        {
            if (string.IsNullOrWhiteSpace(mensaje))
                return "No recibí ningún mensaje. ¿En qué te puedo ayudar?";

            var texto = mensaje.ToLower().Trim();

            // Saludos
            if (Contiene(texto, "hola", "buenos", "buenas", "hey", "saludos"))
                return "¡Hola! Bienvenido a nuestra tienda. Puedes preguntarme por productos, precios, disponibilidad o cómo comprar.";

            // Catálogo / Productos
            if (Contiene(texto, "producto", "productos", "catálogo", "catalogo", "qué venden", "que venden"))
                return "Tenemos varios productos disponibles. ¿Buscas algo en específico? También puedes decirme una categoría.";

            // Precios
            if (Contiene(texto, "precio", "precios", "cuánto", "cuanto", "costo", "vale"))
                return "¿De qué producto te gustaría saber el precio? Dime el nombre y te lo confirmo.";

            // Disponibilidad / Stock
            if (Contiene(texto, "disponible", "hay", "stock", "existencia", "tienen"))
                return "Dime el nombre del producto y te confirmo si tenemos disponibilidad.";

            // Comprar / Pedido
            if (Contiene(texto, "comprar", "pedido", "ordenar", "encargar", "quiero"))
                return "¡Claro! Para realizar un pedido dime qué producto deseas y la cantidad. Luego te generaré el enlace de pago.";

            // Envíos
            if (Contiene(texto, "envío", "envio", "entrega", "shipping", "domicilio"))
                return "Realizamos envíos a todo el país. El costo y tiempo dependen de tu ubicación. ¿Desde qué departamento escribes?";

            // Gracias
            if (Contiene(texto, "gracias", "thank", "ok", "vale", "perfecto"))
                return "¡Con gusto! Si necesitas algo más, aquí estoy.";

            // Despedida
            if (Contiene(texto, "adiós", "adios", "chao", "hasta luego", "bye"))
                return "¡Hasta luego! Que tengas un excelente día.";

            // Respuesta por defecto
            return "No entendí bien tu mensaje. Puedes preguntarme sobre:\n• Productos / Catálogo\n• Precios\n• Disponibilidad\n• Cómo comprar\n• Envíos";
        }

        private bool Contiene(string texto, params string[] palabras)
        {
            return palabras.Any(p => texto.Contains(p));
        }
    }
}