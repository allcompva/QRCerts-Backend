// Decompiled with JetBrains decompiler
// Type: QRCerts.Api.Controllers.UploadController
// Assembly: QRCerts.Api, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 727CB6D4-E29D-47B1-9E4A-93BB4836AB5B
// Assembly location: C:\Users\allco\Downloads\QRCerts_full\src\QRCerts.Api\bin\Release\net8.0\publish\QRCerts.Api.dll

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

#nullable enable
namespace QRCerts.Api.Controllers
{
  [ApiController]
  [Route("api/app/upload")]
  [Authorize]
  public class UploadController : ControllerBase
  {
    private readonly IWebHostEnvironment _environment;
    private readonly ILogger<UploadController> _logger;

    public UploadController(IWebHostEnvironment environment, ILogger<UploadController> logger)
    {
      this._environment = environment;
      this._logger = logger;
    }

    [HttpPost("image")]
    public async Task<IActionResult> UploadImage(IFormFile file)
    {
      UploadController uploadController = this;
      try
      {
        if (file == null || file.Length == 0L)
          return (IActionResult) uploadController.BadRequest((object) new
          {
            message = "No se seleccionó ningún archivo"
          });
        string[] source = new string[5]
        {
          ".jpg",
          ".jpeg",
          ".png",
          ".gif",
          ".bmp"
        };
        string lowerInvariant = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!((IEnumerable<string>) source).Contains<string>(lowerInvariant))
          return (IActionResult) uploadController.BadRequest((object) new
          {
            message = "Solo se permiten archivos de imagen (jpg, jpeg, png, gif, bmp)"
          });
        if (file.Length > 5242880L)
          return (IActionResult) uploadController.BadRequest((object) new
          {
            message = "El archivo no puede ser mayor a 5MB"
          });
        string str = Path.Combine(uploadController._environment.WebRootPath ?? "wwwroot", "uploads", "images");
        if (!Directory.Exists(str))
          Directory.CreateDirectory(str);
        DefaultInterpolatedStringHandler interpolatedStringHandler = new DefaultInterpolatedStringHandler(0, 2);
        interpolatedStringHandler.AppendFormatted<Guid>(Guid.NewGuid());
        interpolatedStringHandler.AppendFormatted(lowerInvariant);
        string fileName = interpolatedStringHandler.ToStringAndClear();
        using (FileStream stream = new FileStream(Path.Combine(str, fileName), FileMode.Create))
          await file.CopyToAsync((Stream) stream);
        uploadController._logger.LogInformation("Imagen subida exitosamente: {FileName}", (object) fileName);
        return (IActionResult) uploadController.Ok((object) new
        {
          fileName = fileName,
          originalName = file.FileName,
          size = file.Length,
          message = "Imagen subida exitosamente"
        });
      }
      catch (Exception ex)
      {
        uploadController._logger.LogError(ex, "Error al subir imagen");
        return (IActionResult) uploadController.StatusCode(500, (object) new
        {
          message = "Error interno del servidor al subir la imagen"
        });
      }
    }

    [HttpDelete("image/{fileName}")]
    public IActionResult DeleteImage(string fileName)
    {
      try
      {
        string path = Path.Combine(Path.Combine(this._environment.WebRootPath ?? "wwwroot", "uploads", "images"), fileName);
        if (!System.IO.File.Exists(path))
          return (IActionResult) this.NotFound((object) new
          {
            message = "Archivo no encontrado"
          });
        System.IO.File.Delete(path);
        this._logger.LogInformation("Imagen eliminada exitosamente: {FileName}", (object) fileName);
        return (IActionResult) this.Ok((object) new
        {
          message = "Imagen eliminada exitosamente"
        });
      }
      catch (Exception ex)
      {
        this._logger.LogError(ex, "Error al eliminar imagen: {FileName}", (object) fileName);
        return (IActionResult) this.StatusCode(500, (object) new
        {
          message = "Error interno del servidor al eliminar la imagen"
        });
      }
    }
  }
}
