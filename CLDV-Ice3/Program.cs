using System;
using Microsoft.Azure.Functions.Worker.Configuration;
using Microsoft.Extensions.Hosting;
using Azure.Data.Tables;
using Microsoft.Extensions.DependencyInjection;

var host = new HostBuilder()
    .ConfigureFunctionsWorkerDefaults()
    .ConfigureAppConfiguration(config => { })
    .ConfigureServices((context, services) =>
    {
        string storageConn = context.Configuration.GetConnectionString("AzureWebJobsStorage");
        services.AddSingleton(_ => new TableServiceClient(storageConn));
    })
    .Build();

host.Run();
