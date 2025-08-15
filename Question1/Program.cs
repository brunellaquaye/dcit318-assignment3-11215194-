using System;
using System.Collections.Generic;

// MODELS 

public record Transaction(int Id, DateTime Date, decimal Amount, string Category);
