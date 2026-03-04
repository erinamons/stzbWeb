using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using System.Collections.Generic;
using stzbWeb.Server.Models;
using Microsoft.AspNetCore.Http;
namespace stzbWeb.Server.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AdminController : ControllerBase
{
    private readonly IWebHostEnvironment _env;
    private readonly string _generalsPath;
    private readonly string _skillsPath;
    private readonly string _gameDataPath;

    public AdminController(IWebHostEnvironment env)
    {
        _env = env;
        _generalsPath = Path.Combine(_env.WebRootPath, "data", "generals.json");
        _skillsPath = Path.Combine(_env.WebRootPath, "data", "skills.json"); // 假设战法数据存储文件
        _gameDataPath = Path.Combine(_env.ContentRootPath, "App_Data", "game_data.json");
    }

    // ---------- 密码验证 ----------
    private bool IsValidAdminPassword(string password)
    {
        var adminPassword = Environment.GetEnvironmentVariable("ADMIN_PASSWORD") ?? "admin123";
        return password == adminPassword;
    }

    [HttpPost("verify-password")]
    public IActionResult VerifyPassword([FromBody] string password)
    {
        if (IsValidAdminPassword(password))
            return Ok(new { success = true });
        return Unauthorized(new { success = false });
    }

    // ---------- 武将管理 ----------
    [HttpGet("generals")]
    public async Task<IActionResult> GetGenerals()
    {
        if (!System.IO.File.Exists(_generalsPath))
            return Ok(new List<General>());

        var json = await System.IO.File.ReadAllTextAsync(_generalsPath);
        return Ok(JsonDocument.Parse(json).RootElement);
    }

    
    [HttpPut("generals/{id}")]
    public async Task<IActionResult> UpdateGeneral(int id, [FromBody] JsonElement updatedGeneral)
    {
        var json = await System.IO.File.ReadAllTextAsync(_generalsPath);
        var generals = JsonSerializer.Deserialize<List<General>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        var index = generals.FindIndex(g => g.Id == id);
        if (index == -1) return NotFound();

        var newGeneral = JsonSerializer.Deserialize<General>(updatedGeneral.GetRawText(), new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        generals[index] = newGeneral;

        var output = JsonSerializer.Serialize(generals, new JsonSerializerOptions { WriteIndented = true });
        await System.IO.File.WriteAllTextAsync(_generalsPath, output);
        return Ok(new { success = true });
    }

    [HttpDelete("generals/{id}")]
    public async Task<IActionResult> DeleteGeneral(int id)
    {
        var json = await System.IO.File.ReadAllTextAsync(_generalsPath);
        var generals = JsonSerializer.Deserialize<List<General>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        var removed = generals.RemoveAll(g => g.Id == id);
        if (removed == 0) return NotFound();

        var output = JsonSerializer.Serialize(generals, new JsonSerializerOptions { WriteIndented = true });
        await System.IO.File.WriteAllTextAsync(_generalsPath, output);
        return Ok(new { success = true });
    }

    // ---------- 战法管理 ----------
    [HttpGet("skills")]
    public async Task<IActionResult> GetSkills()
    {
        try
        {
            if (!System.IO.File.Exists(_skillsPath))
                return Ok(new List<Skill>());

            var json = await System.IO.File.ReadAllTextAsync(_skillsPath);
            var skills = JsonSerializer.Deserialize<List<Skill>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            return Ok(skills ?? new List<Skill>());
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = ex.Message });
        }
    }

    [HttpPost("skills")]
    public async Task<IActionResult> AddSkill([FromBody] JsonElement newSkill)
    {
        try
        {
            var json = await System.IO.File.ReadAllTextAsync(_skillsPath);
            var skills = JsonSerializer.Deserialize<List<Skill>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new List<Skill>();

            var skill = JsonSerializer.Deserialize<Skill>(newSkill.GetRawText(), new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            if (skill == null)
                return BadRequest(new { error = "无效的战法数据" });

            // 生成新 ID
            int newId = skills.Any() ? skills.Max(s => s.Id) + 1 : 1;
            skill.Id = newId;

            skills.Add(skill);

            var output = JsonSerializer.Serialize(skills, new JsonSerializerOptions { WriteIndented = true });
            await System.IO.File.WriteAllTextAsync(_skillsPath, output);

            return Ok(new { success = true, id = newId });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = ex.Message });
        }
    }

    [HttpPut("skills/{id}")]
    public async Task<IActionResult> UpdateSkill(int id, [FromBody] JsonElement updatedSkill)
    {
        try
        {
            var json = await System.IO.File.ReadAllTextAsync(_skillsPath);
            var skills = JsonSerializer.Deserialize<List<Skill>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new List<Skill>();
            var index = skills.FindIndex(s => s.Id == id);
            if (index == -1)
                return NotFound(new { error = "战法不存在" });

            var newSkill = JsonSerializer.Deserialize<Skill>(updatedSkill.GetRawText(), new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            skills[index] = newSkill;

            var output = JsonSerializer.Serialize(skills, new JsonSerializerOptions { WriteIndented = true });
            await System.IO.File.WriteAllTextAsync(_skillsPath, output);
            return Ok(new { success = true });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = ex.Message });
        }
    }

    [HttpDelete("skills/{id}")]
    public async Task<IActionResult> DeleteSkill(int id)
    {
        try
        {
            var json = await System.IO.File.ReadAllTextAsync(_skillsPath);
            var skills = JsonSerializer.Deserialize<List<Skill>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new List<Skill>();
            var removed = skills.RemoveAll(s => s.Id == id);
            if (removed == 0)
                return NotFound(new { error = "战法不存在" });

            var output = JsonSerializer.Serialize(skills, new JsonSerializerOptions { WriteIndented = true });
            await System.IO.File.WriteAllTextAsync(_skillsPath, output);
            return Ok(new { success = true });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = ex.Message });
        }
    }

    // ---------- 游戏数据 ----------
    [HttpGet("game-data")]
    public async Task<IActionResult> GetGameData()
    {
        if (!System.IO.File.Exists(_gameDataPath))
            return Ok(new { }); // 返回空对象
        var json = await System.IO.File.ReadAllTextAsync(_gameDataPath);
        return Ok(JsonDocument.Parse(json).RootElement);
    }

    [HttpPost("game-data")]
    public async Task<IActionResult> SaveGameData([FromBody] JsonElement gameData)
    {
        var json = JsonSerializer.Serialize(gameData, new JsonSerializerOptions { WriteIndented = true });
        await System.IO.File.WriteAllTextAsync(_gameDataPath, json);
        return Ok(new { success = true });
    }

    [HttpPost("upload-general-image/{id}")]
    public async Task<IActionResult> UploadGeneralImage(int id, IFormFile file)
    {
        try
        {
            if (file == null || file.Length == 0)
                return BadRequest(new { error = "未选择文件" });

            // 获取武将信息（可选，用于验证或生成文件名）
            var json = await System.IO.File.ReadAllTextAsync(_generalsPath);
            var generals = JsonSerializer.Deserialize<List<General>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            var general = generals.FirstOrDefault(g => g.Id == id);
            if (general == null)
                return NotFound(new { error = "武将不存在" });

            // 生成文件名：card_名字_势力_兵种_ID.jpg
            string fileName = $"card_{general.Name}_{general.Force}_{general.ArmyType}_{general.Id}.jpg";
            // 如果武将模型中已有 ImageFileName 且不为空，也可以使用自定义名称
            if (!string.IsNullOrEmpty(general.ImageFileName))
                fileName = general.ImageFileName;

            var uploadsFolder = Path.Combine(_env.WebRootPath, "images", "generals");
            if (!Directory.Exists(uploadsFolder))
                Directory.CreateDirectory(uploadsFolder);

            var filePath = Path.Combine(uploadsFolder, fileName);
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            return Ok(new { success = true, fileName });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = ex.Message });
        }
    }


    [HttpPost("generals")]
    public async Task<IActionResult> AddGeneral([FromBody] JsonElement newGeneral)
    {
        try
        {
            var json = await System.IO.File.ReadAllTextAsync(_generalsPath);
            var generals = JsonSerializer.Deserialize<List<General>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            var general = JsonSerializer.Deserialize<General>(newGeneral.GetRawText(), new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            if (general == null)
                return BadRequest(new { error = "无效的武将数据" });

            // 生成新 ID（最大 ID + 1，若空则从 100000 开始）
            int newId = generals.Any() ? generals.Max(g => g.Id) + 1 : 100000;
            general.Id = newId;

            generals.Add(general);

            var output = JsonSerializer.Serialize(generals, new JsonSerializerOptions { WriteIndented = true });
            await System.IO.File.WriteAllTextAsync(_generalsPath, output);

            return Ok(new { success = true, id = newId });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = ex.Message });
        }
    }


}