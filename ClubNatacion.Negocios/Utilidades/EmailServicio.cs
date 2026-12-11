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
                        client.Connect(_smtpServer, _smtpPort, MailKit.Security.SecureSocketOptions.StartTls);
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
                string cuerpo = $@"
                <div style='font-family: Arial; background-color: #07142B; color: white; padding: 20px;'>
                    <h2 style='color: #C9A35E;'>Aurora Club de Natación</h2>
                    <p>Se ha registrado la inscripción del alumno: <strong>{nombreAlumno}</strong></p>
                    <p>Por favor, confirme la inscripción en el sistema.</p>
                </div>";
                return Enviar(asunto, cuerpo, correoAlumno);
            }

            public bool NotificarEliminacion(string nombreAlumno)
            {
                string asunto = "Confirmación de Eliminación - Aurora Club";
                string cuerpo = $@"
                <div style='font-family: Arial; background-color: #07142B; color: white; padding: 20px;'>
                    <h2 style='color: #C9A35E;'>Aurora Club de Natación</h2>
                    <p>Se ha solicitado eliminar al alumno: <strong>{nombreAlumno}</strong></p>
                    <p>Por favor, confirme la eliminación en el sistema.</p>
                </div>";
                return Enviar(asunto, cuerpo, _correoAdmin);
            }

            public bool NotificarPagoMensualidad(string nombreAlumno, decimal monto, string mes, string correoAlumno)
            {
                string asunto = "Recibo de Pago - Aurora Club";
                string cuerpo = $@"
                <div style='font-family: Arial; background-color: #07142B; color: white; padding: 20px;'>
                    <h2 style='color: #C9A35E;'>Aurora Club de Natación</h2>
                    <p>Se ha recibido el pago de la mensualidad de: <strong>{nombreAlumno}</strong></p>
                    <p>Mes: <strong>{mes}</strong></p>
                    <p>Monto: <strong>${monto}</strong></p>
                    <p>Por favor, confirme la recepción del pago en el sistema.</p>
                </div>";
                return Enviar(asunto, cuerpo, correoAlumno);
            }

            public bool NotificarCompetencia(string nombreAlumno, string nombreCompetencia, string fecha, string correoAlumno)
            {
                string asunto = "Aceptación en Competencia - Aurora Club";
                string cuerpo = $@"
                <div style='font-family: Arial; background-color: #07142B; color: white; padding: 20px;'>
                    <h2 style='color: #C9A35E;'>Aurora Club de Natación</h2>
                    <p>El alumno <strong>{nombreAlumno}</strong> ha sido aceptado en la competencia:</p>
                    <p><strong>{nombreCompetencia}</strong> el día <strong>{fecha}</strong></p>
                    <p>Por favor, confirme la aceptación en el sistema.</p>
                </div>";
                return Enviar(asunto, cuerpo, correoAlumno);
            }
        }
    }
