using Microsoft.AspNetCore.Mvc;
using System.IO;
using System.Threading.Tasks;

namespace DNUResourceBooker.Web.Controllers
{
    [ApiController]
    [Route("api/admin/log")]
    public class AdminLogController : ControllerBase
    {
        private static readonly object _logLock = new object();

        [HttpPost]
        public IActionResult PostLog([FromBody] AdminLogEntry entry)
        {
            var logDir = Path.Combine(Directory.GetCurrentDirectory(), "Logs");
            if (!Directory.Exists(logDir))
                Directory.CreateDirectory(logDir);

            var logFile = Path.Combine(logDir, $"log-{System.DateTime.Now:yyyyMMdd}.txt");
            var logLine = $"[{System.DateTime.Now:yyyy-MM-dd HH:mm:ss}] {entry.Message}\n";
            lock (_logLock)
            {
                System.IO.File.AppendAllText(logFile, logLine);
            }
            return Ok();
        }
    }

    public class AdminLogEntry
    {
        public required string Message { get; set; }
    }
} 