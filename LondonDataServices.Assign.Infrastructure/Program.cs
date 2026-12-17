// ---------------------------------------------------------
// Copyright (c) North East London ICB. All rights reserved.
// ---------------------------------------------------------

using LondonDataServices.Assign.Infrastructure.Services;

namespace LondonDataServices.Assign.Infrastructure
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var scriptGenerationService = new ScriptGenerationService();
            scriptGenerationService.GeneratePrLintScript(branchName: "main");
        }
    }
}
