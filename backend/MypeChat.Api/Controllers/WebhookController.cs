using Microsoft.AspNetCore.Mvc;
using MypeChat.Api.Services;

namespace MypeChat.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class WebhookController : ControllerBase
    {
        private readonly IntentService _intentService;

        public WebhookController(IntentService intentService)
        {
            _intentService = intentService;
        }

        // GET: Verificación del webhook (lo usa Meta/WhatsApp)
        [HttpGet("whatsapp")]
        public IActionResult VerificarWhatsApp(
            [FromQuery(Name = "hub.mode")] string mode,
            [FromQuery(Name = "hub.challenge")] string challenge,
            [FromQuery(Name = "hub.verify_token")] string verifyToken)
        {
            // Token de verificación (cámbialo por uno seguro)
            const string tokenEsperado = "mypechat_token_2026";

            if (mode == "subscribe" && verifyToken == tokenEsperado)
            {
                return Content(challenge);
            }

            return Forbid();
        }

        // POST: Recibir mensajes de WhatsApp
        [HttpPost("whatsapp")]
        public IActionResult RecibirWhatsApp([FromBody] WhatsAppWebhookPayload payload)
        {
            try
            {
                var mensaje = payload?.Entry?
                    .FirstOrDefault()?.Changes?
                    .FirstOrDefault()?.Value?.Messages?
                    .FirstOrDefault()?.Text?.Body;

                if (string.IsNullOrEmpty(mensaje))
                {
                    return Ok(); // Ignorar mensajes vacíos o de estado
                }

                var respuesta = _intentService.ProcesarMensaje(mensaje);

                // Aquí más adelante se enviará la respuesta real a WhatsApp
                // Por ahora solo la devolvemos para pruebas
                return Ok(new
                {
                    recibido = mensaje,
                    respuesta = respuesta
                });
            }
            catch
            {
                return Ok(); // Siempre responder 200 a Meta
            }
        }

        // Endpoint de prueba (para probar sin WhatsApp)
        [HttpPost("test")]
        public IActionResult ProbarMensaje([FromBody] TestMessageDto dto)
        {
            var respuesta = _intentService.ProcesarMensaje(dto.Mensaje ?? "");
            return Ok(new
            {
                recibido = dto.Mensaje,
                respuesta = respuesta
            });
        }
    }

    // DTOs simples para el webhook
    public class TestMessageDto
    {
        public string? Mensaje { get; set; }
    }

    public class WhatsAppWebhookPayload
    {
        public List<WhatsAppEntry>? Entry { get; set; }
    }

    public class WhatsAppEntry
    {
        public List<WhatsAppChange>? Changes { get; set; }
    }

    public class WhatsAppChange
    {
        public WhatsAppValue? Value { get; set; }
    }

    public class WhatsAppValue
    {
        public List<WhatsAppMessage>? Messages { get; set; }
    }

    public class WhatsAppMessage
    {
        public WhatsAppText? Text { get; set; }
    }

    public class WhatsAppText
    {
        public string? Body { get; set; }
    }
}