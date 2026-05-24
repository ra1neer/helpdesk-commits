Log.Logger = new LoggerConfiguration().WriteTo.Console().WriteTo.File("logs/helpdesk.log", rollingInterval: RollingInterval.Day).CreateLogger();
