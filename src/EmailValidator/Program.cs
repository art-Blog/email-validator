using EmailValidator.Cli;
using EmailValidator.Rules;
using EmailValidator.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddSingleton<IEmailValidationService, EmailValidationService>();
builder.Services.AddSingleton<RuleDefinitionProvider>();
builder.Services.AddSingleton<ICliCommand, ValidateEmailCommand>();
builder.Services.AddSingleton<ICliCommand, ShowRulesCommand>();
builder.Services.AddSingleton<CliModule>();

var host = builder.Build();

var cliModule = host.Services.GetRequiredService<CliModule>();
return await cliModule.ExecuteAsync(args);
