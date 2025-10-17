using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.OpenApi.Models;
using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using ApiDeTeste2.IOT;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.AddCors(options =>
{
	options.AddDefaultPolicy(
		policy =>
		{
			policy
			.AllowAnyOrigin() //Apenas em Dev
			.AllowAnyHeader()
			.AllowAnyMethod();
		});
});

builder.Services.AddControllers()
	.AddJsonOptions(x => 
		x.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles);

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
	c.SwaggerDoc("v1", new OpenApiInfo { Title = "API Gestao pessoas", Version = "v1" });

	c.AddSecurityDefinition(
	"Bearer",
	new OpenApiSecurityScheme
	{
		In = ParameterLocation.Header,
		Description = "Copie 'Bearer ' + token",
		Name = "Authorization",
		Type = SecuritySchemeType.ApiKey
	});

	c.AddSecurityRequirement(new OpenApiSecurityRequirement
	{
		{
			new OpenApiSecurityScheme
			{
				In = ParameterLocation.Header,
				Name = "Bearer",
                //    Scheme = "oauth2",
                Reference = new OpenApiReference
				{
					Type = ReferenceType.SecurityScheme,
					Id = "Bearer"
				}
			},
			new List<string>()
		}
	});

});

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(
options =>
{
	options.TokenValidationParameters = new TokenValidationParameters
	{
		ValidateIssuer = true,
		ValidateAudience = true,
		ValidateLifetime = true,
		ValidateIssuerSigningKey = true,
		ValidIssuer = builder.Configuration["Jwt:Issuer"],
		ValidAudience = builder.Configuration["Jwt:Audience"],
		IssuerSigningKey = new SymmetricSecurityKey(
			Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]))
	};
});

var app = builder.Build();

// Configure the HTTP request pipeline.
//if (app.Environment.IsDevelopment())
//{
app.MapControllerRoute("default", "{controller}/{action=Index}/{id?}");

app.UseSwagger(c =>
{
	c.RouteTemplate = "docs/{documentName}/swagger.json";
	c.PreSerializeFilters.Add((swaggerDoc, httpReq) =>
	{
		if (!httpReq.Headers.ContainsKey("Referer")) return;

		var referer = httpReq?.Headers["Referer"].ToString() ?? "";
		Regex regex = new(@"(.*?)\/docs.*", RegexOptions.IgnoreCase);
		var match = regex.Match(referer);

		if (match.Groups.Count <= 0) return;

		var serverUrl = match.Groups[1].Value;
		swaggerDoc.Servers = new List<OpenApiServer> { new() { Url = serverUrl } };
	});
});
app.UseSwaggerUI(c =>
{
	c.RoutePrefix = "docs";
	c.SwaggerEndpoint("v1/swagger.json", "V1");
});
//}

app.UseHttpsRedirection();

app.UseCors();

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();
