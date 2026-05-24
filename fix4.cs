var circuitBreaker = Policy.Handle<Exception>().CircuitBreakerAsync(3, TimeSpan.FromSeconds(30), onBreak: (ex, delay) => Log.Error("Circuit broken"));
