using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
namespace ClubNatacion.Negocios.Utilidades
{
    public class EmailServicio
    {
        private readonly string _smtpServer = "smtp.gmail.com";
        private readonly int _smtpPort = 587;
        private readonly string _emailEmisor = "lexbridge.notificaciones@gmail.com";
        private readonly string _passwordEmisor = "aldk iudc mhwt hpke";
        private readonly string _correoAdmin = "akim4082@gmail.com";

        private string GenerarPlantillaHtml(string titulo, string contenido)
        {
            return $@"
            <!DOCTYPE html>
            <html lang='es'>
            <head>
                <meta charset='UTF-8'>
                <style>
                    body {{ font-family: 'Century Gothic', 'Segoe UI', Arial, sans-serif; background-color: #f4f6f9; margin: 0; padding: 0; }}
                    .wrapper {{ width: 100%; table-layout: fixed; background-color: #f4f6f9; padding-bottom: 40px; }}
                    .main {{ background-color: #ffffff; margin: 0 auto; width: 100%; max-width: 600px; border-spacing: 0; color: #07142B; border-radius: 8px; overflow: hidden; margin-top: 40px; box-shadow: 0 4px 10px rgba(0,0,0,0.1); }}
                    .header {{ background-color: #07142B; padding: 30px; text-align: center; border-bottom: 4px solid #C9A35E; }}
                    .header h1 {{ color: #C9A35E; margin: 0; font-size: 26px; letter-spacing: 2px; text-transform: uppercase; }}
                    .header p {{ color: #ffffff; margin: 5px 0 0 0; font-size: 12px; letter-spacing: 1px; opacity: 0.85; }}
                    .content {{ padding: 36px 30px; background-color: #ffffff; }}
                    .content h2 {{ color: #07142B; margin-top: 0; font-size: 20px; }}
                    .content p {{ color: #4a5568; line-height: 1.6; font-size: 15px; }}
                    .highlight {{ color: #07142B; font-weight: bold; background-color: #fdf8ee; padding: 6px 10px; border-left: 4px solid #C9A35E; border-radius: 4px; display: inline-block; }}
                    .footer {{ background-color: #07142B; text-align: center; padding: 20px; color: #8d9db6; font-size: 12px; }}
                    .footer-wave {{ font-size: 22px; color: #C9A35E; margin-bottom: 8px; letter-spacing: -2px; }}
                </style>
            </head>
            <body>
                <table class='wrapper' role='presentation'>
                    <tr>
                        <td align='center'>
                            <table class='main' role='presentation'>
                                <tr>
                                    <td class='header'>
                                        <h1>AURORA</h1>
                                        <p>CLUB DE NATACION</p>
                                    </td>
                                </tr>
                                <tr>
                                    <td class='content'>
                                        <h2>{WebUtility.HtmlEncode(titulo)}</h2>
                                        {contenido}
                                    </td>
                                </tr>
                                <tr>
                                    <td class='footer'>
                                        <div class='footer-wave'>~ ~ ~ ~ ~ ~</div>
                                        <p>Fuerza · Disciplina · Pasion</p>
                                        <p>Este es un correo automatico, por favor no responder.</p>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                </table>
            </body>
            </html>";
        }

        private bool Enviar(string asunto, string cuerpoHtml, string correoDestino)
        {
            try
            {
                var mensaje = new MimeMessage();
                mensaje.From.Add(new MailboxAddress("Aurora Club", _emailEmisor));
                mensaje.To.Add(new MailboxAddress("Destinatario", correoDestino));
                mensaje.Subject = asunto;

                var bodyBuilder = new BodyBuilder { HtmlBody = cuerpoHtml };
                mensaje.Body = bodyBuilder.ToMessageBody();

                using (var client = new SmtpClient())
                {
                    client.Connect(_smtpServer, _smtpPort, SecureSocketOptions.StartTls);
                    client.Authenticate(_emailEmisor, _passwordEmisor);
                    client.Send(mensaje);
                    client.Disconnect(true);
                }
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception("Error al enviar el correo: " + ex.Message);
            }
        }

        public bool NotificarInscripcion(string nombreAlumno, string correoAlumno)
        {
            string asunto = "Confirmacion de Inscripcion - Aurora Club";
            string contenido = $@"
                <p>Hola! Nos alegra informarte que se ha registrado la inscripcion del alumno:</p>
                <p class='highlight'>{WebUtility.HtmlEncode(nombreAlumno)}</p>
                <p>Por favor, confirme la inscripcion en el sistema de gestion para completar el proceso.</p>";
            return Enviar(asunto, GenerarPlantillaHtml("Inscripcion Registrada", contenido), correoAlumno);
        }

        public bool NotificarEliminacion(string nombreAlumno)
        {
            string asunto = "Confirmacion de Eliminacion - Aurora Club";
            string contenido = $@"
                <p>Se ha solicitado la baja de nuestro sistema del siguiente alumno:</p>
                <p class='highlight'>{WebUtility.HtmlEncode(nombreAlumno)}</p>
                <p>Si usted ha autorizado esta accion, por favor confirme la eliminacion en el sistema de gestion.</p>";
            return Enviar(asunto, GenerarPlantillaHtml("Solicitud de Baja", contenido), _correoAdmin);
        }

        public bool NotificarPagoMensualidad(string nombreAlumno, decimal monto, string mes, string correoAlumno)
        {
            string asunto = "Recibo de Pago - Aurora Club";
            string contenido = $@"
                <p>Hemos recibido con exito el pago de la mensualidad correspondiente a:</p>
                <p class='highlight'>{WebUtility.HtmlEncode(nombreAlumno)}</p>
                <table style='width: 100%; margin-top: 20px; border-collapse: collapse;'>
                    <tr style='background-color: #f4f6f9;'>
                        <td style='padding: 10px; border: 1px solid #e2e8f0; font-weight: bold;'>Concepto</td>
                        <td style='padding: 10px; border: 1px solid #e2e8f0;'>Mensualidad {WebUtility.HtmlEncode(mes)}</td>
                    </tr>
                    <tr>
                        <td style='padding: 10px; border: 1px solid #e2e8f0; font-weight: bold;'>Monto</td>
                        <td style='padding: 10px; border: 1px solid #e2e8f0; color: #C9A35E; font-weight: bold;'>${monto}</td>
                    </tr>
                </table>
                <p style='margin-top: 20px;'>Por favor, confirme la recepcion del pago en el sistema.</p>";
            return Enviar(asunto, GenerarPlantillaHtml("Recibo de Pago", contenido), correoAlumno);
        }

        public bool NotificarCompetencia(string nombreAlumno, string nombreCompetencia, string fecha, string correoAlumno)
        {
            string asunto = "Aceptacion en Competencia - Aurora Club";
            string contenido = $@"
                <p>Tenemos grandes noticias! El alumno:</p>
                <p class='highlight'>{WebUtility.HtmlEncode(nombreAlumno)}</p>
                <p>Ha sido oficialmente aceptado para participar en la competencia:</p>
                <div style='background-color: #07142B; color: white; padding: 15px; border-left: 4px solid #C9A35E; margin: 20px 0; border-radius: 4px;'>
                    <h3 style='margin: 0 0 5px 0; color: #C9A35E;'>{WebUtility.HtmlEncode(nombreCompetencia)}</h3>
                    <p style='margin: 0; color: #ffffff;'>Fecha del evento: <strong>{WebUtility.HtmlEncode(fecha)}</strong></p>
                </div>
                <p>Por favor, confirme la aceptacion en el sistema de gestion.</p>";
            return Enviar(asunto, GenerarPlantillaHtml("Aceptacion en Competencia", contenido), correoAlumno);
        }

        public bool EnviarCorreoFelicitacionPodio(
            string destinatario,
            string nombreAlumno,
            string puestoPodio,
            string competencia,
            string estilo,
            TimeSpan tiempo)
        {
            if (string.IsNullOrWhiteSpace(destinatario))
                return false;

            string asunto = $"Felicidades {nombreAlumno}! Alcanzaste el {puestoPodio} en Aurora Club";
            string contenido = $@"
                <p>Hola <strong>{WebUtility.HtmlEncode(nombreAlumno)}</strong>,</p>
                <p>Queremos felicitarte por tu excelente desempeno en <strong>{WebUtility.HtmlEncode(competencia)}</strong>. Tu esfuerzo te ha llevado al podio:</p>
                <div style='background-color: #07142B; color: #ffffff; padding: 16px; border-left: 4px solid #C9A35E; margin: 18px 0; border-radius: 4px;'>
                    <p style='margin: 4px 0; color: #C9A35E; font-size: 16px;'><strong>Posicion: {WebUtility.HtmlEncode(puestoPodio)}</strong></p>
                    <p style='margin: 4px 0; color: #ffffff;'><strong>Estilo:</strong> {WebUtility.HtmlEncode(estilo)}</p>
                    <p style='margin: 4px 0; color: #ffffff;'><strong>Tiempo registrado:</strong> {WebUtility.HtmlEncode(tiempo.ToString())}</p>
                </div>
                <p style='color: #07142B; font-weight: bold;'>Sigue entrenando con esa misma dedicacion!</p>";

            return Enviar(asunto, GenerarPlantillaHtml("Felicitaciones en el Podio", contenido), destinatario);
        }

        public bool EnviarHorarioHtml(string correoDestino, string nombreAlumno, DataTable dtHorarios)
        {
            if (string.IsNullOrWhiteSpace(correoDestino) || dtHorarios == null || dtHorarios.Rows.Count == 0)
                return false;

            StringBuilder headers = new StringBuilder();
            foreach (DataColumn col in dtHorarios.Columns)
            {
                string nombreCol = col.ColumnName.ToLower();
                if (nombreCol == "id" || nombreCol.StartsWith("id_"))
                    continue;

                headers.Append(
                    $"<th style='padding:10px 12px; background-color:#07142B; color:#C9A35E; text-align:left; font-size:12px; border-bottom:2px solid #C9A35E;'>{WebUtility.HtmlEncode(col.ColumnName.ToUpper())}</th>"
                );
            }

            StringBuilder rows = new StringBuilder();
            int indiceFila = 0;
            foreach (DataRow fila in dtHorarios.Rows)
            {
                string bgColor = indiceFila % 2 == 0 ? "#ffffff" : "#f4f6f9";
                rows.Append($"<tr style='background-color:{bgColor};'>");

                foreach (DataColumn col in dtHorarios.Columns)
                {
                    string nombreCol = col.ColumnName.ToLower();
                    if (nombreCol == "id" || nombreCol.StartsWith("id_"))
                        continue;

                    string valor = fila[col]?.ToString() ?? "";
                    rows.Append(
                        $"<td style='padding:9px 12px; color:#07142B; font-size:13px; border-bottom:1px solid #e2e8f0;'>{WebUtility.HtmlEncode(valor)}</td>"
                    );
                }

                rows.Append("</tr>");
                indiceFila++;
            }

            string contenido = $@"
                <p>Hola <strong>{WebUtility.HtmlEncode(nombreAlumno)}</strong>, aqui tienes el horario actualizado de entrenamientos:</p>
                <table style='width: 100%; margin-top: 16px; border-collapse: collapse; border: 1px solid #e2e8f0;'>
                    <thead><tr>{headers}</tr></thead>
                    <tbody>{rows}</tbody>
                </table>
                <p style='margin-top: 18px;'>Recuerda llegar con anticipacion y tu equipo completo para cada sesion.</p>";

            return Enviar(
                "Horario de Natacion - Aurora Club",
                GenerarPlantillaHtml("Horario Oficial de Entrenamientos", contenido),
                correoDestino
            );
        }
    }
}