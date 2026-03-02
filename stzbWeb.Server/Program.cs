var builder = WebApplication.CreateBuilder(args);

// 添加控制器
builder.Services.AddControllers();

// 添加 CORS 策略
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend",
        policy =>
        {
            policy.WithOrigins("https://localhost:7114") // 你的前端地址（务必写对）
                  .AllowAnyMethod()
                  .AllowAnyHeader();
        });
});

// 添加 Swagger（可选）
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// 启用 CORS 中间件：必须放在 UseRouting 之后，UseAuthorization 之前
app.UseRouting();
app.UseCors("AllowFrontend");   // 关键：使用 CORS 策略
app.UseAuthorization();

app.MapControllers();

// 如果提供静态文件（如 data/generals.json），需启用静态文件中间件
app.UseStaticFiles(new StaticFileOptions
{
    OnPrepareResponse = ctx =>
    {
        // 对 data/generals.json 禁用缓存
        if (ctx.File.Name == "generals.json" && ctx.Context.Request.Path.StartsWithSegments("/data"))
        {
            ctx.Context.Response.Headers.Append("Cache-Control", "no-cache, no-store, must-revalidate");
            ctx.Context.Response.Headers.Append("Pragma", "no-cache");
            ctx.Context.Response.Headers.Append("Expires", "0");
        }
    }
});

app.Run();