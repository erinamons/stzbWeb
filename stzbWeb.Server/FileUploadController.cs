using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace stzbWeb.Server.Controllers;

[ApiController]
[Route("api/[controller]")]
public class FileUploadController : ControllerBase
{

    private readonly IWebHostEnvironment _env;

    public FileUploadController(IWebHostEnvironment env)
    {
        _env = env;
    }

    [HttpPost("save-generals")]
    public async Task<IActionResult> SaveGenerals([FromBody] JsonElement generalsJson)
    {
        try
        {
            // 获取 WebRootPath，如果为 null 则从 ContentRootPath 构建
            string webRootPath = _env.WebRootPath;
            if (string.IsNullOrEmpty(webRootPath))
            {
                webRootPath = Path.Combine(_env.ContentRootPath, "wwwroot");
                // 输出日志以便调试
                Console.WriteLine($"WebRootPath 为 null，使用 ContentRootPath 构建: {webRootPath}");
            }

            // 构建文件路径
            var filePath = Path.Combine(webRootPath, "data", "generals.json");
            var directory = Path.GetDirectoryName(filePath);

            // 确保目录存在
            if (!Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory!);
            }

            // 格式化 JSON 并写入文件
            var options = new JsonSerializerOptions { WriteIndented = true };
            string jsonString = JsonSerializer.Serialize(generalsJson, options);
            await System.IO.File.WriteAllTextAsync(filePath, jsonString);

            return Ok(new { success = true, message = "文件保存成功" });
        }
        catch (Exception ex)
        {
            // 记录详细异常信息
            Console.WriteLine($"保存失败: {ex}");
            return StatusCode(500, new { success = false, message = ex.Message });
        }
    }
}