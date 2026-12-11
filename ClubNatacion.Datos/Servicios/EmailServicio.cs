using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using System;
using System.Collections.Generic;
using System.Linq;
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
                    body {{ font-family: 'Segoe UI', Arial, sans-serif; background-color: #f4f6f9; margin: 0; padding: 0; }}
                    .wrapper {{ width: 100%; table-layout: fixed; background-color: #f4f6f9; padding-bottom: 40px; }}
                    .main {{ background-color: #ffffff; margin: 0 auto; width: 100%; max-width: 600px; border-spacing: 0; color: #07142B; border-radius: 8px; overflow: hidden; margin-top: 40px; box-shadow: 0 4px 10px rgba(0,0,0,0.1); }}
                    .header {{ background-color: #07142B; padding: 30px; text-align: center; border-bottom: 4px solid #C9A35E; }}
                    .header h1 {{ color: #C9A35E; margin: 0; font-size: 26px; letter-spacing: 2px; text-transform: uppercase; }}
                    .header p {{ color: #ffffff; margin: 5px 0 0 0; font-size: 12px; letter-spacing: 1px; opacity: 0.8; }}
                    .content {{ padding: 40px 30px; background-color: #ffffff; }}
                    .content h2 {{ color: #07142B; margin-top: 0; font-size: 20px; }}
                    .content p {{ color: #4a5568; line-height: 1.6; font-size: 15px; }}
                    .highlight {{ color: #07142B; font-weight: bold; background-color: #fdf8ee; padding: 2px 6px; border-radius: 4px; }}
                    .footer {{ background-color: #07142B; text-align: center; padding: 20px; color: #8d9db6; font-size: 12px; }}
                    .footer-wave {{ font-size: 24px; color: #C9A35E; margin-bottom: 10px; letter-spacing: -2px; }}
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
                                        <p>CLUB DE NATACIÓN</p>
                                    </td>
                                </tr>
                                <tr>
                                    <td class='content'>
                                        <h2>{titulo}</h2>
                                        {contenido}
                                    </td>
                                </tr>
                                <tr>
                                    <td class='footer'>
                                        <div class='footer-wave'>~ ~ ~ ~ ~ ~</div>
                                        <p>Fuerza · Disciplina · Pasión</p>
                                        <p>Este es un correo automático, por favor no responder.</p>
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
                string asunto = "Confirmación de Inscripción - Aurora Club";
                string contenido = $@"
                <p>¡Hola! Nos alegra informarte que se ha registrado la inscripción del alumno:</p>
                <p class='highlight'>{nombreAlumno}</p>
                <p>Por favor, confirme la inscripción en el sistema de gestión para completar el proceso.</p>";
                return Enviar(asunto, GenerarPlantillaHtml("Inscripción Registrada", contenido), correoAlumno);
            }

            public bool NotificarEliminacion(string nombreAlumno)
            {
                string asunto = "Confirmación de Eliminación - Aurora Club";
                string contenido = $@"
                <p>Se ha solicitado la baja de nuestro sistema del siguiente alumno:</p>
                <p class='highlight'>{nombreAlumno}</p>
                <p>Si usted ha autorizado esta acción, por favor confirme la eliminación en el sistema de gestión.</p>";
                return Enviar(asunto, GenerarPlantillaHtml("Solicitud de Baja", contenido), _correoAdmin);
            }

            public bool NotificarPagoMensualidad(string nombreAlumno, decimal monto, string mes, string correoAlumno)
            {
                string asunto = "Recibo de Pago - Aurora Club";
                string contenido = $@"
                <p>Hemos recibido con éxito el pago de la mensualidad correspondiente a:</p>
                <p class='highlight'>{nombreAlumno}</p>
                <table style='width: 100%; margin-top: 20px; border-collapse: collapse;'>
                    <tr style='background-color: #f4f6f9;'>
                        <td style='padding: 10px; border: 1px solid #e2e8f0; font-weight: bold;'>Concepto</td>
                        <td style='padding: 10px; border: 1px solid #e2e8f0;'>Mensualidad {mes}</td>
                    </tr>
                    <tr>
                        <td style='padding: 10px; border: 1px solid #e2e8f0; font-weight: bold;'>Monto</td>
                        <td style='padding: 10px; border: 1px solid #e2e8f0; color: #C9A35E; font-weight: bold;'>${monto}</td>
                    </tr>
                </table>
                <p style='margin-top: 20px;'>Por favor, confirme la recepción del pago en el sistema.</p>";
                return Enviar(asunto, GenerarPlantillaHtml("Recibo de Pago", contenido), correoAlumno);
            }

            public bool NotificarCompetencia(string nombreAlumno, string nombreCompetencia, string fecha, string correoAlumno)
            {
                string asunto = "Aceptación en Competencia - Aurora Club";
                string contenido = $@"
                <p>¡Tenemos grandes noticias! El alumno:</p>
                <p class='highlight'>{nombreAlumno}</p>
                <p>Ha sido oficialmente aceptado para participar en la competencia:</p>
                <div style='background-color: #07142B; color: white; padding: 15px; border-left: 4px solid #C9A35E; margin: 20px 0;'>
                    <h3 style='margin: 0 0 5px 0; color: #C9A35E;'>{nombreCompetencia}</h3>
                    <p style='margin: 0; color: #ffffff;'>Fecha del evento: <strong>{fecha}</strong></p>
                </div>
                <p>Por favor, confirme la aceptación en el sistema de gestión.</p>";
                return Enviar(asunto, GenerarPlantillaHtml("Aceptación en Competencia", contenido), correoAlumno);
            }
        }
    }
