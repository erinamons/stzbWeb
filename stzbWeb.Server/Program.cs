var builder = WebApplication.CreateBuilder(args);

// 添加控制器
builder.Services.AddControllers();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend",
        policy =>
        {
            policy.WithOrigins(
                "https://localhost:7114",      // 开发环境
                "http://192.168.1.5:7114"    // 局域网 IP（根据实际修改）
                )
                  .AllowAnyMethod()
                  .AllowAnyHeader();
        });
});

// 添加 Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseCors("AllowFrontend");
app.UseAuthorization();

app.MapControllers();

// 静态文件
app.UseStaticFiles();

app.Run();